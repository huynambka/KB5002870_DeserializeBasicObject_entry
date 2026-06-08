using System;
using System.Globalization;

namespace Microsoft.SharePoint.IR;

internal class SPIRReferenceCollection : SPIRStorageBase<IRReferenceCollection>
{
	internal static Guid ReferenceCollectionFieldId = new Guid("F7FC85EB-1178-4AC6-ADDF-2395EC963267");

	internal static string ListIdKey = "_VTI_IR_REFERENCECOLLECTION_LISTID";

	internal SPIRReferenceCollection(SPWeb web)
		: base(web)
	{
	}

	protected override void Init()
	{
		base.KeyOfListId = ListIdKey;
		base.CompositeKeyFieldName = "CompositeKey";
		base.UniqueIdFieldName = ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().ReferenceCollectionId);
		base.ListTemplateType = SPListTemplateType.ItemReferenceReferenceCollection;
		base.ListName = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceCollectionList_ListName");
		base.ListDescription = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceCollectionList_ListDescription");
		indicesDict.Add(ReferenceCollectionFieldId, value: true);
	}

	protected override SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.DatesInUtc = true;
		return sPQuery;
	}

	protected override IRReferenceCollection ConvertToT(SPListItem listItem)
	{
		if (listItem == null)
		{
			return null;
		}
		object obj = null;
		IRReferenceCollection referenceCollection = new IRReferenceCollection();
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.ReferenceCollectionId)]) != null)
		{
			referenceCollection.ReferenceCollectionId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.CollectionId)]) != null)
		{
			referenceCollection.CollectionId = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.ReferenceId)]) != null)
		{
			referenceCollection.ReferenceId = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.Role)]) != null)
		{
			referenceCollection.Role = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.LastModifiedDateTime)]) != null)
		{
			referenceCollection.LastModifiedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.CreatedByID)]) != null)
		{
			referenceCollection.CreatedByID = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.CreatedByDisplayName)]) != null)
		{
			referenceCollection.CreatedByDisplayName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.CreatedBySipAddress)]) != null)
		{
			referenceCollection.CreatedBySipAddress = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.CreatedByTenantId)]) != null)
		{
			referenceCollection.CreatedByTenantId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.CreatedByTenantName)]) != null)
		{
			referenceCollection.CreatedByTenantName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => referenceCollection.CreatedByDateTime)]) != null)
		{
			referenceCollection.CreatedByDateTime = (DateTime)obj;
		}
		referenceCollection.ResetChangedFields();
		return referenceCollection;
	}

	protected override string[] GetFieldNamesForCompositeKey()
	{
		IRReferenceCollection x = new IRReferenceCollection();
		return new string[2]
		{
			ItemReferenceUtil.GetMemberName(() => x.CollectionId),
			ItemReferenceUtil.GetMemberName(() => x.ReferenceId)
		};
	}
}
