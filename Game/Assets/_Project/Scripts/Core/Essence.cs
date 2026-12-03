using System;

namespace Alchemist.Core
{
    public enum Axis { Life, Warmth, Purity }

    public enum Processing { None, Dried, Aged, Cooled }

    // 성분 3종. 음수는 반대 속성(진정·냉기·탁함)이다.
    public readonly struct Essence : IEquatable<Essence>
    {
        public readonly int Life, Warmth, Purity;

        public Essence(int life, int warmth, int purity)
        {
            Life = life;
            Warmth = warmth;
            Purity = purity;
        }

        public int this[Axis a] => a == Axis.Life ? Life : a == Axis.Warmth ? Warmth : Purity;

        public Essence With(Axis a, int value) => new Essence(
            a == Axis.Life ? value : Life,
            a == Axis.Warmth ? value : Warmth,
            a == Axis.Purity ? value : Purity);

        // 절댓값이 가장 큰 성분. 동률은 데이터에서 금지한다 (GameDataTests).
        public Axis MainAxis
        {
            get
            {
                var main = Axis.Life;
                if (Math.Abs(Warmth) > Math.Abs(this[main])) main = Axis.Warmth;
                if (Math.Abs(Purity) > Math.Abs(this[main])) main = Axis.Purity;
                return main;
            }
        }

        public static Essence operator +(Essence a, Essence b) =>
            new Essence(a.Life + b.Life, a.Warmth + b.Warmth, a.Purity + b.Purity);

        public bool Equals(Essence o) => Life == o.Life && Warmth == o.Warmth && Purity == o.Purity;
        public override bool Equals(object o) => o is Essence e && Equals(e);
        public override int GetHashCode() => (Life * 31 + Warmth) * 31 + Purity;
        public override string ToString() => $"{Life} / {Warmth} / {Purity}";
    }

    public static class ProcessingRules
    {
        // 세기 구간 하나의 폭과 같다: 말리면 세기가 한 단계 올라간다.
        public const int DryBoost = 2;

        public static Essence Apply(Essence e, Processing p)
        {
            var main = e.MainAxis;
            int v = e[main];
            switch (p)
            {
                case Processing.Dried: return e.With(main, v + DryBoost * Math.Sign(v));
                case Processing.Aged: return e.With(main, -v);
                case Processing.Cooled: return new Essence().With(main, v);
                default: return e;
            }
        }
    }
}
