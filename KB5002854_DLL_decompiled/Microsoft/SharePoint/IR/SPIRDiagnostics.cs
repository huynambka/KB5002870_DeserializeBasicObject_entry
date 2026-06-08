using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR;

internal class SPIRDiagnostics
{
	public delegate string ProcessIRStorageDelegate(SPWeb web);

	private bool isVerbose;

	private bool isGetODBInformationDone;

	[JsonProperty]
	internal Guid CorrelationId { get; set; }

	[JsonProperty]
	internal string MySiteUrl { get; set; }

	[JsonProperty]
	internal string OdbSiteOwner { get; set; }

	[JsonProperty]
	internal string WebTemplate { get; set; }

	[JsonProperty]
	internal bool IsItemReferenceFeatureEnabled { get; set; }

	[JsonProperty]
	private Dictionary<string, string> StorageWebProperties { get; set; }

	[JsonProperty]
	internal ItemReferenceListState[] CollectionListState { get; set; }

	[JsonProperty]
	internal ItemReferenceListState[] ReferenceListState { get; set; }

	[JsonProperty]
	internal ItemReferenceListState[] ReferenceCollectionListState { get; set; }

	private Dictionary<string, ItemReferenceListState[]> ListStateDict { get; set; }

	[JsonProperty]
	private Dictionary<string, bool> FlightingStatus { get; set; }

	private Collection<IRReference> References { get; set; }

	[JsonProperty]
	private List<Dictionary<string, object>> ItemReferences => FilterFields(References);

	private Collection<IRReference> HiddenReferences { get; set; }

	[JsonProperty]
	private List<Dictionary<string, object>> HiddenReferenceDict => FilterFields(HiddenReferences);

	[JsonProperty]
	private List<SharedWithMeItem> OldSWMRemovedItems { get; set; }

	internal SPIRDiagnostics()
	{
	}

	internal SPIRDiagnostics(string mySiteUrl)
	{
		MySiteUrl = mySiteUrl;
	}

	private void RetrieveStorageState(SPWeb web)
	{
		LogEnteringMethod();
		GetODBInformation(web);
		IsItemReferenceFeatureEnabled = web.Features.GetFeature(ItemReferenceUtil.ItemReferenceFeatureId) != null;
		ListStateDict = new Dictionary<string, ItemReferenceListState[]>();
		StorageWebProperties = new Dictionary<string, string>();
		CollectionListState = RetrieveListState(web, SPIRCollection.ListIdKey, SPListTemplateType.ItemReferenceCollection);
		ReferenceListState = RetrieveListState(web, SPIRReference.ListIdKey, SPListTemplateType.ItemReferenceReference);
		ReferenceCollectionListState = RetrieveListState(web, SPIRReferenceCollection.ListIdKey, SPListTemplateType.ItemReferenceReferenceCollection);
		ListStateDict[SPIRCollection.ListIdKey] = CollectionListState;
		ListStateDict[SPIRReference.ListIdKey] = ReferenceListState;
		ListStateDict[SPIRReferenceCollection.ListIdKey] = ReferenceCollectionListState;
		FlightingStatus = RetrieveFlightingStatus();
		References = RetrieveAllIrReference(isHidden: false, allowExternal: false, allowInaccessible: false);
		HiddenReferences = RetrieveAllIrReference(isHidden: true, allowExternal: false, allowInaccessible: false);
		OldSWMRemovedItems = GetOldSWMRemovedItemsAsJson(web);
	}

	private void GetODBInformation(SPWeb web)
	{
		LogEnteringMethod();
		if (!isGetODBInformationDone)
		{
			CorrelationId = ULS.CorrelationGet();
			OdbSiteOwner = web.Site.Owner.ToString();
			WebTemplate = web.WebTemplate;
			ItemReferenceUtil.ValidateODBWeb(web);
			isGetODBInformationDone = true;
		}
	}

	private ItemReferenceListState[] RetrieveListState(SPWeb web, string keyOfListId, SPListTemplateType templateType)
	{
		LogEnteringMethod();
		if (web.AllProperties.ContainsKey(keyOfListId))
		{
			string value = (string)web.AllProperties[keyOfListId];
			StorageWebProperties.Add(keyOfListId, value);
		}
		Guid itemReferenceBaseListId = SPIRStorageBase<IIRStorageEntity>.GetItemReferenceBaseListId(web, keyOfListId);
		List<ItemReferenceListState> list = new List<ItemReferenceListState>();
		foreach (SPList list2 in web.Lists)
		{
			if (list2.BaseTemplate == templateType)
			{
				ItemReferenceListState itemReferenceListState = new ItemReferenceListState();
				itemReferenceListState.Id = list2.ID;
				itemReferenceListState.Created = list2.Created;
				itemReferenceListState.IsOrphan = list2.ID != itemReferenceBaseListId;
				list.Add(itemReferenceListState);
			}
		}
		return list.ToArray();
	}

