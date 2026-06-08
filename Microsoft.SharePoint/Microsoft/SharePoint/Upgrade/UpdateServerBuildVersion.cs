using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D8 RID: 13016
	[TargetSchemaVersion("4.0.2.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class UpdateServerBuildVersion : SPServerAction
	{
		// Token: 0x17009E71 RID: 40561
		// (get) Token: 0x0601EAB0 RID: 125616 RVA: 0x00A89D5C File Offset: 0x00A87F5C
		public override string Description
		{
			get
			{
				return "Updates the server build version and ensures local resources each time upgrade is run.";
			}
		}

		// Token: 0x0601EAB1 RID: 125617 RVA: 0x00A89D64 File Offset: 0x00A87F64
		public override void Upgrade()
		{
			try
			{
				SPServer.StaticProvision(SPConfigurationDatabase.Local);
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2458435U, string.Format(CultureInfo.InvariantCulture, "Could not ensure local resources for this SPServer. {0}", new object[] { ex }));
			}
		}
	}
}
