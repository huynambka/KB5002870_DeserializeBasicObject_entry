using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public class SetFilterEventArgs : EventArgs
{
	private string filterExpression;

	public string FilterExpression
	{
		get
		{
			return filterExpression;
		}
		set
		{
			filterExpression = value;
		}
	}
}
