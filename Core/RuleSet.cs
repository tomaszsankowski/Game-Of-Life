namespace GameOfLife.Core
{
    public sealed class RuleSet
    {
        public HashSet<int> Birth { get; } = [];
        public HashSet<int> Survive { get; } = [];

        public RuleSet() { }
        public RuleSet(IEnumerable<int> birth, IEnumerable<int> survive)
        {
            Birth = new HashSet<int>(birth);
            Survive = new HashSet<int>(survive);
        }

        public static RuleSet Conway() => new([3], [2, 3]);

        public static bool TryParse(string? text, out RuleSet rules)
        {
            rules = Conway();
            if (string.IsNullOrWhiteSpace(text)) return true;
            try
            {
                var r = new RuleSet();
                var parts = text.ToUpper().Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var p in parts)
                {
                    if (p.StartsWith('B'))
                    {
                        foreach (var ch in p.AsSpan(1)) if (char.IsDigit(ch)) r.Birth.Add(ch - '0');
                    }
                    else if (p.StartsWith('S'))
                    {
                        foreach (var ch in p.AsSpan(1)) if (char.IsDigit(ch)) r.Survive.Add(ch - '0');
                    }
                }
                if (r.Birth.Count == 0 && r.Survive.Count == 0) return false;
                rules = r;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public override string ToString()
        {
            var b = string.Concat(Birth.OrderBy(x => x));
            var s = string.Concat(Survive.OrderBy(x => x));
            return $"B{b}/S{s}";
        }
    }
}
