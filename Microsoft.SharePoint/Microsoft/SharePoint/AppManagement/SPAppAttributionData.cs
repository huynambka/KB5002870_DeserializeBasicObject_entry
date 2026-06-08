using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003895 RID: 14485
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPAppAttributionData
	{
		// Token: 0x1700A8BA RID: 43194
		// (get) Token: 0x0602188F RID: 137359 RVA: 0x00BB15BD File Offset: 0x00BAF7BD
		// (set) Token: 0x06021890 RID: 137360 RVA: 0x00BB15C5 File Offset: 0x00BAF7C5
		public SPAppPrincipalInstallationMetadata AppInstanceMetadata
		{
			get
			{
				return this.appInstanceMetadata;
			}
			set
			{
				this.appInstanceMetadata = value;
			}
		}

		// Token: 0x1700A8BB RID: 43195
		// (get) Token: 0x06021891 RID: 137361 RVA: 0x00BB15CE File Offset: 0x00BAF7CE
		// (set) Token: 0x06021892 RID: 137362 RVA: 0x00BB15D6 File Offset: 0x00BAF7D6
		public SPAppPrincipalInfo AppPrincipalInfo
		{
			get
			{
				return this.appPrincipalInfo;
			}
			set
			{
				this.appPrincipalInfo = value;
			}
		}

		// Token: 0x0401B077 RID: 110711
		private SPAppPrincipalInstallationMetadata appInstanceMetadata;

		// Token: 0x0401B078 RID: 110712
		private SPAppPrincipalInfo appPrincipalInfo;
	}
}
