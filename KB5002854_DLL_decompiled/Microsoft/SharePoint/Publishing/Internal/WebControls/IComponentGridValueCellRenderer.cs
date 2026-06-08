using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal interface IComponentGridValueCellRenderer
{
	WebControl GetCellViewRenderer(ComponentProperty componentProperty, string id);

	bool HandlesType(Type type);
}
