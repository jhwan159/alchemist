using System;
using System.Collections.Generic;
using System.Linq;

namespace Alchemist.Core
{
    // 달인 기록 = 노트의 결과 기록 = 처방전
    public sealed class BrewRecord
    {
        public readonly Item[] Slots;
        public readonly PotionDef Potion;
        public readonly Essence Result;
        public readonly Grade Grade;
        public readonly bool Big;

        public BrewRecord(Item[] slots, PotionDef potion, Essence result, Grade grade, bool big)
        {
            Slots = slots;
            Potion = potion;
            Result = result;
            Grade = grade;
            Big = big;
        }
    }

    public enum Phase { Morning, Open, Night, Ended }

    // 게임 상태 전체. 씬은 이것만 부른다.
    // 명령은 될 때만 true를 돌려주고 Changed를 쏜다. 안 될 때는 아무것도 바꾸지 않는다.
    public sealed class Shop
    {
        public const int CauldronSlots = 5, BigBatch = 3;

        public event Action Changed;

        readonly List<Item> slots = new List<Item>();
        readonly Dictionary<(PotionDef potion, Grade grade), int> potions = new Dictionary<(PotionDef, Grade), int>();
        readonly List<BrewRecord> log = new List<BrewRecord>();
        readonly List<BrewRecord> recipes = new List<BrewRecord>();
        readonly HashSet<PotionDef> books = new HashSet<PotionDef>();
        readonly HashSet<Processing> machines = new HashSet<Processing>();
        readonly DayPlan[] days;
        int visit;                                       // 오늘 손님 목록에서의 순번

        public Shop(DayPlan[] days = null) => this.days = days ?? new DayPlan[0];

        public Phase Phase { get; private set; }
        public int Day { get; private set; } = 1;
        public int Coins { get; private set; }
        public int Reputation { get; private set; }
        public int SupplyRequests { get; private set; }
        public CustomerDef Customer { get; private set; }    // 응대 중인 손님, 없으면 null
        public Payment? LastPayment { get; private set; }    // 이 손님에게 받은 값. null = 아직 응대 중
        public Inventory Items { get; } = new Inventory();
        public Knowledge Knowledge { get; } = new Knowledge();
        public IReadOnlyList<Item> Slots => slots;       // 솥은 칸만 기억한다. 재고는 Brew 때 한 번에 뺀다
        public bool BigCauldron { get; private set; }
        public PotionDef Target { get; private set; }    // 막대의 목표 범위, Brew의 판정 기준
        public IReadOnlyDictionary<(PotionDef potion, Grade grade), int> Potions => potions;
        public IReadOnlyList<BrewRecord> Log => log;
        public IReadOnlyList<BrewRecord> Recipes => recipes;
        public bool CanRegisterRecipes { get; private set; }
        public bool HasBigCauldron { get; private set; }

        public bool Knows(PotionDef p) => books.Contains(p);
        public bool Has(Processing machine) => machines.Contains(machine);
        public int Free(Item i) => Items.Left(i, slots);    // 상자에 남은 수 (재고 − 솥에 넣은 몫)

        public void Unlock(PotionDef[] books = null, Processing[] machines = null, bool recipes = false, bool bigCauldron = false)
        {
            if (books != null) this.books.UnionWith(books);
            if (machines != null) this.machines.UnionWith(machines);
            CanRegisterRecipes |= recipes;
            HasBigCauldron |= bigCauldron;
            Changed?.Invoke();
        }

        // ── 공방 ──

        public bool Taste(IngredientDef i)
        {
            if (!TakeFree(new Item(i))) return false;
            Knowledge.Taste(i);
            return Done();
        }

        public bool Process(Item raw, Processing machine)
        {
            if (raw.Processing != Processing.None || machine == Processing.None || !Has(machine)) return false;
            if (!TakeFree(raw)) return false;
            var made = new Item(raw.Ingredient, machine);
            Items.Add(made);
            Knowledge.See(made);
            return Done();
        }

        public bool AddToCauldron(Item i)
        {
            if (slots.Count >= CauldronSlots) return false;
            if (Items.Count(i) <= slots.Count(s => s.Equals(i))) return false;   // 손으로는 가진 것만 넣는다
            slots.Add(i);
            if (!Items.CanCover(slots, 1))
            {
                slots.RemoveAt(slots.Count - 1);
                return false;
            }
            return Done();
        }

        public bool RemoveFromCauldron(int slot)
        {
            if (slot < 0 || slot >= slots.Count) return false;
            slots.RemoveAt(slot);
            return Done();
        }

        public bool SetTarget(PotionDef p)
        {
            if (!Knows(p)) return false;
            Target = p;
            return Done();
        }

