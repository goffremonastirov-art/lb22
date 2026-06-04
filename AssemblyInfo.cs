using System.Data.SqlTypes;

namespace TextEditor.Model;

/// <summary>
/// Represents a trie node.
/// </summary>
public sealed class TrieNode
{
    public NodeType NodeType {get; internal set;}
    /// <summary>
    /// Definition of the context clue if <see cref="NodeType"/> is <see cref="NodeType.WordTerminator"/>
    /// </summary>
    public string? Definition { get; internal set; }
    /// <summary>
    /// Current value of the trie node.
    /// </summary>
    public char Value {get; init;}

    public TrieNode? Parent {get; init;}
    public IDictionary<char, TrieNode> Children {get; init;}

    public TrieNode(TrieNode? parent)
    {
        Children = new Dictionary<char, TrieNode>();
        Parent = parent;
    }

    public TrieNode(char val, NodeType nodeType, TrieNode? parent) : this(parent)
    {
        Value = val;
        NodeType = nodeType;
    }

    public string GetFullPath()
    {
        List<char> chars = new List<char>();
        GetFullPath(in chars);

        chars.Reverse();
        
        return new string(chars.ToArray());
    }

    private void GetFullPath(in List<char> chars)
    {
        chars.Add(Value);
        Parent?.GetFullPath(chars);
    }

    /// <summary>
    /// Creates a root node.
    /// </summary>
    /// <returns></returns>
    public static TrieNode CreateRootNode()
    {
        return new TrieNode(val: '\0', nodeType: NodeType.Root, parent: null);
    }
}