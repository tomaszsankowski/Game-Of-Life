using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using GameOfLife.Core;
using GameOfLife.Rendering;

namespace GameOfLife.ViewModels
{
    public sealed class GameViewModel : INotifyPropertyChanged
    {
        private LifeEngine _engine;
        private readonly BoardRenderer _renderer = new();
        private readonly DispatcherTimer _timer = new();

        private int _width = 100;
        public int Width
        {
            get => _width;
            set { if (Set(ref _width, value)) ResizeEngine(); }
        }

        private int _height = 100;
        public int Height
        {
            get => _height;
            set { if (Set(ref _height, value)) ResizeEngine(); }
        }

        private string _rulesText = "B3/S23";
        public string RulesText
        {
            get => _rulesText;
            set { if (Set(ref _rulesText, value)) TryApplyRules(); }
        }

        public int CellSize { get; } = 6;

        private double _zoom = 1.0;
        public double Zoom
        {
            get => _zoom;
            set { if (Set(ref _zoom, value)) { OnPropertyChanged(nameof(BoardViewWidth)); OnPropertyChanged(nameof(BoardViewHeight)); } }
        }

        private int _speed = 200;
        public int Speed
        {
            get => _speed;
            set { if (Set(ref _speed, value)) { if (IsRunning) _timer.Interval = TimeSpan.FromMilliseconds(value); OnPropertyChanged(nameof(SpeedLabel)); } }
        }

        private bool _isRunning;
        public bool IsRunning
        {
            get => _isRunning;
            private set { if (Set(ref _isRunning, value)) { RunCommand.RaiseCanExecuteChanged(); StopCommand.RaiseCanExecuteChanged(); } }
        }

        public string SpeedLabel => Speed.ToString();

        private string _selectedColor = "Lime";
        public string SelectedColor
        {
            get => _selectedColor;
            set { if (Set(ref _selectedColor, value)) { _renderer.CellColor = (Color)ColorConverter.ConvertFromString(value)!; UpdateRender(); } }
        }

        private string _selectedShape = "Square";
        public string SelectedShape
        {
            get => _selectedShape;
            set { if (Set(ref _selectedShape, value)) { _renderer.Shape = value; UpdateRender(); } }
        }

        private BitmapSource? _renderBitmap;
        public BitmapSource? RenderBitmap
        {
            get => _renderBitmap;
            private set { if (Set(ref _renderBitmap, value)) { OnPropertyChanged(nameof(BoardViewWidth)); OnPropertyChanged(nameof(BoardViewHeight)); } }
        }

        public double BoardViewWidth => (RenderBitmap?.PixelWidth ?? 0) * Zoom;
        public double BoardViewHeight => (RenderBitmap?.PixelHeight ?? 0) * Zoom;

        private long _generation;
        public long Generation { get => _generation; private set => Set(ref _generation, value); }
        private long _born;
        public long Born { get => _born; private set => Set(ref _born, value); }
        private long _died;
        public long Died { get => _died; private set => Set(ref _died, value); }
        private int _alive;
        public int Alive { get => _alive; private set => Set(ref _alive, value); }

        public ObservableCollection<string> Colors { get; } = new(new[] { "Lime", "Red", "DodgerBlue", "Orange", "Magenta" });
        public ObservableCollection<string> Shapes { get; } = new(new[] { "Square", "Circle" });

        public RelayCommand InitCommand { get; }
        public RelayCommand RandomizeCommand { get; }
        public RelayCommand ClearCommand { get; }
        public RelayCommand StepCommand { get; }
        public RelayCommand RunCommand { get; }
        public RelayCommand StopCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand LoadCommand { get; }
        public RelayCommand ExportImageCommand { get; }

