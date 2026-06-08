using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002589 RID: 9609
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class ViewNameComparer : IComparer<SPView>
	{
		// Token: 0x06017842 RID: 96322 RVA: 0x008F5848 File Offset: 0x008F3A48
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
}
