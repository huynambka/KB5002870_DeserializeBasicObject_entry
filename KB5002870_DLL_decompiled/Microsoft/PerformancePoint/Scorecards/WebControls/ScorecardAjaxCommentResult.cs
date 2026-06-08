using System;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[Serializable]
public class ScorecardAjaxCommentResult
{
	private string errorMessage = string.Empty;

	public string Method { get; set; }

	public string UserName { get; set; }

	public string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			errorMessage = value;
		}
	}

	[XmlIgnore]
	public ScorecardCommentRecord[] CommentsArray { get; set; }

	public XmlCDataSection Comments
	{
		get
		{
			string data = string.Empty;
			if (CommentsArray != null)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				data = javaScriptSerializer.Serialize(CommentsArray);
			}
			return new XmlDocument().CreateCDataSection(data);
		}
		set
		{
		}
	}
}
