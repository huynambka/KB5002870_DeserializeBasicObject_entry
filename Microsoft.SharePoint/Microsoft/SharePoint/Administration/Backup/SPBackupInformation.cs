using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CAC RID: 3244
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPBackupInformation : SPBackupRestoreInformation
	{
		// Token: 0x06008B42 RID: 35650 RVA: 0x003D6BE8 File Offset: 0x003D4DE8
		internal SPBackupInformation(SPBackupRestore br, SPBackupRestoreObject self)
			: base(br, self)
		{
		}

		// Token: 0x170029B4 RID: 10676
		// (get) Token: 0x06008B43 RID: 35651 RVA: 0x003D6BF2 File Offset: 0x003D4DF2
		// (set) Token: 0x06008B44 RID: 35652 RVA: 0x003D6C00 File Offset: 0x003D4E00
		public bool IsDifferentialBackupRequested
		{
			get
			{
				return base.GetParameterAsBool("SPRequestDifferentialBackup", false);
			}
			set
			{
				base.SetParameter("SPRequestDifferentialBackup", value.ToString());
			}
		}
	}
}
