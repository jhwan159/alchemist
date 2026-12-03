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
