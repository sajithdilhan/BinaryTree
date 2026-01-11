using System.Linq;

// See https://aka.ms/new-console-template for more information
using BinaryTree;

Console.WriteLine("Binary Search Tree");

BinarySearchTree tree = new BinarySearchTree();


var root = tree.Insert(null, new(6, "six"));
tree.Insert(root, new(2, "two"));
tree.Insert(root, new(7, "seven"));
tree.Insert(root, new(4, "four"));
tree.Insert(root, new(5, "five"));
tree.Insert(root, new(3, "three"));
tree.Insert(root, new(10, "ten"));
tree.Insert(root, new(9, "nine"));
tree.Insert(root, new(8, "eight"));

tree.PreOrderTraverse(root);

Console.WriteLine(tree.MaxDepth(root));

Console.WriteLine(tree.Search(root, 5));


