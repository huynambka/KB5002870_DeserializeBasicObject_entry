using System;
using System.Globalization;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE6 RID: 7142
	internal class SPIRCollection : SPIRStorageBase<IRCollection>
	{
		// Token: 0x06011BCF RID: 72655 RVA: 0x006DB6A3 File Offset: 0x006D98A3
		internal SPIRCollection(SPWeb web)
			: base(web)
		{
		}

		// Token: 0x06011BD0 RID: 72656 RVA: 0x006DB6AC File Offset: 0x006D98AC
		protected override void Init()
		{
			base.KeyOfListId = SPIRCollection.ListIdKey;
			base.UniqueIdFieldName = ItemReferenceUtil.GetMemberName<Guid>(() => new IRCollection().CollectionId);
			base.ListTemplateType = SPListTemplateType.ItemReferenceCollection;
			base.ListName = SPResource.GetString(CultureInfo.CurrentCulture, "IR_CollectionList_ListName", new object[0]);
			base.ListDescription = SPResource.GetString(CultureInfo.CurrentCulture, "IR_CollectionList_ListDescription", new object[0]);
			this.indicesDict.Add(SPIRCollection.CollectionFieldId, true);
		}

		// Token: 0x06011BD1 RID: 72657 RVA: 0x006DB75C File Offset: 0x006D995C
		protected override SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
		{
			return new SPQuery
			{
				ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"",
				ViewFields = "<FieldRef Name='ID' /><FieldRef Name='Title' /><FieldRef Name='CollectionId' />",
				DatesInUtc = true
			};
		}

		// Token: 0x06011BD2 RID: 72658 RVA: 0x006DB798 File Offset: 0x006D9998
		protected override IRCollection ConvertToT(SPListItem listItem)
		{
			if (listItem == null)
			{
				return null;
			}
			IRCollection collection = new IRCollection();
			object obj;
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => collection.CollectionId)]) != null)
			{
				collection.CollectionId = Guid.Parse((string)obj);
			}
			collection.Title = (string)listItem[SPBuiltInFieldId.Title];
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => collection.CoverId)]) != null)
			{
				collection.CoverId = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => collection.CreatedDateTime)]) != null)
			{
				collection.CreatedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => collection.LastModifiedDateTime)]) != null)
			{
				collection.LastModifiedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => collection.ChildCount)]) != null)
			{
				collection.ChildCount = (int)obj;
			}
			collection.ResetChangedFields();
			return collection;
		}

		// Token: 0x0400BA02 RID: 47618
		internal static Guid CollectionFieldId = new Guid("75FA6A81-3C2F-4BB9-99FC-9E3967E39C52");

		// Token: 0x0400BA03 RID: 47619
		internal static string ListIdKey = "_VTI_IR_COLLECTION_LISTID";
	}
}
