using System;
using System.Data;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
public class PartialListReadyEventArgs : EventArgs
{
	private DataTable list;

	public DataTable List
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}
}
