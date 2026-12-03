namespace Alchemist.Core
{
    public readonly struct Payment
    {
        public readonly int Coins, Tip, Reputation;

        public Payment(int coins, int tip, int reputation)
        {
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
            if (handed == null || handed == Grade.Fail) return new Payment(0, 0, 0);
            if (!rightCure) return new Payment(Price, 0, 0);
            return handed == Grade.Precise ? new Payment(Price, PreciseTip, 2) : new Payment(Price, 0, 1);
        }
    }
}
