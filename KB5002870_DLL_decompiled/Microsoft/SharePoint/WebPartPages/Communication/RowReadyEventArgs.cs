using System;
using System.Data;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
public class RowReadyEventArgs : EventArgs
{
	private DataRow[] rows;

	private string selectionStatus;

	public DataRow[] Rows
	{
		get
		{
			return rows;
		}
		set
		{
			rows = value;
		}
	}

	public string SelectionStatus
	{
		get
		{
			return selectionStatus;
		}
		set
		{
			selectionStatus = value;
		}
	}
}
