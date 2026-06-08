using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery;

internal class SiteRetentionFeatureReceiver : SPFeatureReceiver
{
	private const int PolicyEventListTemplate = 1325;

	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(((object)this).GetType());
			}
			return log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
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
		Uri uri = new Uri(val.Url);
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(val.RootWeb);
		if (policyCenterUrl != null)
		{
			Uri uri2 = null;
			try
			{
				uri2 = new Uri(policyCenterUrl);
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(9205019u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Policy center with ill formatted url {0} will be replaced by {1}. Exception: {2}", policyCenterUrl, val.Url, ex.ToString());
			}
			if (uri2 != null)
			{
				if (uri2 != uri)
				{
					if (SPSite.Exists(uri2))
					{
						ULS.SendTraceTag(4485188u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating policy center. It already exists at: {0}", policyCenterUrl);
						throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyCenterAlreadyExists, policyCenterUrl));
					}
					ULS.SendTraceTag(9205020u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Non existed Policy center url at: {0} will be overwrote by {1}.", policyCenterUrl, val.Url);
				}
				else
				{
					ULS.SendTraceTag(9205021u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Policy center with same url already exists at: {0}", policyCenterUrl);
				}
			}
		}
		ULS.SendTraceTag(4485189u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Creating policy center at: {0}", policyCenterUrl);
		try
		{
			SPComplianceUtility.SetPolicyCenterUrl(val, uri);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4334032u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating policy center url during SiteLevelPolicy feature activation: {0}", ex2.ToString());
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_UrlSetError));
		}
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(val.EventReceivers, typeof(SiteLevelPolicySiteEventReceiver).Name, typeof(SiteLevelPolicySiteEventReceiver), (SPEventReceiverType)201, 65535, (SPEventReceiverSynchronization)1);
		using (SPPolicyStore sPPolicyStore = new SPPolicyStore(val.RootWeb))
		{
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(sPPolicyStore.PolicyDefinitionsList.EventReceivers, typeof(SiteLevelPolicyItemEventReceiver).Name, typeof(SiteLevelPolicyItemEventReceiver), (SPEventReceiverType)3, 4000, (SPEventReceiverSynchronization)1);
			try
			{
				CreateSampleItems(sPPolicyStore, val);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(4543758u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating sample items for policy center: {0}", ex3.ToString());
			}
		}
		using (SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(val.RootWeb))
		{
			try
			{
				sPDarTaskStore.InitializeDarTaskAggregate();
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(4806428u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating Dar Task Aggregate items for policy center: {0}", ex4.ToString());
			}
		}
		ResetNavBars(val);
		RegisterItemDeletingEventReceivers(val);
		SetNoCrawlForSite(val);
		CreateIndexesOnEventList(val);
		SPWeb rootWeb = val.RootWeb;
		if (rootWeb.Properties != null)
		{
			if (((StringDictionary)(object)rootWeb.Properties).ContainsKey(SPComplianceConstants.TenantPolicyBindingScopeNameFixed))
			{
				((StringDictionary)(object)rootWeb.Properties)[SPComplianceConstants.TenantPolicyBindingScopeNameFixed] = "1";
			}
			else
			{
				((StringDictionary)(object)rootWeb.Properties).Add(SPComplianceConstants.TenantPolicyBindingScopeNameFixed, "1");
			}
			rootWeb.Properties.Update();
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties == null || properties.Feature == null || properties.Feature.Parent == null || upgradeActionName == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			Log.ErrorTag(9315529u, upgradeActionName + ": Feature parent site is null");
			return;
		}
		if (val.RootWeb == null)
		{
			Log.ErrorTag(9315530u, upgradeActionName + ": Feature parent site RootWeb is null.");
			return;
		}
		switch (upgradeActionName)
		{
		case "UpgradeNavBars":
			ResetNavBars(val);
			break;
		case "DeleteOldPages":
		{
			SPWeb rootWeb = val.RootWeb;
			Log.InfoTag(9315531u, "Running DeleteOldPages upgrade action: deleting file.");
			string[] array = ParseParameterIntoArray(parameters["FilesToDelete"]);
			string[] array2 = array;
			foreach (string text in array2)
			{
				SPFile file = rootWeb.GetFile(text);
				if (file != null && file.Exists)
				{
					file.Delete();
					Log.InfoTag(9315532u, "File deleted: {0}", new object[1] { file.Url });
				}
			}
			Log.InfoTag(9315533u, "Finished running DeleteOldPages upgrade action: deleting file.");
			break;
		}
		case "RegisterEventReceivers":
			RegisterItemDeletingEventReceivers(val);
			break;
		case "FixListIdsForDependentLookupField":
			FixListIdsForDependentLookupField(val);
			break;
		case "SetNoCrawlForSite":
			SetNoCrawlForSite(val);
			break;
		case "ChangePolicyBindingIndex":
			ChangePolicyBindingIndexAndBackFill(val);
			break;
		case "FixListIdForAssociationList":
			FixListIdForAssociationList(val);
			break;
		case "AddEventList":
			CreateEventList(val.RootWeb);
			break;
		case "AddEventListFields":
			AddEventListFields(val.RootWeb);
			break;
		case "FixEventList":
			FixEventList(val.RootWeb);
			break;
		case "EnableVersionForPolicyRule":
			EnableVersionForPolicyRule(val.RootWeb);
			break;
		case "ChangeScopeNameToSiteId":
			ChangeScopeNameToSiteId(val);
			break;
		}
	}

	internal void RegisterItemDeletingEventReceivers(SPSite site)
	{
		if (!SPGlobal.IsSPO)
		{
			using (SPPolicyStore sPPolicyStore = new SPPolicyStore(site.RootWeb))
			{
				RegisterItemDeletingEventReceiver(sPPolicyStore.PolicyDefinitionsList.EventReceivers, typeof(PolicyDefinitionListEventReceiver));
				RegisterItemDeletingEventReceiver(sPPolicyStore.PolicyBindingsList.EventReceivers, typeof(PolicyBindingListEventReceiver));
			}
		}
	}

	internal void RegisterItemDeletingEventReceiver(SPEventReceiverDefinitionCollection eventReceivers, Type receiverType)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		bool flag = false;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Class == receiverType.FullName)
			{
				flag = true;
				Log.InfoTag(17429275u, receiverType.Name + " already exists.");
				break;
			}
		}
		if (!flag)
		{
			Log.InfoTag(17429276u, "Adding " + receiverType.Name);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, receiverType.Name, receiverType, (SPEventReceiverType)3, 10000);
		}
	}

	private void CreateIndexesOnEventList(SPSite site)
	{
		try
		{
			SPList list = null;
			EcmCommonUrls.TryGetList(site.RootWeb, EcmCommonUrls.Id.PolicyEventList, out list);
			if (list != null)
			{
				EnsureIndex(list, SPBuiltInFieldId.Created);
				EnsureIndex(list, SPBuiltInFieldId.Modified);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21858268u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating indexes on event list for policy center: {0}", ex.ToString());
		}
	}

	public void CreateEventList(SPWeb web)
	{
		try
		{
			SPList list = null;
			EcmCommonUrls.TryGetList(web, EcmCommonUrls.Id.PolicyEventList, out list);
			if (list == null)
			{
				ULS.SendTraceTag(22386762u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Creating event list for policy center: {0}", web.Url);
				Guid guid = web.Lists.Add(SPUtility.GetLocalizedString("$Resources:dlccore,PolicyEventListInstance_Title;", (string)null, web.Language), SPUtility.GetLocalizedString("$Resources:dlccore,PolicyEventListInstance_Title;", (string)null, web.Language), EcmCommonUrls.GetUrl(web, EcmCommonUrls.Id.PolicyEventList), IPFeatureIds.SiteLevelPolicy.ToString(), 1325, "100");
				list = web.Lists[guid];
				EnsureIndex(list, SPBuiltInFieldId.Created);
				EnsureIndex(list, SPBuiltInFieldId.Modified);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22386763u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating event list for policy center: {0}. Exception {1}", web.Url, ex.ToString());
			Log.ErrorTag(22386764u, "Error creating policy event list");
		}
	}

	public void AddEventListFields(SPWeb web)
	{
		try
		{
			ULS.SendTraceTag(22684034u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Adding policy event type id and/or event query fields to policy center: {0}.", web.Url);
			SPList list = null;
			EcmCommonUrls.TryGetList(web, EcmCommonUrls.Id.PolicyEventList, out list);
			if (list != null)
			{
				if (!list.Fields.ContainsFieldWithStaticName(PolicyEventInternalNames.PolicyEventTypeId))
				{
					list.Fields.Add(SPUtility.GetLocalizedString("$Resources:dlccore,PE_PolicyEventTypeId;", (string)null, web.Language), (SPFieldType)2, false);
				}
				if (!list.Fields.ContainsFieldWithStaticName(PolicyEventInternalNames.PolicyEventAssetIdQuery))
				{
					list.Fields.Add(SPUtility.GetLocalizedString("$Resources:dlccore,PE_EventAssetIdQuery;", (string)null, web.Language), (SPFieldType)3, false);
				}
				if (list.Fields.ContainsFieldWithStaticName(PolicyEventInternalNames.PolicyEventTag))
				{
					SPField fieldByInternalName = list.Fields.GetFieldByInternalName(PolicyEventInternalNames.PolicyEventTag);
					fieldByInternalName.Type = (SPFieldType)3;
					fieldByInternalName.Update();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22684035u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating adding policy event type id and/or event query fields to policy center: {0}. Exception {1}", web.Url, ex.ToString());
			Log.ErrorTag(22684036u, "Error adding policy event type and/or event query to policy event list");
		}
	}

	public void FixEventList(SPWeb web)
	{
		try
		{
			SPList list = null;
			EcmCommonUrls.TryGetList(web, EcmCommonUrls.Id.PolicyEventList, out list);
			if (list != null)
			{
				ULS.SendTraceTag(23094090u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Removing existing event list for policy center: {0}", web.Url);
				if (!list.AllowDeletion)
				{
					list.AllowDeletion = true;
					list.Update();
				}
				if (EcmCommonUrls.TryGetList(web, EcmCommonUrls.Id.PolicyEventList, out list))
				{
					list.Delete();
				}
			}
			ULS.SendTraceTag(23094091u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Recreating event list for policy center: {0}", web.Url);
			Guid guid = web.Lists.Add(SPUtility.GetLocalizedString("$Resources:dlccore,PolicyEventListInstance_Title;", (string)null, web.Language), SPUtility.GetLocalizedString("$Resources:dlccore,PolicyEventListInstance_Title;", (string)null, web.Language), EcmCommonUrls.GetUrl(web, EcmCommonUrls.Id.PolicyEventList), IPFeatureIds.SiteLevelPolicy.ToString(), 1325, "100");
			list = web.Lists[guid];
			EnsureIndex(list, SPBuiltInFieldId.Created);
			EnsureIndex(list, SPBuiltInFieldId.Modified);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23094092u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error fixing eventlist in policy center: {0}. Exception {1}", web.Url, ex.ToString());
			Log.ErrorTag(23094093u, $"Error adding policy event type and/or event query to policy event list. Exception {ex.ToString()}");
		}
	}

	public void EnableVersionForPolicyRule(SPWeb web)
	{
		try
		{
			SPList list = null;
			EcmCommonUrls.TryGetList(web, EcmCommonUrls.Id.PolicyRuleList, out list);
			if (list != null)
			{
				ULS.SendTraceTag(24654597u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Enable Version for Policy rule list in policy center: {0}", web.Url);
				if (!list.EnableVersioning)
				{
					list.EnableVersioning = true;
					list.Update();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654598u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Enable Version for Policy rule list in policy center: {0}. Exception {1}", web.Url, ex.ToString());
			Log.ErrorTag(24654599u, $"Error Enable Version for Policy rule list. Exception {ex.ToString()}");
		}
	}

	private static void EnsureIndex(SPList list, Guid fieldId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SPField val = list.Fields[fieldId];
		if (val == null)
		{
			return;
		}
		bool flag = false;
		foreach (SPFieldIndex item in (SPBaseCollection)list.FieldIndexes)
		{
			SPFieldIndex val2 = item;
			if (val2.FieldCount == 1 && val2.GetField(0).Equals(val.Id))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(21858269u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Adding index for {0} field", val.InternalName);
			list.FieldIndexes.Add(val);
			list.Update();
		}
	}

	private static void CreateSampleItems(SPPolicyStore store, SPSite site)
	{
		Guid policyId = CreateSampleDefinition(store, SPUtility.GetLocalizedString("$Resources:dlccore,PolicyDefinitionListInstance_SampleItem1Name;", (string)null, site.RootWeb.Language), SPUtility.GetLocalizedString("$Resources:dlccore,PolicyDefinitionListInstance_SampleItem1Description;", (string)null, site.RootWeb.Language));
		CreatePolicyRule(store, policyId, SPUtility.GetLocalizedString("$Resources:dlccore,PolicyRuleListInstance_SampleItem1Name;", (string)null, site.RootWeb.Language), 5, isDefault: true);
		CreatePolicyRule(store, policyId, SPUtility.GetLocalizedString("$Resources:dlccore,PolicyRuleListInstance_SampleItem2Name;", (string)null, site.RootWeb.Language), 3, isDefault: false);
		CreatePolicyRule(store, policyId, SPUtility.GetLocalizedString("$Resources:dlccore,PolicyRuleListInstance_SampleItem3Name;", (string)null, site.RootWeb.Language), 1, isDefault: false);
		Guid policyId2 = CreateSampleDefinition(store, SPUtility.GetLocalizedString("$Resources:dlccore,PolicyDefinitionListInstance_SampleItem2Name;", (string)null, site.RootWeb.Language), SPUtility.GetLocalizedString("$Resources:dlccore,PolicyDefinitionListInstance_SampleItem2Description;", (string)null, site.RootWeb.Language));
		CreatePolicyRule(store, policyId2, SPUtility.GetLocalizedString("$Resources:dlccore,PolicyRuleListInstance_SampleItem4Name;", (string)null, site.RootWeb.Language), 5, isDefault: true);
	}

	private static void CreatePolicyRule(SPPolicyStore store, Guid policyId, string name, int years, bool isDefault)
	{
		PolicyRule policyRule = new PolicyRule();
		policyRule.Name = name;
		policyRule.Actions = new List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>
		{
			new SPRecycleAction()
		};
		policyRule.Condition = new QueryPredicate(new GreaterThanPredicate(new Property("Item.ModifiedAgeInYears", typeof(int)), new List<string> { years.ToString(CultureInfo.InvariantCulture) }));
		PolicyRule policyRule2 = policyRule;
		SPPolicyRule sPPolicyRule = SPPolicyStore.CreatePolicyRule();
		sPPolicyRule.Rule = policyRule2;
		sPPolicyRule.Name = policyRule2.Name;
		sPPolicyRule.PolicyDefinitionConfigId = policyId;
		sPPolicyRule.Scenario = PolicyScenario.Retention;
		sPPolicyRule.Source = PolicySource.Local;
		sPPolicyRule.Workload = Workload.SharePoint;
		store.UpdatePolicyRule(sPPolicyRule);
		if (isDefault)
		{
			SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)store.GetPolicyDefinition(policyId);
			sPPolicyDefinition.DefaultPolicyRuleConfigId = sPPolicyRule.Identity;
			store.UpdatePolicyDefinition(sPPolicyDefinition);
		}
	}

	private static Guid CreateSampleDefinition(SPPolicyStore store, string name, string description)
	{
		SPPolicyDefinition sPPolicyDefinition = SPPolicyStore.CreatePolicyDefinition();
		sPPolicyDefinition.Identity = Guid.NewGuid();
		sPPolicyDefinition.WhenCreatedUTC = DateTime.UtcNow;
		sPPolicyDefinition.WhenChangedUTC = DateTime.UtcNow;
		sPPolicyDefinition.Mode = Mode.Enforce;
		sPPolicyDefinition.Name = name;
		sPPolicyDefinition.Source = PolicySource.Local;
		sPPolicyDefinition.Description = description;
		store.UpdatePolicyDefinition(sPPolicyDefinition);
		return sPPolicyDefinition.Identity;
	}

	private void ResetNavBars(SPSite site)
	{
		if (site == null || site.Url == null || site.RootWeb == null)
		{
			string text = ((site == null) ? "site is null." : ((site.Url != null) ? "site rootweb is null." : "site url is null."));
			Log.ErrorTag(9315534u, text);
			return;
		}
		Log.InfoTag(9315535u, "Start upgrading the Compliance Policy Center site collection with url: {0}", new object[1] { site.Url });
		SPNavigationNodeCollection quickLaunch = site.RootWeb.Navigation.QuickLaunch;
		Log.InfoTag(9315536u, "Start deleting old quick launch nodes.");
		DeleteQuickLaunchNodes(quickLaunch);
		uint lCID = (uint)site.RootWeb.UICulture.LCID;
		string serverRelativeUrl = site.RootWeb.ServerRelativeUrl;
		SPNavigationNode[] array = null;
		array = (SPNavigationNode[])(object)((!SPGlobal.IsSPO) ? new SPNavigationNode[7] : new SPNavigationNode[4]);
		Log.InfoTag(9315537u, "Constructing new nodes.");
		array[0] = CreateNavNode("CompliancePolicyNavDeletionHome", "DeletionPolicies.aspx", lCID, serverRelativeUrl);
		array[1] = CreateNavNode("RetentionPolicyNavPoliciesHome", "DefinitionsModule.aspx", lCID, serverRelativeUrl);
		array[2] = CreateNavNode("RetentionPolicyNavTemplateAssignmentHome", "TemplateAssociations.aspx?FilterField1=PolicyAssociationType&FilterValue1=SPTemplate", lCID, serverRelativeUrl);
		array[3] = CreateNavNode("RetentionPolicyNavSiteAssignmentHome", "SiteAssociations.aspx?FilterField1=PolicyAssociationType&FilterValue1=SPSiteCollection", lCID, serverRelativeUrl);
		Log.InfoTag(9315538u, "Adding top level nodes.");
		quickLaunch.AddAsFirst(array[0]);
		Log.InfoTag(9315539u, "Adding child nodes.");
		array[0].Children.AddAsFirst(array[1]);
		array[0].Children.Add(array[2], array[1]);
		array[0].Children.AddAsLast(array[3]);
		if (!SPGlobal.IsSPO)
		{
			array[4] = CreateNavNode("CompliancePolicyNavDLPHome", "DLPPolicies.aspx", lCID, serverRelativeUrl);
			array[5] = CreateNavNode("CompliancePolicyNavDLPManagement", "DLPManagement.aspx", lCID, serverRelativeUrl);
			array[6] = CreateNavNode("CompliancePolicyNavDLPAssignments", "DLPBindings.aspx", lCID, serverRelativeUrl);
			quickLaunch.AddAsLast(array[4]);
			array[4].Children.AddAsFirst(array[5]);
			array[4].Children.AddAsLast(array[6]);
		}
		Log.InfoTag(9315540u, "Refreshing node status.");
		SPNavigationNode[] array2 = array;
		foreach (SPNavigationNode val in array2)
		{
			val.Update();
		}
		site.RootWeb.Update();
		Log.InfoTag(9315541u, "Finished upgrading the Compliance Policy Center site collection with url: {0}", new object[1] { site.Url });
	}

	private SPNavigationNode CreateNavNode(string resName, string pageurl, uint lcid, string relativeUrl)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		string localizedString = SPUtility.GetLocalizedString("$Resources:dlccore," + resName + ";", (string)null, lcid);
		string text = SPUrlUtility.CombineUrl(relativeUrl, HttpEncodingUtility.UrlPathEncode(pageurl));
		return new SPNavigationNode(localizedString, text);
	}

	private void DeleteQuickLaunchNodes(SPNavigationNodeCollection allNodes)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		List<SPNavigationNode> list = new List<SPNavigationNode>();
		foreach (SPNavigationNode item2 in (SPBaseCollection)allNodes)
		{
			SPNavigationNode item = item2;
			list.Add(item);
		}
		list.ForEach(delegate(SPNavigationNode node)
		{
			if (node.Children != null && ((SPBaseCollection)node.Children).Count != 0)
			{
				Log.InfoTag(9315542u, "Deleting child nodes of node \"{0}\" with url: {1}", new object[2] { node.Title, node.Url });
				DeleteQuickLaunchNodes(node.Children);
			}
			Log.InfoTag(9315543u, "Deleting node \"{0}\" with url: {1}", new object[2] { node.Title, node.Url });
			allNodes.Delete(node);
		});
	}

	private string[] ParseParameterIntoArray(string parameter)
	{
		string[] array = null;
		if (!string.IsNullOrEmpty(parameter))
		{
			array = parameter.Trim().Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
		}
		return array;
	}

	internal void FixListIdsForDependentLookupField(SPSite site)
	{
		try
		{
			ULS.SendTraceTag(18958104u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start SiteRetentionFeature upgrade for at: {0}", site.Url);
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(site.RootWeb);
			SPList policyBindingsList = sPPolicyStore.PolicyBindingsList;
			SPList policyDefinitionsList = sPPolicyStore.PolicyDefinitionsList;
			SPList policyRulesList = sPPolicyStore.PolicyRulesList;
			SPList policyAssociationsList = sPPolicyStore.PolicyAssociationsList;
			SPField obj = policyBindingsList.Fields[IPFieldIds.PolicyBinding_PolicyId];
			SPFieldLookup val = (SPFieldLookup)(object)((obj is SPFieldLookup) ? obj : null);
			if (val != null)
			{
				val.LookupList = policyDefinitionsList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				((SPField)val).Update();
			}
			else
			{
				ULS.SendTraceTag(18958105u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error set the List for  PolicyBinding_PolicyId");
			}
			SPField obj2 = policyBindingsList.Fields[IPFieldIds.PolicyBinding_RuleId];
			SPFieldLookup val2 = (SPFieldLookup)(object)((obj2 is SPFieldLookup) ? obj2 : null);
			if (val2 != null)
			{
				val2.LookupList = policyRulesList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				((SPField)val2).Update();
			}
			else
			{
				ULS.SendTraceTag(18958106u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error set the List for  PolicyBinding_RuleId at: {0}", site.Url);
			}
			SPField obj3 = policyBindingsList.Fields[IPFieldIds.PolicyBinding_AssociationId];
			SPFieldLookup val3 = (SPFieldLookup)(object)((obj3 is SPFieldLookup) ? obj3 : null);
			if (val3 != null)
			{
				val3.LookupList = policyAssociationsList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				((SPField)val3).Update();
			}
			else
			{
				ULS.SendTraceTag(18958107u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error set the List for  PolicyBinding_AssociationId at: {0}", site.Url);
			}
			SPField obj4 = policyDefinitionsList.Fields[IPFieldIds.PolicyDefinition_RuleId];
			SPFieldLookup val4 = (SPFieldLookup)(object)((obj4 is SPFieldLookup) ? obj4 : null);
			if (val4 != null)
			{
				val4.LookupList = policyRulesList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				((SPField)val4).Update();
			}
			else
			{
				ULS.SendTraceTag(18958108u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error set the List for  PolicyDefinition_RuleId at: {0}", site.Url);
			}
			SPField obj5 = policyRulesList.Fields[IPFieldIds.RulePolicyId];
			SPFieldLookup val5 = (SPFieldLookup)(object)((obj5 is SPFieldLookup) ? obj5 : null);
			if (val5 != null)
			{
				val5.LookupList = policyDefinitionsList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				((SPField)val5).Update();
			}
			else
			{
				ULS.SendTraceTag(18958109u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error set the List for  Rule_PolicyId at: {0}", site.Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18958110u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Fix the field schema for policy center Site: {0}, Exception: {1}", site.Url, ex.ToString());
			Log.ErrorTag(18958111u, "Error Fix the field schema");
		}
	}

	internal void FixListIdForAssociationList(SPSite site)
	{
		try
		{
			ULS.SendTraceTag(22062048u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start SiteRetentionFeature upgrade for at: {0}", site.Url);
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(site.RootWeb);
			SPList policyDefinitionsList = sPPolicyStore.PolicyDefinitionsList;
			string text = policyDefinitionsList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			SPList policyAssociationsList = sPPolicyStore.PolicyAssociationsList;
			SPField obj = policyAssociationsList.Fields[IPFieldIds.PolicyDefinitionIds];
			SPFieldLookup val = (SPFieldLookup)(object)((obj is SPFieldLookup) ? obj : null);
			if (val != null && string.Compare(val.LookupList, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				val.LookupList = text;
				((SPField)val).Update();
			}
			SPField obj2 = policyAssociationsList.Fields[IPFieldIds.PolicyAssociation_DefaultPolicyDefinitionId];
			SPFieldLookup val2 = (SPFieldLookup)(object)((obj2 is SPFieldLookup) ? obj2 : null);
			if (val2 != null && string.Compare(val2.LookupList, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				val2.LookupList = text;
				((SPField)val2).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22062049u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Fix the field schema for policy center Site: {0}, Exception: {1}", site.Url, ex.ToString());
			Log.ErrorTag(22062050u, "Error Fix the field schema");
		}
	}

	internal void SetNoCrawlForSite(SPSite site)
	{
		try
		{
			ULS.SendTraceTag(21496545u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start SiteRetentionFeature upgrade for NoCrawl at: {0}", site.Url);
			SPWeb rootWeb = site.RootWeb;
			if (!rootWeb.NoCrawl)
			{
				site.RootWeb.NoCrawl = true;
				site.RootWeb.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21496546u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Set the NoCrawl for policy center Site: {0}, Exception: {1}", site.Url, ex.ToString());
			Log.ErrorTag(21496547u, "Error Set the NoCrawl");
		}
	}

	internal void ChangePolicyBindingIndexAndBackFill(SPSite policySite)
	{
		//IL_01a9: Expected O, but got Unknown
		//IL_0319: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		SPWeb rootWeb = policySite.RootWeb;
		bool flag = false;
		ULS.SendTraceTag(21845143u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start SiteRetentionFeature upgrade for at: {0}", policySite.Url);
		try
		{
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(rootWeb);
			SPList policyBindingsList = sPPolicyStore.PolicyBindingsList;
			if (policyBindingsList != null)
			{
				SPField val = policyBindingsList.Fields[IPFieldIds.PolicyBinding_ScopeName];
				if (val == null)
				{
					string text = "Cannot  not find scopeName field  " + policyBindingsList.RootFolderUrl;
					throw new SPException(text);
				}
				if (!val.Indexed)
				{
					val.Indexed = true;
					val.Update();
				}
				string text2 = "<Where><Gt><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">0</Value></Gt></Where>";
				uint rowLimit = 1000u;
				int num = 2000;
				SPQuery val2 = new SPQuery();
				val2.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"PolicyWorkLoad\"/><FieldRef Name=\"PolicyScope\"/><FieldRef Name=\"PolicyScopeName\"/>";
				val2.RowLimit = rowLimit;
				val2.ViewAttributes = "Scope=\"Recursive\"";
				text2 += "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" Ascending=\"FALSE\"/></OrderBy>";
				val2.Query = text2;
				int num2 = 0;
				while (!flag)
				{
					try
					{
						SPListItemCollection items = policyBindingsList.GetItems(val2);
						num2++;
						if (num2 > num)
						{
							string text = "Not finish to process the container from scope  " + policyBindingsList.RootFolderUrl;
							ULS.SendTraceTag(21845144u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
						}
						else if (((SPBaseCollection)items).Count > 0)
						{
							foreach (SPListItem item in (SPBaseCollection)items)
							{
								SPListItem val3 = item;
								string text3 = (string)((SPItem)val3)["PolicyScope"];
								string value = (string)((SPItem)val3)["PolicyWorkLoad"];
								if (string.IsNullOrEmpty(text3))
								{
									continue;
								}
								bool flag2 = false;
								try
								{
									if (!string.IsNullOrEmpty(value) && SPComplianceUtility.GetEnumValueFromListItem<Workload>(value) == Workload.ModernGroup)
									{
										flag2 = true;
									}
								}
								catch (SPException ex)
								{
									SPException ex2 = ex;
									string text = "Failed resolve the workload " + policyBindingsList.RootFolderUrl + " Error " + ((object)ex2).ToString();
									ULS.SendTraceTag(22062051u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, text);
									flag2 = false;
								}
								if (flag2)
								{
									if (text3.StartsWith("[SharePoint]", StringComparison.OrdinalIgnoreCase))
									{
										text3 = text3.Replace("[SharePoint]", "");
									}
									if (text3 == "All")
									{
										val3[IPFieldIds.PolicyBinding_ScopeName] = "All";
										((SPItem)val3).Update();
									}
									continue;
								}
								if (text3 == "All")
								{
									val3[IPFieldIds.PolicyBinding_ScopeName] = "All";
								}
								else
								{
									try
									{
										SPContainerId sPContainerId = SPContainerId.Create(text3);
										val3[IPFieldIds.PolicyBinding_ScopeName] = sPContainerId.SiteUrl;
									}
									catch (SPPerObjectPolicyException ex3)
									{
										ULS.SendTraceTag(21845145u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed Get the container from scope  " + policyBindingsList.RootFolderUrl + "scope " + text3 + " Error " + ((object)ex3).ToString());
									}
								}
								((SPItem)val3).Update();
							}
							val2.ListItemCollectionPosition = items.ListItemCollectionPosition;
							if (val2.ListItemCollectionPosition != null)
							{
								continue;
							}
							flag = true;
						}
						else
						{
							flag = true;
						}
					}
					catch (SPException ex4)
					{
						SPException ex5 = ex4;
						string text = "Failed Fix the Policy Binding list " + policyBindingsList.RootFolderUrl + " Error " + ((object)ex5).ToString();
						ULS.SendTraceTag(21845146u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, text);
					}
					break;
				}
				if (flag && rootWeb.Properties != null)
				{
					if (((StringDictionary)(object)rootWeb.Properties).ContainsKey(SPComplianceConstants.TenantPolicyBindingScopeNameFixed))
					{
						((StringDictionary)(object)rootWeb.Properties)[SPComplianceConstants.TenantPolicyBindingScopeNameFixed] = "1";
					}
					else
					{
						((StringDictionary)(object)rootWeb.Properties).Add(SPComplianceConstants.TenantPolicyBindingScopeNameFixed, "1");
					}
					rootWeb.Properties.Update();
				}
			}
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(21845147u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Fix the field schema for policy center Site: {0}, Exception: {1}", policySite.Url, ex6.ToString());
			Log.ErrorTag(21845148u, "Error Fix the field schema");
		}
		if (!flag)
		{
			Log.ErrorTag(21845149u, "Error Back Fill the ScopeName field");
		}
		ULS.SendTraceTag(21845150u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start SiteRetentionFeature upgrade for at: {0}", policySite.Url);
	}

	internal void ChangeScopeNameToSiteId(SPSite policySite)
	{
		//IL_0191: Expected O, but got Unknown
		//IL_03e8: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		SPWeb rootWeb = policySite.RootWeb;
		bool flag = false;
		ULS.SendTraceTag(36234264u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start SiteRetentionFeature upgrade for at: {0}", policySite.Url);
		try
		{
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(rootWeb);
			SPList policyBindingsList = sPPolicyStore.PolicyBindingsList;
			if (policyBindingsList != null)
			{
				SPField val = policyBindingsList.Fields[IPFieldIds.PolicyBinding_ScopeName];
				if (val == null)
				{
					string text = "Cannot  not find scopeName field  " + policyBindingsList.RootFolderUrl;
					throw new SPException(text);
				}
				string text2 = "<Where><Gt><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">0</Value></Gt></Where>";
				uint rowLimit = 1000u;
				int num = 2000;
				SPQuery val2 = new SPQuery();
				val2.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"PolicyWorkLoad\"/><FieldRef Name=\"PolicyScope\"/><FieldRef Name=\"PolicyScopeName\"/>";
				val2.RowLimit = rowLimit;
				val2.ViewAttributes = "Scope=\"Recursive\"";
				text2 += "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" Ascending=\"FALSE\"/></OrderBy>";
				val2.Query = text2;
				int num2 = 0;
				while (!flag)
				{
					try
					{
						SPListItemCollection items = policyBindingsList.GetItems(val2);
						num2++;
						if (num2 > num)
						{
							string text = "Not finish to process the container from scope  " + policyBindingsList.RootFolderUrl;
							ULS.SendTraceTag(36234265u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
						}
						else if (((SPBaseCollection)items).Count > 0)
						{
							foreach (SPListItem item in (SPBaseCollection)items)
							{
								SPListItem val3 = item;
								string text3 = (string)((SPItem)val3)["PolicyScope"];
								string value = (string)((SPItem)val3)["PolicyWorkLoad"];
								if (string.IsNullOrEmpty(text3))
								{
									continue;
								}
								bool flag2 = false;
								try
								{
									if (!string.IsNullOrEmpty(value) && SPComplianceUtility.GetEnumValueFromListItem<Workload>(value) == Workload.ModernGroup)
									{
										flag2 = true;
									}
								}
								catch (SPException ex)
								{
									SPException ex2 = ex;
									string text = "Failed resolve the workload " + policyBindingsList.RootFolderUrl + " Error " + ((object)ex2).ToString();
									ULS.SendTraceTag(36234266u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, text);
									flag2 = false;
								}
								if (flag2)
								{
									if (text3.StartsWith("[SharePoint]", StringComparison.OrdinalIgnoreCase))
									{
										text3 = text3.Replace("[SharePoint]", "");
									}
									if (text3 == "All")
									{
										val3[IPFieldIds.PolicyBinding_ScopeName] = "All";
										((SPItem)val3).Update();
										continue;
									}
									string text4 = (string)val3[IPFieldIds.PolicyBinding_ScopeName];
									if (string.IsNullOrEmpty(text3) || !SPComplianceUtility.IsValidUrl(text4))
									{
										continue;
									}
									string text5 = null;
									try
									{
										SPSite val4 = new SPSite(text4);
										try
										{
											text5 = val4.ID.ToString();
											val3[IPFieldIds.PolicyBinding_ScopeName] = text5;
											((SPItem)val3).Update();
										}
										finally
										{
											((IDisposable)val4)?.Dispose();
										}
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(36234267u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed Get the site from Url  " + policyBindingsList.RootFolderUrl + "SiteUrl  " + text4 + " Error " + ex3.ToString());
									}
									continue;
								}
								if (text3 == "All")
								{
									val3[IPFieldIds.PolicyBinding_ScopeName] = "All";
								}
								else
								{
									try
									{
										SPContainerId sPContainerId = SPContainerId.Create(text3);
										val3[IPFieldIds.PolicyBinding_ScopeName] = sPContainerId.SiteId.ToString();
									}
									catch (SPPerObjectPolicyException ex4)
									{
										ULS.SendTraceTag(36234268u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed Get the container from scope  " + policyBindingsList.RootFolderUrl + "scope " + text3 + " Error " + ((object)ex4).ToString());
									}
								}
								((SPItem)val3).Update();
							}
							val2.ListItemCollectionPosition = items.ListItemCollectionPosition;
							if (val2.ListItemCollectionPosition != null)
							{
								continue;
							}
							flag = true;
						}
						else
						{
							flag = true;
						}
					}
					catch (SPException ex5)
					{
						SPException ex6 = ex5;
						string text = "Failed Fix the Policy Binding list " + policyBindingsList.RootFolderUrl + " Error " + ((object)ex6).ToString();
						ULS.SendTraceTag(36234269u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, text);
					}
					break;
				}
				if (flag && rootWeb.Properties != null)
				{
					if (((StringDictionary)(object)rootWeb.Properties).ContainsKey(SPComplianceConstants.TenantPolicyBindingScopeNameFixed))
					{
						((StringDictionary)(object)rootWeb.Properties)[SPComplianceConstants.TenantPolicyBindingScopeNameFixed] = "1";
					}
					else
					{
						((StringDictionary)(object)rootWeb.Properties).Add(SPComplianceConstants.TenantPolicyBindingScopeNameFixed, "1");
					}
					rootWeb.Properties.Update();
				}
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(36234270u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Fix the field schema for policy center Site: {0}, Exception: {1}", policySite.Url, ex7.ToString());
			Log.ErrorTag(36234271u, "Error Fix the field schema");
		}
		if (!flag)
		{
			Log.ErrorTag(36234272u, "Error Back Fill the ScopeName field");
		}
		ULS.SendTraceTag(36234273u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start SiteRetentionFeature upgrade for at: {0}", policySite.Url);
	}
}
