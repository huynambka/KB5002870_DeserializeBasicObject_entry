using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015E5 RID: 5605
	[SubsetCallableType]
	[ClientCallableType(Name = "RelatedField", ServerTypeId = "{a91deb1a-2f24-4ac5-a1a6-3b1e530c307f}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/lists({listid})/GetRelatedFields()/GetByFieldId({fieldid})")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPRelatedField
	{
		// Token: 0x0600E4BC RID: 58556 RVA: 0x0059EAF2 File Offset: 0x0059CCF2
		internal SPRelatedField(SPRelatedFieldCollection fields, object[,] arrRelatedFieldsSchema, int ifld)
		{
			this.m_RelatedFields = fields;
			this.m_arrRelatedFieldsSchema = arrRelatedFieldsSchema;
			this.m_Index = ifld;
		}

		// Token: 0x170045D8 RID: 17880
		// (get) Token: 0x0600E4BD RID: 58557 RVA: 0x0059EB16 File Offset: 0x0059CD16
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPList LookupList
		{
			get
			{
				return this.m_RelatedFields.List;
			}
		}

		// Token: 0x170045D9 RID: 17881
		// (get) Token: 0x0600E4BE RID: 58558 RVA: 0x0059EB23 File Offset: 0x0059CD23
		[ClientCallable]
		public Guid WebId
		{
			get
			{
				checked
				{
					return new Guid((byte[])this.m_arrRelatedFieldsSchema[(int)((IntPtr)0L), (int)((IntPtr)(unchecked((long)this.m_Index)))]);
				}
			}
		}

		// Token: 0x170045DA RID: 17882
		// (get) Token: 0x0600E4BF RID: 58559 RVA: 0x0059EB45 File Offset: 0x0059CD45
		[ClientCallable]
		public Guid ListId
		{
			get
			{
				checked
				{
					return new Guid((byte[])this.m_arrRelatedFieldsSchema[(int)((IntPtr)1L), (int)((IntPtr)(unchecked((long)this.m_Index)))]);
				}
			}
		}

		// Token: 0x170045DB RID: 17883
		// (get) Token: 0x0600E4C0 RID: 58560 RVA: 0x0059EB67 File Offset: 0x0059CD67
		[ClientCallable]
		public Guid FieldId
		{
			get
			{
				checked
				{
					return new Guid((byte[])this.m_arrRelatedFieldsSchema[(int)((IntPtr)2L), (int)((IntPtr)(unchecked((long)this.m_Index)))]);
				}
			}
		}

		// Token: 0x170045DC RID: 17884
		// (get) Token: 0x0600E4C1 RID: 58561 RVA: 0x0059EB89 File Offset: 0x0059CD89
		[ClientCallable]
		public SPRelationshipDeleteBehavior RelationshipDeleteBehavior
		{
			get
			{
				checked
				{
					return (SPRelationshipDeleteBehavior)Enum.ToObject(typeof(SPRelationshipDeleteBehavior), this.m_arrRelatedFieldsSchema[(int)((IntPtr)3L), (int)((IntPtr)(unchecked((long)this.m_Index)))]);
				}
			}
		}

		// Token: 0x170045DD RID: 17885
		// (get) Token: 0x0600E4C2 RID: 58562 RVA: 0x0059EBB5 File Offset: 0x0059CDB5
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetRelatedFieldCanonicalId(this);
			}
		}

		// Token: 0x04008FEB RID: 36843
		private SPRelatedFieldCollection m_RelatedFields;

		// Token: 0x04008FEC RID: 36844
		private int m_Index = -1;

		// Token: 0x04008FED RID: 36845
		private object[,] m_arrRelatedFieldsSchema;
	}
}
