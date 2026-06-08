using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
public class CellReadyEventArgs : EventArgs
{
	private object cell;

	public object Cell
	{
		get
		{
			return cell;
		}
		set
		{
			cell = value;
		}
	}
}
