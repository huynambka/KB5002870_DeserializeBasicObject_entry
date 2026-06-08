using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "716d9f4b-550f-4131-8224-bfaeceedf893", CollectionChildItemType = typeof(EnterpriseResourceCostRate), CollectionCreateEntityMethodClientName = "Add", CollectionIndexerMethodClientName = "GetByDateUrl", DeleteMethodClientName = "Remove")]
public class EnterpriseResourceCostRateCollection : CostRateCollection
{
	internal EnterpriseResourceCostRateCollection(IEnumerable<ICostRateData> costRateData, EnterpriseResourceCostRateTable parentTable)
		: base(costRateData, parentTable)
	{
	}

	internal new EnterpriseResourceCostRate GetByDate(DateTime date)
	{
		return (EnterpriseResourceCostRate)base.GetByDate(date);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The effectiveDate parameter must match the format: yyyy-MM-dd", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableMethod(Name = "GetByDateUrl", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public EnterpriseResourceCostRate GetByDate([ClientCallableParameter(Name = "effectiveDate", RESTfulParameterSource = RESTfulParameterSource.Path)] string date)
	{
		if (PJClientCallable<UpdateTracker>.TryParseDate(date, out var result))
		{
			return GetByDate(result);
		}
		throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
	}

	[ClientCallableMethod]
	public new EnterpriseResourceCostRate Add(CostRateCreationInformation parameters)
	{
		EnterpriseResourceCostRate result = (EnterpriseResourceCostRate)base.Add(parameters);
		if (RESTfulOperationContext.Current != null)
		{
			RESTfulUpdate();
		}
		return result;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool Remove(EnterpriseResourceCostRate costRate)
	{
		return Remove((CostRate)costRate);
	}

	internal override CostRate MakeCostRate(CostRateCreationInformation rateInfo)
	{
		EnterpriseResource enterpriseResource = (EnterpriseResource)base.Table.TableCollection.ParentObject;
		ResourceRateRowAdapter resourceRateRowAdapter = new ResourceRateRowAdapter(enterpriseResource.ResourcesData, base.Table.TableCollection.ParentObject.Id, (int)base.Table.Name, rateInfo.EffectiveDate.Date);
		resourceRateRowAdapter.StandardRate = rateInfo.StandardRate;
		resourceRateRowAdapter.OvertimeRate = rateInfo.OvertimeRate;
		resourceRateRowAdapter.CostPerUse = rateInfo.CostPerUse;
		ResourceRateRowAdapter data = resourceRateRowAdapter;
		return MakeCostRate(data);
	}

	protected override CostRate MakeDefaultCostRate()
	{
		EnterpriseResource enterpriseResource = (EnterpriseResource)base.Table.TableCollection.ParentObject;
		ResourceRateRowAdapter data = new ResourceRateRowAdapter(enterpriseResource.ResourcesData, base.Table.TableCollection.ParentObject.Id, (int)base.Table.Name, null);
		return MakeCostRate(data);
	}

	internal override CostRate MakeCostRate(ICostRateData data)
	{
		return new EnterpriseResourceCostRate(data, this);
	}
}
