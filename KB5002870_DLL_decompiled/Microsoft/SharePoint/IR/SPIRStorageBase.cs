using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IR;

internal abstract class SPIRStorageBase<T> : IIRStorage<T> where T : IIRStorageEntity
{
	protected const string IdSeperator = ":";

	private const char IdTitleSeperator = ',';

	protected readonly Dictionary<Guid, bool> indicesDict;

	protected SPList ItemReferenceBaseList;

	protected string KeyOfListId { get; set; }

	protected string UniqueIdFieldName { get; set; }

	protected string CompositeKeyFieldName { get; set; }

	protected SPListTemplateType ListTemplateType { get; set; }

	protected string ListName { get; set; }

	protected string ListDescription { get; set; }

	protected Version Version { get; private set; }

	protected virtual bool IsFieldAvailable(string fieldName)
	{
		return true;
	}

	protected SPIRStorageBase(string mysiteUrl)
	{
	}

	protected SPIRStorageBase(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		indicesDict = new Dictionary<Guid, bool>();
		Init();
		ItemReferenceUtil.ValidateODBWeb(web);
		ItemReferenceUtil.EnsureItemReferenceFeature(web);
		EnsureContainer(web);
		Version = ItemReferenceUtil.GetItemReferenceFeatureVersion(web, throwOnError: true);
	}

	protected virtual void Init()
	{
	}

	private SPList CreateListWithTemplate(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Guid uniqueID = web.Lists.Add(string.Format(CultureInfo.InvariantCulture, "({0}, {1})", new object[2]
		{
			ListName,
			Guid.NewGuid().ToString("N")
		}), ListDescription, ListTemplateType);
		return web.Lists[uniqueID];
	}

