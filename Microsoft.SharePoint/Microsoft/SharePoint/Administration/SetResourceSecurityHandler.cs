using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A58 RID: 2648
	internal class SetResourceSecurityHandler : SPUnattendFarmJoinHandler
	{
		// Token: 0x17001F40 RID: 8000
		// (get) Token: 0x06006E5A RID: 28250 RVA: 0x003397AC File Offset: 0x003379AC
		public override string ExpectKey
		{
			get
			{
				return "SetResourcesSecurity";
			}
		}

		// Token: 0x17001F41 RID: 8001
		// (get) Token: 0x06006E5B RID: 28251 RVA: 0x003397B3 File Offset: 0x003379B3
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06006E5C RID: 28252 RVA: 0x003397BA File Offset: 0x003379BA
		protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
		{
			SPResourceAccess.SecureResources(false, null);
		}
	}
}
