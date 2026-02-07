namespace DataStructures.BinarySearchTree
{
    public class Program
    {
        static void Main(string[] args)
        {
            var rootNode = new Node(10);
            AddNode(rootNode, 9);
            AddNode(rootNode, 6);
            AddNode(rootNode, 12);
            AddNode(rootNode, 14);
            AddNode(rootNode, 5);
            AddNode(rootNode, 1);
            AddNode(rootNode, 20);

            var json = System.Text.Json.JsonSerializer.Serialize(rootNode);
            Console.WriteLine("Json output \n" + json);

                    /*
                    10
                  /    \
                 9      12
                /         \
               6          14
              /             \
             5              20
            /
           1
             */

            Traverse(rootNode);
            Console.ReadLine();
        }
  
        public static void Traverse(Node rootNode)
        {
            if (rootNode is null) return;

            Traverse(rootNode.LeftNode);
            Console.WriteLine(rootNode.Val);
            Traverse(rootNode.RightNode);
        }


        public static void AddNode(Node rootNode, int val)
        {
            if (val < rootNode.Val)
            {
                if (rootNode.LeftNode is null)
                {
                    rootNode.LeftNode = new Node(val);
                    return;
                }
                else
                {
                    AddNode(rootNode.LeftNode, val);
                }
            }
            else
            {
                if (rootNode.RightNode is null)
                {
                    rootNode.RightNode = new Node(val);
                    return;
                }
                else
                {
                    AddNode(rootNode.RightNode, val);
                }
            }
        }
    }
}