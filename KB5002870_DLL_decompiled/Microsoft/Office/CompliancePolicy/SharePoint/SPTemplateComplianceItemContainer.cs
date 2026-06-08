using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPTemplateComplianceItemContainer : SPComplianceItemContainer
{
	private Guid siteSubscriptionId;

	private SPSiteSubscription siteSubscription;

	private string template;

	private SPContentDatabase contentDatabase;

	private SPSite policyStoreSite;

	private string policyStoreUrl;

	private Workload workload = (SPGlobal.IsSPO ? Workload.SharePoint : Workload.SharePointOnPremises);

	private bool disposed;

	public override string Id => $"{siteSubscriptionId.ToString()};{template}";

	public Guid SiteSubscriptionId => siteSubscriptionId;

	public SPSiteSubscription SiteSubscription => siteSubscription;

	public override bool HasItems => false;

	public override Workload Workload => workload;

	public override string Template => template;

	public override bool SupportsAssociation => false;

	public override bool SupportsTemplateBinding => true;

	public override List<ComplianceItemContainer> Ancestors => null;

	public override SPWeb SearchContextWeb
	{
		get
		{
			EnsurePolicyCenterSiteInitialization();
			return policyStoreSite.RootWeb;
		}
	}

	public override string SearchScopePath => null;

	public override Guid WebApplicationId
	{
		get
		{
			EnsurePolicyCenterSiteInitialization();
			return ((SPPersistedObject)policyStoreSite.WebApplication).Id;
		}
	}

	public SPTemplateComplianceItemContainer(SPContentDatabase contentDatabase, Guid siteSubscriptionId, string template)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (siteSubscriptionId != Guid.Empty)
		{
			siteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
			if (siteSubscription == null)
			{
				throw new ArgumentException("siteSubscriptionId is invalid");
			}
		}
		this.contentDatabase = contentDatabase;
		this.siteSubscriptionId = siteSubscriptionId;
		policyStoreUrl = SPComplianceUtility.GetPolicyCenterUrl(siteSubscriptionId, contentDatabase.WebApplication);
		this.template = template;
	}

	public override bool SupportsBinding(Workload workLoad, string scope)
	{
		return true;
	}

	public override bool SupportsPolicy(PolicyScenario scenario)
	{
		return false;
	}

	public override void UpdatePolicy(Dictionary<PolicyScenario, List<PolicyRuleConfig>> rules)
	{
	}

	public override bool AddPolicy(PolicyDefinitionConfig definition, PolicyRule rule)
	{
		return false;
	}

	public override bool HasPolicy(Guid policyId, PolicyScenario scenario)
	{
		return false;
	}

	public override bool RemovePolicy(Guid id, PolicyScenario scenario, PolicyRule originalRule = null)
	{
		return false;
	}

	public override bool ForEachChildContainer(Func<ComplianceItemContainer, bool> containerHandler, Func<ComplianceItemContainer, Exception, bool> exHandler)
	{
		return false;
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && policyStoreSite != null)
			{
				policyStoreSite.Close();
			}
			policyStoreSite = null;
			disposed = true;
		}
	}

	private void EnsurePolicyCenterSiteInitialization()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (policyStoreSite == null)
		{
			policyStoreSite = new SPSite(policyStoreUrl, SPUserToken.SystemAccount);
		}
	}
}
