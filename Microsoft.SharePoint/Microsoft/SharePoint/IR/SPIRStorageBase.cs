using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE5 RID: 7141
	internal abstract class SPIRStorageBase<T> : IIRStorage<T> where T : IIRStorageEntity
	{
		// Token: 0x170056A2 RID: 22178
		// (get) Token: 0x06011B9E RID: 72606 RVA: 0x006DA806 File Offset: 0x006D8A06
		// (set) Token: 0x06011B9D RID: 72605 RVA: 0x006DA7FD File Offset: 0x006D89FD
		protected string KeyOfListId { get; set; }

		// Token: 0x170056A3 RID: 22179
		// (get) Token: 0x06011BA0 RID: 72608 RVA: 0x006DA817 File Offset: 0x006D8A17
		// (set) Token: 0x06011B9F RID: 72607 RVA: 0x006DA80E File Offset: 0x006D8A0E
		protected string UniqueIdFieldName { get; set; }

		// Token: 0x170056A4 RID: 22180
		// (get) Token: 0x06011BA2 RID: 72610 RVA: 0x006DA828 File Offset: 0x006D8A28
		// (set) Token: 0x06011BA1 RID: 72609 RVA: 0x006DA81F File Offset: 0x006D8A1F
		protected string CompositeKeyFieldName { get; set; }

		// Token: 0x170056A5 RID: 22181
		// (get) Token: 0x06011BA4 RID: 72612 RVA: 0x006DA839 File Offset: 0x006D8A39
		// (set) Token: 0x06011BA3 RID: 72611 RVA: 0x006DA830 File Offset: 0x006D8A30
		protected SPListTemplateType ListTemplateType { get; set; }

		// Token: 0x170056A6 RID: 22182
		// (get) Token: 0x06011BA6 RID: 72614 RVA: 0x006DA84A File Offset: 0x006D8A4A
		// (set) Token: 0x06011BA5 RID: 72613 RVA: 0x006DA841 File Offset: 0x006D8A41
		protected string ListName { get; set; }

		// Token: 0x170056A7 RID: 22183
		// (get) Token: 0x06011BA8 RID: 72616 RVA: 0x006DA85B File Offset: 0x006D8A5B
		// (set) Token: 0x06011BA7 RID: 72615 RVA: 0x006DA852 File Offset: 0x006D8A52
		protected string ListDescription { get; set; }

		// Token: 0x170056A8 RID: 22184
		// (get) Token: 0x06011BA9 RID: 72617 RVA: 0x006DA863 File Offset: 0x006D8A63
		// (set) Token: 0x06011BAA RID: 72618 RVA: 0x006DA86B File Offset: 0x006D8A6B
		private protected Version Version { protected get; private set; }

		// Token: 0x06011BAB RID: 72619 RVA: 0x006DA874 File Offset: 0x006D8A74
		protected virtual bool IsFieldAvailable(string fieldName)
		{
			return true;
		}

		// Token: 0x06011BAC RID: 72620 RVA: 0x006DA877 File Offset: 0x006D8A77
		protected SPIRStorageBase(string mysiteUrl)
		{
		}

		// Token: 0x06011BAD RID: 72621 RVA: 0x006DA880 File Offset: 0x006D8A80
		protected SPIRStorageBase(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.indicesDict = new Dictionary<Guid, bool>();
			this.Init();
			ItemReferenceUtil.ValidateODBWeb(web);
			ItemReferenceUtil.EnsureItemReferenceFeature(web);
			this.EnsureContainer(web);
			this.Version = ItemReferenceUtil.GetItemReferenceFeatureVersion(web, true);
		}

		// Token: 0x06011BAE RID: 72622 RVA: 0x006DA8D2 File Offset: 0x006D8AD2
		protected virtual void Init()
		{
		}

		// Token: 0x06011BAF RID: 72623 RVA: 0x006DA8D4 File Offset: 0x006D8AD4
		private SPList CreateListWithTemplate(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			Guid guid = web.Lists.Add(string.Format(CultureInfo.InvariantCulture, "({0}, {1})", new object[]
			{
				this.ListName,
				Guid.NewGuid().ToString("N")
			}), this.ListDescription, this.ListTemplateType);
			return web.Lists[guid];
		}

		// Token: 0x06011BB0 RID: 72624 RVA: 0x006DA948 File Offset: 0x006D8B48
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
			SPIRStorageBase<T>.RemoveKeyOfListIdFromPropertyBag(web, this.KeyOfListId);
			SPIRStorageBase<T>.AddKeyOfListIdToPropertyBag(web, list, this.KeyOfListId);
			this.SetListProperties(list);
			this.SetupListPermissions(list);
			if (indicesDict != null && indicesDict.Count != 0)
			{
				ItemReferenceUtil.AddIndicesToList(list, indicesDict);
			}
			list.Update();
			web.Update();
			return list;
		}

		// Token: 0x06011BB1 RID: 72625 RVA: 0x006DA9B8 File Offset: 0x006D8BB8
		private SPList EnsureListIndexes(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (list.ItemCount >= 4999)
			{
				HashSet<Guid> toBeIndexedFields = SPIRStorageBase<T>.GetToBeIndexedFields(list);
				SPIRStorageBase<T>.AddIndexes(list, toBeIndexedFields);
			}
			return list;
		}

		// Token: 0x06011BB2 RID: 72626 RVA: 0x006DA9F0 File Offset: 0x006D8BF0
		private static HashSet<Guid> GetToBeIndexedFields(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			HashSet<Guid> hashSet = new HashSet<Guid>
			{
				new Guid("{376D62A4-B637-417C-9E0A-827EB463CFE4}"),
				new Guid("{93116E8F-343E-4E64-9768-7F36AE402DCF}"),
				new Guid("{A174BC76-FF4B-4055-AB72-52BB0FB212F1}"),
				new Guid("{234E99F9-B176-4C0A-8B37-024523EBE120}")
			};
			foreach (object obj in list.FieldIndexes)
			{
				SPFieldIndex spfieldIndex = (SPFieldIndex)obj;
				if (spfieldIndex.FieldCount == 1 && hashSet.Contains(spfieldIndex.GetField(0)))
				{
					hashSet.Remove(spfieldIndex.GetField(0));
				}
			}
			return hashSet;
		}

		// Token: 0x06011BB3 RID: 72627 RVA: 0x006DAAC8 File Offset: 0x006D8CC8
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
			if (shouldBeIndexedFieldIds.Count != 0)
			{
				foreach (Guid guid in shouldBeIndexedFieldIds)
				{
					SPField spfield = list.Fields[guid];
					if (spfield == null)
					{
						string text = string.Format("The list, {0}, doesn't have the field with Id, {1}.", list.ID, guid);
						InvalidOperationException ex = new InvalidOperationException(text);
						ULS.SendTraceTag(34997382U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
						throw ex;
					}
					list.FieldIndexes.Add(spfield);
				}
				list.Update();
			}
		}

		// Token: 0x06011BB4 RID: 72628 RVA: 0x006DAB94 File Offset: 0x006D8D94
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
			web.AllProperties.Add(keyOfListID, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
			{
				list.ID.ToString(),
				',',
				list.Title
			}));
		}

		// Token: 0x06011BB5 RID: 72629 RVA: 0x006DAC18 File Offset: 0x006D8E18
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
			ULS.SendTraceTag(19527687U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.RemoveKeyOfListIdFromPropertyBag - the key of list Id, {0}, doesn't present in the web property bag", new object[] { keyOfListID });
		}

		// Token: 0x06011BB6 RID: 72630 RVA: 0x006DAC7E File Offset: 0x006D8E7E
		private void SetupListPermissions(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (!list.HasUniqueRoleAssignments)
			{
				list.BreakRoleInheritance(false, false);
			}
		}

		// Token: 0x06011BB7 RID: 72631 RVA: 0x006DACA0 File Offset: 0x006D8EA0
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

		// Token: 0x06011BB8 RID: 72632 RVA: 0x006DACEC File Offset: 0x006D8EEC
		internal SPList TryGetList(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			bool flag;
			SPList splist = this.TryGetListCore(web, out flag);
			ULS.SendTraceTag(19527688U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPIRStorageBase.TryGetList(): IncompatibleListWithSameNameExists: {0}", new object[] { flag });
			return splist;
		}

		// Token: 0x06011BB9 RID: 72633 RVA: 0x006DAD3C File Offset: 0x006D8F3C
		private SPList TryGetListCore(SPWeb web, out bool incompatibleListWithSameNameExists)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPList splist = null;
			SPList splist2 = null;
			incompatibleListWithSameNameExists = false;
			Guid itemReferenceBaseListId = SPIRStorageBase<T>.GetItemReferenceBaseListId(web, this.KeyOfListId);
			if (itemReferenceBaseListId != Guid.Empty)
			{
				try
				{
					splist = web.Lists.GetListById(itemReferenceBaseListId, true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19527689U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.TryGetListCore - Did not find the list. Exception: {0}", new object[] { ex });
					throw;
				}
			}
			if (splist != null)
			{
				if (splist.BaseTemplate == this.ListTemplateType)
				{
					splist2 = splist;
				}
				else
				{
					incompatibleListWithSameNameExists = true;
				}
			}
			return splist2;
		}

		// Token: 0x06011BBA RID: 72634 RVA: 0x006DADDC File Offset: 0x006D8FDC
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
			Guid guid = Guid.Empty;
			if (web.AllProperties.ContainsKey(keyOfListID))
			{
				string text = (string)web.AllProperties[keyOfListID];
				string[] array = text.Split(new char[] { ',' });
				if (array == null || array.Length <= 1)
				{
					ULS.SendTraceTag(19527691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.GetItemReferenceBaseListId - The value,[{0}], of the list ID Key, [{1}], is not valid at location: {2}", new object[] { array, keyOfListID, web.Url });
					throw new InvalidOperationException();
				}
				if (!Guid.TryParse(array[0], out guid))
				{
					guid = Guid.Empty;
					ULS.SendTraceTag(19527690U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.GetItemReferenceBaseListId - Failed to parse the list Id, {0}, at location {1}", new object[]
					{
						array[0],
						web.Url
					});
				}
			}
			else
			{
				ULS.SendTraceTag(19527692U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.GetItemReferenceBaseListId - Did not find the list Id Key,{0}, in the web property bag at location {1}", new object[] { keyOfListID, web.Url });
			}
			return guid;
		}

		// Token: 0x06011BBB RID: 72635 RVA: 0x006DAF00 File Offset: 0x006D9100
		private void EnsureContainer(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.ItemReferenceBaseList = this.TryGetList(web);
			ULS.SendTraceTag(19527693U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPIRStorageBase.EnsureContainer - Create list with Id Key[{0}] start.", new object[] { this.KeyOfListId });
			if (this.ItemReferenceBaseList != null)
			{
				return;
			}
			bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
			try
			{
				web.AllowUnsafeUpdates = true;
				this.ItemReferenceBaseList = this.CreateListWithTemplate(web);
				if (this.ItemReferenceBaseList == null)
				{
					InvalidOperationException ex = new InvalidOperationException("The list was not created for the web.");
					ULS.SendTraceTag(19527694U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.EnsureContainer - The list was not created for the web. Exception: {0}", new object[] { ex });
					throw ex;
				}
				this.ItemReferenceBaseList = this.LockDownAsHiddenList(web, this.ItemReferenceBaseList, this.indicesDict);
				if (!SPKillSwitch.IsActivated(new Guid("{2E3A847F-D305-4DC1-95C9-2DF1F7EC7298}"), "1/18/2018", "EnsureListIndexesKillSwitch"))
				{
					this.EnsureListIndexes(this.ItemReferenceBaseList);
				}
			}
			finally
			{
				web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			ULS.SendTraceTag(19527695U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPIRStorageBase.EnsureContainer -Created list with Id Key[{0}] success.");
		}

		// Token: 0x06011BBC RID: 72636 RVA: 0x006DB01C File Offset: 0x006D921C
		public virtual bool Exists(string compositeKey)
		{
			SPListItemCollection splistItemCollection = this.ReadItemsByCompositeKey(compositeKey);
			return splistItemCollection.Count != 0;
		}

		// Token: 0x06011BBD RID: 72637 RVA: 0x006DB040 File Offset: 0x006D9240
		private SPListItemCollection ReadItemsByID(Guid itemId)
		{
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Concat(new object[] { "<Where><Eq><FieldRef Name=\"", this.UniqueIdFieldName, "\"></FieldRef><Value Type=\"Guid\">", itemId, "</Value></Eq></Where>" });
			spquery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			spquery.DatesInUtc = true;
			return this.ItemReferenceBaseList.GetItems(spquery);
		}

		// Token: 0x06011BBE RID: 72638 RVA: 0x006DB0B0 File Offset: 0x006D92B0
		private SPListItemCollection ReadItemsByCompositeKey(string compositeKey)
		{
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Concat(new string[] { "<Where><Eq><FieldRef Name=\"", this.CompositeKeyFieldName, "\"></FieldRef><Value Type=\"Text\">", compositeKey, "</Value></Eq></Where>" });
			spquery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			spquery.DatesInUtc = true;
			return this.ItemReferenceBaseList.GetItems(spquery);
		}

		// Token: 0x06011BBF RID: 72639 RVA: 0x006DB11C File Offset: 0x006D931C
		public virtual T CreateItem(T storageItem)
		{
			SPListItem splistItem = null;
			try
			{
				ULS.SendTraceTag(19527696U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.CreateItem - Adding an entry");
				SPListItemCollection items = this.ItemReferenceBaseList.GetItems(SPQuery.TrivialQueryUtc);
				splistItem = items.Add();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(19527697U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPIRStorageBase.CreateItem - Exception while trying to add an entry in the list. {0}", new object[] { ex });
				throw;
			}
			Dictionary<string, object> asDictionary = storageItem.GetAsDictionary();
			if (asDictionary.ContainsKey(this.UniqueIdFieldName))
			{
				throw new InvalidOperationException("Unique Id should not be specified for item creation.");
			}
			asDictionary[this.UniqueIdFieldName] = Guid.NewGuid();
			string[] fieldNamesForCompositeKey = this.GetFieldNamesForCompositeKey();
			if (fieldNamesForCompositeKey != null && fieldNamesForCompositeKey.Length != 0)
			{
				string text = SPIRStorageBase<T>.BuildCompositeKey(fieldNamesForCompositeKey, asDictionary, true);
				asDictionary[this.CompositeKeyFieldName] = text;
			}
			this.UpdateFieldValuesForItemReferenceItem(splistItem, asDictionary);
			return this.ConvertToT(splistItem);
		}

		// Token: 0x06011BC0 RID: 72640 RVA: 0x006DB20C File Offset: 0x006D940C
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
			foreach (KeyValuePair<string, object> keyValuePair in fieldValuesDict)
			{
				SPField fieldByInternalName = listItem.Fields.GetFieldByInternalName(keyValuePair.Key, false);
				if (fieldByInternalName != null)
				{
					listItem[keyValuePair.Key] = keyValuePair.Value;
				}
				else
				{
					if (this.IsFieldAvailable(keyValuePair.Key))
					{
						ULS.SendTraceTag(22857164U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.UpdateFieldValuesForItemReferenceItem() - field [{0}] doesn't exist.", new object[] { keyValuePair.Key });
						throw new ArgumentNullException(keyValuePair.Key);
					}
					ULS.SendTraceTag(22857165U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRStorageBase.UpdateFieldValuesForItemReferenceItem() - field [{0}] is not available for the current storage version {1}.", new object[] { keyValuePair.Key, this.Version });
				}
			}
			try
			{
				listItem.Update();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(19527699U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPIRStorageBase.UpdateFieldValuesForItemReferenceItem - Exception while trying to commit changes for an entry in the list. {0}", new object[] { ex });
				throw;
			}
			return listItem;
		}

		// Token: 0x06011BC1 RID: 72641 RVA: 0x006DB35C File Offset: 0x006D955C
		public virtual T ReadItem(Guid itemId)
		{
			return this.ConvertToT(this.ReadItemInternal(itemId, true));
		}

		// Token: 0x06011BC2 RID: 72642 RVA: 0x006DB36C File Offset: 0x006D956C
		private SPListItem ReadItemInternal(Guid itemId, bool throwIfNotExist)
		{
			SPListItemCollection splistItemCollection = this.ReadItemsByID(itemId);
			if (splistItemCollection.Count != 0)
			{
				return splistItemCollection[0];
			}
			if (throwIfNotExist)
			{
				throw new InvalidOperationException("An item with the specified itemId doesn't exist.");
			}
			return null;
		}

		// Token: 0x06011BC3 RID: 72643 RVA: 0x006DB3A0 File Offset: 0x006D95A0
		private SPListItem ReadItemInternal(string compositeKey, bool throwIfNotExist)
		{
			SPListItemCollection splistItemCollection = this.ReadItemsByCompositeKey(compositeKey);
			if (splistItemCollection.Count != 0)
			{
				return splistItemCollection[0];
			}
			if (throwIfNotExist)
			{
				throw new InvalidOperationException("An item with the specified composite key doesn't exit.");
			}
			return null;
		}

		// Token: 0x06011BC4 RID: 72644 RVA: 0x006DB3D4 File Offset: 0x006D95D4
		public T UpdateItem(T storageItem)
		{
			return this.UpdateItemInternal(storageItem, false);
		}

		// Token: 0x06011BC5 RID: 72645 RVA: 0x006DB3DE File Offset: 0x006D95DE
		public T Upsert(T storageItem)
		{
			return this.UpdateItemInternal(storageItem, true);
		}

		// Token: 0x06011BC6 RID: 72646 RVA: 0x006DB3E8 File Offset: 0x006D95E8
		private T UpdateItemInternal(T storageItem, bool createIfNotExists)
		{
			Guid uinqueId = storageItem.GetUinqueId();
			Dictionary<string, object> asDictionary = storageItem.GetAsDictionary();
			string text = null;
			string[] fieldNamesForCompositeKey = this.GetFieldNamesForCompositeKey();
			if (fieldNamesForCompositeKey != null && fieldNamesForCompositeKey.Length != 0)
			{
				text = SPIRStorageBase<T>.BuildCompositeKey(fieldNamesForCompositeKey, asDictionary, false);
			}
			SPListItem splistItem;
			if (uinqueId != Guid.Empty)
			{
				splistItem = this.ReadItemInternal(uinqueId, true);
				if (text != null && text != (string)splistItem[this.CompositeKeyFieldName])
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
				splistItem = this.ReadItemInternal(text, false);
			}
			if (splistItem != null)
			{
				return this.ConvertToT(this.UpdateFieldValuesForItemReferenceItem(splistItem, asDictionary));
			}
			if (createIfNotExists)
			{
				return this.CreateItem(storageItem);
			}
			throw new InvalidOperationException("itemId");
		}

		// Token: 0x06011BC7 RID: 72647 RVA: 0x006DB4B0 File Offset: 0x006D96B0
		public virtual void DeleteItem(Guid itemId)
		{
			SPListItem splistItem = this.ReadItemInternal(itemId, true);
			splistItem.Delete();
		}

		// Token: 0x06011BC8 RID: 72648 RVA: 0x006DB4CC File Offset: 0x006D96CC
		public Collection<T> ReadItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
		{
			SPQuery spquery = this.BuildBasicQuery(sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
			SPListItemCollection splistItemCollection;
			if (!SPKillSwitch.IsActivated(new Guid("{7B3F8F23-98A9-4A3E-91B9-B28461516088}"), "1/25/2018", "DoSPQueryWithPagingInfoKillSwitch"))
			{
				splistItemCollection = ItemReferenceUtil.DoSPQueryWithSkipNew(this.ItemReferenceBaseList, spquery, skip, limit);
			}
			else
			{
				splistItemCollection = ItemReferenceUtil.DoSPQueryWithSkip(this.ItemReferenceBaseList, spquery, skip, limit);
			}
			return this.ConvertToCollection(splistItemCollection);
		}

		// Token: 0x06011BC9 RID: 72649 RVA: 0x006DB530 File Offset: 0x006D9730
		public Collection<T> ReadItems(string pagingInfo, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
		{
			SPQuery spquery = this.BuildBasicQuery(sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
			SPListItemCollection splistItemCollection = ItemReferenceUtil.DoSPQueryWithPagingInfo(this.ItemReferenceBaseList, spquery, pagingInfo, limit);
			return this.ConvertToCollection(splistItemCollection);
		}

		// Token: 0x06011BCA RID: 72650
		protected abstract T ConvertToT(SPListItem item);

		// Token: 0x06011BCB RID: 72651 RVA: 0x006DB564 File Offset: 0x006D9764
		private Collection<T> ConvertToCollection(SPListItemCollection listItems)
		{
			if (listItems == null)
			{
				return null;
			}
			Collection<T> collection = new Collection<T>();
			foreach (object obj in listItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				collection.Add(this.ConvertToT(splistItem));
			}
			return collection;
		}

		// Token: 0x06011BCC RID: 72652
		protected abstract SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible);

		// Token: 0x06011BCD RID: 72653 RVA: 0x006DB5CC File Offset: 0x006D97CC
		protected virtual string[] GetFieldNamesForCompositeKey()
		{
			return null;
		}

		// Token: 0x06011BCE RID: 72654 RVA: 0x006DB5D0 File Offset: 0x006D97D0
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
			int i = 0;
			while (i < subKeyFieldNames.Length)
			{
				string text = subKeyFieldNames[i];
				if (!fieldValuesDict.ContainsKey(text) || string.IsNullOrEmpty(fieldValuesDict[text].ToString()))
				{
					if (throwIfkSubKeysNotExist)
					{
						throw new ArgumentException("The field can not be absent or empty", text);
					}
					return null;
				}
				else
				{
					i++;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text2 in subKeyFieldNames)
			{
				stringBuilder.Append(fieldValuesDict[text2]);
				stringBuilder.Append(":");
			}
			stringBuilder.Length -= ":".Length;
			return stringBuilder.ToString();
		}

		// Token: 0x0400B9F7 RID: 47607
		protected const string IdSeperator = ":";

		// Token: 0x0400B9F8 RID: 47608
		private const char IdTitleSeperator = ',';

		// Token: 0x0400B9F9 RID: 47609
		protected readonly Dictionary<Guid, bool> indicesDict;

		// Token: 0x0400B9FA RID: 47610
		protected SPList ItemReferenceBaseList;
	}
}
