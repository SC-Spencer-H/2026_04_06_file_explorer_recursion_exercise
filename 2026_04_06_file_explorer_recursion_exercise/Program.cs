using App.Classes;

internal class Program
{
    static void Main()
    {
        FileExplorer.ShowFiles(@$"{Directory.GetCurrentDirectory()}\..\..\..\..");
    }
}

// REFLECTION QUESTIONS
//
// 1) A base case is the condition that tells the recursive method when to stop calling itself and return
// 2) Without a base case, the recursive method will probably run infinitely and cause stack overflow
// 3) Recursion can be nice for situations where you need to loop through an unknown number of dimensions. For this exercise,
//    it would be difficult to put together a for loop that can handle any depth of directory structure, since each nested 
//    directory is like a new dimension that requires a new loop. But with recursion, the code is relatively simple. 