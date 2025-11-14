using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenealogyTree;

namespace GenealogyTree;
class BalancedTree
{
    private TreeNode root;

    // Метод вставки узла
    public void Insert(Person person)
    {
        root = InsertRec(root, person);
    }

    private TreeNode InsertRec(TreeNode node, Person person)
    {
        if (node == null) return new TreeNode(person);

        if (string.Compare(person.FullName, node.Data.FullName) < 0)
            node.Left = InsertRec(node.Left, person);
        else
            node.Right = InsertRec(node.Right, person);

        return node;
    }

    // Прямой обход дерева 
    public void PreorderTraversal()
    {
        Console.WriteLine("Прямой обход дерева:");
        PreorderRec(root);
        Console.WriteLine();
    }

    private void PreorderRec(TreeNode node)
    {
        if (node == null) return;
        Console.WriteLine(node.Data);
        PreorderRec(node.Left);
        PreorderRec(node.Right);
    }

    // Вычисление высоты (глубины) дерева
    public int GetHeight()
    {
        return GetHeightRec(root);
    }

    private int GetHeightRec(TreeNode node)
    {
        if (node == null) return -1;
        return Math.Max(GetHeightRec(node.Left), GetHeightRec(node.Right)) + 1;
    }

    // Количество узлов на определенном уровне (m = d^i)
    public int CountNodesAtLevel(int level)
    {
        return CountNodesRec(root, level, 0);
    }

    private int CountNodesRec(TreeNode node, int targetLevel, int currentLevel)
    {
        if (node == null) return 0;
        if (currentLevel == targetLevel) return 1;
        return CountNodesRec(node.Left, targetLevel, currentLevel + 1) +
               CountNodesRec(node.Right, targetLevel, currentLevel + 1);
    }

    // Подсчет живых членов семьи
    public int CountLivingMembers()
    {
        return CountLivingRec(root);
    }

    private int CountLivingRec(TreeNode node)
    {
        if (node == null) return 0;
        return (node.Data.IsAlive() ? 1 : 0) + CountLivingRec(node.Left) + CountLivingRec(node.Right);
    }

    // Подсчет средней продолжительности жизни
    public double AverageLifespan()
    {
        int totalAge = 0, count = 0;
        CalculateLifespan(root, ref totalAge, ref count);
        return count > 0 ? (double)totalAge / count : 0;
    }

    private void CalculateLifespan(TreeNode node, ref int totalAge, ref int count)
    {
        if (node == null) return;
        if (!node.Data.IsAlive())
        {
            totalAge += node.Data.GetAge();
            count++;
        }
        CalculateLifespan(node.Left, ref totalAge, ref count);
        CalculateLifespan(node.Right, ref totalAge, ref count);
    }

    // Поиск людей, рожденных в указанном веке
    public void PrintPeopleByCentury(int century)
    {
        Console.WriteLine($"Члены семьи, рожденные в {century} веке:");
        PrintByCenturyRec(root, century);
        Console.WriteLine();
    }

    private void PrintByCenturyRec(TreeNode node, int century)
    {
        if (node == null) return;
        if (node.Data.GetCentury() == century)
            Console.WriteLine(node.Data);
        PrintByCenturyRec(node.Left, century);
        PrintByCenturyRec(node.Right, century);
    }
}
