public partial class Program
{
    static int height;
    static int width;

    static void GetTerminalSize()
    {
        height = Console.WindowHeight;
        width = Console.WindowWidth;
    }

    void OnTerminalResize(int r, int c)
    {
        height = r;
        width = c;
        CenterText(new Term { rows = r, cols = c }, [$"Rows: {r}, Cols: {c}"]);
    }

    public static async Task Main()
    {
        var p = new Program();
        Console.CursorVisible = false;
        Console.TreatControlCAsInput = true;
        Console.Write("\x1b[2J");

        GetTerminalSize();
        p.OnTerminalResize(height, width);

        _ = Task.Run(async () =>
        {
            while (true)
            {
                if (Console.WindowHeight != height || Console.WindowWidth != width)
                {
                    p.OnTerminalResize(Console.WindowHeight, Console.WindowWidth);
                }
                await Task.Delay(100);
            }
        });

        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Q || (key.Key == ConsoleKey.C && key.Modifiers.HasFlag(ConsoleModifiers.Control)))
                {
                    break;
                }
            }
            await Task.Delay(50);
        }

        Console.CursorVisible = true;
        Console.Write("\x1b[2J");
    }
  
    void CenterText(Term term, string[] text)
    {
      Console.Write("\x1b[2J");

      var startRow = Math.Max(1, Math.Floor((double)(term.rows - text.Length) / 2));

      for (int i = 0; i < text.Length; i++)
      {
        var line = text[i];
        var startCol = Math.Max(1, Math.Floor((double)(term.cols - line.Length) / 2));

        Console.Write($"\x1b[{startRow + i};{startCol}H{line}");
      }

      Console.Write($"\x1b[{term.rows};1H");
    }
    
}

public class Term 
{
  public int rows;
  public int cols;
}
