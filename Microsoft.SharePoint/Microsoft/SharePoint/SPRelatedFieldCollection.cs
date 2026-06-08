using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015E8 RID: 5608
	[ClientCallableType(Name = "RelatedFieldCollection", CollectionChildItemType = typeof(SPRelatedField), CollectionIndexerMethodClientName = "GetByFieldId", ServerTypeId = "{4703193f-e3ed-445b-8612-7c6218e0eb5a}", SampleUrl = "{apiroot}/web/lists({listid})/GetRelatedFields()")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPRelatedFieldCollection : SPBaseCollection
	{
		// Token: 0x0600E4D3 RID: 58579 RVA: 0x0059EE18 File Offset: 0x0059D018
		internal SPRelatedFieldCollection(SPList list, SPRelationshipDeleteBehavior? deleteBehavior)
		{
			this.m_List = list;
			this.m_relationshipDeleteBehavior = deleteBehavior;
			this.EnsureRelatedFields();
		}

		// Token: 0x170045E7 RID: 17895
		// (get) Token: 0x0600E4D4 RID: 58580 RVA: 0x0059EE34 File Offset: 0x0059D034
		public SPList List
		{
			get
			{
				return this.m_List;
			}
		}

		// Token: 0x170045E8 RID: 17896
		// (get) Token: 0x0600E4D5 RID: 58581 RVA: 0x0059EE3C File Offset: 0x0059D03C
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170045E9 RID: 17897
		// (get) Token: 0x0600E4D6 RID: 58582 RVA: 0x0059EE3F File Offset: 0x0059D03F
		internal SPRelationshipDeleteBehavior? RelationshipDeleteBehavior
		{
			get
			{
				return this.m_relationshipDeleteBehavior;
			}
		}

		// Token: 0x0600E4D7 RID: 58583 RVA: 0x0059EE47 File Offset: 0x0059D047
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600E4D8 RID: 58584 RVA: 0x0059EE50 File Offset: 0x0059D050
		internal override void Undirty()
		{
		}

		// Token: 0x170045EA RID: 17898
		// (get) Token: 0x0600E4D9 RID: 58585 RVA: 0x0059EE52 File Offset: 0x0059D052
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureRelatedFields();
				return this.m_iCount;
			}
		}

		// Token: 0x0600E4DA RID: 58586 RVA: 0x0059EE60 File Offset: 0x0059D060
		internal void EnsureRelatedFields()
		{
			if (this.m_bRelatedDataInited)
			{
				return;
			}
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			SPWeb web = this.m_List.Lists.Web;
			SPRequest request = web.Request;
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
			request.GetRelatedFieldsAsSafeArray(web.Url, this.m_List.InternalName, this.m_relationshipDeleteBehavior == null, (int)((this.m_relationshipDeleteBehavior != null) ? this.m_relationshipDeleteBehavior.Value : SPRelationshipDeleteBehavior.None), out num, out num2, out obj);
			this.m_bRelatedDataInited = true;
			this.m_arrRelatedFieldSchema = (object[,])obj;
			this.m_iCount = (int)num2;
		}

		// Token: 0x0600E4DB RID: 58587 RVA: 0x0059EF0C File Offset: 0x0059D10C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPRelatedField[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (array.Rank != 1 || index >= array.Length || this.Count + index > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int i = 0;
			int num = index;
			while (i < this.Count)
			{
				array.SetValue(this[i++], num++);
			}
		}

		// Token: 0x170045EB RID: 17899
		public SPRelatedField this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException("iIndex");
				}
				return new SPRelatedField(this, this.m_arrRelatedFieldSchema, iIndex);
			}
		}

		// Token: 0x0600E4DD RID: 58589 RVA: 0x0059EFAC File Offset: 0x0059D1AC
		[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		internal SPRelatedField GetByFieldId(Guid fieldId)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPRelatedField sprelatedField = this[i];
				if (sprelatedField.FieldId == fieldId)
				{
					return sprelatedField;
				}
			}
			return null;
		}

		// Token: 0x04008FF6 RID: 36854
		private SPList m_List;

		// Token: 0x04008FF7 RID: 36855
		private int m_iCount;

		// Token: 0x04008FF8 RID: 36856
		private object[,] m_arrRelatedFieldSchema;

		// Token: 0x04008FF9 RID: 36857
		private bool m_bRelatedDataInited;

		// Token: 0x04008FFA RID: 36858
		private SPRelationshipDeleteBehavior? m_relationshipDeleteBehavior;

		// Token: 0x020015E9 RID: 5609
		internal enum RelatedFields
		{
			// Token: 0x04008FFC RID: 36860
			Min = -1,
			// Token: 0x04008FFD RID: 36861
			WebId,
			// Token: 0x04008FFE RID: 36862
			ListId,
			// Token: 0x04008FFF RID: 36863
			FieldId,
			// Token: 0x04009000 RID: 36864
			DeleteBehavior,
			// Token: 0x04009001 RID: 36865
			Max
		}
	}
}
