using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200174C RID: 5964
	internal class SPWorkflowActionsElement : SPElementDefinition
	{
		// Token: 0x17004C4A RID: 19530
		// (get) Token: 0x0600F6E4 RID: 63204 RVA: 0x00606231 File Offset: 0x00604431
		public static string RootTag
		{
			get
			{
				return "WorkflowActions";
			}
		}

		// Token: 0x17004C4B RID: 19531
		// (get) Token: 0x0600F6E5 RID: 63205 RVA: 0x00606238 File Offset: 0x00604438
		public string ActionsXML
		{
			get
			{
				return base.XmlDefinition.InnerXml;
			}
		}

		// Token: 0x0600F6E6 RID: 63206 RVA: 0x00606245 File Offset: 0x00604445
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
		}
	}
}