	private Dictionary<string, bool> RetrieveFlightingStatus()
	{
		LogEnteringMethod();
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		if (SPContext.Current != null)
		{
			ExpFeatureId[] array = new ExpFeatureId[5]
			{
				ExpFeatureId.ItemReferenceStorage,
				ExpFeatureId.SendTrackedItemMessages,
				ExpFeatureId.SWMReadFromItemReference,
				ExpFeatureId.EnableHidingTrackedItems,
				ExpFeatureId.OnlyRetrieveItemReference
			};
			ExpFeatureId[] array2 = array;
			foreach (ExpFeatureId expFeatureId in array2)
			{
				dictionary.Add(expFeatureId.ToString(), VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId));
			}
		}
		return dictionary;
	}

	private string ProcessIRStorage(ProcessIRStorageDelegate processIRStorageDelegate)
	{
		LogEnteringMethod();
		string result = string.Empty;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			if (MySiteUrl == string.Empty)
			{
				MySiteUrl = ItemReferenceUtil.GetMySiteUrl();
			}
			using SPSite sPSite = new SPSite(MySiteUrl);
			using SPWeb sPWeb = sPSite.OpenWeb();
			bool allowUnsafeUpdates = sPWeb.AllowUnsafeUpdates;
			sPWeb.AllowUnsafeUpdates = true;
			RetrieveStorageState(sPWeb);
			result = processIRStorageDelegate(sPWeb);
			sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		});
		return result;
	}

	internal string ItemReferenceStorageTroubleShooting(string action, bool isVerbose = true)
	{
		ULS.SendTraceTag(22156929u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.ItemReferenceStorageTroubleShooting - the action is {0} with isVerbose set to {1}", action, isVerbose);
		this.isVerbose = isVerbose;
		string result = string.Empty;
		if (action == null || action.Length == 0)
		{
			return result;
		}
		if (action.Equals("GetItemReferenceStorageInformation", StringComparison.InvariantCultureIgnoreCase))
		{
			result = GetItemReferenceStorageInformation();
		}
		if (action.Equals("RemoveItemReferenceStorageMapping", StringComparison.InvariantCultureIgnoreCase))
		{
			result = RemoveItemReferenceStorageMapping();
		}
		if (action.Equals("RemoveItemReferenceStorageOrphan", StringComparison.InvariantCultureIgnoreCase))
		{
			result = RemoveItemReferenceStorageOrphan();
		}
		if (action.Equals("UnhideAllReferences", StringComparison.InvariantCultureIgnoreCase))
		{
			result = UnhideAllReferences();
		}
		return result;
	}

	internal string GetItemRefereneStorageInformationAsJson(SPWeb web)
	{
		LogEnteringMethod();
		string result = string.Empty;
		try
		{
			result = JsonConvert.SerializeObject((object)this, (Formatting)1);
		}
		catch
		{
		}
		return result;
	}

	internal List<SharedWithMeItem> GetOldSWMRemovedItemsAsJson(SPWeb web)
	{
		LogEnteringMethod();
		string text = web.Properties["SharedWithRemovedItems"];
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		List<SharedWithMeItem> result = null;
		if (!string.IsNullOrEmpty(text))
		{
			result = javaScriptSerializer.Deserialize<List<SharedWithMeItem>>(text);
		}
		return result;
	}

	internal string GetItemReferenceStorageInformation()
	{
		LogEnteringMethod();
		return ProcessIRStorage(GetItemRefereneStorageInformationAsJson);
	}

	internal string RemoveItemReferenceStorageMapping()
	{
		LogEnteringMethod();
		return ProcessIRStorage(RemoveItemReferenceStorageMapping);
	}

	internal string RemoveItemReferenceStorageMapping(SPWeb web)
	{
		LogEnteringMethod();
		RemoveMapping(web, SPIRCollection.ListIdKey, deleteList: false);
		RemoveMapping(web, SPIRReference.ListIdKey, deleteList: false);
		RemoveMapping(web, SPIRReferenceCollection.ListIdKey, deleteList: false);
		web.Update();
		RetrieveStorageState(web);
		return GetItemRefereneStorageInformationAsJson(web);
	}

	private void RemoveMapping(SPWeb web, string keyOfListId, bool deleteList)
	{
		LogEnteringMethod();
		SPIRStorageBase<IIRStorageEntity>.RemoveKeyOfListIdFromPropertyBag(web, keyOfListId);
		if (deleteList)
		{
			DeleteOrphanListForOneType(web, ListStateDict[keyOfListId]);
		}
	}

	internal string RemoveItemReferenceStorageOrphan()
	{
		LogEnteringMethod();
		return ProcessIRStorage(RemoveItemReferenceStorageOrphanLists);
	}

	internal string RemoveItemReferenceStorageOrphanLists(SPWeb web)
	{
		LogEnteringMethod();
		foreach (ItemReferenceListState[] value in ListStateDict.Values)
		{
			if (value != null && value.Length != 0)
			{
				DeleteOrphanListForOneType(web, value);
			}
		}
		RetrieveStorageState(web);
		return GetItemRefereneStorageInformationAsJson(web);
	}

	internal string UnhideAllReferences()
	{
		LogEnteringMethod();
		return ProcessIRStorage(UnhideAllReferences);
	}

	internal string UnhideAllReferences(SPWeb web)
	{
		LogEnteringMethod();
		int num = 0;
		foreach (IRReference hiddenReference in HiddenReferences)
		{
			IRReference iRReference = new IRReference();
			iRReference.OwnerTenantId = hiddenReference.OwnerTenantId;
			iRReference.RemoteItemSiteId = hiddenReference.RemoteItemSiteId;
			iRReference.RemoteItemWebId = hiddenReference.RemoteItemWebId;
			iRReference.RemoteItemListId = hiddenReference.RemoteItemListId;
			iRReference.RemoteItemItemId = hiddenReference.RemoteItemItemId;
			iRReference.SWMHidden = false;
			IRReference iRReference2 = iRReference;
			IRStorageManager sPIRStorageManager = IRStorageManager.GetSPIRStorageManager(web);
			sPIRStorageManager.ReferenceUpdate(iRReference2);
			num++;
		}
		ULS.SendTraceTag(22156930u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.UnhideAllReferences - number of unhide references is {0}", num);
		RetrieveStorageState(web);
		return GetItemRefereneStorageInformationAsJson(web);
	}

	private void DeleteOrphanListForOneType(SPWeb web, ItemReferenceListState[] listStateArray)
	{
		LogEnteringMethod();
		int num = 0;
		if (listStateArray != null && listStateArray.Length != 0)
		{
			foreach (ItemReferenceListState itemReferenceListState in listStateArray)
			{
				if (itemReferenceListState.IsOrphan)
				{
					SPList byId = web.Lists.GetById(itemReferenceListState.Id);
					byId.AllowDeletion = true;
					byId.Update();
					web.Lists.Delete(itemReferenceListState.Id);
					web.Update();
					num++;
				}
			}
		}
		ULS.SendTraceTag(22156931u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.DeleteOrphanListForOneType - number of orphan lists deleted is {0}", num);
	}

	private Collection<IRReference> RetrieveAllIrReference(bool isHidden, bool allowExternal, bool allowInaccessible)
	{
		LogEnteringMethod();
		IRStorageManager sPIRStorageManager = IRStorageManager.GetSPIRStorageManager();
		Collection<IRReference> collection = sPIRStorageManager.ReferenceReadAllItems(0, 500, "LastModifiedTime", isAscendingSort: false, isHidden, allowExternal, allowExternal);
		ULS.SendTraceTag(22156932u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.RetrieveAllIrReference - isHidden = {0}, reference count is {1}", isHidden, collection?.Count ?? 0);
		return collection;
	}

	private List<Dictionary<string, object>> FilterFields(Collection<IRReference> references)
	{
		LogEnteringMethod();
		if (references == null)
		{
			return new List<Dictionary<string, object>>();
		}
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (IRReference reference in references)
		{
			list.Add(reference.GetAsDictionary(onlyChangedFields: false));
		}
		if (!isVerbose)
		{
			List<string> list2 = new List<string>();
			list2.Add("RemoteItemSiteId");
			list2.Add("RemoteItemWebId");
			list2.Add("RemoteItemListId");
			list2.Add("RemoteItemItemUniqueId");
			list2.Add("RemoteItemModifiedDateTime");
			List<string> second = list2;
			foreach (Dictionary<string, object> item in list)
			{
				if (item == null || item.Count == 0)
				{
					continue;
				}
				List<string> list3 = item.Keys.Except(second).ToList();
				foreach (string item2 in list3)
				{
					item.Remove(item2);
				}
			}
		}
		ULS.SendTraceTag(22156933u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.FilterFields - Item count of the list is {0}", list.Count);
		return list;
	}

	private static void LogEnteringMethod()
	{
		ULS.SendTraceTag(22156934u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.{0} - entering ...", new StackTrace().GetFrame(1).GetMethod().Name);
	}
}
