using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPMemberScopeRulesManager : IDisposable
{
	private const int SecurityGroupNumberLimitPerRule = 5;

	private Guid m_SiteSubscriptionId;

	private SPList m_MemberScopeRulesList;

	private SPTenantStore m_TenantStore;

	private JavaScriptSerializer m_Serializer = new JavaScriptSerializer();

	private bool disposed;

	private SPTenantStore TenantStore
	{
		get
		{
			if (m_TenantStore == null)
			{
				m_TenantStore = SPTenantStore.LoadFromSiteSubscriptionId(m_SiteSubscriptionId, useTenantStoreCache: false);
			}
			return m_TenantStore;
		}
	}

	private SPList MemberScopeRulesList => m_MemberScopeRulesList;

	internal static SPMemberScopeRulesManager GetSPMemberScopeRulesManager(Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(7193558u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.GetSPMemberScopeRulesManager: Cannot instantiate instance because siteSubscriptionId is Empty Guid.");
			return null;
		}
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.HybridPartnerAccess))
		{
			ULS.SendTraceTag(7193559u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.GetSPMemberScopeRulesManager: Cannot instantiate instance because the feature is not enabled.");
			return null;
		}
		SPMemberScopeRulesManager sPMemberScopeRulesManager = new SPMemberScopeRulesManager(siteSubscriptionId);
		if (!sPMemberScopeRulesManager.Initialize())
		{
			return null;
		}
		return sPMemberScopeRulesManager;
	}

	private SPMemberScopeRulesManager(Guid siteSubscriptionId)
	{
		m_SiteSubscriptionId = siteSubscriptionId;
	}

	private bool Initialize()
	{
		if (m_MemberScopeRulesList != null)
		{
			return true;
		}
		using (new SPMonitoredScope("SPMemberScopeRulesManager.get_MemberScopeRulesList: Fetching Hybrid B2B Policies List", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			if (TenantStore == null)
			{
				ULS.SendTraceTag(7193560u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager: TenantStore could not be instantiated.");
				return false;
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("get_MemberScopeRulesList", TaggingUtilities.ReserveTag(7193561u), TaggingUtilities.ReserveTag(7193562u), TaggingUtilities.ReserveTag(7193563u));
			m_MemberScopeRulesList = TenantStore.TryGetList("Hybrid B2B Policies");
			if (m_MemberScopeRulesList == null)
			{
				ULS.SendTraceTag(7193564u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager: Member Scope rules List not found.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7193565u), "Member Scope rules List not found.");
				return false;
			}
			sPReliabilityMonitor.Success();
		}
		return true;
	}

	internal SPMemberScopeRule GetRule(Guid siteId)
	{
		SPListItem ruleItem = GetRuleItem(siteId);
		if (ruleItem == null)
		{
			return null;
		}
		string textFieldValue = GetTextFieldValue(ruleItem, B2BPoliciesListFieldDisplayNames.PolicyDetail);
		return DeserializeRuleContent(textFieldValue);
	}

	internal bool TryAddOrUpdateRule(Guid siteId, SPMemberScopeRule rule)
	{
		if (!CheckRule(rule))
		{
			return false;
		}
		SPListItem ruleItem = GetRuleItem(siteId);
		if (ruleItem == null)
		{
			return AddRuleNoCheck(siteId, rule);
		}
		return UpdateRuleNoCheck(ruleItem, rule);
	}

	internal bool TryAddRule(Guid siteId, SPMemberScopeRule rule)
	{
		if (GetRuleItem(siteId) != null)
		{
			ULS.SendTraceTag(7193566u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager.TryAddRule: Rule already exists on site '{0}'.", siteId);
			return false;
		}
		if (!CheckRule(rule))
		{
			return false;
		}
		return AddRuleNoCheck(siteId, rule);
	}

	internal bool TryUpdateRule(Guid siteId, SPMemberScopeRule rule)
	{
		SPListItem ruleItem = GetRuleItem(siteId);
		if (ruleItem == null)
		{
			ULS.SendTraceTag(7193567u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager.TryUpdateRule: Rule does not exist on site '{0}'.", siteId);
			return false;
		}
		if (!CheckRule(rule))
		{
			return false;
		}
		return UpdateRuleNoCheck(ruleItem, rule);
	}

	internal bool TryDeleteRule(Guid siteId)
	{
		SPListItem ruleItem = GetRuleItem(siteId);
		if (ruleItem == null)
		{
			return false;
		}
		bool allowUnsafeUpdates = MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates;
		try
		{
			MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = true;
			ruleItem.Delete();
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(7193568u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete Member Scope Rule item '{0}': {1}", ruleItem.Url, ex.ToString());
			return false;
		}
		finally
		{
			MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return true;
	}

	private bool AddRuleNoCheck(Guid siteId, SPMemberScopeRule rule)
	{
		SPListItem sPListItem = MemberScopeRulesList.AddItem();
		sPListItem[B2BPoliciesListFieldDisplayNames.PolicyDetail] = m_Serializer.Serialize(rule);
		sPListItem[B2BPoliciesListFieldDisplayNames.PolicyId] = siteId;
		return UpdateListItem(sPListItem);
	}

	private bool UpdateRuleNoCheck(SPListItem ruleItem, SPMemberScopeRule rule)
	{
		ruleItem[B2BPoliciesListFieldDisplayNames.PolicyDetail] = m_Serializer.Serialize(rule);
		return UpdateListItem(ruleItem);
	}

	private bool CheckRule(SPMemberScopeRule rule)
	{
		if (rule == null)
		{
			ULS.SendTraceTag(7193569u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.CheckRule: Rule cannot be null.");
			return false;
		}
		if (rule.SecurityGroupIds != null && rule.SecurityGroupIds.Count > 5)
		{
			ULS.SendTraceTag(7193570u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.CheckRule: Security groups count {0} exceeds limit {1}.", rule.SecurityGroupIds.Count, 5);
			return false;
		}
		return true;
	}

	private string GetTextFieldValue(SPListItem item, string fieldName)
	{
		string text = string.Empty;
		try
		{
			text = item[fieldName] as string;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(7193571u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMemberScopeRulesManager.GetTextFieldValue(): Failed to get field with id = '{0}' due to exception '{1}'.", fieldName, ex);
		}
		if (text == null)
		{
			text = string.Empty;
		}
		return text;
	}

	private SPMemberScopeRule DeserializeRuleContent(string ruleContent)
	{
		SPMemberScopeRule result = null;
		if (string.IsNullOrEmpty(ruleContent))
		{
			return null;
		}
		try
		{
			result = m_Serializer.Deserialize<SPMemberScopeRule>(ruleContent);
		}
		catch (SerializationException)
		{
			ULS.SendTraceTag(7193600u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "SPMemberScopeRulesManager: Error deseializing rule data: " + ruleContent);
		}
		return result;
	}

	private SPListItem GetRuleItem(Guid siteId)
	{
		SPListItem result = null;
		string name = string.Format(CultureInfo.InvariantCulture, "SPHybridB2BPoliciesManager.GetRuleItem: Featching Member Scope Rule from MemberScopeRulesList: {0}", new object[1] { MemberScopeRulesList.DefaultViewUrl });
		using (new SPMonitoredScope(name, TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			SPQuery sPQuery = new SPQuery();
			SPField sPField = MemberScopeRulesList.Fields[B2BPoliciesListFieldDisplayNames.PolicyId];
			sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                        <Where>\r\n                            <Eq>\r\n                                <FieldRef Name='{0}' />\r\n                                <Value Type='Guid'>{1}</Value>\r\n                            </Eq>\r\n                        </Where>\r\n                    ", new object[2]
			{
				sPField.InternalName,
				siteId.ToString("B")
			});
			SPListItemCollection items = MemberScopeRulesList.GetItems(sPQuery);
			if (items.Count > 0)
			{
				result = items[0];
			}
		}
		return result;
	}

	private bool UpdateListItem(SPListItem item)
	{
		bool allowUnsafeUpdates = MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates;
		try
		{
			MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = true;
			item.Update();
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(7193601u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to update Member Scope Rule item '{0}': {1}", item.Url, ex.ToString());
			return false;
		}
		finally
		{
			MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && m_TenantStore != null)
			{
				m_TenantStore.Dispose();
				m_TenantStore = null;
			}
			disposed = true;
		}
	}
}
