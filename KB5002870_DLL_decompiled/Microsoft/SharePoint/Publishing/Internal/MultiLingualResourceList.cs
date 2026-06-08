using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BihConsumerInterop;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class MultiLingualResourceList
{
	private const string MultiLingualResourceKey = "VariationsResource";

	private const string VariationGroupIdKey = "VariationGroupIdKey";

	private const string VariationsBatchSizePropName = "VariationsBatchSize";

	private const string SyncingDisabledKey = "ListSyncDisabled";

	private const string ListCreatedByVariationsPropName = "ProvisionedByVariations";

	private SPList backingList;

	private Hashtable propertyBag;

	private bool updateRequired;

	internal static string[] VariationViewFields = new string[6] { "_UIVersion", "MetaInfo", "PublishingVariationGroupID", "PublishingVariationRelationshipLinkFieldID", "PublishingPageLayout", "VariationsItemGroupID" };

	private Guid variationGroupId = Guid.Empty;

	public bool MultiLingualResource
	{
		get
		{
			return IsMultiLingualResource(Properties);
		}
		set
		{
			bool flag = Properties.ContainsKey("VariationsResource");
			if (value != flag)
			{
				if (value)
				{
					Properties.Add("VariationsResource", value);
				}
				else
				{
					Properties.Remove("VariationsResource");
				}
				updateRequired = true;
			}
		}
	}

	internal SPList List => backingList;

	public Guid VariationGroupId
	{
		get
		{
			if (variationGroupId == Guid.Empty && Properties["VariationGroupIdKey"] != null)
			{
				variationGroupId = new Guid((string)Properties["VariationGroupIdKey"]);
			}
			return variationGroupId;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "VariationGroupId");
			variationGroupId = value;
			string text = value.ToString("N", CultureInfo.InvariantCulture);
			string text2 = Properties["VariationGroupIdKey"] as string;
			if (text != text2)
			{
				Properties["VariationGroupIdKey"] = text;
				updateRequired = true;
			}
		}
	}

	internal Hashtable Properties
	{
		get
		{
			if (propertyBag == null)
			{
				propertyBag = backingList.RootFolder.Properties;
			}
			return propertyBag;
		}
	}

	internal bool IsReceivingUpdates
	{
		get
		{
			bool result = true;
			if (Properties.ContainsKey("ListSyncDisabled"))
			{
				string value = Properties["ListSyncDisabled"] as string;
				if (!string.IsNullOrEmpty(value))
				{
					try
					{
						result = !bool.Parse(value);
					}
					catch (FormatException)
					{
					}
				}
			}
			return result;
		}
		set
		{
			if (value == IsReceivingUpdates)
			{
				return;
			}
			if (value)
			{
				if (!Properties.ContainsKey("ListSyncDisabled"))
				{
					Properties.Add("ListSyncDisabled", false.ToString());
				}
				else
				{
					Properties["ListSyncDisabled"] = false.ToString();
				}
			}
			else
			{
				Properties["ListSyncDisabled"] = true.ToString();
			}
			updateRequired = true;
		}
	}

	internal string RootFolderUrl => backingList.RootFolder.ServerRelativeUrl;

	internal static string GetVariationViewFields
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ContentIterator.ItemCoreViewFields + "<FieldRef Name=\"{0}\" /><FieldRef Name=\"{1}\" /><FieldRef Name=\"{2}\" /><FieldRef Name=\"{3}\" /><FieldRef Name=\"{4}\" /><FieldRef Name=\"{5}\" />", VariationViewFields);
			return stringBuilder.ToString();
		}
	}

	private static uint GetItemBatchSize(SPWebApplication wa)
	{
		uint result = 200u;
		if (((SPPersistedObject)wa).Properties.ContainsKey("VariationsBatchSize") && uint.TryParse(((SPPersistedObject)wa).Properties["VariationsBatchSize"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			result = result2;
		}
		return result;
	}

	public MultiLingualResourceList(SPList resourceList)
	{
		CommonUtilities.ConfirmNotNull(resourceList, "resourceList");
		backingList = resourceList;
	}

	internal Guid EnsureVariationGroupId(out bool created)
	{
		created = false;
		Guid guid = VariationGroupId;
		if (guid == Guid.Empty)
		{
			guid = (VariationGroupId = backingList.ID);
			Update();
			created = true;
		}
		return guid;
	}

	private static void EnsureItemGroupIdField(SPList list, bool isSource)
	{
		SPField val = null;
		if (!list.Fields.Contains(FieldId.VariationsItemGroupId))
		{
			val = list.ParentWeb.Site.RootWeb.Fields[FieldId.VariationsItemGroupId];
			list.Fields.Add(val);
			list.Update();
			val = list.Fields[FieldId.VariationsItemGroupId];
			val.Indexed = !isSource;
			val.AllowDeletion = false;
			val.Update();
		}
	}

	public static bool NominateResource(SPList list, bool updateRootFolder)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(list, "list");
		if (!IsValidResourceList(list.BaseType, list.BaseTemplate))
		{
			throw new ArgumentException(Resources.GetFormattedString("VariationsListCreateInvalidListType", list.Title), "list");
		}
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(list.ParentWeb);
		if (list.ID != publishingWeb.PagesListId)
		{
			EnsureItemGroupIdField(list, isSource: true);
			if (!list.EnableModeration || !list.EnableVersioning)
			{
				list.EnableModeration = true;
				list.EnableVersioning = true;
				list.Update();
			}
			VariationsItemGroupIdGenerator.Register(list);
			VariationsItemPropagator.Register(list);
		}
		MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(list);
		multiLingualResourceList.MultiLingualResource = true;
		if (updateRootFolder)
		{
			multiLingualResourceList.Update();
		}
		return multiLingualResourceList.updateRequired;
	}

	internal static bool IsValidResourceList(SPBaseType listType, SPListTemplateType listTemplate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		bool result = false;
		if ((int)listType == 0)
		{
			if ((int)listTemplate == 100 || (int)listTemplate == 104)
			{
				result = true;
			}
		}
		else if ((int)listType == 1 && ((int)listTemplate == 101 || (int)listTemplate == 109 || (int)listTemplate == 850 || (int)listTemplate == 851))
		{
			result = true;
		}
		return result;
	}

	internal static bool IsMultiLingualResource(SPList list)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		return IsMultiLingualResource(list.RootFolder.Properties);
	}

	internal static bool IsMultiLingualResource(Hashtable properties)
	{
		return properties?.ContainsKey("VariationsResource") ?? false;
	}

	internal void Update()
	{
		if (updateRequired)
		{
			backingList.RootFolder.Update();
			updateRequired = false;
		}
	}

	internal void CreateMultiLingualVariations(PublishingWeb parentArea, VariationLabel targetLabel, CachedVariationSettings variationSettings, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(parentArea, "parentArea");
		if (!MultiLingualResource)
		{
			ULS.SendTraceTag(74714u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "CreateMultiLingualVariations(): Work item was created on a list that does not participate in Variations: {0}", backingList.Title);
			return;
		}
		ULS.SendTraceTag(2184093u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin MultiLingualResourceList::CreateMultiLingualVariation() on list = '{0}', SourceWeb = '{1}', label = '{2}'", backingList.Title, parentArea.Url, targetLabel.Title);
		PublishingWeb targetArea = parentArea.GetVariation(targetLabel);
		if (targetArea == null)
		{
			ULS.SendTraceTag(1704593u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "List Replication, source PublishingWeb = '{0}', List title = '{1}', varlabel = '{2}' . First attempt to determine target PublishingWeb failed, retrying with cache refresh.", parentArea.Url, backingList.Title, targetLabel.Title);
			targetArea = parentArea.GetVariation(targetLabel, forceRefresh: true);
		}
		BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("VariationsList_CreateMultiLingualVariations_SetTargetAreaToNull");
		if (val != null && val.IntData.HasValue)
		{
			targetArea = null;
		}
		if (targetArea == null)
		{
			ULS.SendTraceTag(74715u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "List Replication, source PublishingWeb = '{0}', List title = '{1}', varlabel = '{2}' . Early termination because the target PublishingWeb cannot be determined.", parentArea.Url, backingList.Title, targetLabel.Title);
			VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.ListSpawnNoTargetSite, variationSettings.SiteCompatibilityLevel, parentArea.Url, backingList.RootFolder.ServerRelativeUrl, targetLabel.Title);
			errors.Add(item);
			return;
		}
		if (EnsureTargetListAndStatus(parentArea, targetArea, targetLabel, errors, out var targetList))
		{
			lroLogger.AddSuccess(Resources.GetFormattedString("CreateListVariationsStarted", targetList.Title, targetArea.Url, targetLabel.Title));
			Dictionary<string, PageLayout> availableLayoutDict = new Dictionary<string, PageLayout>();
			Hashtable pageLayoutTable = null;
			if (backingList.ID == parentArea.PagesListId)
			{
				PageLayout[] availablePageLayouts = targetArea.GetAvailablePageLayouts();
				PageLayout[] array = availablePageLayouts;
				foreach (PageLayout pageLayout in array)
				{
					availableLayoutDict.Add(pageLayout.Name.ToUpperInvariant(), pageLayout);
				}
				pageLayoutTable = PublishingWeb.CreateVariationPageLayoutTable(targetLabel);
			}
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("CreateHierarchiesListCreation");
			SPMonitoredScope val2 = monitoredScopeWrapper.CreateScope();
			try
			{
				try
				{
					if (SpawnSitesJobDefinition.BulkOperationContext.ContainsKey(targetList.ID))
					{
						ULS.SendTraceTag(295705u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Previous stale state indicating that a bulk operation is in progress for list {0} in site {1}. This might indicate that a previous spawn site work item exited unexpectedly", backingList.Title, parentArea.Url);
					}
					lock (SpawnSitesJobDefinition.BulkOperationContext)
					{
						SpawnSitesJobDefinition.BulkOperationContext[targetList.ID] = DateTime.UtcNow;
					}
					SPQuery val3 = new SPQuery();
					val3.Query = ContentIterator.ItemEnumerationOrderByPath;
					val3.ViewFields = GetVariationViewFields;
					val3.RowLimit = GetItemBatchSize(parentArea.Web.Site.WebApplication);
					val3.ViewAttributes = "Scope=\"RecursiveAll\"";
					VariationContext.TimerJobUtility.ProcessListItems(backingList, val3, delegate(SPListItemCollection items)
					{
						DeploymentWrapper deploymentWrapper = new DeploymentWrapper(VariationContext.RootSite, backingList);
						deploymentWrapper.CreateVariantItems(parentArea, targetArea, backingList, targetList, items, enforceMajorVersion: false, variationSettings, targetLabel, pageLayoutTable, availableLayoutDict, lroLogger, errors);
					}, null);
				}
				finally
				{
					lock (SpawnSitesJobDefinition.BulkOperationContext)
					{
						SpawnSitesJobDefinition.BulkOperationContext.Remove(targetList.ID);
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (!VariationContext.TimerJobUtility.Cancelled)
			{
				RelationshipListUtility.UpdatePendingRelationshipEntry(VariationContext.RootSite, VariationGroupId, targetLabel.ItemUniqueId, targetList.RootFolder.ServerRelativeUrl, targetArea.Web.ServerRelativeUrl, RelationshipType.SPList, VariationCreationStatus.Completed);
			}
			else
			{
				lroLogger.AddSuccess(Resources.GetFormattedString("CreateListVariationsPaused", targetArea.Url));
			}
		}
		if (!VariationContext.TimerJobUtility.Cancelled && targetList != null)
		{
			try
			{
				targetLabel.MarkHierarchyAsCreatedIfComplete(VariationContext.RootSite, VariationContext.RootWeb, lroLogger);
				MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(targetList);
				multiLingualResourceList.MultiLingualResource = true;
				multiLingualResourceList.VariationGroupId = VariationGroupId;
				multiLingualResourceList.Update();
				lroLogger.AddSuccess(Resources.GetFormattedString("CreateListVariationsFinished", targetList.Title, targetArea.Url));
				VariationsEmail.SendEmailForListSuccess(variationSettings, targetLabel, targetList);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1406739u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "unexcepted exception finishing up variations list creation for list {0}: {1}", targetList.RootFolder.ServerRelativeUrl, ex.ToString());
				if (CommonUtilities.IsFatalException(ex))
				{
					throw;
				}
				VariationCreateUpdateError item2 = new VariationCreateUpdateError(VariationCreateUpdateError.Type.ListSpawnUnknownException, variationSettings.SiteCompatibilityLevel, backingList.RootFolder.ServerRelativeUrl, targetArea.Uri.AbsolutePath);
				errors.Add(item2);
			}
		}
		ULS.SendTraceTag(2184094u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End MultiLingualResourceList::CreateMultiLingualVariation() on list = '{0}', SourceWeb = '{1}', label = '{2}'", backingList.Title, parentArea.Url, targetLabel.Title);
	}

	internal SPList GetVariation(PublishingWeb targetArea, VariationLabel label)
	{
		Guid itemUniqueId = label.ItemUniqueId;
		if (targetArea == null || itemUniqueId == Guid.Empty)
		{
			return null;
		}
		SPList list = null;
		SPWeb val = ((VariationContext.RootWeb != null) ? VariationContext.RootWeb : targetArea.Web.Site.RootWeb);
		using (new VariationContext(VariationContext.RootSite, val, VariationContext.VariationRootWeb))
		{
			SPListItem relItem = RelationshipListUtility.GetRelationshipEntryWithGroupIdAndVariationLabelId(RelationshipListUtility.GetRelationshipList(VariationContext.RootWeb), VariationGroupId, itemUniqueId);
			if (relItem == null)
			{
				ULS.SendTraceTag(2405922u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "VariationsList::GetVariation() - Unable to find relationship entry for Group Id = '{0}' Label Id = '{1}'.  Trying to get relationship entry based on label instead.", VariationGroupId, itemUniqueId);
				relItem = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndVariationLabel(RelationshipListUtility.GetRelationshipList(VariationContext.RootWeb), VariationGroupId.ToString(), label);
				if (relItem != null)
				{
					CmsSecurityUtilities.RunWithAllowUnsafeUpdates(val, delegate
					{
						SPLog instance = SPLog.GetInstance(typeof(PublishingFeatureHandler));
						RelationshipsListUpgrader relationshipsListUpgrader = new RelationshipsListUpgrader(instance);
						relationshipsListUpgrader.UpgradeRelationshipEntry(relItem, label, RelationshipType.SPList);
					});
				}
			}
			if (relItem == null)
			{
				ULS.SendTraceTag(1431434u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "VariationsList::GetVariation() - Still unable to find relationship entry for Group Id = '{0}' Label Id = '{1}' using label name '{2}'", VariationGroupId, itemUniqueId, label.DisplayName);
				return list;
			}
			string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(relItem);
			if (!string.IsNullOrEmpty(objectUrlInServerRelativeForm))
			{
				ULS.SendTraceTag(74716u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "VariationsList: A valid relationship entry was found for list {0} in variation {1} : {2}", backingList.Title, itemUniqueId.ToString(), objectUrlInServerRelativeForm);
				if (!CommonUtilities.TryGetListByServerRelativeUrl(targetArea.Web, objectUrlInServerRelativeForm, out list))
				{
					list = null;
				}
			}
		}
		return list;
	}

	internal static string GetVariation(SPListItemCollection variants, VariationLabel label)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		string text = null;
		string value = CommonUtilities.EnsureEndsWithPathSeparator(label.TopWebUrl);
		bool flag = false;
		foreach (SPListItem item2 in (SPBaseCollection)variants)
		{
			SPListItem item = item2;
			text = RelationshipListUtility.GetObjectUrlProperty(item);
			if (text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				break;
			}
		}
		string output = (flag ? string.Format(CultureInfo.InvariantCulture, "Variation for label '{0}' is '{1}'", new object[2] { label.DisplayName, text }) : string.Format(CultureInfo.InvariantCulture, "Unable to find variation for label '{0}'", new object[1] { label.DisplayName }));
		ULS.SendTraceTag(1431435u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, output);
		if (!flag)
		{
			return string.Empty;
		}
		return text;
	}

	private static SPQuery GetPeerItemQuery(Guid sourceItemGroupId)
	{
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "VariationsItemGroupID", (SPFieldType)14, sourceItemGroupId.ToString());
		SPQuery query = camlQueryHelper.Query;
		query.ViewAttributes = "Scope=\"RecursiveAll\"";
		query.RowLimit = 1u;
		return query;
	}

	internal static Guid GetPeerItemId(SPListItem sourceItem, SPList targetList)
	{
		CommonUtilities.ConfirmNotNull(sourceItem, "sourceItem");
		CommonUtilities.ConfirmNotNull(targetList, "targetList");
		Guid result = Guid.Empty;
		string text = sourceItem[FieldId.VariationsItemGroupId] as string;
		if (!string.IsNullOrEmpty(text))
		{
			SPQuery peerItemQuery = GetPeerItemQuery(new Guid(text));
			SPListItemCollection items = targetList.GetItems(peerItemQuery);
			if (((SPBaseCollection)items).Count != 0)
			{
				result = items[0].UniqueId;
			}
		}
		return result;
	}

	private bool EnsurePendingStatus(VariationCreationStatus status, VariationLabel targetLabel, string relationshipUrl)
	{
		if (status == VariationCreationStatus.Completed && string.IsNullOrEmpty(relationshipUrl))
		{
			ULS.SendTraceTag(74717u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "EnsurePendingStatus: Relationship entry for {0} in variation {1} was invalid. Marked as complete with empty object url", backingList.Title, targetLabel.Title);
			return true;
		}
		if (status != VariationCreationStatus.Pending)
		{
			return status == VariationCreationStatus.PendingCreateHierarchies;
		}
		return true;
	}

	internal bool EnsureTargetListAndStatus(PublishingWeb parentArea, PublishingWeb targetArea, VariationLabel targetLabel, List<VariationCreateUpdateError> errors, out SPList targetList)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected O, but got Unknown
		bool result = false;
		targetList = null;
		if (targetArea == null || parentArea == null || targetLabel == null)
		{
			return result;
		}
		VariationSettings.bihConsumer.BehaveAndThrow("VariationsList_EnsureTargetListAndStatus_SetTargetAreaToNull", (Exception)new SPException());
		VariationCreationStatus status;
		string relationshipListEntryWithGroupIdAndVariationLabel = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndVariationLabel(VariationContext.RootSite, VariationGroupId, targetLabel.ItemUniqueId, out status);
		result = EnsurePendingStatus(status, targetLabel, relationshipListEntryWithGroupIdAndVariationLabel);
		if (!result)
		{
			ULS.SendTraceTag(74718u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EnsureTargetListAndStatus: A valid relationship exists for list {0} in site {1} for variation {2} with url {3}. List replication will be skipped", backingList.Title, parentArea.Url, targetLabel.Title, relationshipListEntryWithGroupIdAndVariationLabel);
		}
		Guid iD = backingList.ID;
		if (iD == parentArea.PagesListId)
		{
			targetList = targetArea.PagesList;
		}
		else if (!string.IsNullOrEmpty(relationshipListEntryWithGroupIdAndVariationLabel))
		{
			bool flag = CommonUtilities.TryGetListByServerRelativeUrl(targetArea.Web, relationshipListEntryWithGroupIdAndVariationLabel, out targetList);
			BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("VariationsList_EnsureTargetListAndStatus_VariantListDoesNotExist");
			if (val != null && val.BooleanData.HasValue)
			{
				flag = val.BooleanData.Value;
			}
			if (flag)
			{
				ULS.SendTraceTag(74719u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EnsureTargetListAndStatus: A variation exists for list {0} in site {1} for variation {2} with url {3}", backingList.Title, parentArea.Url, targetLabel.Title, relationshipListEntryWithGroupIdAndVariationLabel);
			}
			else
			{
				ULS.SendTraceTag(74720u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "EnsureTargetListAndStatus: A pending relationship entry exists for list {0} in site {1} for variation {2} with url {3}. Target list does not exist", backingList.Title, parentArea.Url, targetLabel.Title, relationshipListEntryWithGroupIdAndVariationLabel);
				targetList = null;
				VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.ListSpawnTargetListNotFound);
				errors.Add(item);
			}
		}
		else
		{
			targetList = CreateOrAttachToExistingListForVariation(targetArea, errors);
			BehaviorPointData val2 = VariationSettings.bihConsumer.BehaveAndGetData("VariationsList_EnsureTargetListAndStatus_VariantListCreateFailure");
			if (val2 != null && val2.IntData.HasValue)
			{
				targetList = null;
			}
			if (targetList == null)
			{
				ULS.SendTraceTag(74721u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "EnsureTargetListAndStatus: A valid target list could not be created for list {0} at {1} for variation {2}", backingList.Title, parentArea.Url, targetLabel.Title);
			}
			else
			{
				ULS.SendTraceTag(74722u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "EnsureTargetListAndStatus: Updating information for target variation {0} with list name {1} for site {2}", targetLabel.Title, targetList.Title, targetArea.Url);
				VariationSettings.bihConsumer.BehaveAndThrow("VariationsList_EnsureTargetListAndStatus_VariantListRelListUpdateFailure", (Exception)new SPException());
				RelationshipListUtility.UpdatePendingRelationshipEntry(VariationContext.RootSite, VariationGroupId, targetLabel.ItemUniqueId, targetList.RootFolder.ServerRelativeUrl, targetArea.Web.ServerRelativeUrl, RelationshipType.SPList, status);
			}
		}
		if (targetList == null)
		{
			result = false;
		}
		return result;
	}

	private SPList CreateOrAttachToExistingListForVariation(PublishingWeb targetArea, List<VariationCreateUpdateError> errors)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		string text = CommonUtilities.ConcatUrls(targetArea.Web.ServerRelativeUrl, backingList.RootFolder.Url);
		try
		{
			val = targetArea.Web.GetList(text);
		}
		catch (Exception ex)
		{
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
		}
		if (val == null)
		{
			val = CreateListForVariation(targetArea, errors);
		}
		else if (!IsValidResourceList(val.BaseType, val.BaseTemplate))
		{
			VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.ListSpawnTargetListIncompatible, targetArea.Web.Site.CompatibilityLevel, val.RootFolder.ServerRelativeUrl, targetArea.Title);
			errors.Add(item);
			val = null;
		}
		else if (!val.EnableModeration || !val.EnableVersioning)
		{
			val.EnableVersioning = true;
			val.EnableModeration = true;
			val.Update();
		}
		if (val != null)
		{
			EnsureItemGroupIdField(val, isSource: false);
		}
		return val;
	}

	private static void markListAsCreatedByVariations(SPList list)
	{
		list.RootFolder.Properties.Add("ProvisionedByVariations", "1");
	}

	internal static bool IsListMarkedAsCreatedByVariations(SPList list)
	{
		return list.RootFolder.Properties.ContainsKey("ProvisionedByVariations");
	}

	private SPList CreateListForVariation(PublishingWeb targetArea, List<VariationCreateUpdateError> errors)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected I4, but got Unknown
		if (targetArea == null)
		{
			return null;
		}
		string url = backingList.RootFolder.Url;
		SPList val = null;
		try
		{
			Guid guid = targetArea.Web.Lists.Add((backingList.TitleResource == null) ? backingList.Title : backingList.TitleResource.Value, (backingList.DescriptionResource == null) ? backingList.Description : backingList.DescriptionResource.Value, url, backingList.TemplateFeatureId.ToString(), (int)backingList.BaseTemplate, (string)null);
			if (guid != Guid.Empty)
			{
				ULS.SendTraceTag(1431436u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CreateListForVariation: Created list for variation with id = '{0}'", guid);
				val = targetArea.Web.Lists[guid];
			}
			if (val != null)
			{
				val.EnableVersioning = true;
				val.EnableModeration = true;
				markListAsCreatedByVariations(val);
				val.Update();
			}
		}
		catch (Exception ex)
		{
			val = null;
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
			VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.ListSpawnUnknownException, targetArea.Web.Site.CompatibilityLevel, backingList.RootFolder.ServerRelativeUrl, targetArea.Uri.AbsolutePath);
			errors.Add(item);
		}
		return val;
	}
}
