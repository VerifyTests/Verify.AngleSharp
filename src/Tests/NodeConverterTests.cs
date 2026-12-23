public class NodeConverterTests
{
    static IDocument Parse(string body) =>
        new HtmlParser().ParseDocument($"<!DOCTYPE html><html><body>{body}</body></html>");

    [Test]
    public Task Element()
    {
        var document = Parse("""<div id="a"><p>One</p><p>Two</p></div>""");
        return Verify(
            new
            {
                Nested = document.QuerySelector("div"),
                Leaf = document.QuerySelector("p"),
                Missing = document.QuerySelector("span")
            });
    }

    [Test]
    public Task RootElement() =>
        Verify(Parse("""<div id="a"><p>One</p></div>""").QuerySelector("div"));

    [Test]
    public Task Lists()
    {
        var document = Parse("<ul><li>One</li><li><b>Two</b></li></ul>");
        return Verify(
            new
            {
                Elements = document.QuerySelectorAll("li"),
                Nodes = document.QuerySelector("ul")!.ChildNodes,
                None = document.QuerySelectorAll("span")
            });
    }

    [Test]
    public Task Fragment()
    {
        var fragment = Parse("").CreateDocumentFragment();
        fragment.Append(
            Parse("<p>One</p>").QuerySelector("p")!,
            Parse("<p>Two</p>").QuerySelector("p")!);
        var host = Parse("<div></div>").QuerySelector("div")!;
        var shadow = host.AttachShadow();
        shadow.InnerHtml = "<p>One</p><pre>a\n  b</pre>";
        return Verify(
            new
            {
                fragment,
                shadow
            });
    }

    [Test]
    public Task NonElements()
    {
        var document = Parse("<!--note--><p id='a' title='x &amp; y'>One &lt; Two</p>");
        var paragraph = document.QuerySelector("p")!;
        return Verify(
            new
            {
                Comment = document.Body!.FirstChild,
                Text = paragraph.FirstChild,
                document.Doctype,
                Attribute = paragraph.Attributes["title"],
                paragraph.Attributes
            });
    }

    [Test]
    public Task Svg() =>
        Verify(
            new
            {
                Svg = Parse("""<svg width="10"><linearGradient id="g"/><rect fill="red"/></svg>""").QuerySelector("svg")
            });

    [Test]
    public Task PreservesPreformattedText() =>
        Verify(
            new
            {
                Element = Parse("<div><pre>one\n    two <b>three</b>\nfour</pre></div>").QuerySelector("div")
            });

    // Formatting swaps out preformatted content while it runs, which must not reach the node passed in
    [Test]
    public async Task DoesNotChangeTheNode()
    {
        var document = Parse("<div><pre>one\n    two</pre><template><p>x</p></template></div>");
        var before = document.DocumentElement.OuterHtml;

        await Verify(
            new
            {
                document
            });

        await Assert.That(document.DocumentElement.OuterHtml).IsEqualTo(before);
    }
}
