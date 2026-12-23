/// <summary>
/// Writes a node as its html. Written member by member, a node repeats its relatives through
/// Children, NextElementSibling and so on, so a small document serializes to thousands of lines.
/// </summary>
class NodeConverter :
    WriteOnlyJsonConverter<INode>
{
    public override void Write(VerifyJsonWriter writer, INode node) =>
        writer.WriteValue(HtmlPrettyPrint.Format(node));
}
