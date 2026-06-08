using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200174D RID: 5965
	internal class SPWorkflowActions4Element : SPElementDefinition
	{
		// Token: 0x17004C4C RID: 19532
		// (get) Token: 0x0600F6E8 RID: 63208 RVA: 0x0060624F File Offset: 0x0060444F
		public static string RootTag
		{
			get
			{
				return "WorkflowActions4";
			}
		}

		// Token: 0x17004C4D RID: 19533
		// (get) Token: 0x0600F6E9 RID: 63209 RVA: 0x00606256 File Offset: 0x00604456
		public string ActionsXML
		{
			get
			{
				return base.XmlDefinition.InnerXml;
			}
		}

		// Token: 0x0600F6EA RID: 63210 RVA: 0x00606263 File Offset: 0x00604463
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
		}
	}
}
