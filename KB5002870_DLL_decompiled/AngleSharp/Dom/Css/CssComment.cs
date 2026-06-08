using System.IO;

namespace AngleSharp.Dom.Css;

internal sealed class CssComment : CssNode, ICssComment, ICssNode, IStyleFormattable
{
	private readonly string _data;

	public string Data => _data;

	public CssComment(string data)
	{
		_data = data;
	}

	public override void ToCss(TextWriter writer, IStyleFormatter formatter)
	{
		writer.Write(formatter.Comment(_data));
	}
}
