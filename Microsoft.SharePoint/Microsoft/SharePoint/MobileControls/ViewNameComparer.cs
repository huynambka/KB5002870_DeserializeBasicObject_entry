using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002631 RID: 9777
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class ViewNameComparer : IComparer<SPView>
	{
		// Token: 0x06017C43 RID: 97347 RVA: 0x009048E8 File Offset: 0x00902AE8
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
