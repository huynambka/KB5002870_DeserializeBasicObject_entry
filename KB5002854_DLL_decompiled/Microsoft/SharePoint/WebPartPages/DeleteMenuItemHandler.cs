using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class DeleteMenuItemHandler
{
	private System.Web.UI.WebControls.WebParts.WebPart _part;

	internal DeleteMenuItemHandler(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		_part = part;
	}

	internal void DeleteMenuOptionClick(object sender, EventArgs eventArgs)
	{
		WebPart.DeleteMenuOptionClick(_part, sender, eventArgs);
	}
}
