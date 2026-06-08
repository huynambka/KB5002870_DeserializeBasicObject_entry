using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200325A RID: 12890
	[TargetSchemaVersion("4.0.2.0")]
	internal class InitializeHostHeaderPrefixCollection : SPWebServiceAction
	{
		// Token: 0x17009DF0 RID: 40432
		// (get) Token: 0x0601E93D RID: 125245 RVA: 0x00A871DA File Offset: 0x00A853DA
		public override string Description
		{
			get
			{
				return "Initialize the host header prefix collection.";
			}
		}

		// Token: 0x0601E93E RID: 125246 RVA: 0x00A871E4 File Offset: 0x00A853E4
		public override void Upgrade()
		{
			base.Log.InfoTag(2458629U, "Initializing host header prefix collection.");
			base.WebService.InitializeHostHeaderPrefixCollection();
			base.WebService.Update();
			base.Log.InfoTag(2458630U, "Successfully initialized the host header prefix collection.");
		}
	}
}
