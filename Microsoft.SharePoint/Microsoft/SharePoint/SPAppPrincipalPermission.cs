using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001279 RID: 4729
	internal class SPAppPrincipalPermission
	{
		// Token: 0x0600BB3A RID: 47930 RVA: 0x004BEF06 File Offset: 0x004BD106
		public SPAppPrincipalPermission(SPAppPrincipalPermissionKind permissionKind)
		{
			this.m_permissionKind = permissionKind;
		}

		// Token: 0x170037F2 RID: 14322
		// (get) Token: 0x0600BB3B RID: 47931 RVA: 0x004BEF15 File Offset: 0x004BD115
		public SPAppPrincipalPermissionKind PermissionKind
		{
			get
			{
				return this.m_permissionKind;
			}
		}

		// Token: 0x0600BB3C RID: 47932 RVA: 0x004BEF20 File Offset: 0x004BD120
		internal int ToStorage()
		{
			return (int)this.m_permissionKind;
		}

		// Token: 0x0600BB3D RID: 47933 RVA: 0x004BEF38 File Offset: 0x004BD138
		internal static SPAppPrincipalPermission FromStorage(int perm)
		{
			SPAppPrincipalPermissionKind spappPrincipalPermissionKind = (SPAppPrincipalPermissionKind)(perm & 65535);
			return new SPAppPrincipalPermission(spappPrincipalPermissionKind);
		}

		// Token: 0x0600BB3E RID: 47934 RVA: 0x004BEF58 File Offset: 0x004BD158
		internal byte[] ToBinary()
		{
			int num = this.ToStorage();
			return BitConverter.GetBytes(num);
		}

		// Token: 0x0600BB3F RID: 47935 RVA: 0x004BEF74 File Offset: 0x004BD174
		internal static SPAppPrincipalPermission FromBinary(byte[] binary)
		{
			int num = BitConverter.ToInt32(binary, 0);
			return SPAppPrincipalPermission.FromStorage(num);
		}

		// Token: 0x04006E4A RID: 28234
		private SPAppPrincipalPermissionKind m_permissionKind;
	}
}
