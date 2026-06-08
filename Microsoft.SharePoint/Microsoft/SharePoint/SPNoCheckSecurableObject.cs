using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011CB RID: 4555
	internal class SPNoCheckSecurableObject : SPSecurableObject
	{
		// Token: 0x0600B62C RID: 46636 RVA: 0x00492958 File Offset: 0x00490B58
		internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600B62D RID: 46637 RVA: 0x0049295F File Offset: 0x00490B5F
		public override SPBasePermissions GetUserEffectivePermissions(string userName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600B62E RID: 46638 RVA: 0x00492966 File Offset: 0x00490B66
		internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600B62F RID: 46639 RVA: 0x0049296D File Offset: 0x00490B6D
		public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170036D9 RID: 14041
		// (get) Token: 0x0600B630 RID: 46640 RVA: 0x00492974 File Offset: 0x00490B74
		internal override SPSecurableObjectImpl SecurableObjectImpl
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170036DA RID: 14042
		// (get) Token: 0x0600B631 RID: 46641 RVA: 0x0049297B File Offset: 0x00490B7B
		public override SPBasePermissions EffectiveBasePermissions
		{
			get
			{
				return SPBasePermissions.FullMask;
			}
		}

		// Token: 0x170036DB RID: 14043
		// (get) Token: 0x0600B632 RID: 46642 RVA: 0x00492986 File Offset: 0x00490B86
		public override SPReusableAcl ReusableAcl
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170036DC RID: 14044
		// (get) Token: 0x0600B633 RID: 46643 RVA: 0x0049298D File Offset: 0x00490B8D
		public override SPSecurableObject FirstUniqueAncestorSecurableObject
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}
}
