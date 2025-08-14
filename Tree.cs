using System.Text;

namespace Trees
{
    public class Tree
    {
        public Node? RootNode { get; set; } = null;
        public Node Insert(int value)
        {
            var node = new Node(value);
            if (RootNode == null)
            {
                RootNode = node;
                return node;
            }

            var currentNode = RootNode;
            while (true)
            {
                if (node.Value == currentNode.Value)
                {
                    return currentNode;
                }

                if (node.Value < currentNode.Value)
                {
                    if (currentNode.LeftNode == null)
                    {
                        currentNode.LeftNode = node;
                        return node;
                    }

                    currentNode = currentNode.LeftNode;
                }
                if (node.Value > currentNode.Value)
                {
                    if (currentNode.RightNode == null)
                    {
                        currentNode.RightNode = node;
                        return node;
                    }

                    currentNode = currentNode.RightNode;
                }
            }
        }
        public string ShowTree(Node? node)
        {
            if (node == null) return string.Empty;
            var sb = new StringBuilder();
            void Build(Node? n, string prefix, bool isTail)
            {
                if (n == null) return;
                sb.Append(prefix);
                sb.Append(isTail ? "\\-- " : "|-- ");
                sb.AppendLine(n.Value.ToString());
                var left = n.LeftNode;
                var right = n.RightNode;
                var nextPrefix = prefix + (isTail ? "    " : "|   ");
                if (left != null && right != null)
                {
                    Build(left, nextPrefix, false);
                    Build(right, nextPrefix, true);
                }
                else if (left != null)
                {
                    Build(left, nextPrefix, true);
                }
                else if (right != null)
                {
                    Build(right, nextPrefix, true);
                }
            }
            sb.AppendLine(node.Value.ToString());
            var hasLeft = node.LeftNode != null;
            var hasRight = node.RightNode != null;
            if (hasLeft && hasRight)
            {
                Build(node.LeftNode, "", false);
                Build(node.RightNode, "", true);
            }
            else if (hasLeft)
            {
                Build(node.LeftNode, "", true);
            }
            else if (hasRight)
            {
                Build(node.RightNode, "", true);
            }
            return sb.ToString().TrimEnd();
        }
        public Node? Search(int value)
        {
            if (RootNode == null) return null;
            var currentNode = RootNode;
            while (true)
            {
                if (value == currentNode.Value)
                {
                    return currentNode;
                }

                if (value < currentNode.Value)
                {
                    if (currentNode.LeftNode == null) return null;
                    currentNode = currentNode.LeftNode;
                }

                if (value > currentNode.Value)
                {
                    if (currentNode.RightNode == null) return null;
                    currentNode = currentNode.RightNode;
                }
            }
        }
        public void Print()
        {
            Console.WriteLine(ShowTree(RootNode));
        }
    }
}
