using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001404 RID: 5124
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldPageSeparator : SPField
	{
		// Token: 0x0600CD52 RID: 52562 RVA: 0x00520C33 File Offset: 0x0051EE33
		public SPFieldPageSeparator(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD53 RID: 52563 RVA: 0x00520C3D File Offset: 0x0051EE3D
		public SPFieldPageSeparator(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CD54 RID: 52564 RVA: 0x00520C48 File Offset: 0x0051EE48
		internal SPFieldPageSeparator(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}
	}
}
