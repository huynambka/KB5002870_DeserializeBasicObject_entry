using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002FAC RID: 12204
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IWebPartConnectionCompatibility
	{
		// Token: 0x0601D8E8 RID: 121064
		bool IsCompatibleWith(WebPart consumerWebPart, ConnectionPoint srcConnectionPoint, ConnectionPoint targetConnectionPoint);
	}
}
