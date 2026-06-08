using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public class ParametersInReadyEventArgs : EventArgs
{
	private string[] paramValues;

	public string[] ParameterValues
	{
		get
		{
			return paramValues;
		}
		set
		{
			paramValues = value;
		}
	}
}
