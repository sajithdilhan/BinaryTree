namespace BinaryTree;

public class BinarySearchTree
{
    public Node Insert(Node? root, Data data)
    {
        if (root == null)
        {
            root = CreateNode(data);
        }
        else
        {
            if (data.Key > root.Data.Key)
            {
                root.Right = Insert(root.Right, data);
            }
            else
            {
                root.Left = Insert(root.Left, data);
            }
        }

        return root;
    }

    public void PreOrderTraverse(Node? root)
    {
        if (root is null)
            return;

        Console.WriteLine(root.Data.Key);
        PreOrderTraverse(root.Left);
        PreOrderTraverse(root.Right);
    }

    public void InOrderTraverse(Node? root)
    {
        if (root is null)
            return;

        InOrderTraverse(root.Left);
        Console.WriteLine(root.Data.Key);
        InOrderTraverse(root.Right);
    }

    public void PostOrderTraverse(Node? root)
    {
        if (root is null)
            return;

        PostOrderTraverse(root.Left);
        PostOrderTraverse(root.Right);
        Console.WriteLine(root.Data.Key);
    }

    public int MaxDepth(Node? root)
    {
        if (root == null)
            return 0;
        else
        {
            int leftDepth = MaxDepth(root.Left);
            int rightDepth = MaxDepth(root.Right);
            return 1 + Math.Max(leftDepth, rightDepth);
        }
    }

    public string Search(Node? root, int key)
    {
        if (root == null)
        {
            return string.Empty;
        }

        if (root.Data.Key == key)
        {
            return root.Data.UserData;
        }
        else
        {
            var result = string.Empty;
            if (key > root.Data.Key)
                result = Search(root.Right, key);
            else
                result = Search(root.Left, key);
            return result;
        }
    }


    private Node CreateNode(Data data)
    {
        Node newNode = new(data.Key, data.UserData);
        return newNode;
    }

}

public class Node
{
    public Data Data { get; set; }
    public Node? Left { get; set; }
    public Node? Right { get; set; }

    public Node(int key, string value)
    {
        Data = new Data(key, value);
    }
}

public record Data(int Key, string UserData);