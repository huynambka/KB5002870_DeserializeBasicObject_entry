using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000DA2 RID: 3490
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPItem : SPSecurableObject
	{
		// Token: 0x0600964A RID: 38474 RVA: 0x004076A0 File Offset: 0x004058A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPItem()
		{
		}

		// Token: 0x17002D1A RID: 11546
		// (get) Token: 0x0600964B RID: 38475 RVA: 0x004076A8 File Offset: 0x004058A8
		// (set) Token: 0x0600964C RID: 38476 RVA: 0x004076B0 File Offset: 0x004058B0
		public virtual SPFieldCollection Fields
		{
			get
			{
				return this.m_Fields;
			}
			set
			{
				this.m_Fields = value;
			}
		}

		// Token: 0x17002D1B RID: 11547
		// (get) Token: 0x0600964D RID: 38477 RVA: 0x004076B9 File Offset: 0x004058B9
		// (set) Token: 0x0600964E RID: 38478 RVA: 0x004076BC File Offset: 0x004058BC
		public virtual int ID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17002D1C RID: 11548
		public abstract object this[int index] { get; set; }

		// Token: 0x17002D1D RID: 11549
		public abstract object this[string fieldName] { get; set; }

		// Token: 0x17002D1E RID: 11550
		// (get) Token: 0x06009653 RID: 38483 RVA: 0x004076BE File Offset: 0x004058BE
		public virtual Dictionary<string, object> ClientFormItemData
		{
			get
			{
				if (this.m_itemData == null)
				{
					this.m_itemData = new Dictionary<string, object>();
				}
				return this.m_itemData;
			}
		}

		// Token: 0x06009654 RID: 38484
		public abstract void Update();

		// Token: 0x06009655 RID: 38485
		public abstract void Delete();

		// Token: 0x17002D1F RID: 11551
		// (get) Token: 0x06009656 RID: 38486 RVA: 0x004076D9 File Offset: 0x004058D9
		internal override SPSecurableObjectImpl SecurableObjectImpl
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17002D20 RID: 11552
		// (get) Token: 0x06009657 RID: 38487 RVA: 0x004076E0 File Offset: 0x004058E0
		public override SPBasePermissions EffectiveBasePermissions
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17002D21 RID: 11553
		// (get) Token: 0x06009658 RID: 38488 RVA: 0x004076E7 File Offset: 0x004058E7
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override SPReusableAcl ReusableAcl
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06009659 RID: 38489 RVA: 0x004076EE File Offset: 0x004058EE
		internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17002D22 RID: 11554
		// (get) Token: 0x0600965A RID: 38490 RVA: 0x004076F5 File Offset: 0x004058F5
		public override SPSecurableObject FirstUniqueAncestorSecurableObject
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600965B RID: 38491 RVA: 0x004076FC File Offset: 0x004058FC
		public override SPBasePermissions GetUserEffectivePermissions(string userName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600965C RID: 38492 RVA: 0x00407703 File Offset: 0x00405903
		internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600965D RID: 38493 RVA: 0x0040770A File Offset: 0x0040590A
		public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040053B9 RID: 21433
		public const int InvalidItemId = 0;

		// Token: 0x040053BA RID: 21434
		internal const int NewItemId = -1;

		// Token: 0x040053BB RID: 21435
		protected SPFieldCollection m_Fields;

		// Token: 0x040053BC RID: 21436
		private Dictionary<string, object> m_itemData;
	}
}