        // null = 달일 수 없음(목표 없음·빈 솥·재고 부족)
        public Grade? Brew()
        {
            int batch = BigCauldron ? BigBatch : 1;
            if (Target == null || slots.Count == 0 || !Items.CanCover(slots, batch)) return null;

            var result = slots.Aggregate(new Essence(), (sum, s) => sum + s.Essence);
            var grade = Judge.Evaluate(Target, result);
            Items.Consume(slots, batch);
            Knowledge.CountBrew(slots);
            if (grade != Grade.Fail)
            {
                potions.TryGetValue((Target, grade), out int have);
                potions[(Target, grade)] = have + batch;
            }
            log.Add(new BrewRecord(slots.ToArray(), Target, result, grade, BigCauldron));
            slots.Clear();
            Done();
            return grade;
        }

        // Log의 마지막이 성공·정밀일 때 처방전으로 등록한다.
        public bool RegisterRecipe()
        {
            if (!CanRegisterRecipes || log.Count == 0) return false;
            var last = log[log.Count - 1];
            if (last.Grade == Grade.Fail) return false;
            if (recipes.Any(r => r.Potion == last.Potion && Sorted(r.Slots).SequenceEqual(Sorted(last.Slots)))) return false;
            recipes.Add(last);
            return Done();
        }

        public bool FillFromRecipe(BrewRecord r)
        {
            if (!recipes.Contains(r) || !Items.CanCover(r.Slots, 1)) return false;
            slots.Clear();
            slots.AddRange(r.Slots);
            Target = r.Potion;
            return Done();
        }

        public bool SetBigCauldron(bool on)
        {
            if (on && !HasBigCauldron) return false;
            BigCauldron = on;
            return Done();
        }

        // ── 가게 ──

        // 보급 + 해금, Morning → Open, 첫 손님
        public bool StartDay()
        {
            if (Phase != Phase.Morning || Day > days.Length) return false;
            var today = days[Day - 1];
            AddSupply(today);
            Phase = Phase.Open;
            visit = 0;
            Customer = today.Customers.Length > 0 ? today.Customers[0] : null;
            LastPayment = null;
            Unlock(today.Books, today.Machines, today.Recipes, today.BigCauldron);
            return true;
        }

        // 그날 보급을 한 번 더 받는다. 무료지만 횟수를 센다(종료 화면).
        public bool RequestSupply()
        {
            if (Phase != Phase.Open) return false;
            AddSupply(days[Day - 1]);
            SupplyRequests++;
            return Done();
        }

        public bool ChooseSymptom(SymptomDef s) => SetTarget(s.Cure);

        // 증상이 맞았는지는 건넨 포션이 손님 증상의 약인가로만 본다.
        public bool HandOver(PotionDef p, Grade g)
        {
            if (Customer == null || LastPayment != null) return false;
            if (!potions.TryGetValue((p, g), out int have)) return false;
            if (have == 1) potions.Remove((p, g));
            else potions[(p, g)] = have - 1;
            return Pay(Economy.Settle(g, p == Customer.Symptom.Cure));
        }

        // 못 만들고 보낸다.
        public bool SendAway()
        {
            if (Customer == null || LastPayment != null) return false;
            return Pay(Economy.Settle(null, false));
        }

        // 다음 손님, 없으면 Open → Night
        public bool NextCustomer()
        {
            if (Phase != Phase.Open || (Customer != null && LastPayment == null)) return false;
            var customers = days[Day - 1].Customers;
            visit++;
            Customer = visit < customers.Length ? customers[visit] : null;
            LastPayment = null;
            if (Customer == null) Phase = Phase.Night;
            return Done();
        }

        // Night → 다음 날 Morning, 마지막 날이면 Ended
        public bool EndDay()
        {
            if (Phase != Phase.Night) return false;
            if (Day == days.Length) Phase = Phase.Ended;
            else
            {
                Day++;
                Phase = Phase.Morning;
            }
            return Done();
        }

        void AddSupply(DayPlan day)
        {
            foreach (var (item, count) in day.Supply) Items.Add(item, count);
        }

        bool Pay(Payment payment)
        {
            Coins += payment.Coins + payment.Tip;
            Reputation += payment.Reputation;
            LastPayment = payment;
            return Done();
        }

        // 재고에서 1개 꺼낸다. 솥에 넣어 둔 몫은 꺼내지 않는다.
        bool TakeFree(Item i)
        {
            if (!Items.TryTake(i)) return false;
            if (Items.CanCover(slots, 1)) return true;
            Items.Add(i);
            return false;
        }

        static IEnumerable<Item> Sorted(Item[] items) =>
            items.OrderBy(i => i.Ingredient.Id, StringComparer.Ordinal).ThenBy(i => i.Processing);

        bool Done()
        {
            Changed?.Invoke();
            return true;
        }
    }
}
