# GameOfLife

An interactive cellular automaton simulator built with **WPF (.NET 8)**. Explore Conway's Game of Life and beyond — configure custom birth/survival rules, edit the board by hand, run continuous animations, and watch populations evolve in real time.

![WPF](https://img.shields.io/badge/WPF-.NET%208-blueviolet)

<img width="1919" height="1029" alt="image" src="https://github.com/user-attachments/assets/438a37be-683b-4783-9f53-7bf79deef80d" />

## Features

| Feature | Description |
| :--- | :--- |
| **Configurable Board Size** | Set any width × height (100×100 and above). |
| **Custom Rules** | Enter rules in `B.../S...` notation (e.g. `B3/S23` for Conway, `B36/S23` for HighLife). |
| **Cell Editing** | Click cells to toggle them on/off when the simulation is paused. |
| **Randomize & Clear** | Fill the board with random live cells or wipe it clean in one click. |
| **Step & Animate** | Advance a single generation or run continuous animation with adjustable speed (20–1000 ms). |
| **Live Statistics** | Track generation count, total births, total deaths, and current population. |
| **Save / Load State** | Persist the board, dimensions, and rules to a text file and reload later. |
| **PNG Export** | Export the current board as a PNG image. |
| **Smooth Zoom** | Mouse-wheel zoom with anchor-to-cursor behavior; the entire board stays alive even when zoomed in. |
| **Visual Customization** | Choose cell color (Lime, Red, DodgerBlue, Orange, Magenta) and shape (Square, Circle). |
| **WPF Showcase** | Demonstrates styles, control templates, triggers, data binding, commands, and MVVM architecture. |

## Tech Stack

- **Framework:** WPF on .NET 8 (`net8.0-windows`)
- **Architecture:** MVVM (`INotifyPropertyChanged`, `ICommand`)
- **Rendering:** `BitmapSource` pixel buffer for fast, flicker-free drawing
- **Simulation Engine:** `HashSet`-based sparse grid — only live cells consume memory

## Project Structure

```
GameOfLife/
??? Core/
?   ??? LifeEngine.cs          # Simulation logic (step, toggle, randomize)
?   ??? RuleSet.cs             # Birth/Survival rule parser (B.../S... notation)
?   ??? StateSerializer.cs     # Save/load board state to text file
?   ??? Stats.cs               # Generation & population statistics
??? Rendering/
?   ??? BoardRenderer.cs       # Bitmap rendering (square / circle cells, palette)
??? ViewModels/
?   ??? GameViewModel.cs       # Main ViewModel — binds UI to engine
?   ??? RelayCommand.cs        # ICommand implementation
??? MainWindow.xaml             # UI layout (side panel + scrollable board)
??? MainWindow.xaml.cs          # Code-behind (mouse input, zoom handling)
??? App.xaml                    # Application entry point
??? App.xaml.cs
??? GameOfLife.csproj           # Project file (.NET 8, WPF)
```

## Requirements

- **.NET SDK** 8.0 or higher
- **Windows** (WPF is Windows-only)

## How to Run

1. **Clone the repository:**

```sh
git clone https://github.com/<your-username>/GameOfLife.git
cd GameOfLife
```

2. **Build & run:**

```sh
dotnet restore
dotnet run
```

3. **Use the app:**
   - Set board dimensions and rules in the left panel, then click **Init**.
   - Click **Random** to populate the board, or click individual cells to draw patterns.
   - Press **Run** to start the animation, **Stop** to pause, **Step** for a single generation.
   - Adjust speed with the slider. Zoom in/out with the mouse wheel.
   - **Save State** / **Load State** to persist your board to a `.txt` file.
   - **Export PNG** to save the current view as an image.

## Rule Format

Rules follow the `B.../S...` notation:

| Rule String | Name | Description |
| :--- | :--- | :--- |
| `B3/S23` | Conway's Game of Life | Classic — a cell is born with 3 neighbors, survives with 2 or 3. |
| `B36/S23` | HighLife | Like Conway but also births with 6 neighbors — produces replicators. |
| `B1357/S1357` | Replicator | Symmetric rule — every pattern replicates. |

## State File Format

Plain text, easily editable:

```
100,100
B3/S23
12,34
56,78
...
```

- **Line 1:** `width,height`
- **Line 2:** Rule string
- **Remaining lines:** `x,y` coordinates of live cells