        public GameViewModel()
        {
            _engine = new LifeEngine(_width, _height, RuleSet.Conway());
            _renderer.CellSize = CellSize;
            _renderer.Shape = _selectedShape;
            _renderer.CellColor = (Color)ColorConverter.ConvertFromString(_selectedColor)!;

            _timer.Interval = TimeSpan.FromMilliseconds(_speed);
            _timer.Tick += (s, e) => { _engine.Step(); UpdateStatsFromEngine(); UpdateRender(); };

            InitCommand = new RelayCommand(Init);
            RandomizeCommand = new RelayCommand(() => { _engine.Randomize(0.25); UpdateStatsFromEngine(); UpdateRender(); });
            ClearCommand = new RelayCommand(() => { _engine.Clear(); UpdateStatsFromEngine(); UpdateRender(); });
            StepCommand = new RelayCommand(() => { _engine.Step(); UpdateStatsFromEngine(); UpdateRender(); });
            RunCommand = new RelayCommand(Start, () => !IsRunning);
            StopCommand = new RelayCommand(Stop, () => IsRunning);
            SaveCommand = new RelayCommand(SaveState);
            LoadCommand = new RelayCommand(LoadState);
            ExportImageCommand = new RelayCommand(ExportImage);

            UpdateStatsFromEngine();
            UpdateRender();
        }

        private void Init()
        {
            TryApplyRules();
            _engine = new LifeEngine(_width, _height, ParseRulesOrDefault());
            Stop();
            UpdateStatsFromEngine();
            UpdateRender();
        }

        private void Start()
        {
            _timer.Interval = TimeSpan.FromMilliseconds(Speed);
            _timer.Start();
            IsRunning = true;
        }

        private void Stop()
        {
            _timer.Stop();
            IsRunning = false;
        }

        private void ResizeEngine()
        {
            _engine.Resize(_width, _height);
            UpdateRender();
        }

        private void TryApplyRules()
        {
            if (RuleSet.TryParse(_rulesText, out var rules)) _engine.SetRules(rules);
        }

        private RuleSet ParseRulesOrDefault()
        {
            return RuleSet.TryParse(_rulesText, out var rules) ? rules : RuleSet.Conway();
        }

        public void ToggleCellAt(int x, int y)
        {
            if (IsRunning) return;
            _engine.Toggle(x, y);
            UpdateStatsFromEngine();
            UpdateRender();
        }

        private void UpdateStatsFromEngine()
        {
            Generation = _engine.Statistics.Generation;
            Born = _engine.Statistics.BornTotal;
            Died = _engine.Statistics.DiedTotal;
            Alive = _engine.Statistics.Alive;
        }

        private void UpdateRender()
        {
            RenderBitmap = _renderer.RenderBitmap(_engine.Width, _engine.Height, _engine.GetAlive() as IReadOnlyCollection<(int x, int y)> ?? _engine.GetAlive().ToList());
        }

        private void SaveState()
        {
            var dlg = new Microsoft.Win32.SaveFileDialog { Filter = "Game of Life (*.txt)|*.txt|All (*.*)|*.*" };
            if (dlg.ShowDialog() == true)
            {
                StateSerializer.Save(dlg.FileName, _engine.Width, _engine.Height, _engine.Rules, _engine.GetAlive());
            }
        }

        private void LoadState()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Game of Life (*.txt)|*.txt|All (*.*)|*.*" };
            if (dlg.ShowDialog() == true)
            {
                var state = StateSerializer.Load(dlg.FileName);
                Width = state.width;
                Height = state.height;
                RulesText = state.rules.ToString();
                _engine = new LifeEngine(state.width, state.height, state.rules);
                _engine.LoadAlive(state.alive);
                Stop();
                UpdateStatsFromEngine();
                UpdateRender();
            }
        }

        private void ExportImage()
        {
            var dlg = new Microsoft.Win32.SaveFileDialog { Filter = "PNG Image (*.png)|*.png" };
            if (dlg.ShowDialog() == true && RenderBitmap != null)
            {
                using var fs = new FileStream(dlg.FileName, FileMode.Create);
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(RenderBitmap));
                encoder.Save(fs);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            return true;
        }
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
