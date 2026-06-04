using System.Collections;
using System.Text;

namespace TextEditor.Model;

/// <summary>
/// Represents a prefix tree. Used for context clues lookup.
/// </summary>
public sealed class Trie /* : ICollection<string> */
{
    public TrieNode Root {get; private set;}

    public int Count {get; private set;}

    public bool IsReadOnly => false;

    public Trie()
    {
        Root = TrieNode.CreateRootNode();
    }
    public Trie(IEnumerable<(string, string)> valuesAndDefinitions) : this()
    {
        AddRange(valuesAndDefinitions);
    }

    public void Add(string item, string? definition)
    {
        TrieNode current = Root;
        int index = 0;
        while (index < item.Length)
        {
            TrieNode child;
            if (!current.Children.ContainsKey(item[index]))
            {
                child = new TrieNode(item[index], NodeType.Default, current);

                current.Children[item[index]] = child;
                if (index == item.Length - 1)
                {
                    Count++;
                }
                
            }
            else 
            {
                child = current.Children[item[index]];
            }

            current = child;
            index++;
        }
        
        current.NodeType = NodeType.WordTerminator;
        current.Definition = definition;
    }

    public void AddRange(IEnumerable<(string, string)> valuesAndDefinitions)
    {
        foreach(var item in valuesAndDefinitions)
        {
            Add(item.Item1, item.Item2);
        }
    }
    public void Clear()
    {
        Root = TrieNode.CreateRootNode();
    }

    public bool Contains(string item)
    {
        TrieNode current = Root;
        int index = 0;

        while (index < item.Length)
        {
            if (!current.Children.TryGetValue(item[index], out TrieNode? child))
            {
                return false;
            }
            current = child;
            index++;
        }
        return current.NodeType == NodeType.WordTerminator;
    }

    public string? GetDefinitionFor(string item)
    {
        TrieNode current = Root;
        int index = 0;

        while (index < item.Length)
        {
            if (!current.Children.TryGetValue(item[index], out TrieNode? child))
            {
                return null;
            }
            current = child;
            index++;
        }
        return current.Definition;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    /// <exception cref="NotSupportedException"></exception>
    public bool Remove(string item)
    {
        throw new NotSupportedException("Cannot delete a value from a prefix tree!");
    }

    public IEnumerator<string> GetEnumerator()
    {
        List<string> values = new List<string>();
        GetAllValues(in values, Root);

        return values.GetEnumerator();
    }

    private void GetAllValues(in List<string> values, TrieNode node)
    {
        foreach(var pair in node.Children)
        {
            TrieNode child = pair.Value;

            GetAllValues(in values, child);
        }

        if (node.NodeType == NodeType.WordTerminator)
        {
            values.Add(node.GetFullPath());
        }
    }
}