using System.IO;
using System.Text;

namespace GameOfLife.Core
{
    public static class StateSerializer
    {
        public static void Save(string path, int width, int height, RuleSet rules, IEnumerable<(int x, int y)> alive)
        {
            using var sw = new StreamWriter(path, false, Encoding.UTF8);
            sw.WriteLine($"{width},{height}");
            sw.WriteLine(rules.ToString());
            foreach (var (x, y) in alive)
                sw.WriteLine($"{x},{y}");
        }

        public static (int width, int height, RuleSet rules, List<(int x, int y)> alive) Load(string path)
        {
            var lines = File.ReadAllLines(path);
            if (lines.Length < 2) throw new InvalidDataException("Invalid file format");
            var size = lines[0].Split(',');
            int width = int.Parse(size[0]);
            int height = int.Parse(size[1]);
            if (!RuleSet.TryParse(lines[1], out var rules)) throw new InvalidDataException("Invalid rules");
            var alive = new List<(int x, int y)>();
            foreach (var line in lines.Skip(2))
            {
                var p = line.Split(',');
                if (p.Length == 2 && int.TryParse(p[0], out var x) && int.TryParse(p[1], out var y)) alive.Add((x, y));
            }
            return (width, height, rules, alive);
        }
    }
}
