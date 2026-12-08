using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;


namespace General_Tree
{
    public class clsTree<T>
    {
        public class TreeNode<T> 
        {
            public T value { get; set; }

            public List<TreeNode<T>> Children { get; set; }

            public TreeNode(T Value) 
            {
                this.value = Value;
                this.Children = new List<TreeNode<T>>();
            }
            public void AddChild(TreeNode<T> Child) 
            { 
                Children.Add(Child); 
            }

        }
        public class Tree<T> 
        {
            public TreeNode<T> Root { get; private set; }

            public Tree(T RootValue) 
            {
                this.Root = new TreeNode<T>(RootValue);
            }

        }

        public static void PrintTree(TreeNode<T> Start, string Space = " ")
        {

            Console.WriteLine(Space + Start.value);

            foreach (var Item in Start.Children)
            {
                PrintTree(Item, Space + " ");
            }
        }
    }
}
