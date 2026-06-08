using System;
using System.Globalization;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE9 RID: 7145
	internal class SPIRReferenceCollection : SPIRStorageBase<IRReferenceCollection>
	{
		// Token: 0x06011BE7 RID: 72679 RVA: 0x006DE0B1 File Offset: 0x006DC2B1
		internal SPIRReferenceCollection(SPWeb web)
			: base(web)
		{
		}

		// Token: 0x06011BE8 RID: 72680 RVA: 0x006DE0BC File Offset: 0x006DC2BC
		protected override void Init()
		{
			base.KeyOfListId = SPIRReferenceCollection.ListIdKey;
			base.CompositeKeyFieldName = "CompositeKey";
			base.UniqueIdFieldName = ItemReferenceUtil.GetMemberName<Guid>(() => new IRReferenceCollection().ReferenceCollectionId);
			base.ListTemplateType = SPListTemplateType.ItemReferenceReferenceCollection;
			base.ListName = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceCollectionList_ListName", new object[0]);
			base.ListDescription = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceCollectionList_ListDescription", new object[0]);
			this.indicesDict.Add(SPIRReferenceCollection.ReferenceCollectionFieldId, true);
		}

		// Token: 0x06011BE9 RID: 72681 RVA: 0x006DE178 File Offset: 0x006DC378
		protected override SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
		{
			return new SPQuery
			{
				ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"",
				DatesInUtc = true
			};
		}

		// Token: 0x06011BEA RID: 72682 RVA: 0x006DE1A8 File Offset: 0x006DC3A8
		protected override IRReferenceCollection ConvertToT(SPListItem listItem)
		{
			if (listItem == null)
			{
				return null;
			}
			IRReferenceCollection referenceCollection = new IRReferenceCollection();
			object obj;
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => referenceCollection.ReferenceCollectionId)]) != null)
			{
				referenceCollection.ReferenceCollectionId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => referenceCollection.CollectionId)]) != null)
			{
				referenceCollection.CollectionId = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => referenceCollection.ReferenceId)]) != null)
			{
				referenceCollection.ReferenceId = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => referenceCollection.Role)]) != null)
			{
				referenceCollection.Role = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => referenceCollection.LastModifiedDateTime)]) != null)
			{
				referenceCollection.LastModifiedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => referenceCollection.CreatedByID)]) != null)
			{
				referenceCollection.CreatedByID = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => referenceCollection.CreatedByDisplayName)]) != null)
			{
				referenceCollection.CreatedByDisplayName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => referenceCollection.CreatedBySipAddress)]) != null)
			{
				referenceCollection.CreatedBySipAddress = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => referenceCollection.CreatedByTenantId)]) != null)
			{
				referenceCollection.CreatedByTenantId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => referenceCollection.CreatedByTenantName)]) != null)
			{
				referenceCollection.CreatedByTenantName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => referenceCollection.CreatedByDateTime)]) != null)
			{
				referenceCollection.CreatedByDateTime = (DateTime)obj;
			}
			referenceCollection.ResetChangedFields();
			return referenceCollection;
		}

		// Token: 0x06011BEB RID: 72683 RVA: 0x006DE58C File Offset: 0x006DC78C
		protected override string[] GetFieldNamesForCompositeKey()
		{
			IRReferenceCollection x = new IRReferenceCollection();
			return new string[]
			{
				ItemReferenceUtil.GetMemberName<string>(() => x.CollectionId),
				ItemReferenceUtil.GetMemberName<string>(() => x.ReferenceId)
			};
		}

		// Token: 0x0400BA0E RID: 47630
		internal static Guid ReferenceCollectionFieldId = new Guid("F7FC85EB-1178-4AC6-ADDF-2395EC963267");

		// Token: 0x0400BA0F RID: 47631
		internal static string ListIdKey = "_VTI_IR_REFERENCECOLLECTION_LISTID";
	}
}
