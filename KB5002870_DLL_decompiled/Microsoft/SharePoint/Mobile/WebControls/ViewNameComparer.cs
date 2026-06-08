using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ViewNameComparer : IComparer<SPView>
{
	int IComparer<SPView>.Compare(SPView viewX, SPView viewY)
	{
		if (viewX == null)
		{
			throw new ArgumentNullException("viewX");
		}
		if (viewY == null)
		{
			throw new ArgumentNullException("viewY");
		}
		Comparer comparer = new Comparer(CultureInfo.InvariantCulture);
		return comparer.Compare(viewX.Title, viewY.Title);
	}
}
