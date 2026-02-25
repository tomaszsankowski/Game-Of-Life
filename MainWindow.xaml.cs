using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GameOfLife.ViewModels;

namespace GameOfLife
{
    public partial class MainWindow : Window
    {
        private GameViewModel _vm;
        public MainWindow()
        {
            InitializeComponent();
            _vm = new GameViewModel();
            DataContext = _vm;
        }

        private void BoardImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var pos = e.GetPosition((IInputElement)sender);
            if (_vm.RenderBitmap == null) return;

            int cellSize = _vm.CellSize;
            double zoom = _vm.Zoom;
            int x = (int)(pos.X / (cellSize * zoom));
            int y = (int)(pos.Y / (cellSize * zoom));
            _vm.ToggleCellAt(x, y);
        }

        private void BoardScroll_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (_vm == null || _vm.RenderBitmap == null) return;
            double oldZoom = _vm.Zoom;
            double delta = e.Delta > 0 ? 1.1 : 1.0 / 1.1;
            double newZoom = Math.Clamp(oldZoom * delta, 0.1, 100.0);

            var scroll = (ScrollViewer)sender;
            var mouseOnImage = e.GetPosition(BoardImage);
            var mouseOnScroll = e.GetPosition(scroll);

            double worldX = mouseOnImage.X / oldZoom;
            double worldY = mouseOnImage.Y / oldZoom;

            _vm.Zoom = newZoom;

            double newContentX = worldX * newZoom;
            double newContentY = worldY * newZoom;

            double targetHOffset = newContentX - mouseOnScroll.X;
            double targetVOffset = newContentY - mouseOnScroll.Y;

            scroll.ScrollToHorizontalOffset(Math.Max(0, targetHOffset));
            scroll.ScrollToVerticalOffset(Math.Max(0, targetVOffset));

            e.Handled = true;
        }
    }
}