	private SPList LockDownAsHiddenList(SPWeb web, SPList list, Dictionary<Guid, bool> indicesDict)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		RemoveKeyOfListIdFromPropertyBag(web, KeyOfListId);
		AddKeyOfListIdToPropertyBag(web, list, KeyOfListId);
		SetListProperties(list);
		SetupListPermissions(list);
		if (indicesDict != null && indicesDict.Count != 0)
		{
			ItemReferenceUtil.AddIndicesToList(list, indicesDict);
		}
		list.Update();
		web.Update();
		return list;
	}

	private SPList EnsureListIndexes(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.ItemCount >= 4999)
		{
			HashSet<Guid> toBeIndexedFields = GetToBeIndexedFields(list);
			AddIndexes(list, toBeIndexedFields);
		}
		return list;
	}

	private static HashSet<Guid> GetToBeIndexedFields(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		hashSet.Add(new Guid("{376D62A4-B637-417C-9E0A-827EB463CFE4}"));
		hashSet.Add(new Guid("{93116E8F-343E-4E64-9768-7F36AE402DCF}"));
		hashSet.Add(new Guid("{A174BC76-FF4B-4055-AB72-52BB0FB212F1}"));
		hashSet.Add(new Guid("{234E99F9-B176-4C0A-8B37-024523EBE120}"));
		HashSet<Guid> hashSet2 = hashSet;
		foreach (SPFieldIndex fieldIndex in list.FieldIndexes)
		{
			if (fieldIndex.FieldCount == 1 && hashSet2.Contains(fieldIndex.GetField(0)))
			{
				hashSet2.Remove(fieldIndex.GetField(0));
			}
		}
		return hashSet2;
	}

	private static void AddIndexes(SPList list, HashSet<Guid> shouldBeIndexedFieldIds)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (shouldBeIndexedFieldIds == null)
		{
			throw new ArgumentNullException("shouldBeIndexedFieldIds");
		}
		if (shouldBeIndexedFieldIds.Count == 0)
		{
			return;
		}
		foreach (Guid shouldBeIndexedFieldId in shouldBeIndexedFieldIds)
		{
			SPField sPField = list.Fields[shouldBeIndexedFieldId];
			if (sPField != null)
			{
				list.FieldIndexes.Add(sPField);
				continue;
			}
			string text = $"The list, {list.ID}, doesn't have the field with Id, {shouldBeIndexedFieldId}.";
			InvalidOperationException ex = new InvalidOperationException(text);
			ULS.SendTraceTag(34997382u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
			throw ex;
		}
		list.Update();
	}

	private static void AddKeyOfListIdToPropertyBag(SPWeb web, SPList list, string keyOfListID)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (keyOfListID == null)
		{
			throw new ArgumentNullException("keyOfListID");
		}
		web.AllProperties.Add(keyOfListID, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			list.ID.ToString(),
			',',
			list.Title
		}));
	}

	internal static void RemoveKeyOfListIdFromPropertyBag(SPWeb web, string keyOfListID)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (keyOfListID == null)
		{
			throw new ArgumentNullException("keyOfListID");
		}
		if (web.AllProperties.ContainsKey(keyOfListID))
		{
			web.AllProperties.Remove(keyOfListID);
			return;
		}
		ULS.SendTraceTag(19527687u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.RemoveKeyOfListIdFromPropertyBag - the key of list Id, {0}, doesn't present in the web property bag", keyOfListID);
	}

	private void SetupListPermissions(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (!list.HasUniqueRoleAssignments)
		{
			list.BreakRoleInheritance(copyRoleAssignments: false, clearSubscopes: false);
		}
	}

	private void SetListProperties(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		list.DisableGridEditing = true;
		list.EnableFolderCreation = false;
		list.EnableSyndication = false;
		list.ReadSecurity = 1;
		list.RequestAccessEnabled = false;
		list.RestrictUserUpdates = true;
		list.WriteSecurity = 1;
	}

	internal SPList TryGetList(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		bool incompatibleListWithSameNameExists;
		SPList result = TryGetListCore(web, out incompatibleListWithSameNameExists);
		ULS.SendTraceTag(19527688u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPIRStorageBase.TryGetList(): IncompatibleListWithSameNameExists: {0}", incompatibleListWithSameNameExists);
		return result;
	}

	private SPList TryGetListCore(SPWeb web, out bool incompatibleListWithSameNameExists)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPList sPList = null;
		SPList result = null;
		incompatibleListWithSameNameExists = false;
		Guid itemReferenceBaseListId = GetItemReferenceBaseListId(web, KeyOfListId);
		if (itemReferenceBaseListId != Guid.Empty)
		{
			try
			{
				sPList = web.Lists.GetListById(itemReferenceBaseListId, bThrowException: true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19527689u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.TryGetListCore - Did not find the list. Exception: {0}", ex);
				throw;
			}
		}
		if (sPList != null)
		{
			if (sPList.BaseTemplate == ListTemplateType)
			{
				result = sPList;
			}
			else
			{
				incompatibleListWithSameNameExists = true;
			}
		}
		return result;
	}

	internal static Guid GetItemReferenceBaseListId(SPWeb web, string keyOfListID)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (keyOfListID == null)
		{
			throw new ArgumentNullException("keyOfListID");
		}
		Guid result = Guid.Empty;
		if (web.AllProperties.ContainsKey(keyOfListID))
		{
			string text = (string)web.AllProperties[keyOfListID];
			string[] array = text.Split(',');
			if (array == null || array.Length <= 1)
			{
				ULS.SendTraceTag(19527691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.GetItemReferenceBaseListId - The value,[{0}], of the list ID Key, [{1}], is not valid at location: {2}", array, keyOfListID, web.Url);
				throw new InvalidOperationException();
			}
			if (!Guid.TryParse(array[0], out result))
			{
				result = Guid.Empty;
				ULS.SendTraceTag(19527690u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.GetItemReferenceBaseListId - Failed to parse the list Id, {0}, at location {1}", array[0], web.Url);
			}
		}
		else
		{
			ULS.SendTraceTag(19527692u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.GetItemReferenceBaseListId - Did not find the list Id Key,{0}, in the web property bag at location {1}", keyOfListID, web.Url);
		}
		return result;
	}

	private void EnsureContainer(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		ItemReferenceBaseList = TryGetList(web);
		ULS.SendTraceTag(19527693u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPIRStorageBase.EnsureContainer - Create list with Id Key[{0}] start.", KeyOfListId);
		if (ItemReferenceBaseList != null)
		{
			return;
		}
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			ItemReferenceBaseList = CreateListWithTemplate(web);
			if (ItemReferenceBaseList == null)
			{
				InvalidOperationException ex = new InvalidOperationException("The list was not created for the web.");
				ULS.SendTraceTag(19527694u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.EnsureContainer - The list was not created for the web. Exception: {0}", ex);
				throw ex;
			}
			ItemReferenceBaseList = LockDownAsHiddenList(web, ItemReferenceBaseList, indicesDict);
			if (!SPKillSwitch.IsActivated(new Guid("{2E3A847F-D305-4DC1-95C9-2DF1F7EC7298}"), "1/18/2018", "EnsureListIndexesKillSwitch"))
			{
				EnsureListIndexes(ItemReferenceBaseList);
			}
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		ULS.SendTraceTag(19527695u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPIRStorageBase.EnsureContainer -Created list with Id Key[{0}] success.");
	}

	public virtual bool Exists(string compositeKey)
	{
		SPListItemCollection sPListItemCollection = ReadItemsByCompositeKey(compositeKey);
		return sPListItemCollection.Count != 0;
	}

	private SPListItemCollection ReadItemsByID(Guid itemId)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Concat("<Where><Eq><FieldRef Name=\"", UniqueIdFieldName, "\"></FieldRef><Value Type=\"Guid\">", itemId, "</Value></Eq></Where>");
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.DatesInUtc = true;
		return ItemReferenceBaseList.GetItems(sPQuery);
	}

	private SPListItemCollection ReadItemsByCompositeKey(string compositeKey)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"" + CompositeKeyFieldName + "\"></FieldRef><Value Type=\"Text\">" + compositeKey + "</Value></Eq></Where>";
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.DatesInUtc = true;
		return ItemReferenceBaseList.GetItems(sPQuery);
	}

	public virtual T CreateItem(T storageItem)
	{
		SPListItem sPListItem = null;
		try
		{
			ULS.SendTraceTag(19527696u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.CreateItem - Adding an entry");
			SPListItemCollection items = ItemReferenceBaseList.GetItems(SPQuery.TrivialQueryUtc);
			sPListItem = items.Add();
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(19527697u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPIRStorageBase.CreateItem - Exception while trying to add an entry in the list. {0}", ex);
			throw;
		}
		Dictionary<string, object> asDictionary = storageItem.GetAsDictionary();
		if (asDictionary.ContainsKey(UniqueIdFieldName))
		{
			throw new InvalidOperationException("Unique Id should not be specified for item creation.");
		}
		asDictionary[UniqueIdFieldName] = Guid.NewGuid();
		string[] fieldNamesForCompositeKey = GetFieldNamesForCompositeKey();
		if (fieldNamesForCompositeKey != null && fieldNamesForCompositeKey.Length != 0)
		{
			string value = BuildCompositeKey(fieldNamesForCompositeKey, asDictionary, throwIfkSubKeysNotExist: true);
			asDictionary[CompositeKeyFieldName] = value;
		}
		UpdateFieldValuesForItemReferenceItem(sPListItem, asDictionary);
		return ConvertToT(sPListItem);
	}

	private SPListItem UpdateFieldValuesForItemReferenceItem(SPListItem listItem, Dictionary<string, object> fieldValuesDict)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (fieldValuesDict == null || fieldValuesDict.Count == 0)
		{
			return listItem;
		}
		foreach (KeyValuePair<string, object> item in fieldValuesDict)
		{
			SPField fieldByInternalName = listItem.Fields.GetFieldByInternalName(item.Key, bThrowException: false);
			if (fieldByInternalName != null)
			{
				listItem[item.Key] = item.Value;
				continue;
			}
			if (IsFieldAvailable(item.Key))
			{
				ULS.SendTraceTag(22857164u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.UpdateFieldValuesForItemReferenceItem() - field [{0}] doesn't exist.", item.Key);
				throw new ArgumentNullException(item.Key);
			}
			ULS.SendTraceTag(22857165u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.UpdateFieldValuesForItemReferenceItem() - field [{0}] is not available for the current storage version {1}.", item.Key, Version);
		}
		try
		{
			listItem.Update();
			return listItem;
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(19527699u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPIRStorageBase.UpdateFieldValuesForItemReferenceItem - Exception while trying to commit changes for an entry in the list. {0}", ex);
			throw;
		}
	}

	public virtual T ReadItem(Guid itemId)
	{
		return ConvertToT(ReadItemInternal(itemId, throwIfNotExist: true));
	}

	private SPListItem ReadItemInternal(Guid itemId, bool throwIfNotExist)
	{
		SPListItemCollection sPListItemCollection = ReadItemsByID(itemId);
		if (sPListItemCollection.Count == 0)
		{
			if (throwIfNotExist)
			{
				throw new InvalidOperationException("An item with the specified itemId doesn't exist.");
			}
			return null;
		}
		return sPListItemCollection[0];
	}

	private SPListItem ReadItemInternal(string compositeKey, bool throwIfNotExist)
	{
		SPListItemCollection sPListItemCollection = ReadItemsByCompositeKey(compositeKey);
		if (sPListItemCollection.Count == 0)
		{
			if (throwIfNotExist)
			{
				throw new InvalidOperationException("An item with the specified composite key doesn't exit.");
			}
			return null;
		}
		return sPListItemCollection[0];
	}

	public T UpdateItem(T storageItem)
	{
		return UpdateItemInternal(storageItem, createIfNotExists: false);
	}

	public T Upsert(T storageItem)
	{
		return UpdateItemInternal(storageItem, createIfNotExists: true);
	}

	private T UpdateItemInternal(T storageItem, bool createIfNotExists)
	{
		Guid uinqueId = storageItem.GetUinqueId();
		Dictionary<string, object> asDictionary = storageItem.GetAsDictionary();
		string text = null;
		string[] fieldNamesForCompositeKey = GetFieldNamesForCompositeKey();
		if (fieldNamesForCompositeKey != null && fieldNamesForCompositeKey.Length != 0)
		{
			text = BuildCompositeKey(fieldNamesForCompositeKey, asDictionary, throwIfkSubKeysNotExist: false);
		}
		SPListItem sPListItem = null;
		if (uinqueId != Guid.Empty)
		{
			sPListItem = ReadItemInternal(uinqueId, throwIfNotExist: true);
			if (text != null && text != (string)sPListItem[CompositeKeyFieldName])
			{
				throw new InvalidOperationException("The sub keys of composite key can not be modified.");
			}
		}
		else
		{
			if (text == null)
			{
				throw new InvalidOperationException("There should be either Unique Id or Composite Key specified.");
			}
			sPListItem = ReadItemInternal(text, throwIfNotExist: false);
		}
		if (sPListItem == null)
		{
			if (createIfNotExists)
			{
				return CreateItem(storageItem);
			}
			throw new InvalidOperationException("itemId");
		}
		return ConvertToT(UpdateFieldValuesForItemReferenceItem(sPListItem, asDictionary));
	}

	public virtual void DeleteItem(Guid itemId)
	{
		SPListItem sPListItem = ReadItemInternal(itemId, throwIfNotExist: true);
		sPListItem.Delete();
	}

	public Collection<T> ReadItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
	{
		SPQuery spQuery = BuildBasicQuery(sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
		SPListItemCollection sPListItemCollection = null;
		sPListItemCollection = (SPKillSwitch.IsActivated(new Guid("{7B3F8F23-98A9-4A3E-91B9-B28461516088}"), "1/25/2018", "DoSPQueryWithPagingInfoKillSwitch") ? ItemReferenceUtil.DoSPQueryWithSkip(ItemReferenceBaseList, spQuery, skip, limit) : ItemReferenceUtil.DoSPQueryWithSkipNew(ItemReferenceBaseList, spQuery, skip, limit));
		return ConvertToCollection(sPListItemCollection);
	}

	public Collection<T> ReadItems(string pagingInfo, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
	{
		SPQuery spQuery = BuildBasicQuery(sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
		SPListItemCollection listItems = ItemReferenceUtil.DoSPQueryWithPagingInfo(ItemReferenceBaseList, spQuery, pagingInfo, limit);
		return ConvertToCollection(listItems);
	}

	protected abstract T ConvertToT(SPListItem item);

	private Collection<T> ConvertToCollection(SPListItemCollection listItems)
	{
		if (listItems == null)
		{
			return null;
		}
		Collection<T> collection = new Collection<T>();
		foreach (SPListItem listItem in listItems)
		{
			collection.Add(ConvertToT(listItem));
		}
		return collection;
	}

	protected abstract SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible);

	protected virtual string[] GetFieldNamesForCompositeKey()
	{
		return null;
	}

	protected static string BuildCompositeKey(string[] subKeyFieldNames, Dictionary<string, object> fieldValuesDict, bool throwIfkSubKeysNotExist)
	{
		if (subKeyFieldNames == null || subKeyFieldNames.Length == 0)
		{
			return null;
		}
		if (fieldValuesDict == null || fieldValuesDict.Count == 0)
		{
			throw new ArgumentNullException("fieldValuesDict");
		}
		foreach (string text in subKeyFieldNames)
		{
			if (!fieldValuesDict.ContainsKey(text) || string.IsNullOrEmpty(fieldValuesDict[text].ToString()))
			{
				if (throwIfkSubKeysNotExist)
				{
					throw new ArgumentException("The field can not be absent or empty", text);
				}
				return null;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in subKeyFieldNames)
		{
			stringBuilder.Append(fieldValuesDict[key]);
			stringBuilder.Append(":");
		}
		stringBuilder.Length -= ":".Length;
		return stringBuilder.ToString();
	}
}
