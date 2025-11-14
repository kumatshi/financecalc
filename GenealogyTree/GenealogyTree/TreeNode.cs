using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenealogyTree;

namespace GenealogyTree;
 
    class TreeNode
{
    public Person Data;
    public TreeNode Left, Right;

    public TreeNode(Person data)
    {
        Data = data;
        Left = Right = null;
    }
}