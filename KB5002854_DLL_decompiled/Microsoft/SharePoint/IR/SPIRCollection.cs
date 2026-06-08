using System;
using System.Globalization;

namespace Microsoft.SharePoint.IR;

internal class SPIRCollection : SPIRStorageBase<IRCollection>
{
	internal static Guid CollectionFieldId = new Guid("75FA6A81-3C2F-4BB9-99FC-9E3967E39C52");

	internal static string ListIdKey = "_VTI_IR_COLLECTION_LISTID";

	internal SPIRCollection(SPWeb web)
		: base(web)
	{
	}

	protected override void Init()
	{
		base.KeyOfListId = ListIdKey;
		base.UniqueIdFieldName = ItemReferenceUtil.GetMemberName(() => new IRCollection().CollectionId);
		base.ListTemplateType = SPListTemplateType.ItemReferenceCollection;
		base.ListName = SPResource.GetString(CultureInfo.CurrentCulture, "IR_CollectionList_ListName");
		base.ListDescription = SPResource.GetString(CultureInfo.CurrentCulture, "IR_CollectionList_ListDescription");
		indicesDict.Add(CollectionFieldId, value: true);
	}

	protected override SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.ViewFields = "<FieldRef Name='ID' /><FieldRef Name='Title' /><FieldRef Name='CollectionId' />";
		sPQuery.DatesInUtc = true;
		return sPQuery;
	}

	protected override IRCollection ConvertToT(SPListItem listItem)
	{
		if (listItem == null)
		{
			return null;
		}
		object obj = null;
		IRCollection collection = new IRCollection();
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => collection.CollectionId)]) != null)
		{
			collection.CollectionId = Guid.Parse((string)obj);
		}
		collection.Title = (string)listItem[SPBuiltInFieldId.Title];
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => collection.CoverId)]) != null)
		{
			collection.CoverId = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => collection.CreatedDateTime)]) != null)
		{
			collection.CreatedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => collection.LastModifiedDateTime)]) != null)
		{
			collection.LastModifiedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => collection.ChildCount)]) != null)
		{
			collection.ChildCount = (int)obj;
		}
		collection.ResetChangedFields();
		return collection;
	}
}
