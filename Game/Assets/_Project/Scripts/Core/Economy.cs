namespace Alchemist.Core
{
    public enum Outcome { Nothing, Wrong, Good, Great }    // 값 표의 4줄. 손님 반응도 이것으로 고른다

    public readonly struct Payment
    {
        public readonly Outcome Outcome;
        public readonly int Coins, Tip, Reputation;

        public Payment(Outcome outcome, int coins, int tip, int reputation)
        {
            Outcome = outcome;
            Coins = coins;
            Tip = tip;
            Reputation = reputation;
        }
    }

    // 값의 출처: 「03 포션 가게 프로토타입 기획서」 6장 값 표.
    public static class Economy
    {
        public const int Price = 10, PreciseTip = 3;

        // handed == null: 못 만들고 보냄. rightCure: 건넨 포션이 손님 증상의 약인가.
        public static Payment Settle(Grade? handed, bool rightCure)
        {
            if (handed == null || handed == Grade.Fail) return new Payment(Outcome.Nothing, 0, 0, 0);
            if (!rightCure) return new Payment(Outcome.Wrong, Price, 0, 0);
            return handed == Grade.Precise
                ? new Payment(Outcome.Great, Price, PreciseTip, 2)
                : new Payment(Outcome.Good, Price, 0, 1);
        }
    }
}
