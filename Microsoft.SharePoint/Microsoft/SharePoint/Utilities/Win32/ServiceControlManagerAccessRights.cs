using System;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037DA RID: 14298
	[Flags]
	internal enum ServiceControlManagerAccessRights
	{
		// Token: 0x0401AD2B RID: 109867
		SC_MANAGER_CONNECT = 1,
		// Token: 0x0401AD2C RID: 109868
		SC_MANAGER_CREATE_SERVICE = 2,
		// Token: 0x0401AD2D RID: 109869
		SC_MANAGER_ENUMERATE_SERVICE = 4,
		// Token: 0x0401AD2E RID: 109870
		SC_MANAGER_LOCK = 8,
		// Token: 0x0401AD2F RID: 109871
		SC_MANAGER_QUERY_LOCK_STATUS = 16,
		// Token: 0x0401AD30 RID: 109872
		SC_MANAGER_MODIFY_BOOT_CONFIG = 32,
		// Token: 0x0401AD31 RID: 109873
		SC_MANAGER_ALL_ACCESS = 983103
	}
}
