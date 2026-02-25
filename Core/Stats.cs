namespace GameOfLife.Core
{
    public sealed class Stats
    {
        public long Generation { get; private set; }
        public long BornTotal { get; private set; }
        public long DiedTotal { get; private set; }
        public int Alive { get; internal set; }

        public void Reset()
        {
            Generation = 0;
            BornTotal = 0;
            DiedTotal = 0;
            Alive = 0;
        }

        public void UpdateAfterStep(long born, long died, int alive)
        {
            Generation++;
            BornTotal += born;
            DiedTotal += died;
            Alive = alive;
        }
    }
}