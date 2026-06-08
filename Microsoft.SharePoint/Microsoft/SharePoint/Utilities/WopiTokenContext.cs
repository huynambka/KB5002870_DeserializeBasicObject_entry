using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200216B RID: 8555
	internal class WopiTokenContext
	{
		// Token: 0x1700643F RID: 25663
		// (get) Token: 0x06014E54 RID: 85588 RVA: 0x0080CC5C File Offset: 0x0080AE5C
		// (set) Token: 0x06014E55 RID: 85589 RVA: 0x0080CC64 File Offset: 0x0080AE64
		public string ItemUniqueId { get; set; }

		// Token: 0x17006440 RID: 25664
		// (get) Token: 0x06014E56 RID: 85590 RVA: 0x0080CC6D File Offset: 0x0080AE6D
		// (set) Token: 0x06014E57 RID: 85591 RVA: 0x0080CC75 File Offset: 0x0080AE75
		public string ProofKeyId { get; set; }

		// Token: 0x17006441 RID: 25665
		// (get) Token: 0x06014E58 RID: 85592 RVA: 0x0080CC7E File Offset: 0x0080AE7E
		// (set) Token: 0x06014E59 RID: 85593 RVA: 0x0080CC86 File Offset: 0x0080AE86
		public string UserUniqueId { get; set; }

		// Token: 0x17006442 RID: 25666
		// (get) Token: 0x06014E5A RID: 85594 RVA: 0x0080CC8F File Offset: 0x0080AE8F
		// (set) Token: 0x06014E5B RID: 85595 RVA: 0x0080CC97 File Offset: 0x0080AE97
		public bool CanRead { get; private set; }

		// Token: 0x17006443 RID: 25667
		// (get) Token: 0x06014E5C RID: 85596 RVA: 0x0080CCA0 File Offset: 0x0080AEA0
		// (set) Token: 0x06014E5D RID: 85597 RVA: 0x0080CCA8 File Offset: 0x0080AEA8
		public SPUrlZone Zone { get; set; }

		// Token: 0x17006444 RID: 25668
		// (get) Token: 0x06014E5E RID: 85598 RVA: 0x0080CCB1 File Offset: 0x0080AEB1
		// (set) Token: 0x06014E5F RID: 85599 RVA: 0x0080CCB9 File Offset: 0x0080AEB9
		public bool HasEditLicense { get; set; }

		// Token: 0x17006445 RID: 25669
		// (get) Token: 0x06014E60 RID: 85600 RVA: 0x0080CCC2 File Offset: 0x0080AEC2
		// (set) Token: 0x06014E61 RID: 85601 RVA: 0x0080CCCA File Offset: 0x0080AECA
		public string Restriction { get; set; }

		// Token: 0x17006446 RID: 25670
		// (get) Token: 0x06014E62 RID: 85602 RVA: 0x0080CCD3 File Offset: 0x0080AED3
		// (set) Token: 0x06014E63 RID: 85603 RVA: 0x0080CCDB File Offset: 0x0080AEDB
		public SPBasePermissions Permissions
		{
			get
			{
				return this._perms;
			}
			set
			{
				this._perms = value;
				this.CanRead = (this._perms & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems || (this._perms & SPBasePermissions.OpenItems) == SPBasePermissions.OpenItems;
			}
		}

		// Token: 0x17006447 RID: 25671
		// (get) Token: 0x06014E64 RID: 85604 RVA: 0x0080CD09 File Offset: 0x0080AF09
		// (set) Token: 0x06014E65 RID: 85605 RVA: 0x0080CD11 File Offset: 0x0080AF11
		public string ApplicationId { get; set; }

		// Token: 0x0400D9CE RID: 55758
		private SPBasePermissions _perms;
	}
}
