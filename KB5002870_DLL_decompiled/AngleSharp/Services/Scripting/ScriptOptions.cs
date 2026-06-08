using System.Text;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;

namespace AngleSharp.Services.Scripting;

public sealed class ScriptOptions
{
	public IHtmlScriptElement Element { get; set; }

	public Encoding Encoding { get; set; }

	public IDocument Document { get; private set; }

	public ScriptOptions(IDocument document)
	{
		Document = document;
	}
}
