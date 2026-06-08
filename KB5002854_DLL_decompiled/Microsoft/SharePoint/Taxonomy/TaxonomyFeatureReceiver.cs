using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaxonomyFeatureReceiver : SPFeatureReceiver
{
	public const string catchAllGuid = "{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}";

	internal const string catchAllLabelGuid = "{8F6B6DD8-9357-4019-8172-966FCD502ED2}";

	internal const string keywordHTGuid = "{1390a86a-23da-45f0-8efe-ef36edadfb39}";

	private static int itemsExamined = 0;

	private static int itemsUpdated = 0;

	private static Guid featureId = new Guid("73EF14B1-13A9-416b-A9B5-ECECA2B0604C");

	private static readonly string[] TaxonomyHiddenListFieldNamesToIndex = new string[2] { "IdForTerm", "IdForTermSet" };

	public static Guid FeatureId => featureId;

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Taxonomy TaxonomyFeatureReceiver.FeatureActivated", TaggingUtilities.ReserveTag(16861136u), TaggingUtilities.ReserveTag(16861137u), TaggingUtilities.ReserveTag(16861138u), (SPLogType)0);
		if (properties == null || properties.Feature == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(properties.Feature.DefinitionId);
		bool flag = false;
		if (val.Features[featureId] == null)
		{
			flag = true;
		}
		if (val != null)
		{
			ULS.SendTraceTag(1634165298u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Activating Taxonomy Features");
			bool createdList = false;
			CreateHiddenList(val.RootWeb, out createdList);
			if (!createdList && !flag)
			{
				TaxonomySession taxonomySession = new TaxonomySession(val);
				foreach (TermStore termStore in taxonomySession.TermStores)
				{
					termStore.UpdateUsedTermsOnSite(val);
				}
			}
			CreateFields(val);
			if (!SkipSiteBasedOnWebTemplate(val.RootWeb))
			{
				using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("Taxonomy TaxonomyFeatureReceiver.FeatureActivated->ContentTypeSync", TaggingUtilities.ReserveTag(16861139u), TaggingUtilities.ReserveTag(16861140u), TaggingUtilities.ReserveTag(16861141u), (SPLogType)0);
				if ((int)effectiveFeatureActivationPhase != 1)
				{
					bool allowUnsafeUpdates = val.RootWeb.AllowUnsafeUpdates;
					try
					{
						val.RootWeb.AllowUnsafeUpdates = true;
						MetadataHubFeatureReceiver.EnsureLogList(val.RootWeb, isApplicationLog: false);
					}
					finally
					{
						val.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
					if (!SPKillSwitch.IsActivated(new Guid("6672D31B-2777-41C7-996F-3C553ED9E94B"), "06/30/2016", "Skip activating VideoAndRichMedia feature") && !(val.WebApplication is SPAdministrationWebApplication))
					{
						ULS.SendTraceTag(36749699u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Activating Feature: VideoAndRichMedia, DocumentSet");
						if (val.Features[Microsoft.Office.Server.Internal.FeatureIds.VideoAndRichMedia] == null && val.CompatibilityLevel >= 15)
						{
							val.Features.Add(Microsoft.Office.Server.Internal.FeatureIds.VideoAndRichMedia);
						}
						if (val.Features[Microsoft.Office.Server.Internal.FeatureIds.DocumentSet] == null)
						{
							val.Features.Add(Microsoft.Office.Server.Internal.FeatureIds.DocumentSet);
						}
					}
					Syndicate(val);
					sPReliabilityMonitor2.Success();
				}
			}
		}
		sPReliabilityMonitor.Success();
	}

	private static bool SkipSiteBasedOnWebTemplate(SPWeb web)
	{
		string webTemplateConfiguration = web.WebTemplate + "#" + web.Configuration.ToString(CultureInfo.InvariantCulture);
		ULS.SendTraceTag(21525640u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "TaxonomyFeatureReceiver:SkipSiteBasedOnWebTemplate started for web {0} site {1}, template {2} configuration {3}", web.ID, web.Site.ID, web.WebTemplate, web.Configuration);
		List<string> list = new List<string>();
		list.Add("GROUP");
		list.Add("SITEPAGEPUBLISHING");
		list.Add("STS#3");
		List<string> source = list;
		bool result = false;
		string value = source.FirstOrDefault((string template) => webTemplateConfiguration.StartsWith(template, StringComparison.OrdinalIgnoreCase));
		if (!string.IsNullOrWhiteSpace(value))
		{
			result = true;
			ULS.SendTraceTag(21525641u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipped content type syndication on site {0} because its web template is {1}", web.Url, webTemplateConfiguration);
		}
		return result;
	}

	private static void CreateFields(SPSite site)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		try
		{
			_ = site.RootWeb.Fields[new Guid("{1390a86a-23da-45f0-8efe-ef36edadfb39}")];
		}
		catch (ArgumentException)
		{
			site.RootWeb.Fields.AddFieldAsXml(BuildFieldSchema(((object)(SPFieldType)3).ToString(), "TaxKeywordTaxHTField", "TaxKeywordTaxHTField", string.Empty, null, string.Empty, "{1390a86a-23da-45f0-8efe-ef36edadfb39}", string.Empty, showInViewForms: false, hidden: true, canToggleHidden: true, demoteValueIntoStream: false, bDefaultListField: false));
		}
		TaxonomyField taxonomyField = null;
		taxonomyField = site.RootWeb.Fields.CreateNewField("TaxonomyFieldType", "$Resources:osrvcore,field_KeywordsFieldName") as TaxonomyField;
		SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(FeatureIds.Taxonomy);
		if ((int)effectiveFeatureActivationPhase != 1)
		{
			Guid guid = new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}");
			if (!site.RootWeb.Fields.Contains(guid))
			{
				string text = site.RootWeb.Fields.AddFieldAsXml(BuildFieldSchema("TaxonomyFieldType", "$Resources:osrvcore,field_KeywordsFieldName", "TaxKeyword", ((SPFieldLookup)taxonomyField).LookupList, null, ((SPFieldLookup)taxonomyField).LookupWebId.ToString(), "{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}", "Term", showInViewForms: true, hidden: false, canToggleHidden: true, demoteValueIntoStream: false, bDefaultListField: true));
				taxonomyField = site.RootWeb.Fields.GetFieldByInternalName(text) as TaxonomyField;
			}
			else
			{
				taxonomyField = site.RootWeb.Fields[guid] as TaxonomyField;
			}
			if (taxonomyField != null)
			{
				((SPField)taxonomyField).OnAdded((SPAddFieldOptions)0);
				((SPField)taxonomyField).ShowInViewForms = true;
				((SPField)taxonomyField).Group = "$Resources:osrvcore,field_KeywordsGroupName";
				((SPField)taxonomyField).Description = "$Resources:osrvcore,field_KeywordsFieldDesc";
				taxonomyField.UserCreated = false;
				taxonomyField.IsKeyword = true;
				taxonomyField.AnchorId = Guid.Empty;
				((SPField)taxonomyField).AllowDeletion = true;
				((SPField)taxonomyField).Sealed = true;
				((SPField)taxonomyField).Update();
			}
		}
		SPFieldLookup val = null;
		try
		{
			SPField obj = site.RootWeb.Fields[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")];
			val = (SPFieldLookup)(object)((obj is SPFieldLookup) ? obj : null);
		}
		catch (ArgumentException)
		{
			string text2 = site.RootWeb.Fields.AddFieldAsXml(BuildFieldSchema(((object)(SPFieldType)7).ToString(), Resources.GetString("CatchAllColumnName"), "TaxCatchAll", ((SPFieldLookup)taxonomyField).LookupList, null, ((SPFieldLookup)taxonomyField).LookupWebId.ToString(), "{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}", "CatchAllData", showInViewForms: false, hidden: true, canToggleHidden: true, demoteValueIntoStream: false, bDefaultListField: false));
			SPField fieldByInternalName = site.RootWeb.Fields.GetFieldByInternalName(text2);
			val = (SPFieldLookup)(object)((fieldByInternalName is SPFieldLookup) ? fieldByInternalName : null);
			if (val != null)
			{
				val.AllowMultipleValues = true;
				((SPField)val).AllowDeletion = true;
				((SPField)val).Sealed = true;
				((SPField)val).Update();
			}
		}
		SPFieldLookup val2 = null;
		try
		{
			SPField obj2 = site.RootWeb.Fields[new Guid("{8F6B6DD8-9357-4019-8172-966FCD502ED2}")];
			val2 = (SPFieldLookup)(object)((obj2 is SPFieldLookup) ? obj2 : null);
		}
		catch (ArgumentException)
		{
			string text3 = site.RootWeb.Fields.AddFieldAsXml(BuildFieldSchema(((object)(SPFieldType)7).ToString(), Resources.GetString("CatchAllColumnName") + "1", "TaxCatchAllLabel", ((SPFieldLookup)taxonomyField).LookupList, "{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}", ((SPFieldLookup)taxonomyField).LookupWebId.ToString(), "{8F6B6DD8-9357-4019-8172-966FCD502ED2}", "CatchAllDataLabel", showInViewForms: false, hidden: true, canToggleHidden: true, demoteValueIntoStream: false, bDefaultListField: false));
			SPField fieldByInternalName2 = site.RootWeb.Fields.GetFieldByInternalName(text3);
			val2 = (SPFieldLookup)(object)((fieldByInternalName2 is SPFieldLookup) ? fieldByInternalName2 : null);
			if (val2 != null)
			{
				val2.AllowMultipleValues = true;
				((SPField)val2).AllowDeletion = true;
				((SPField)val2).Sealed = true;
				((SPField)val2).Update();
			}
		}
	}

	public static void MigrateKeywordsData(SPSite site)
	{
		if (site == null || !site.RootWeb.Exists)
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidSite"));
		}
		MigrateKeywordsDataInner(site, forceMigrate: true);
	}

	private static void MigrateKeywordsDataInner(SPSite site, bool forceMigrate)
	{
		ULS.SendTraceTag(1667314547u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Starting migration of keywords to taxonomy keywords.");
		SPField fieldByInternalName = site.RootWeb.Fields.GetFieldByInternalName("Keywords");
		if (fieldByInternalName == null)
		{
			ULS.SendTraceTag(1667314548u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not find Wss Keywords Field in site {0}.", site.Url);
			return;
		}
		ICollection<SPFieldTemplateUsage> collection = fieldByInternalName.ListsFieldUsedIn();
		SPWeb val = null;
		try
		{
			foreach (SPFieldTemplateUsage item in collection)
			{
				if (val == null || val.ID != item.WebID)
				{
					if (val != null)
					{
						val.Close();
						val = null;
					}
					val = site.OpenWeb(item.WebID);
				}
				try
				{
					SPList val2 = val.Lists[item.ListID];
					if (val2 == null)
					{
						ULS.SendTraceTag(1667314551u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not find list {0} in web {1} in site {2}.", item.ListID, item.WebID, site.Url);
					}
					else
					{
						MigrateKeywordsDataOnList(val2, forceMigrate);
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1701720113u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not find list {0} in web {1} in site {2}.  May have been deleted", item.ListID, item.WebID, site.Url);
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1701720114u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not find list {0} in web {1} in site {2}.  May have been deleted", item.ListID, item.WebID, site.Url);
				}
			}
		}
		finally
		{
			if (val != null)
			{
				val.Close();
				val = null;
			}
		}
		ULS.SendTraceTag(1667314552u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Finishing migration of keywords to taxonomy keywords.");
	}

	private static bool ContentTypeContainsCustomXsn(SPContentType contentType)
	{
		string value = contentType.XmlDocuments["http://schemas.microsoft.com/office/2006/metadata/customXsn"];
		if (!string.IsNullOrEmpty(value))
		{
			return true;
		}
		return false;
	}

	private static void MigrateKeywordsDataOnList(SPList list, bool forceMigrate)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		if ((int)list.BaseType != 1)
		{
			return;
		}
		try
		{
			ULS.SendTraceTag(1667314553u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Migrating Keywords on list {0} in web {1} in site {2}.", list.Title, list.ParentWeb.Url, list.ParentWeb.Site.Url);
			bool flag = false;
			if (!list.Fields.ContainsFieldWithStaticName("TaxKeyword"))
			{
				SPField fieldByInternalName = list.ParentWeb.Site.RootWeb.Fields.GetFieldByInternalName("TaxKeyword");
				foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
				{
					SPContentType val = item;
					if (!ContentTypeContainsCustomXsn(val))
					{
						val.FieldLinks.Add(new SPFieldLink(fieldByInternalName));
						val.Update(false, false);
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(1698065014u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Didn't add keywords field to list {0} in web {1} in site {2}.  Content type {3} had custom xsn.", list.Title, list.ParentWeb.Url, list.ParentWeb.Site.Url, val.Name);
					}
				}
				if (flag)
				{
					list.Update();
				}
			}
			if (list.ItemCount > 0 && (flag || forceMigrate))
			{
				SPQuery val2 = new SPQuery();
				val2.ViewFields = "<FieldRef Name='Keywords'/><FieldRef Name='TaxKeyword'/><FieldRef Name='TaxKeywordTaxHTField'/><FieldRef Name='TaxCatchAll'/><FieldRef Name='CheckoutUser'/>";
				val2.ViewAttributes = "Scope=\"RecursiveAll\"";
				if (!ContentIterator.UseLargeListQuerySemantics(list))
				{
					val2.Query = "<Where><And><Neq><FieldRef Name='Keywords'/><Value Type='Text'></Value></Neq><IsNotNull><FieldRef Name='Keywords'/></IsNotNull></And></Where>";
				}
				val2.Query += ContentIterator.ItemEnumerationOrderByID;
				ContentIterator.ItemProcessor itemProcessor = ProcessItem;
				ContentIterator.ItemProcessorErrorCallout errorCallout = ProcessItemError;
				itemsExamined = 0;
				itemsUpdated = 0;
				ContentIterator contentIterator = new ContentIterator();
				contentIterator.ProcessListItems(list, val2, itemProcessor, errorCallout);
				ULS.SendTraceTag(1667314554u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished Migrating Keywords on list {0} in web {1} in site {2}.", list.Title, list.ParentWeb.Url, list.ParentWeb.Site.Url);
				if (itemsExamined > 0)
				{
					ULS.SendTraceTag(1698065015u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Migrating Keywords on list {0} in web {1} in site {2}.  Examined {3} list items, updated {4}", list.Title, list.ParentWeb.Url, list.ParentWeb.Site.Url, itemsExamined, itemsUpdated);
				}
			}
			else
			{
				ULS.SendTraceTag(1698065016u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Migrating Keywords on list {0} in web {1} in site {2}.  No changes made to list.", list.Title, list.ParentWeb.Url, list.ParentWeb.Site.Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698065017u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Exception occured while updating list.  Error was {0}", ex.Message + ex.StackTrace.ToString());
		}
	}

	private static bool ProcessItemError(SPListItem item, Exception err)
	{
		ULS.SendTraceTag(1667314736u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Exception occured while processing items");
		return true;
	}

	private static void ProcessItem(SPListItem currentItem)
	{
		checked
		{
			itemsExamined++;
			try
			{
				if (!string.IsNullOrEmpty(((SPItem)currentItem)["Keywords"] as string))
				{
					itemsUpdated++;
					currentItem.SystemUpdate();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667314737u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Exception {0} occured while processing item {1}.", ex.Message + ex.StackTrace.ToString(), currentItem.Path);
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val != null)
		{
			SubscriberUtility.RemoveLogList(val.RootWeb);
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties == null || properties.Feature == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(upgradeActionName) && upgradeActionName.Equals("UpgradeKeywordsHidden"))
		{
			ULS.SendTraceTag(2418082u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Upgrading Keywords field to allow hidden");
			UpdateKeywordsCanToggleHidden(val);
			return;
		}
		ULS.SendTraceTag(1634165302u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Upgrading Taxonomy Features");
		if (((StringDictionary)(object)val.RootWeb.Properties).ContainsKey("TaxonomyHiddenList"))
		{
			val.RootWeb.Lists.Delete(new Guid(((StringDictionary)(object)val.RootWeb.Properties)["TaxonomyHiddenList"]));
		}
		bool createdList = false;
		CreateHiddenList(val.RootWeb, out createdList);
		CreateFields(val);
	}

	internal static string BuildFieldSchema(string type, string displayName, string internalName, string lookupId, string fieldRefLookupId, string webId, string fieldId, string showField, bool showInViewForms, bool hidden, bool canToggleHidden, bool demoteValueIntoStream, bool bDefaultListField)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("Type", type);
		xmlElement.SetAttribute("DisplayName", displayName);
		xmlElement.SetAttribute("StaticName", internalName);
		xmlElement.SetAttribute("Name", internalName);
		xmlElement.SetAttribute("ID", fieldId);
		xmlElement.SetAttribute("ShowInViewForms", showInViewForms ? "TRUE" : "FALSE");
		if (bDefaultListField)
		{
			xmlElement.SetAttribute("DefaultListField", "TRUE");
		}
		if (!string.IsNullOrEmpty(lookupId))
		{
			xmlElement.SetAttribute("List", lookupId);
		}
		if (!string.IsNullOrEmpty(webId))
		{
			xmlElement.SetAttribute("WebId", webId);
		}
		xmlElement.SetAttribute("Required", "FALSE");
		xmlElement.SetAttribute("Hidden", hidden ? "TRUE" : "FALSE");
		xmlElement.SetAttribute("CanToggleHidden", canToggleHidden ? "TRUE" : "FALSE");
		if (!string.IsNullOrEmpty(showField))
		{
			xmlElement.SetAttribute("ShowField", showField);
		}
		if (!string.IsNullOrEmpty(fieldRefLookupId))
		{
			xmlElement.SetAttribute("FieldRef", fieldRefLookupId);
		}
		if (demoteValueIntoStream)
		{
			xmlElement.SetAttribute("ForcePromoteDemote", "TRUE");
		}
		return xmlElement.OuterXml;
	}

	internal static bool EnsureHiddenListFieldsIndexed(SPList list)
	{
		bool flag = true;
		string[] taxonomyHiddenListFieldNamesToIndex = TaxonomyHiddenListFieldNamesToIndex;
		foreach (string fieldName in taxonomyHiddenListFieldNamesToIndex)
		{
			flag = flag && ContentIterator.EnsureFieldIndexedEx(list, fieldName, deferIndexCreation: true) != false;
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "60a78eb8-8c62-4e05-afb8-511fc399c081" })]
	internal static SPList CreateHiddenList(SPWeb web, out bool createdList)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(947531825u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Creating taxonomy hidden list");
		SPList val = null;
		createdList = false;
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		web.AllowUnsafeUpdates = true;
		SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(FeatureIds.Taxonomy);
		try
		{
			val = web.Lists["TaxonomyHiddenList"];
			if (!((StringDictionary)(object)web.Properties).ContainsKey("TaxonomyHiddenList") || ((StringDictionary)(object)web.Properties)["TaxonomyHiddenList"] != val.ID.ToString())
			{
				((StringDictionary)(object)web.Properties)["TaxonomyHiddenList"] = val.ID.ToString();
				web.Properties.Update();
			}
			if ((int)effectiveFeatureActivationPhase != 1)
			{
				SetHiddenListPermissions(web, val);
				createdList = true;
			}
		}
		catch (ArgumentException)
		{
			if (val == null)
			{
				Guid guid = web.Lists.Add("TaxonomyHiddenList", Resources.GetString("HiddenListDesc"), (SPListTemplateType)100);
				SPList val2 = web.Lists[guid];
				try
				{
					val2.Fields.Add("IdForTermStore", (SPFieldType)2, false);
					val2.Fields.Add("IdForTerm", (SPFieldType)2, true);
					val2.Fields.Add("IdForTermSet", (SPFieldType)2, true);
					val2.Fields.Add("Term", (SPFieldType)2, false);
					val2.Fields.Add("Path", (SPFieldType)2, false);
					val2.Fields.Add("CatchAllData", (SPFieldType)2, false);
					val2.Fields.Add("CatchAllDataLabel", (SPFieldType)2, false);
					foreach (SPLanguage item in (SPBaseCollection)SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel))
					{
						SPLanguage val3 = item;
						string text = val3.LCID.ToString(CultureInfo.InvariantCulture);
						val2.Fields.Add("Term" + text, (SPFieldType)2, false);
						val2.Fields.Add("Path" + text, (SPFieldType)2, false);
					}
					val2.Hidden = true;
					val2.EnableDeployWithDependentList = false;
					val2.EnableFolderCreation = false;
					val2.EnableSchemaCaching = true;
					val2.RootWebOnly = true;
					val2.AllowDeletion = false;
					val2.Update();
					if ((int)effectiveFeatureActivationPhase != 1)
					{
						SetHiddenListPermissions(web, val2);
					}
					createdList = true;
				}
				catch (Exception)
				{
					val2.Delete();
					throw;
				}
				if (((StringDictionary)(object)web.Properties).ContainsKey("TaxonomyHiddenList"))
				{
					if (((StringDictionary)(object)web.Properties)["TaxonomyHiddenList"] != guid.ToString())
					{
						val2.Delete();
						val = TaxonomyField.GetLookupList(web.Site);
					}
				}
				else
				{
					((StringDictionary)(object)web.Properties).Add("TaxonomyHiddenList", guid.ToString());
					web.Properties.Update();
					ULS.SendTraceTag(947531826u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Created taxonomy hidden list");
				}
				val = web.Lists[guid];
			}
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return val;
	}

	private static void SetHiddenListPermissions(SPWeb web, SPList newList)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_013b: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		((SPSecurableObject)newList).BreakRoleInheritance(false);
		string value = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
		SPRoleDefinition val = null;
		try
		{
			val = web.RoleDefinitions.GetByType((SPRoleType)2);
		}
		catch (ArgumentException)
		{
			val = new SPRoleDefinition();
			val.Name = Resources.GetString("ReaderRoleName");
			val.Description = Resources.GetString("ReaderRoleDescription");
			val.BasePermissions = (SPBasePermissions)4611686224787345505L;
			web.RoleDefinitions.Add(val);
			try
			{
				val = web.RoleDefinitions[Resources.GetString("ReaderRoleName")];
			}
			catch (SPException)
			{
				ULS.SendTraceTag(1684631863u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Cannot add new reader role to hidden list");
				val = null;
			}
		}
		if (val != null)
		{
			if (web.Site.WebApplication.UseClaimsAuthentication)
			{
				SPClaim val2 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
				string text = SPClaimProviderManager.Local.EncodeClaim(val2);
				SPRoleAssignment val3 = new SPRoleAssignment(text, string.Empty, string.Empty, string.Empty);
				val3.RoleDefinitionBindings.Add(val);
				((SPSecurableObject)newList).RoleAssignments.AddToCurrentScopeOnly(val3);
			}
			else
			{
				try
				{
					SPRoleAssignment val4 = new SPRoleAssignment(value, string.Empty, value, string.Empty);
					val4.RoleDefinitionBindings.Add(val);
					((SPSecurableObject)newList).RoleAssignments.AddToCurrentScopeOnly(val4);
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(1718969136u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to add role assignments to the taxonomy list on web {0}.  Error was {1}.", web.Url, ((object)ex4).ToString());
				}
			}
		}
		newList.AllowEveryoneViewItems = true;
		newList.AnonymousPermMask64 = (SPBasePermissions)1;
		newList.Update();
	}

	private static void Syndicate(SPSite site)
	{
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			using Subscriber subscriber = new Subscriber();
			subscriber.ProcessSite(site);
		});
	}

	private static void UpdateKeywordsCanToggleHidden(SPSite site)
	{
		//IL_003e: Expected O, but got Unknown
		try
		{
			Guid guid = new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}");
			if (site.RootWeb.AvailableFields.Contains(guid))
			{
				SPField val = site.RootWeb.AvailableFields[guid];
				if (val != null)
				{
					CommonUtilities.SetCanToggleHidden(val, canToggleHidden: true);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2418083u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Unable to find or update the keywords field: " + ((object)ex2).ToString());
		}
	}
}
