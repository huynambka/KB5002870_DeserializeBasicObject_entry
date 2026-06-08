using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class CachedVariationSettings
{
	private const string CachedVariationSettingsKey = "CVS";

	internal const string EnableAutoSpawnPropertyName = "EnableAutoSpawnPropertyName";

	internal const string StopAutoSpawnAfterDeletePropertyName = "AutoSpawnStopAfterDeletePropertyName";

	internal const string CopyResourcesPropertyName = "CopyResourcesPropertyName";

	internal const string SourceVarRootWebTemplatePropertyName = "SourceVarRootWebTemplatePropertyName";

	internal const string SendNotificationEmailPropertyName = "SendNotificationEmailPropertyName";

	internal const string DisableAutomaticPropagationPropertyName = "DisableAutomaticPropagation";

	internal const string EnablePersistingTitleAndDescriptionPropertyName = "EnablePersistingTitleAndDescription";

	internal const string UpdateWebPartsPropertyName = "UpdateWebPartsPropertyName";

	private const string DeploymentInProgress = "DeploymentInProgress";

	private Guid siteId;

	private string siteUrl;

	private string rootPublishingWebUrl = "";

	private ReadOnlyCollection<VariationLabel> labels;

	private ReadOnlyCollection<VariationLabel> spawnedLabels;

	private ReadOnlyCollection<VariationLabel> unspawnedLabels;

	private VariationLabel sourceLabel;

	private bool userConfiguredEnableAutoSpawn;

	private bool stopAutoSpawnAfterDelete;

	private bool enableAutoSpawn;

	private bool sendNotificationEmail;

	private bool disableAutomaticPropagation;

	private bool enablePersistingTitleAndDescription;

	private bool copyResources;

	private bool updateWebParts;

	private string sourceRootWebTemplate;

	private CultureInfo rootWebLocale;

	private CultureInfo rootWebUICulture;

	private Hashtable allLabels;

	private int siteCompatibilityLevel;

	private Dictionary<string, VariationLabel> labelDictionary;

	internal string RootPublishingWebUrl => rootPublishingWebUrl;

	internal int SiteCompatibilityLevel => siteCompatibilityLevel;

	internal Guid SiteId => siteId;

	internal string SiteUrl => siteUrl;

	internal Hashtable AllLabels => allLabels;

	internal ReadOnlyCollection<VariationLabel> Labels => labels;

	internal Dictionary<string, VariationLabel> LabelDictionary => labelDictionary;

	internal ReadOnlyCollection<VariationLabel> SpawnedLabels => spawnedLabels;

	internal ReadOnlyCollection<VariationLabel> UnspawnedLabels => unspawnedLabels;

	internal VariationLabel SourceLabel => sourceLabel;

	internal bool UserConfiguredEnableAutoSpawn => userConfiguredEnableAutoSpawn;

	internal bool EnableAutoSpawn => enableAutoSpawn;

	internal bool StopAutoSpawnAfterDelete => stopAutoSpawnAfterDelete;

	internal bool SendNotificationEmail => sendNotificationEmail;

	internal bool DisableAutomaticPropagation => disableAutomaticPropagation;

	internal bool EnablePersistingTitleAndDescription => enablePersistingTitleAndDescription;

	internal bool CopyResources => copyResources;

	internal bool UpdateWebParts => updateWebParts;

	internal string SourceRootWebTemplate => sourceRootWebTemplate;

	internal CultureInfo RootWebLocale => rootWebLocale;

	internal CultureInfo RootWebUICulture => rootWebUICulture;

	internal static CachedVariationSettings CreateVariationSettings(SPSite site, SPUrlZone zone, bool forceRefresh)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		CachedVariationSettings retVal = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			ICacheManager cacheManager = CacheManagerFactory.TryGetManager(site);
			string key = "CVS" + site.ID.ToString() + ((object)zone).GetHashCode().ToString(CultureInfo.InvariantCulture);
			object value = null;
			if (forceRefresh || cacheManager == null || !cacheManager.RootWebItemCache.TryGetValue(key, out value))
			{
				retVal = new CachedVariationSettings(site, zone);
				if (cacheManager != null)
				{
					cacheManager.RootWebItemCache[key] = retVal;
				}
			}
			else
			{
				retVal = value as CachedVariationSettings;
			}
		});
		return retVal;
	}

	internal static CachedVariationSettings CreateVariationSettings(Guid siteId, SPUrlZone zone)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		CachedVariationSettings varSettings = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(siteId);
			try
			{
				varSettings = CreateVariationSettings(val, zone, forceRefresh: false);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return varSettings;
	}

	internal static CachedVariationSettings CreateVariationSettings(SPSite site)
	{
		return CreateVariationSettings(site, forceRefresh: false);
	}

	internal static CachedVariationSettings CreateVariationSettings(SPSite site, bool forceRefresh)
	{
		return CreateVariationSettings(site, (SPUrlZone)0, forceRefresh);
	}

	internal static CachedVariationSettings CreateVariationSettings(Guid siteId)
	{
		return CreateVariationSettings(siteId, (SPUrlZone)0);
	}

	internal CachedVariationSettings(SPSite site, SPUrlZone zone)
	{
		siteId = site.ID;
		SPWeb rootWeb = site.RootWeb;
		CommonUtilities.ElevatedSiteAndWebProcessor callWithElevatedSiteAndWeb = delegate(SPSite elevatedSite, SPWeb val, bool newUserToken)
		{
			siteUrl = elevatedSite.Url;
			SPList variationLabelsList = GetVariationLabelsList(val);
			if (variationLabelsList == null)
			{
				ULS.SendTraceTag(1422166u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Variation labels list is missing in publishing site {0}", siteUrl);
			}
			else
			{
				SPList relationshipList = RelationshipListUtility.GetRelationshipList(val);
				if (relationshipList == null)
				{
					ULS.SendTraceTag(1422167u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Variation relationships list is missing in publishing site {0}", siteUrl);
				}
				else
				{
					SPFolder rootFolder = relationshipList.RootFolder;
					SPFolder rootFolder2 = val.RootFolder;
					rootPublishingWebUrl = GetVariationRootPublishingWebUrl(val, relationshipList);
					LoadLabels(variationLabelsList, out labels, out spawnedLabels, out unspawnedLabels, out sourceLabel, out allLabels, out labelDictionary);
					rootWebLocale = val.Locale;
					rootWebUICulture = val.UICulture;
					if (rootFolder.Properties["EnableAutoSpawnPropertyName"] != null)
					{
						userConfiguredEnableAutoSpawn = Convert.ToBoolean((string)rootFolder.Properties["EnableAutoSpawnPropertyName"], CultureInfo.InvariantCulture);
					}
					else
					{
						userConfiguredEnableAutoSpawn = true;
					}
					if (rootFolder.Properties["AutoSpawnStopAfterDeletePropertyName"] != null)
					{
						stopAutoSpawnAfterDelete = Convert.ToBoolean((string)rootFolder.Properties["AutoSpawnStopAfterDeletePropertyName"], CultureInfo.InvariantCulture);
					}
					if (userConfiguredEnableAutoSpawn)
					{
						if (rootFolder2 != null)
						{
							string key = "DeploymentInProgress_" + siteId.ToString();
							enableAutoSpawn = rootFolder2.Properties[key] == null;
						}
						else
						{
							enableAutoSpawn = true;
						}
					}
					if (rootFolder.Properties["SendNotificationEmailPropertyName"] != null)
					{
						sendNotificationEmail = Convert.ToBoolean((string)rootFolder.Properties["SendNotificationEmailPropertyName"], CultureInfo.InvariantCulture);
					}
					else
					{
						sendNotificationEmail = true;
					}
					if (rootFolder.Properties["DisableAutomaticPropagation"] != null)
					{
						disableAutomaticPropagation = Convert.ToBoolean((string)rootFolder.Properties["DisableAutomaticPropagation"], CultureInfo.InvariantCulture);
					}
					if (rootFolder.Properties["EnablePersistingTitleAndDescription"] != null)
					{
						enablePersistingTitleAndDescription = Convert.ToBoolean((string)rootFolder.Properties["EnablePersistingTitleAndDescription"], CultureInfo.InvariantCulture);
					}
					if (rootFolder.Properties["CopyResourcesPropertyName"] != null)
					{
						copyResources = Convert.ToBoolean((string)rootFolder.Properties["CopyResourcesPropertyName"], CultureInfo.InvariantCulture);
					}
					if (rootFolder.Properties["UpdateWebPartsPropertyName"] != null)
					{
						updateWebParts = Convert.ToBoolean((string)rootFolder.Properties["UpdateWebPartsPropertyName"], CultureInfo.InvariantCulture);
					}
					else
					{
						updateWebParts = true;
					}
					if (rootFolder.Properties["SourceVarRootWebTemplatePropertyName"] != null)
					{
						sourceRootWebTemplate = (string)rootFolder.Properties["SourceVarRootWebTemplatePropertyName"];
					}
					else
					{
						sourceRootWebTemplate = val.WebTemplate;
					}
					siteCompatibilityLevel = elevatedSite.CompatibilityLevel;
				}
			}
		};
		CommonUtilities.RunWithElevatedSiteAndWebEx(site, rootWeb, allowUnsafeUpdates: false, isImpersonationStateCheckBypassed: false, callWithElevatedSiteAndWeb);
	}

	private static void LoadLabels(SPList labelsList, out ReadOnlyCollection<VariationLabel> labelsToLoad, out ReadOnlyCollection<VariationLabel> spawnedLabelsToLoad, out ReadOnlyCollection<VariationLabel> unspawnedLabelsToLoad, out VariationLabel sourceLabelToLoad, out Hashtable allVarLabels, out Dictionary<string, VariationLabel> lookupDictionary)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		labelsToLoad = null;
		spawnedLabelsToLoad = null;
		unspawnedLabelsToLoad = null;
		sourceLabelToLoad = null;
		allVarLabels = null;
		lookupDictionary = new Dictionary<string, VariationLabel>();
		Collection<VariationLabel> collection = new Collection<VariationLabel>();
		Collection<VariationLabel> collection2 = new Collection<VariationLabel>();
		Collection<VariationLabel> collection3 = new Collection<VariationLabel>();
		allVarLabels = new Hashtable(StringComparer.OrdinalIgnoreCase);
		SPQuery val = new SPQuery();
		val.Query = "<OrderBy><FieldRef Name=\"Title\" Ascending=\"TRUE\"></FieldRef></OrderBy>";
		SPListItemCollection items = labelsList.GetItems(val);
		foreach (SPListItem item2 in (SPBaseCollection)items)
		{
			SPListItem item = item2;
			VariationLabel variationLabel = VariationLabel.GetVariationLabel(item);
			lookupDictionary.Add(variationLabel.ItemUniqueId.ToString("N", CultureInfo.InvariantCulture), variationLabel);
			collection.Add(variationLabel);
			allVarLabels.Add(variationLabel.Title, variationLabel);
			if (!variationLabel.IsHierarchyCreated)
			{
				collection3.Add(variationLabel);
			}
			else
			{
				collection2.Add(variationLabel);
			}
			if (variationLabel.IsSource && sourceLabelToLoad == null)
			{
				sourceLabelToLoad = variationLabel;
			}
		}
		labelsToLoad = new ReadOnlyCollection<VariationLabel>(collection);
		spawnedLabelsToLoad = new ReadOnlyCollection<VariationLabel>(collection2);
		unspawnedLabelsToLoad = new ReadOnlyCollection<VariationLabel>(collection3);
	}

	internal static SPList GetVariationLabelsList(SPWeb rootWeb)
	{
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
		SPList list = null;
		if (!CommonUtilities.TryGetListByInternalID(rootWeb, publishingWeb.VariationLabelsListId, out list))
		{
			list = null;
		}
		return list;
	}

	private static string GetVariationRootPublishingWebUrl(SPWeb rootWeb, SPList relationshipsList)
	{
		SPListItem item = null;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
		{
			item = RelationshipListUtility.GetRelationshipListEntryOfVariationRootWeb(relationshipsList);
		});
		if (item != null)
		{
			return RelationshipListUtility.GetObjectUrlProperty(item);
		}
		return string.Empty;
	}
}
