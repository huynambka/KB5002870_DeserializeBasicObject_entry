using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000B67 RID: 2919
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPAclRights<TRightsEnum> : SPObjectRights where TRightsEnum : struct
	{
		// Token: 0x06007C59 RID: 31833 RVA: 0x00391078 File Offset: 0x0038F278
		internal SPAclRights(TRightsEnum rightsMask)
		{
			this.m_RightsMask = (ulong)((object)rightsMask);
		}

		// Token: 0x06007C5A RID: 31834 RVA: 0x00391091 File Offset: 0x0038F291
		private SPAclRights(ulong rightsMask)
		{
			this.m_RightsMask = rightsMask;
		}

		// Token: 0x06007C5B RID: 31835 RVA: 0x003910A0 File Offset: 0x0038F2A0
		public override bool IsSubsetOf(SPObjectRights rights)
		{
			if (rights == null)
			{
				return false;
			}
			SPAclRights<TRightsEnum> aclRights = this.GetAclRights(rights);
			return this.m_RightsMask == (this.m_RightsMask & aclRights.m_RightsMask);
		}

		// Token: 0x06007C5C RID: 31836 RVA: 0x003910D0 File Offset: 0x0038F2D0
		public override SPObjectRights Union(SPObjectRights rights)
		{
			if (rights == null)
			{
				return this;
			}
			SPAclRights<TRightsEnum> aclRights = this.GetAclRights(rights);
			return new SPAclRights<TRightsEnum>(this.m_RightsMask | aclRights.m_RightsMask);
		}

		// Token: 0x06007C5D RID: 31837 RVA: 0x003910FC File Offset: 0x0038F2FC
		public override SPObjectRights Except(SPObjectRights rights)
		{
			if (rights == null)
			{
				return this;
			}
			SPAclRights<TRightsEnum> aclRights = this.GetAclRights(rights);
			return new SPAclRights<TRightsEnum>(this.m_RightsMask & ~aclRights.m_RightsMask);
		}

		// Token: 0x06007C5E RID: 31838 RVA: 0x00391129 File Offset: 0x0038F329
		private SPAclRights<TRightsEnum> GetAclRights(IAccessRights rights)
		{
			if (rights != null && base.GetType() != rights.GetType())
			{
				throw new InvalidOperationException();
			}
			return (SPAclRights<TRightsEnum>)rights;
		}

		// Token: 0x17002428 RID: 9256
		// (get) Token: 0x06007C5F RID: 31839 RVA: 0x0039114D File Offset: 0x0038F34D
		internal TRightsEnum InternalRightsMask
		{
			get
			{
				return (TRightsEnum)((object)this.m_RightsMask);
			}
		}

		// Token: 0x06007C60 RID: 31840 RVA: 0x0039115F File Offset: 0x0038F35F
		public override bool Equals(object obj)
		{
			return obj != null && this.Equals(obj as SPAclRights<TRightsEnum>);
		}

		// Token: 0x06007C61 RID: 31841 RVA: 0x00391172 File Offset: 0x0038F372
		public bool Equals(SPAclRights<TRightsEnum> rights)
		{
			return rights != null && this.m_RightsMask == rights.m_RightsMask;
		}

		// Token: 0x06007C62 RID: 31842 RVA: 0x00391187 File Offset: 0x0038F387
		public override int GetHashCode()
		{
			return this.m_RightsMask.GetHashCode();
		}

		// Token: 0x06007C63 RID: 31843 RVA: 0x00391194 File Offset: 0x0038F394
		public static bool operator ==(SPAclRights<TRightsEnum> rights1, SPAclRights<TRightsEnum> rights2)
		{
			return object.ReferenceEquals(rights1, rights2) || (rights1 != null && rights2 != null && rights1.m_RightsMask == rights2.m_RightsMask);
		}

		// Token: 0x06007C64 RID: 31844 RVA: 0x003911B7 File Offset: 0x0038F3B7
		public static bool operator !=(SPAclRights<TRightsEnum> rights1, SPAclRights<TRightsEnum> rights2)
		{
			return !(rights1 == rights2);
		}

		// Token: 0x06007C65 RID: 31845 RVA: 0x003911C3 File Offset: 0x0038F3C3
		public static SPAclRights<TRightsEnum>operator |(SPAclRights<TRightsEnum> rights1, SPAclRights<TRightsEnum> rights2)
		{
			if (null == rights1)
			{
				return rights2;
			}
			return (SPAclRights<TRightsEnum>)rights1.Union(rights2);
		}

		// Token: 0x06007C66 RID: 31846 RVA: 0x003911DC File Offset: 0x0038F3DC
		public static implicit operator SPAclRights<TRightsEnum>(TRightsEnum rightsEnum)
		{
			return new SPAclRights<TRightsEnum>(rightsEnum);
		}

		// Token: 0x0400460F RID: 17935
		private ulong m_RightsMask;
	}
}
