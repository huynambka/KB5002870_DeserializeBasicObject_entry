using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002302 RID: 8962
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IRibbonMenu
	{
		// Token: 0x06016024 RID: 90148
		void Render(XmlWriter xmlWriter);
	}
}
