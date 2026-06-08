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

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BEA RID: 7146
	internal class SPIRDiagnostics
	{
		// Token: 0x170056A9 RID: 22185
		// (get) Token: 0x06011BED RID: 72685 RVA: 0x006DE645 File Offset: 0x006DC845
		// (set) Token: 0x06011BEE RID: 72686 RVA: 0x006DE64D File Offset: 0x006DC84D
		[JsonProperty]
		internal Guid CorrelationId { get; set; }

		// Token: 0x170056AA RID: 22186
		// (get) Token: 0x06011BEF RID: 72687 RVA: 0x006DE656 File Offset: 0x006DC856
		// (set) Token: 0x06011BF0 RID: 72688 RVA: 0x006DE65E File Offset: 0x006DC85E
		[JsonProperty]
		internal string MySiteUrl { get; set; }

		// Token: 0x170056AB RID: 22187
		// (get) Token: 0x06011BF1 RID: 72689 RVA: 0x006DE667 File Offset: 0x006DC867
		// (set) Token: 0x06011BF2 RID: 72690 RVA: 0x006DE66F File Offset: 0x006DC86F
		[JsonProperty]
		internal string OdbSiteOwner { get; set; }

		// Token: 0x170056AC RID: 22188
		// (get) Token: 0x06011BF3 RID: 72691 RVA: 0x006DE678 File Offset: 0x006DC878
		// (set) Token: 0x06011BF4 RID: 72692 RVA: 0x006DE680 File Offset: 0x006DC880
		[JsonProperty]
		internal string WebTemplate { get; set; }

		// Token: 0x170056AD RID: 22189
		// (get) Token: 0x06011BF5 RID: 72693 RVA: 0x006DE689 File Offset: 0x006DC889
		// (set) Token: 0x06011BF6 RID: 72694 RVA: 0x006DE691 File Offset: 0x006DC891
		[JsonProperty]
		internal bool IsItemReferenceFeatureEnabled { get; set; }

		// Token: 0x170056AE RID: 22190
		// (get) Token: 0x06011BF7 RID: 72695 RVA: 0x006DE69A File Offset: 0x006DC89A
		// (set) Token: 0x06011BF8 RID: 72696 RVA: 0x006DE6A2 File Offset: 0x006DC8A2
		[JsonProperty]
		private Dictionary<string, string> StorageWebProperties { get; set; }

		// Token: 0x170056AF RID: 22191
		// (get) Token: 0x06011BF9 RID: 72697 RVA: 0x006DE6AB File Offset: 0x006DC8AB
		// (set) Token: 0x06011BFA RID: 72698 RVA: 0x006DE6B3 File Offset: 0x006DC8B3
		[JsonProperty]
		internal ItemReferenceListState[] CollectionListState { get; set; }

		// Token: 0x170056B0 RID: 22192
		// (get) Token: 0x06011BFB RID: 72699 RVA: 0x006DE6BC File Offset: 0x006DC8BC
		// (set) Token: 0x06011BFC RID: 72700 RVA: 0x006DE6C4 File Offset: 0x006DC8C4
		[JsonProperty]
		internal ItemReferenceListState[] ReferenceListState { get; set; }

		// Token: 0x170056B1 RID: 22193
		// (get) Token: 0x06011BFD RID: 72701 RVA: 0x006DE6CD File Offset: 0x006DC8CD
		// (set) Token: 0x06011BFE RID: 72702 RVA: 0x006DE6D5 File Offset: 0x006DC8D5
		[JsonProperty]
		internal ItemReferenceListState[] ReferenceCollectionListState { get; set; }

		// Token: 0x170056B2 RID: 22194
		// (get) Token: 0x06011BFF RID: 72703 RVA: 0x006DE6DE File Offset: 0x006DC8DE
		// (set) Token: 0x06011C00 RID: 72704 RVA: 0x006DE6E6 File Offset: 0x006DC8E6
		private Dictionary<string, ItemReferenceListState[]> ListStateDict { get; set; }

		// Token: 0x170056B3 RID: 22195
		// (get) Token: 0x06011C01 RID: 72705 RVA: 0x006DE6EF File Offset: 0x006DC8EF
		// (set) Token: 0x06011C02 RID: 72706 RVA: 0x006DE6F7 File Offset: 0x006DC8F7
		[JsonProperty]
		private Dictionary<string, bool> FlightingStatus { get; set; }

		// Token: 0x170056B4 RID: 22196
		// (get) Token: 0x06011C03 RID: 72707 RVA: 0x006DE700 File Offset: 0x006DC900
		// (set) Token: 0x06011C04 RID: 72708 RVA: 0x006DE708 File Offset: 0x006DC908
		private Collection<IRReference> References { get; set; }

		// Token: 0x170056B5 RID: 22197
		// (get) Token: 0x06011C05 RID: 72709 RVA: 0x006DE711 File Offset: 0x006DC911
		[JsonProperty]
		private List<Dictionary<string, object>> ItemReferences
		{
			get
			{
				return this.FilterFields(this.References);
			}
		}

		// Token: 0x170056B6 RID: 22198
		// (get) Token: 0x06011C06 RID: 72710 RVA: 0x006DE71F File Offset: 0x006DC91F
		// (set) Token: 0x06011C07 RID: 72711 RVA: 0x006DE727 File Offset: 0x006DC927
		private Collection<IRReference> HiddenReferences { get; set; }

		// Token: 0x170056B7 RID: 22199
		// (get) Token: 0x06011C08 RID: 72712 RVA: 0x006DE730 File Offset: 0x006DC930
		[JsonProperty]
		private List<Dictionary<string, object>> HiddenReferenceDict
		{
			get
			{
				return this.FilterFields(this.HiddenReferences);
			}
		}

		// Token: 0x170056B8 RID: 22200
		// (get) Token: 0x06011C09 RID: 72713 RVA: 0x006DE73E File Offset: 0x006DC93E
		// (set) Token: 0x06011C0A RID: 72714 RVA: 0x006DE746 File Offset: 0x006DC946
		[JsonProperty]
		private List<SharedWithMeItem> OldSWMRemovedItems { get; set; }

		// Token: 0x06011C0B RID: 72715 RVA: 0x006DE74F File Offset: 0x006DC94F
		internal SPIRDiagnostics()
		{
		}

		// Token: 0x06011C0C RID: 72716 RVA: 0x006DE757 File Offset: 0x006DC957
		internal SPIRDiagnostics(string mySiteUrl)
		{
			this.MySiteUrl = mySiteUrl;
		}

		// Token: 0x06011C0D RID: 72717 RVA: 0x006DE768 File Offset: 0x006DC968
		private void RetrieveStorageState(SPWeb web)
		{
			SPIRDiagnostics.LogEnteringMethod();
			this.GetODBInformation(web);
			this.IsItemReferenceFeatureEnabled = web.Features.GetFeature(ItemReferenceUtil.ItemReferenceFeatureId) != null;
			this.ListStateDict = new Dictionary<string, ItemReferenceListState[]>();
			this.StorageWebProperties = new Dictionary<string, string>();
			this.CollectionListState = this.RetrieveListState(web, SPIRCollection.ListIdKey, SPListTemplateType.ItemReferenceCollection);
			this.ReferenceListState = this.RetrieveListState(web, SPIRReference.ListIdKey, SPListTemplateType.ItemReferenceReference);
			this.ReferenceCollectionListState = this.RetrieveListState(web, SPIRReferenceCollection.ListIdKey, SPListTemplateType.ItemReferenceReferenceCollection);
			this.ListStateDict[SPIRCollection.ListIdKey] = this.CollectionListState;
			this.ListStateDict[SPIRReference.ListIdKey] = this.ReferenceListState;
			this.ListStateDict[SPIRReferenceCollection.ListIdKey] = this.ReferenceCollectionListState;
			this.FlightingStatus = this.RetrieveFlightingStatus();
			this.References = this.RetrieveAllIrReference(false, false, false);
			this.HiddenReferences = this.RetrieveAllIrReference(true, false, false);
			this.OldSWMRemovedItems = this.GetOldSWMRemovedItemsAsJson(web);
		}

		// Token: 0x06011C0E RID: 72718 RVA: 0x006DE874 File Offset: 0x006DCA74
		private void GetODBInformation(SPWeb web)
		{
			SPIRDiagnostics.LogEnteringMethod();
			if (this.isGetODBInformationDone)
			{
				return;
			}
			this.CorrelationId = ULS.CorrelationGet();
			this.OdbSiteOwner = web.Site.Owner.ToString();
			this.WebTemplate = web.WebTemplate;
			ItemReferenceUtil.ValidateODBWeb(web);
			this.isGetODBInformationDone = true;
		}

		// Token: 0x06011C0F RID: 72719 RVA: 0x006DE8CC File Offset: 0x006DCACC
		private ItemReferenceListState[] RetrieveListState(SPWeb web, string keyOfListId, SPListTemplateType templateType)
		{
			SPIRDiagnostics.LogEnteringMethod();
			if (web.AllProperties.ContainsKey(keyOfListId))
			{
				string text = (string)web.AllProperties[keyOfListId];
				this.StorageWebProperties.Add(keyOfListId, text);
			}
			Guid itemReferenceBaseListId = SPIRStorageBase<IIRStorageEntity>.GetItemReferenceBaseListId(web, keyOfListId);
			List<ItemReferenceListState> list = new List<ItemReferenceListState>();
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate == templateType)
				{
					list.Add(new ItemReferenceListState
					{
						Id = splist.ID,
						Created = splist.Created,
						IsOrphan = (splist.ID != itemReferenceBaseListId)
					});
				}
			}
			return list.ToArray();
		}

		// Token: 0x06011C10 RID: 72720 RVA: 0x006DE9B0 File Offset: 0x006DCBB0
		private Dictionary<string, bool> RetrieveFlightingStatus()
		{
			SPIRDiagnostics.LogEnteringMethod();
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			if (SPContext.Current != null)
			{
				ExpFeatureId[] array = new ExpFeatureId[]
				{
					ExpFeatureId.ItemReferenceStorage,
					ExpFeatureId.SendTrackedItemMessages,
					ExpFeatureId.SWMReadFromItemReference,
					ExpFeatureId.EnableHidingTrackedItems,
					ExpFeatureId.OnlyRetrieveItemReference
				};
				foreach (ExpFeatureId expFeatureId in array)
				{
					dictionary.Add(expFeatureId.ToString(), VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId));
				}
			}
			return dictionary;
		}

		// Token: 0x06011C11 RID: 72721 RVA: 0x006DEAF8 File Offset: 0x006DCCF8
		private string ProcessIRStorage(SPIRDiagnostics.ProcessIRStorageDelegate processIRStorageDelegate)
		{
			SPIRDiagnostics.LogEnteringMethod();
			string result = string.Empty;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				if (this.MySiteUrl == string.Empty)
				{
					this.MySiteUrl = ItemReferenceUtil.GetMySiteUrl();
				}
				using (SPSite spsite = new SPSite(this.MySiteUrl))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						bool allowUnsafeUpdates = spweb.AllowUnsafeUpdates;
						spweb.AllowUnsafeUpdates = true;
						this.RetrieveStorageState(spweb);
						result = processIRStorageDelegate(spweb);
						spweb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			});
			return result;
		}

		// Token: 0x06011C12 RID: 72722 RVA: 0x006DEB40 File Offset: 0x006DCD40
		internal string ItemReferenceStorageTroubleShooting(string action, bool isVerbose = true)
		{
			ULS.SendTraceTag(22156929U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.ItemReferenceStorageTroubleShooting - the action is {0} with isVerbose set to {1}", new object[] { action, isVerbose });
			this.isVerbose = isVerbose;
			string text = string.Empty;
			if (action == null || action.Length == 0)
			{
				return text;
			}
			if (action.Equals("GetItemReferenceStorageInformation", StringComparison.InvariantCultureIgnoreCase))
			{
				text = this.GetItemReferenceStorageInformation();
			}
			if (action.Equals("RemoveItemReferenceStorageMapping", StringComparison.InvariantCultureIgnoreCase))
			{
				text = this.RemoveItemReferenceStorageMapping();
			}
			if (action.Equals("RemoveItemReferenceStorageOrphan", StringComparison.InvariantCultureIgnoreCase))
			{
				text = this.RemoveItemReferenceStorageOrphan();
			}
			if (action.Equals("UnhideAllReferences", StringComparison.InvariantCultureIgnoreCase))
			{
				text = this.UnhideAllReferences();
			}
			return text;
		}

		// Token: 0x06011C13 RID: 72723 RVA: 0x006DEBE8 File Offset: 0x006DCDE8
		internal string GetItemRefereneStorageInformationAsJson(SPWeb web)
		{
			SPIRDiagnostics.LogEnteringMethod();
			string text = string.Empty;
			try
			{
				text = JsonConvert.SerializeObject(this, Formatting.Indented);
			}
			catch
			{
			}
			return text;
		}

		// Token: 0x06011C14 RID: 72724 RVA: 0x006DEC20 File Offset: 0x006DCE20
		internal List<SharedWithMeItem> GetOldSWMRemovedItemsAsJson(SPWeb web)
		{
			SPIRDiagnostics.LogEnteringMethod();
			string text = web.Properties["SharedWithRemovedItems"];
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			List<SharedWithMeItem> list = null;
			if (!string.IsNullOrEmpty(text))
			{
				list = javaScriptSerializer.Deserialize<List<SharedWithMeItem>>(text);
			}
			return list;
		}

		// Token: 0x06011C15 RID: 72725 RVA: 0x006DEC5C File Offset: 0x006DCE5C
		internal string GetItemReferenceStorageInformation()
		{
			SPIRDiagnostics.LogEnteringMethod();
			return this.ProcessIRStorage(new SPIRDiagnostics.ProcessIRStorageDelegate(this.GetItemRefereneStorageInformationAsJson));
		}

		// Token: 0x06011C16 RID: 72726 RVA: 0x006DEC75 File Offset: 0x006DCE75
		internal string RemoveItemReferenceStorageMapping()
		{
			SPIRDiagnostics.LogEnteringMethod();
			return this.ProcessIRStorage(new SPIRDiagnostics.ProcessIRStorageDelegate(this.RemoveItemReferenceStorageMapping));
		}

		// Token: 0x06011C17 RID: 72727 RVA: 0x006DEC90 File Offset: 0x006DCE90
		internal string RemoveItemReferenceStorageMapping(SPWeb web)
		{
			SPIRDiagnostics.LogEnteringMethod();
			this.RemoveMapping(web, SPIRCollection.ListIdKey, false);
			this.RemoveMapping(web, SPIRReference.ListIdKey, false);
			this.RemoveMapping(web, SPIRReferenceCollection.ListIdKey, false);
			web.Update();
			this.RetrieveStorageState(web);
			return this.GetItemRefereneStorageInformationAsJson(web);
		}

		// Token: 0x06011C18 RID: 72728 RVA: 0x006DECDD File Offset: 0x006DCEDD
		private void RemoveMapping(SPWeb web, string keyOfListId, bool deleteList)
		{
			SPIRDiagnostics.LogEnteringMethod();
			SPIRStorageBase<IIRStorageEntity>.RemoveKeyOfListIdFromPropertyBag(web, keyOfListId);
			if (deleteList)
			{
				this.DeleteOrphanListForOneType(web, this.ListStateDict[keyOfListId]);
			}
		}

		// Token: 0x06011C19 RID: 72729 RVA: 0x006DED01 File Offset: 0x006DCF01
		internal string RemoveItemReferenceStorageOrphan()
		{
			SPIRDiagnostics.LogEnteringMethod();
			return this.ProcessIRStorage(new SPIRDiagnostics.ProcessIRStorageDelegate(this.RemoveItemReferenceStorageOrphanLists));
		}

		// Token: 0x06011C1A RID: 72730 RVA: 0x006DED1C File Offset: 0x006DCF1C
		internal string RemoveItemReferenceStorageOrphanLists(SPWeb web)
		{
			SPIRDiagnostics.LogEnteringMethod();
			foreach (ItemReferenceListState[] array in this.ListStateDict.Values)
			{
				if (array != null && array.Length != 0)
				{
					this.DeleteOrphanListForOneType(web, array);
				}
			}
			this.RetrieveStorageState(web);
			return this.GetItemRefereneStorageInformationAsJson(web);
		}

		// Token: 0x06011C1B RID: 72731 RVA: 0x006DED90 File Offset: 0x006DCF90
		internal string UnhideAllReferences()
		{
			SPIRDiagnostics.LogEnteringMethod();
			return this.ProcessIRStorage(new SPIRDiagnostics.ProcessIRStorageDelegate(this.UnhideAllReferences));
		}

		// Token: 0x06011C1C RID: 72732 RVA: 0x006DEDAC File Offset: 0x006DCFAC
		internal string UnhideAllReferences(SPWeb web)
		{
			SPIRDiagnostics.LogEnteringMethod();
			int num = 0;
			foreach (IRReference irreference in this.HiddenReferences)
			{
				IRReference irreference2 = new IRReference
				{
					OwnerTenantId = irreference.OwnerTenantId,
					RemoteItemSiteId = irreference.RemoteItemSiteId,
					RemoteItemWebId = irreference.RemoteItemWebId,
					RemoteItemListId = irreference.RemoteItemListId,
					RemoteItemItemId = irreference.RemoteItemItemId,
					SWMHidden = false
				};
				IRStorageManager spirstorageManager = IRStorageManager.GetSPIRStorageManager(web);
				spirstorageManager.ReferenceUpdate(irreference2);
				num++;
			}
			ULS.SendTraceTag(22156930U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.UnhideAllReferences - number of unhide references is {0}", new object[] { num });
			this.RetrieveStorageState(web);
			return this.GetItemRefereneStorageInformationAsJson(web);
		}

		// Token: 0x06011C1D RID: 72733 RVA: 0x006DEE9C File Offset: 0x006DD09C
		private void DeleteOrphanListForOneType(SPWeb web, ItemReferenceListState[] listStateArray)
		{
			SPIRDiagnostics.LogEnteringMethod();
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
			ULS.SendTraceTag(22156931U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.DeleteOrphanListForOneType - number of orphan lists deleted is {0}", new object[] { num });
		}

		// Token: 0x06011C1E RID: 72734 RVA: 0x006DEF40 File Offset: 0x006DD140
		private Collection<IRReference> RetrieveAllIrReference(bool isHidden, bool allowExternal, bool allowInaccessible)
		{
			SPIRDiagnostics.LogEnteringMethod();
			IRStorageManager spirstorageManager = IRStorageManager.GetSPIRStorageManager();
			Collection<IRReference> collection = spirstorageManager.ReferenceReadAllItems(0, 500, "LastModifiedTime", false, isHidden, allowExternal, allowExternal);
			ULS.SendTraceTag(22156932U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.RetrieveAllIrReference - isHidden = {0}, reference count is {1}", new object[]
			{
				isHidden,
				(collection == null) ? 0 : collection.Count
			});
			return collection;
		}

		// Token: 0x06011C1F RID: 72735 RVA: 0x006DEFAC File Offset: 0x006DD1AC
		private List<Dictionary<string, object>> FilterFields(Collection<IRReference> references)
		{
			SPIRDiagnostics.LogEnteringMethod();
			if (references == null)
			{
				return new List<Dictionary<string, object>>();
			}
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			foreach (IRReference irreference in references)
			{
				list.Add(irreference.GetAsDictionary(false));
			}
			if (!this.isVerbose)
			{
				List<string> list2 = new List<string> { "RemoteItemSiteId", "RemoteItemWebId", "RemoteItemListId", "RemoteItemItemUniqueId", "RemoteItemModifiedDateTime" };
				foreach (Dictionary<string, object> dictionary in list)
				{
					if (dictionary != null && dictionary.Count != 0)
					{
						List<string> list3 = dictionary.Keys.Except<string>(list2).ToList<string>();
						foreach (string text in list3)
						{
							dictionary.Remove(text);
						}
					}
				}
			}
			ULS.SendTraceTag(22156933U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.FilterFields - Item count of the list is {0}", new object[] { list.Count });
			return list;
		}

		// Token: 0x06011C20 RID: 72736 RVA: 0x006DF12C File Offset: 0x006DD32C
		private static void LogEnteringMethod()
		{
			ULS.SendTraceTag(22156934U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPIRDiagnostics.{0} - entering ...", new object[] { new StackTrace().GetFrame(1).GetMethod().Name });
		}

		// Token: 0x0400BA10 RID: 47632
		private bool isVerbose;

		// Token: 0x0400BA11 RID: 47633
		private bool isGetODBInformationDone;

		// Token: 0x02001BEB RID: 7147
		// (Invoke) Token: 0x06011C22 RID: 72738
		public delegate string ProcessIRStorageDelegate(SPWeb web);
	}
}
