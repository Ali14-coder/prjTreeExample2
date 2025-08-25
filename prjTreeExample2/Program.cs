namespace prjTreeExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- File System Structure ---");
            Tree<string> tree = new Tree<string>();
            tree.Root = new TreeNode<string>() { Data = "C:" };

            tree.Root.Children = new List<TreeNode<string>>
            {
                new TreeNode<string> {Data="Users", Parent = tree.Root},
                new TreeNode<string> {Data="Program Files", Parent = tree.Root},
                new TreeNode<string> {Data="Windows", Parent = tree.Root},
            };
                        tree.Root.Children[1].Children = new List<TreeNode<string>>
            {
                 new TreeNode<string> {Data="Microsoft", Parent = tree.Root.Children[2]},
                 new TreeNode<string> {Data="Google", Parent = tree.Root.Children[2]},
            };
                        tree.Root.Children[0].Children = new List<TreeNode<string>>
            {
                 new TreeNode<string> {Data="Aliziwe", Parent = tree.Root.Children[0]},
                 
            };
            tree.Root.Children[0].Children[0].Children = new List<TreeNode<string>>
            {
                new TreeNode<string> {Data="Documents", Parent = tree.Root.Children[0]},
                 
            };
            tree.Root.Children[0].Children[0].Children = new List<TreeNode<string>>
            {
                new TreeNode<string> {Data="report.docx", Parent = tree.Root.Children[2]},
            };
           
            tree.PrintTree(tree.Root);

            Console.WriteLine("--Finding 'report.docx' and highlighting it ");
            TreeNode<string> Node = tree.FindNode(tree.Root, "report.docx");
            tree.PrintTree(tree.Root, Node);

        }
    }
}
