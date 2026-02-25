namespace GameOfLife.Core
{
    public sealed class LifeEngine
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public RuleSet Rules { get; private set; }
        public Stats Statistics { get; } = new();

        private HashSet<(int x, int y)> _alive = [];
        private readonly Dictionary<(int x, int y), int> _neighborCounts = [];

        public LifeEngine(int width, int height, RuleSet? rules = null)
        {
            Resize(width, height);
            Rules = rules ?? RuleSet.Conway();
        }

        public void Resize(int width, int height)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException("Invalid board size");
            Width = width; Height = height;
            Clear();
        }

        public void SetRules(RuleSet rules)
        {
            Rules = rules;
        }

        public void Clear()
        {
            _alive.Clear();
            Statistics.Reset();
        }

        public void Toggle(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            var cell = (x, y);
            if (_alive.Contains(cell)) _alive.Remove(cell); else _alive.Add(cell);
            Statistics.Alive = _alive.Count;
        }

        public void Randomize(double density = 0.25)
        {
            var rnd = Random.Shared;
            _alive.Clear();
            int total = (int)(Width * Height * density);
            for (int i = 0; i < total; i++)
            {
                _alive.Add((rnd.Next(Width), rnd.Next(Height)));
            }
            Statistics.Reset();
            Statistics.Alive = _alive.Count;
        }

        public void Step()
        {
            _neighborCounts.Clear();

            foreach (var cell in _alive)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;

                        int nx = cell.x + dx;
                        int ny = cell.y + dy;

                        if (nx >= 0 && ny >= 0 && nx < Width && ny < Height)
                        {
                            var neighbor = (nx, ny);
                            _neighborCounts.TryGetValue(neighbor, out int currentCount);
                            _neighborCounts[neighbor] = currentCount + 1;
                        }
                    }
                }
            }

            var nextGeneration = new HashSet<(int x, int y)>();
            long bornThis = 0, diedThis = 0;

            foreach (var (cell, count) in _neighborCounts)
            {
                bool isAlive = _alive.Contains(cell);

                if (isAlive)
                {
                    if (Rules.Survive.Contains(count))
                    {
                        nextGeneration.Add(cell);
                    }
                }
                else
                {
                    if (Rules.Birth.Contains(count))
                    {
                        nextGeneration.Add(cell);
                        bornThis++;
                    }
                }
            }
            
            diedThis = _alive.Count - (nextGeneration.Count - bornThis);
            _alive = nextGeneration;
            Statistics.UpdateAfterStep(bornThis, diedThis, _alive.Count);
        }

        public void LoadAlive(IEnumerable<(int x, int y)> alive)
        {
            _alive = new HashSet<(int x, int y)>(alive);
            Statistics.Reset();
            Statistics.Alive = _alive.Count;
        }

        public IEnumerable<(int x, int y)> GetAlive() => _alive;
    }
}
