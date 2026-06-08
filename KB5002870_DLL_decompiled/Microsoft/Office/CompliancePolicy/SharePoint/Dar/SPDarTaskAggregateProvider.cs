using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPDarTaskAggregateProvider : DarTaskAggregateProvider
{
	private SPWebApplication webApplication;

	public SPDarTaskAggregateProvider(SPWebApplication webApplication)
	{
		if ((SPPersistedObject)(object)webApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webApplication");
		}
		this.webApplication = webApplication;
	}

	public override DarTaskAggregate Find(string scopeIdString, string taskType)
	{
		Guid siteSubscriptionId = new Guid(scopeIdString);
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(siteSubscriptionId, webApplication);
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(policyCenterUrl);
		return sPDarTaskStore.FindDarTaskAggregate(taskType);
	}

	public override IEnumerable<DarTaskAggregate> FindAll(string scopeIdString)
	{
		Guid siteSubscriptionId = new Guid(scopeIdString);
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(siteSubscriptionId, webApplication);
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(policyCenterUrl);
		return sPDarTaskStore.FindAllDarTaskAggregates();
	}

	public override void Save(DarTaskAggregate taskAggregate)
	{
		if (taskAggregate == null)
		{
			throw new ArgumentNullException("taskAggregate");
		}
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(taskAggregate.ScopeId, webApplication);
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(policyCenterUrl);
		sPDarTaskStore.SaveDarTaskAggregate(taskAggregate);
	}

	public override void Delete(string scopeIdString, string id)
	{
		Guid siteSubscriptionId = new Guid(scopeIdString);
		if (string.IsNullOrEmpty(id))
		{
			throw new ArgumentNullException("id");
		}
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(siteSubscriptionId, webApplication);
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(policyCenterUrl);
		sPDarTaskStore.DeleteDarTaskAggregate(id);
	}
}
