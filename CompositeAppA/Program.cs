using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompositeApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Build the tree using the Component type everywhere
            IFileSystemItem root = new Folder("C:"); 
            IFileSystemItem documents = new Folder("Documents");
            ((Folder)documents).Add(new File("Resume.docx", 24_000));
            ((Folder)documents).Add(new File("CoverLetter.docx", 12_000));

            IFileSystemItem projects = new Folder("Projects");
            IFileSystemItem compositeDemo = new Folder("CompositeDemo");
            ((Folder)compositeDemo).Add(new File("Program.cs", 5_000));
            ((Folder)compositeDemo).Add(new File("CompositeDemo.csproj", 800));
            ((Folder)projects).Add(compositeDemo);

            ((Folder)root).Add(documents);
            ((Folder)root).Add(projects);
            ((Folder)root).Add(new File("notes.txt", 1_000));

            // Client operations use the Component interface only
            Console.WriteLine("=== Directory Structure ===");
            root.Display();

            Console.WriteLine();
            Console.WriteLine("=== Size ===");
            Console.WriteLine($"Documents folder : {documents.GetSize(),10} bytes");
            Console.WriteLine($"CompositeDemo  : {compositeDemo.GetSize(),10} bytes");
            Console.WriteLine($"Total (C:/)      : {root.GetSize(),10} bytes");
        }
    }
    // Component

    public interface IFileSystemItem
    {
        string Name { get; }
        long GetSize();
        void Display(int indent = 0);
    }
    // Leaf

    public class File : IFileSystemItem
    {
        public string Name { get; }
        private readonly long _sizeInBytes;
        public File(string name, long sizeInBytes)
        {
            Name = name;
            _sizeInBytes = sizeInBytes;
        }
        public void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)} {Name} ({_sizeInBytes} bytes)");
        }
        public long GetSize()
        {
            return _sizeInBytes;
        }
    }
    // Composite
    public class Folder : IFileSystemItem
    {
        public string Name { get; }
        private readonly List<IFileSystemItem> _children = new List<IFileSystemItem>();
        public Folder(string name)
        {
            Name = name;
        }
        public void Add(IFileSystemItem item)
        {
            _children.Add(item);
        }
        public void Remove(IFileSystemItem item)
        {
            _children.Remove(item);
        }
        public void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)} {Name}/");
            foreach (var item in _children)
            {
                item.Display(indent + 4);
            }
        }
        public long GetSize()
        {
            long total = 0;
            foreach (var child in _children)
            {
                total += child.GetSize();
            }
            return total;
        }
    }
}
