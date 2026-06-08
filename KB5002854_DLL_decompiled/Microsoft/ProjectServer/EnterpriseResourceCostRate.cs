using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "91925b3f-d6e3-4a92-9f70-909cef4de6d8", FactoryType = typeof(EnterpriseResourceCostRateObjectFactory), DeleteMethodClientName = "RestfulDelete", PatchUpdateMethodClientName = "RESTfulUpdate", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId")]
public class EnterpriseResourceCostRate : CostRate
{
	[ClientCallableProperty]
	public override DateTime EffectiveStarting => base.CostRateData.EffectiveDate;

	[ClientCallableProperty]
	public override DateTime EffectiveUntil => base.EffectiveUntil;

	[ClientCallableProperty]
	public override double StandardRate
	{
		get
		{
			return base.StandardRate;
		}
		set
		{
			base.StandardRate = value;
		}
	}

	[ClientCallableProperty]
	public override double OvertimeRate
	{
		get
		{
			return base.OvertimeRate;
		}
		set
		{
			base.OvertimeRate = value;
		}
	}

	[ClientCallableProperty]
	public override double CostPerUse
	{
		get
		{
			return base.CostPerUse;
		}
		set
		{
			base.CostPerUse = value;
		}
	}

	internal EnterpriseResourceCostRate(ICostRateData costRateData, EnterpriseResourceCostRateCollection parentCollection)
		: base(costRateData, parentCollection)
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override bool DeleteObject()
	{
		return base.DeleteObject();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void RestfulDelete()
	{
		if (base.DeleteObject())
		{
			RESTfulUpdate();
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal new void RESTfulUpdate()
	{
		base.RESTfulUpdate();
	}
}
