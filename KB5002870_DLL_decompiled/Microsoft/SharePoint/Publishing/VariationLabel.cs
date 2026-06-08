using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "fd2e4d24-40a9-4e14-9233-05afe7bca149", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class VariationLabel
{
	internal enum HierarchyCreation
	{
		RootSitesOnly,
		SitesOnly,
		SitesAndPages
	}

	internal const string VariationsLabelDeletingPropertyName = "LabelIsPendingDeletion";

	internal const string VariationsLabelOwnerPropertyName = "LabelOwner";

	internal const char LoginNameSeparator = ',';

	internal const char EmailSeparator = ';';

	private Guid itemUniqueId;

	private int itemID;

	private string title;

	private string displayname;

	private string topWebUrl;

	private string language;

	private string locale;

	private bool isSource;

	private HierarchyCreation hierarchyCreationMode;

	private bool isHierarchyCreated;

	private string ownerCollection;

	private bool notifyOnUpdate;

	private TranslationSettings translationSettings;

	private bool isPendingDeletion;

	internal bool IsPendingDeletion => isPendingDeletion;

	internal bool NotifyOnUpdate => notifyOnUpdate;

	internal Guid ItemUniqueId => itemUniqueId;

	internal TranslationSettings TranslationSettings => translationSettings;

	[ClientCallableProperty(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Title => title;

	[ClientCallableProperty(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string TopWebUrl
	{
		get
		{
			if (string.IsNullOrEmpty(topWebUrl))
			{
				return null;
			}
			return topWebUrl;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(displayname))
			{
				return displayname;
			}
			return Title;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Language
	{
		get
		{
			if (string.IsNullOrEmpty(language))
			{
				return null;
			}
			return language;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Locale => locale;

	[ClientCallableProperty(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsSource => isSource;

	internal HierarchyCreation HierarchyCreationMode => hierarchyCreationMode;

	internal bool IsHierarchyCreated => isHierarchyCreated;

	internal int BackingItemID => itemID;

	internal string Owners => ownerCollection;

	internal static bool IsMarkedAsPendingDeletion(SPListItem labelItem)
	{
		return labelItem.Properties.ContainsKey("LabelIsPendingDeletion");
	}

	internal static void MarkAsPendingDeletion(SPListItem labelItem)
	{
		if (!IsMarkedAsPendingDeletion(labelItem))
		{
			labelItem.Properties.Add("LabelIsPendingDeletion", "1");
			labelItem.SystemUpdate();
		}
	}

	internal static HierarchyCreation GetHierarchyCreationFromString(string hierarchyCreationModeString)
	{
		if (string.CompareOrdinal(hierarchyCreationModeString, "Root Sites Only") == 0)
		{
			return HierarchyCreation.RootSitesOnly;
		}
		if (string.CompareOrdinal(hierarchyCreationModeString, "Publishing Sites Only") == 0)
		{
			return HierarchyCreation.SitesOnly;
		}
		return HierarchyCreation.SitesAndPages;
	}

	internal static string GetHierarchyCreationStringFromMode(HierarchyCreation hierarchyCreationMode)
	{
		return hierarchyCreationMode switch
		{
			HierarchyCreation.RootSitesOnly => "Root Sites Only", 
			HierarchyCreation.SitesOnly => "Publishing Sites Only", 
			_ => "Publishing Sites and All Pages", 
		};
	}

	private VariationLabel(SPListItem item, string title, string topWebUrl, string displayName, string language, string locale, bool isSource, HierarchyCreation hierarchyCreationMode, bool isHierarchyCreated, string ownerCollection)
	{
		itemUniqueId = item.UniqueId;
		itemID = ((SPItem)item).ID;
		this.title = title;
		displayname = displayName;
		this.topWebUrl = topWebUrl;
		this.language = language;
		this.locale = locale;
		this.isSource = isSource;
		this.hierarchyCreationMode = hierarchyCreationMode;
		this.isHierarchyCreated = isHierarchyCreated;
		try
		{
			notifyOnUpdate = CommonUtilities.GetBoolProperty(((SPItem)item)["NotificationMode"], defaultVal: true);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1110611u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "The NotifyOnUpdate field was not found on the variation labels list. Assuming O14 Mode and skipping: {0}", ex.Message);
		}
		translationSettings = TranslationSettings.GenerateTranslationSettings(item);
		this.ownerCollection = ownerCollection;
		isPendingDeletion = IsMarkedAsPendingDeletion(item);
	}

	internal string GetOwnerEmails(SPWeb web)
	{
		//IL_006d: Expected O, but got Unknown
		if (string.IsNullOrEmpty(Owners))
		{
			return string.Empty;
		}
		string[] array = Owners.Split(',');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				SPUser val = web.AllUsers[text];
				if (val != null)
				{
					stringBuilder.Append(val.Email);
					stringBuilder.Append(';');
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(860449u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "label owner {0} was not found in {1}: {2}", text, web.Url, ((Exception)(object)ex2).Message);
			}
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
		}
		return stringBuilder.ToString();
	}

	internal bool IsEqual(VariationLabel compareTo)
	{
		if (compareTo != null)
		{
			return TopWebUrl == compareTo.TopWebUrl;
		}
		return false;
	}

	internal static SPListItem GetVariationLabelItem(VariationSettings variationSettings, string label)
	{
		SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "Title", (SPFieldType)2, label);
		camlQuery.RowLimit = 2u;
		SPListItemCollection items = variationSettings.VariationLabelsList.GetItems(camlQuery);
		if (((SPBaseCollection)items).Count == 0)
		{
			return null;
		}
		return items[0];
	}

	internal static VariationLabel GetVariationLabel(VariationSettings variationSettings, string label)
	{
		SPListItem variationLabelItem = GetVariationLabelItem(variationSettings, label);
		if (variationLabelItem == null)
		{
			return null;
		}
		return GetVariationLabel(variationLabelItem);
	}

	internal static VariationLabel GetVariationLabel(CachedVariationSettings variationSettings, string label)
	{
		Hashtable allLabels = variationSettings.AllLabels;
		return allLabels[label] as VariationLabel;
	}

	internal static VariationLabel GetVariationLabel(SPListItem item)
	{
		string text = (string)item[SPBuiltInFieldId.Title];
		string displayName = (string)((SPItem)item)["Flag Control Display Name"];
		string urlProperty = CommonUtilities.GetUrlProperty((SPItem)(object)item, "Top Web URL");
		string text2 = (string)((SPItem)item)["Language"];
		string text3 = (string)((SPItem)item)["Locale"];
		bool boolProperty = CommonUtilities.GetBoolProperty(((SPItem)item)["Is Source"], defaultVal: false);
		string hierarchyCreationModeString = (string)((SPItem)item)["Hierarchy Creation Mode"];
		HierarchyCreation hierarchyCreationFromString = GetHierarchyCreationFromString(hierarchyCreationModeString);
		bool boolProperty2 = CommonUtilities.GetBoolProperty(((SPItem)item)["Hierarchy Is Created"], defaultVal: false);
		string text4 = null;
		if (item.Properties.ContainsKey("LabelOwner"))
		{
			text4 = item.Properties["LabelOwner"] as string;
		}
		return new VariationLabel(item, text, urlProperty, displayName, text2, text3, boolProperty, hierarchyCreationFromString, boolProperty2, text4);
	}

	internal void Update(PublishingWeb topPublishingWeb, SPWeb rootWeb, bool markHierarchyAsCreated)
	{
		string serverRelativeUrl = topPublishingWeb.Web.ServerRelativeUrl;
		ULS.SendTraceTag(1651914100u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "VariationLabel.Label, Title = {0}, newAreaServerRelativeUrl = {1}", Title, serverRelativeUrl);
		SPList variationLabelsList = CachedVariationSettings.GetVariationLabelsList(rootWeb);
		SPListItem itemByUniqueId = variationLabelsList.GetItemByUniqueId(itemUniqueId);
		bool allowUnsafeUpdates = false;
		try
		{
			allowUnsafeUpdates = itemByUniqueId.Web.AllowUnsafeUpdates;
			itemByUniqueId.Web.AllowUnsafeUpdates = true;
			((SPItem)itemByUniqueId)["Top Web URL"] = serverRelativeUrl;
			if (markHierarchyAsCreated)
			{
				((SPItem)itemByUniqueId)["Hierarchy Is Created"] = true;
			}
			itemByUniqueId.SystemUpdate();
			topWebUrl = CommonUtilities.GetUrlProperty((SPItem)(object)itemByUniqueId, "Top Web URL");
			isHierarchyCreated = markHierarchyAsCreated;
		}
		finally
		{
			itemByUniqueId.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal void MarkHierarchyIsCreated(SPWeb rootWeb, IVariationsLog lroLogger)
	{
		SPList variationLabelsList = CachedVariationSettings.GetVariationLabelsList(rootWeb);
		SPListItem itemByUniqueId = variationLabelsList.GetItemByUniqueId(itemUniqueId);
		bool allowUnsafeUpdates = false;
		try
		{
			allowUnsafeUpdates = itemByUniqueId.Web.AllowUnsafeUpdates;
			itemByUniqueId.Web.AllowUnsafeUpdates = true;
			((SPItem)itemByUniqueId)["Hierarchy Is Created"] = true;
			itemByUniqueId.SystemUpdate();
			isHierarchyCreated = true;
			if (lroLogger.TypeOfOperation != LongRunningOperationJob.OperationType.VariationCreateHierarchies)
			{
				IVariationsLog variationsLog = VariationsLogFactory.CreateLogger(Resources.GetString("VariationsCreateHierarchiesBackgroundJobTitle"), LongRunningOperationJob.OperationType.VariationCreateHierarchies, rootWeb);
				variationsLog.AddSuccess(Resources.GetFormattedString("VariationCreateHierarchyLabelCompleted15", Title, topWebUrl));
				variationsLog.CloseSiteAndWeb();
			}
			else
			{
				lroLogger.AddSuccess(Resources.GetFormattedString("VariationLabelSpawnCompleted", Title));
			}
		}
		finally
		{
			itemByUniqueId.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal void MarkHierarchyAsCreatedIfComplete(SPSite rootSite, SPWeb rootWeb, IVariationsLog lroLogger)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (RelationshipListUtility.CreateHierarchyComplete(rootSite, ItemUniqueId))
		{
			VariationSettings.bihConsumer.BehaveAndThrow("VariationsList_CreateMultiLingualVariations_BeforeMarkingLabelCompletion", (Exception)new SPException());
			MarkHierarchyIsCreated(rootWeb, lroLogger);
		}
	}
}
