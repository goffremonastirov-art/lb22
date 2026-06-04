namespace TextEditor.Model;

public enum NodeType
{
    Default = 0,
    /// <summary>
    /// Used to indicate that the current node ends a word
    /// </summary>
    WordTerminator,
    /// <summary>
    /// Root node. There can only be one such node in a tree and the node must not have any value. 
    /// </summary>
    Root,

}