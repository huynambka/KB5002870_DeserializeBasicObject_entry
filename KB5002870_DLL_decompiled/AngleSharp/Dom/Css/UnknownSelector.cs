using System.IO;
using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class UnknownSelector : CssNode, ISelector, ICssNode, IStyleFormattable
{
	public Priority Specifity => Priority.Zero;

	public string Text => this.ToCss();

	public bool Match(IElement element)
	{
		return false;
	}

	public override void ToCss(TextWriter writer, IStyleFormatter formatter)
	{
		TextView sourceCode = base.SourceCode;
		if (sourceCode != null)
		{
			writer.Write(sourceCode.Text);
		}
	}
}
