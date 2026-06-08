using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200335E RID: 13150
	[ActionBaseType(typeof(SPWebServerAction))]
	[TargetUpgradableObject(typeof(SPWebServiceInstance))]
	[Guid("C7C0F242-93D6-44f3-AFF7-F00D8286FA3B")]
	[TargetSchemaVersion("15.0.5.0")]
	internal sealed class SPWebServerSequence : SPPersistedObjectWssSequence
	{
		// Token: 0x17009F67 RID: 40807
		// (get) Token: 0x0601ED63 RID: 126307 RVA: 0x00A9DC44 File Offset: 0x00A9BE44
		internal SPWebServiceInstance WssServiceInstance
		{
			get
			{
				return (SPWebServiceInstance)base.UpgradableObject;
			}
		}

		// Token: 0x17009F68 RID: 40808
		// (get) Token: 0x0601ED64 RID: 126308 RVA: 0x00A9DC51 File Offset: 0x00A9BE51
		public override bool IsApplicable
		{
			get
			{
				return this.WssServiceInstance.Instance.Length == 0;
			}
		}
	}
}
