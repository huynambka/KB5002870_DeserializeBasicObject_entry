using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ScriptControl : WebControl
{
	private Uri _jsUrl;

	private bool _link;

	private string _contents;

	public ScriptControl(Uri jsUrl)
		: base(HtmlTextWriterTag.Script)
	{
		_jsUrl = jsUrl;
		_link = true;
	}

	public ScriptControl(string scriptText)
		: base(HtmlTextWriterTag.Script)
	{
		_contents = scriptText;
		_link = false;
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/javascript");
		if (_link)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, _jsUrl.OriginalString);
		}
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		if (!_link)
		{
			writer.WriteLine(_contents);
		}
	}
}
