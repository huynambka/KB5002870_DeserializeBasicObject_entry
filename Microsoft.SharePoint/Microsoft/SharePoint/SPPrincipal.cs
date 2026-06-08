using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014A3 RID: 5283
	[ClientCallableType(Name = "Principal", ServerTypeId = "{8a76e712-17a1-4a40-b2df-cca7c060d78f}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPPrincipal : SPMember
	{
		// Token: 0x0600D60A RID: 54794 RVA: 0x0054A3A9 File Offset: 0x005485A9
		internal SPPrincipal(SPWeb web, SPSecurableObject scope, object[,] arrMembersData, uint index)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_SecurableObject = scope;
			this.m_index = index;
			this.m_arrMembersData = arrMembersData;
			this.m_bDataInitialized = arrMembersData != null;
		}

		// Token: 0x1700416B RID: 16747
		// (get) Token: 0x0600D60B RID: 54795 RVA: 0x0054A3E4 File Offset: 0x005485E4
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x1700416C RID: 16748
		// (get) Token: 0x0600D60C RID: 54796 RVA: 0x0054A3EC File Offset: 0x005485EC
		private SPRoleDefinitionBindingCollection RoleBindings
		{
			get
			{
				SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection;
				try
				{
					sproleDefinitionBindingCollection = this.m_web.RoleAssignments.GetAssignmentByPrincipal(this).RoleDefinitionBindings;
				}
				catch (ArgumentException)
				{
					sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
				}
				return sproleDefinitionBindingCollection;
			}
		}

		// Token: 0x1700416D RID: 16749
		// (get) Token: 0x0600D60D RID: 54797 RVA: 0x0054A42C File Offset: 0x0054862C
		[Obsolete("Use the SPRoleAssignment class instead")]
		public SPRoleCollection Roles
		{
			get
			{
				return new SPRoleCollection(this.m_web, this.RoleBindings);
			}
		}

		// Token: 0x1700416E RID: 16750
		// (get) Token: 0x0600D60E RID: 54798
		[ClientCallable]
		internal abstract SPPrincipalType PrincipalType { get; }

		// Token: 0x1700416F RID: 16751
		// (get) Token: 0x0600D60F RID: 54799
		// (set) Token: 0x0600D610 RID: 54800
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "Title")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public abstract string Name { get; set; }

		// Token: 0x17004170 RID: 16752
		// (get) Token: 0x0600D611 RID: 54801
		[ClientCallable]
		public abstract string LoginName { get; }

		// Token: 0x0600D612 RID: 54802
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected abstract void InitMember();

		// Token: 0x0600D613 RID: 54803 RVA: 0x0054A440 File Offset: 0x00548640
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected object GetField(uint fieldIndex)
		{
			if (!this.m_bDataInitialized)
			{
				this.InitMember();
			}
			if (this.m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			if ((ulong)fieldIndex > (ulong)((long)this.m_arrMembersData.GetUpperBound(0)))
			{
				return null;
			}
			return this.m_arrMembersData[(int)((UIntPtr)fieldIndex), (int)((UIntPtr)this.m_index)];
		}

		// Token: 0x0600D614 RID: 54804 RVA: 0x0054A490 File Offset: 0x00548690
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void SetField(uint fieldIndex, object value)
		{
			if (!this.m_bDataInitialized)
			{
				this.InitMember();
			}
			if (this.m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			this.m_arrMembersData[(int)((UIntPtr)fieldIndex), (int)((UIntPtr)this.m_index)] = value;
		}

		// Token: 0x17004171 RID: 16753
		// (get) Token: 0x0600D615 RID: 54805 RVA: 0x0054A4C3 File Offset: 0x005486C3
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 1)]
		[ClientCallable(Name = "Id")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 2147483647U)]
		public override int ID
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17004172 RID: 16754
		// (get) Token: 0x0600D616 RID: 54806 RVA: 0x0054A4C6 File Offset: 0x005486C6
		[ClientCallable]
		public virtual bool IsHiddenInUI
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04008734 RID: 34612
		protected SPWeb m_web;

		// Token: 0x04008735 RID: 34613
		internal SPSecurableObject m_SecurableObject;

		// Token: 0x04008736 RID: 34614
		protected object[,] m_arrMembersData;

		// Token: 0x04008737 RID: 34615
		protected uint m_index;

		// Token: 0x04008738 RID: 34616
		protected bool m_bDataInitialized;
	}
}
