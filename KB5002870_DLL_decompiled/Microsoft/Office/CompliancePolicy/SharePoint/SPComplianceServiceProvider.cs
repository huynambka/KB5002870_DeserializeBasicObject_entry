using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.ComplianceTask;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPComplianceServiceProvider : ComplianceServiceProvider
{
	private SPExecutionLog executionLog;

	private SPContentDatabase contentDatabase;

	private IAuditor auditor;

	private static bool IsFlightEnabled(ExpFeatureId flightId)
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(flightId, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18166656u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for {0} flight failed. Exception: {1}", flightId.ToString(), ex);
		}
		ULS.SendTraceTag(18166657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if {0} flight is enabled : {1}", flightId.ToString(), flag);
		return flag;
	}

	public SPComplianceServiceProvider(SPContentDatabase contentDatabase)
	{
		this.contentDatabase = contentDatabase;
	}

	public override PolicyConfigProvider GetPolicyStore(ComplianceItemContainer rootContainer)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		if (rootContainer == null)
		{
			throw new ArgumentNullException("rootContainer");
		}
		if (rootContainer is SPTenantComplianceItemContainer sPTenantComplianceItemContainer)
		{
			empty = sPTenantComplianceItemContainer.PolicyStoreUrl;
		}
		else
		{
			SPSite site;
			if (rootContainer is SPSiteComplianceItemContainer sPSiteComplianceItemContainer)
			{
				site = sPSiteComplianceItemContainer.Site;
			}
			else if (rootContainer is SPWebComplianceItemContainer sPWebComplianceItemContainer)
			{
				site = sPWebComplianceItemContainer.Web.Site;
			}
			else
			{
				SPListComplianceItemContainer sPListComplianceItemContainer = rootContainer as SPListComplianceItemContainer;
				site = sPListComplianceItemContainer.List.ParentWeb.Site;
			}
			if (site == null)
			{
				throw new SPException("Site is null. Cannot determine Policy Store");
			}
			empty = SPComplianceUtility.GetPolicyCenterUrl(site.RootWeb);
		}
		if (string.IsNullOrEmpty(empty))
		{
			ULS.SendTraceTag(4206809u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Empty Policy Store URL returned for container: {0}", rootContainer.Id);
			return null;
		}
		return new SPPolicyStore(empty);
	}

	public override PolicyConfigProvider GetPolicyStore(string tenantId)
	{
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(tenantId, contentDatabase.WebApplication);
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			ULS.SendTraceTag(4806429u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Empty Policy Store URL returned");
			return null;
		}
		return new SPPolicyStore(policyCenterUrl);
	}

	public override ExecutionLog GetExecutionLog()
	{
		if (executionLog == null)
		{
			executionLog = new SPExecutionLog();
		}
		return executionLog;
	}

	public override IAuditor GetAuditor()
	{
		if (auditor == null)
		{
			auditor = new SPPolicyEvaluationReporter();
		}
		return auditor;
	}

	public override IWorkloadExtensibility GetWorkloadExtensibility()
	{
		return SPPolicyHelper.GetWorkloadExtensiblity();
	}

	public override ComplianceItemPagedReader GetPagedReader(ComplianceItemContainer container, IEnumerable<ComplianceItemContainer> exclusiveContainers, bool filterResults)
	{
		if (container is SPListComplianceItemContainer || container is SPWebComplianceItemContainer || container is SPSiteComplianceItemContainer || container is SPTemplateComplianceItemContainer || container is SPTenantComplianceItemContainer)
		{
			return new SPSearchComplianceItemPagedReader((SPComplianceItemContainer)container, exclusiveContainers, filterResults);
		}
		throw new ArgumentException("Container type is not supported by sp paged reader: " + container.GetType().ToString());
	}

	public override RuleParser GetRuleParser()
	{
		return SPPolicyHelper.GetRuleParser();
	}

	public override RuleCreator GetRuleCreator()
	{
		return SPPolicyHelper.GetRuleCreator();
	}

	public override ComplianceItemContainer GetComplianceItemContainer(string tenantId, string scope)
	{
		//IL_00bf: Expected O, but got Unknown
		try
		{
			if (string.IsNullOrEmpty(scope) || scope == "All")
			{
				return new SPTenantComplianceItemContainer(siteSubscriptionId: new Guid(tenantId), contentDatabase: contentDatabase, policyStoreUrl: null, jobState: null);
			}
			if (scope.Contains("#"))
			{
				return new SPTemplateComplianceItemContainer(siteSubscriptionId: new Guid(tenantId), contentDatabase: contentDatabase, template: scope);
			}
			SPContainerId containerId = SPContainerId.Create(scope);
			SPComplianceUtility.ResolveContainerId(containerId, throwOnError: true, validateOnly: false, out var _, out var itemContainer);
			return itemContainer;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(21857242u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GetComplianceItemContainer: Exception when getting ComplianceItemContainer, the scope belongs to a different farm. TenantId: {0}. Scope: {1} Exception: {2}", tenantId, scope, ex.ToString());
			throw new PolicyEvaluationPermanentException("Error getting ComplianceItemContainer", ex, isPerObjectException: true);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(8950981u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GetComplianceItemContainer: Exception when getting ComplianceItemContainer. TenantId: {0}. Scope: {1} Exception: {2}", tenantId, scope, ((object)ex3).ToString());
			throw new PolicyEvaluationTransientException("Error getting ComplianceItemContainer", (Exception)(object)ex3, isPerObjectException: true);
		}
	}

	public override ComplianceItemContainer GetComplianceItemContainer(string tenantId, string scope, Workload workLoad, bool isExempt)
	{
		//IL_024b: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		try
		{
			ComplianceItemContainer complianceItemContainer = null;
			bool flag = SPComplianceUtility.IsValidUrl(scope);
			Guid result = Guid.Empty;
			bool flag2 = !string.IsNullOrEmpty(scope) && Guid.TryParse(scope, out result);
			if (workLoad == Workload.ModernGroup && !string.IsNullOrEmpty(scope))
			{
				if (scope.StartsWith("[SharePoint]", StringComparison.OrdinalIgnoreCase))
				{
					scope = scope.Remove(0, "[SharePoint]".Length);
				}
				else if (!flag && !flag2)
				{
					return null;
				}
			}
			if (string.IsNullOrEmpty(scope) || scope == "All")
			{
				complianceItemContainer = new SPTenantComplianceItemContainer(siteSubscriptionId: new Guid(tenantId), contentDatabase: contentDatabase, workLoad: workLoad, policyStoreUrl: null, jobState: null);
			}
			else if (workLoad == Workload.ModernGroup)
			{
				if (!Guid.TryParse(tenantId, out var result2))
				{
					ULS.SendTraceTag(19445657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetComplianceItemContainer: TenantId {0} is not valid.", tenantId);
					throw new ArgumentException($"TenantId {tenantId} is not valid.");
				}
				if (flag2)
				{
					if (result != Guid.Empty)
					{
						ULS.SendTraceTag(36234274u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteId  for modern group {0} in tenant {1}.", scope, tenantId);
						SPSite spSite = new SPSite(result);
						complianceItemContainer = new SPSiteComplianceItemContainer(spSite);
					}
					else
					{
						ULS.SendTraceTag(36234275u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetComplianceItemContainer: Group site Id of scope {0} in tenant {1} is null/empty.", scope, tenantId);
					}
				}
				else
				{
					string text = (flag ? scope : SPComplianceUtility.GetModernGroupSiteUrl(scope, result2));
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(19964227u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteUrl for modern group {0} is {1} in tenant {2}.", scope, text, tenantId);
						SPSite spSite2 = new SPSite(text);
						complianceItemContainer = new SPSiteComplianceItemContainer(spSite2);
					}
					else
					{
						ULS.SendTraceTag(19952536u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetComplianceItemContainer: Group site url of scope {0} in tenant {1} is null/empty.", scope, tenantId);
					}
				}
			}
			else
			{
				complianceItemContainer = GetComplianceItemContainer(tenantId, scope);
			}
			if (complianceItemContainer != null)
			{
				complianceItemContainer.IsExempt = isExempt;
			}
			return complianceItemContainer;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(21857243u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GetComplianceItemContainer: Exception when getting ComplianceItemContainer, the scope belongs to a different farm. TenantId: {0}. Scope: {1} Exception: {2}", tenantId, scope, ex.ToString());
			throw new PolicyEvaluationPermanentException("Error getting ComplianceItemContainer", ex, isPerObjectException: true);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(8950982u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GetComplianceItemContainer: Exception when getting ComplianceItemContainer. TenantId: {0}. Scope: {1} Exception: {2}", tenantId, scope, ((object)ex3).ToString());
			throw new PolicyEvaluationTransientException("Error getting ComplianceItemContainer", (Exception)(object)ex3, isPerObjectException: true);
		}
	}

	public override ComplianceItemContainer GetComplianceItemContainer(string tenantId, string scope, string storedBindingDisplayName)
	{
		return GetComplianceItemContainer(tenantId, scope);
	}

	public override ComplianceItemContainer GetComplianceItemContainer(string tenantId, BindingMetadata scopeInfo, bool isExempt)
	{
		//IL_0295: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		ExecutionLog executionLog = GetExecutionLog();
		executionLog.LogOneEntry("SPGetComplianceItemContainer", tenantId, string.Empty, ExecutionLog.EventType.Information, "SP Get ComplianceItem Container Begins", $"SPGetComplianceItemContainer: begins for Binding {scopeInfo.ImmutableIdentity}.", null);
		try
		{
			BindingMetadata bindingMetadata;
			if (scopeInfo.ImmutableIdentity.StartsWith("1;Web;", StringComparison.InvariantCultureIgnoreCase))
			{
				if (scopeInfo.ImmutableIdentity.StartsWith("1;Web;All;All;00000000-0000-0000-0000-000000000000", StringComparison.InvariantCultureIgnoreCase))
				{
					bindingMetadata = new BindingMetadata(null, null, "All", PolicyBindingTypes.Tenant);
					executionLog.LogOneEntry("SPGetComplianceItemContainer", tenantId, string.Empty, ExecutionLog.EventType.Information, "EOP incorrectly resolves tenant level binding", $"EOP incorrectly resolves tenant level binding", null);
				}
				else
				{
					SPContainerId sPContainerId = SPContainerId.Create(scopeInfo.ImmutableIdentity);
					SPSite val = new SPSite(sPContainerId.SiteId);
					try
					{
						string immutableIdentity = SPContainerId.CreateFromSite(val).Serialize();
						bindingMetadata = new BindingMetadata(null, null, immutableIdentity, PolicyBindingTypes.IndividualResource);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					executionLog.LogOneEntry("SPGetComplianceItemContainer", tenantId, string.Empty, ExecutionLog.EventType.Information, "EOP incorrectly resolves site level binding", $"EOP incorrectly resolves site level binding", null);
				}
			}
			else
			{
				bindingMetadata = new BindingMetadata(null, null, scopeInfo.ImmutableIdentity, scopeInfo.Type);
			}
			bindingMetadata.Workload = scopeInfo.Workload;
			if (bindingMetadata.Workload != Workload.SharePoint && bindingMetadata.Workload != Workload.OneDriveForBusiness && bindingMetadata.Workload != Workload.SharePointOnPremises)
			{
				executionLog.LogOneEntry("SPGetComplianceItemContainer", tenantId, string.Empty, ExecutionLog.EventType.Information, "EOP incorrectly saves the workload", $"EOP incorrectly saves the workload for {bindingMetadata.Type} level binding as {bindingMetadata.Workload}", null);
				bindingMetadata.Workload = Workload.SharePoint;
				scopeInfo.Workload = Workload.SharePoint;
			}
			SPComplianceItemContainer itemContainer;
			switch (bindingMetadata.Type)
			{
			case PolicyBindingTypes.IndividualResource:
			{
				SPContainerId sPContainerId2 = SPContainerId.Create(bindingMetadata.ImmutableIdentity);
				if (sPContainerId2.ContainerType != SPContainerType.Site)
				{
					throw new NotSupportedException(sPContainerId2.ContainerType.ToString() + " container is not supported!");
				}
				SPComplianceUtility.ResolveContainerId(sPContainerId2, throwOnError: true, validateOnly: false, out var _, out itemContainer);
				break;
			}
			case PolicyBindingTypes.Tenant:
			{
				string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(tenantId, contentDatabase.WebApplication);
				itemContainer = new SPTenantComplianceItemContainer(Guid.Parse(tenantId), policyCenterUrl, bindingMetadata);
				break;
			}
			default:
				throw new NotSupportedException(bindingMetadata.Type.ToString() + " is not supported!");
			}
			itemContainer.IsExempt = isExempt;
			return itemContainer;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(21857244u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GetComplianceItemContainer: Exception when getting ComplianceItemContainer, the scope belongs to a different farm. TenantId: {0}. Scope: {1} Exception: {2}", tenantId, scopeInfo.ImmutableIdentity, ex.ToString());
			throw new PolicyEvaluationPermanentException("Error getting ComplianceItemContainer", ex, isPerObjectException: true);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(21857245u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GetComplianceItemContainer: Exception when getting ComplianceItemContainer. TenantId: {0}. Exception: {1}", tenantId, ((object)ex3).ToString());
			throw new PolicyEvaluationTransientException("Error getting ComplianceItemContainer", (Exception)(object)ex3, isPerObjectException: true);
		}
	}

	public override TenantContext TryGetMsoTenantContext(string tenantId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(tenantId, contentDatabase.WebApplication);
		if (!string.IsNullOrEmpty(policyCenterUrl))
		{
			SPSite val = new SPSite(policyCenterUrl, SPUserToken.SystemAccount);
			try
			{
				Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(val);
				if (msoTenantId.HasValue)
				{
					return new TenantContext(msoTenantId.Value, policyCenterUrl);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return null;
	}
}
