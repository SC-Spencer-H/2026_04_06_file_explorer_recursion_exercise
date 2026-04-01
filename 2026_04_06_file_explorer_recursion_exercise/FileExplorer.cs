using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal static class FileExplorer
    {
        public static void ShowFiles(string path, string indent = "|- ")
        {
            string[] directories = Directory.GetDirectories(path);
            string[] files = Directory.GetFiles(path);

            Console.WriteLine(indent + path.Split('\\').Last<string>());

            if (files.Length > 0)
            {
                foreach (string file in files)
                {
                    Console.WriteLine("   " + indent + file.Split('\\').Last<string>());
                }
            }

            if (directories.Length == 0)
            {
                return;
            }

            foreach (string directory in directories)
            {
                ShowFiles(directory, "   " + indent);
            }
        }
    }
}
