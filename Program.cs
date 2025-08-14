namespace Trees
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var tree = new Tree();
            var values = new List<int> { 212, 4, 123, 42, 5, 42, 67, 3, 6, 46, 7, 134 };

            foreach (var value in values)
            {
                tree.Insert(value);
            }

            var search = tree.Search(67);
            if (search == null)
            {
                Console.WriteLine("Not found");
            }
            else
            {
                Console.WriteLine($"Founded {search.Id}");
            }
            //tree.Print();
        }
    }
}
