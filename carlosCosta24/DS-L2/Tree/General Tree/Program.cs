using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General_Tree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create a tree with root as a ceo

            clsTree<string>.Tree<string> TreeRoot = new clsTree<string>.Tree<string>("CEO");
            clsTree<string>.TreeNode<string> HumanResources = new clsTree<string>.TreeNode<string>("HR");
            clsTree<string>.TreeNode<string> Tec = new clsTree<string>.TreeNode<string>("CTO");
            clsTree<string>.TreeNode<string> Finance = new clsTree<string>.TreeNode<string>("CFO");

            TreeRoot.Root.AddChild(HumanResources);
            TreeRoot.Root.AddChild(Tec);
            TreeRoot.Root.AddChild(Finance);

            HumanResources.AddChild(new clsTree<string>.TreeNode<string>("HR Manager"));
            HumanResources.AddChild(new clsTree<string>.TreeNode<string>("HR Employee"));

            Tec.AddChild(new clsTree<string>.TreeNode<string>("BackEnd Developer"));
            Tec.AddChild(new clsTree<string>.TreeNode<string>("FrontEnd Developer"));
            Tec.AddChild(new clsTree<string>.TreeNode<string>("DevOps "));

            Finance.AddChild(new clsTree<string>.TreeNode<string>("Accountant"));



            clsTree<string>.PrintTree(TreeRoot.Root);

            Console.ReadKey();

        }
    }
}
