using System;
using FinalPract1;

namespace FinalPract1
{
    class Program
    {
        const int WindowWidth = 84;
        const int WindowHeight = 25;

        static void Main()
        {
            Console.SetWindowSize(WindowWidth, WindowHeight);
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.Clear();

            var files = FileRepository.GetMockFiles();
            var renderer = new NcRenderer(WindowWidth, WindowHeight);

            renderer.DrawMenuBar();
            renderer.DrawFrame();
            renderer.DrawCatalogInfo();
            renderer.DrawLeftPanel(files);
            renderer.DrawRightPanel(files);
            renderer.DrawHotKeys();

            Console.SetCursorPosition(0, WindowHeight - 1);
            Console.ReadKey();
        }
    }
}
