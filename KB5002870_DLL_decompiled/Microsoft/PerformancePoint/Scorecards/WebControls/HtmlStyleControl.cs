using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class HtmlStyleControl : WebControl
{
	private string _bodyStr;

	public HtmlStyleControl(string bodyStr)
		: base(HtmlTextWriterTag.Style)
	{
		_bodyStr = bodyStr;
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.WriteLine(_bodyStr);
	}
}
