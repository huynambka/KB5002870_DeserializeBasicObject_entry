using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class CustomBatchedEntityInstanceEnumerator : BatchableEntityInstanceEnumerator
{
	internal CustomBatchedEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executioncallBack, bool isBatchingEnabled)
		: base(entity, methodInstance, filters, lobSystemInstance, executioncallBack, isBatchingEnabled)
	{
	}

	protected override void InitializeFilterForNextBatch(IFilter filter)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		if ((int)filter.FilterDescriptor.Type == 16 || (int)filter.FilterDescriptor.Type == 17)
		{
			InputOutputFilter inputOutputFilter = (InputOutputFilter)(object)filter;
			inputOutputFilter[0] = inputOutputFilter.Value;
		}
	}

	protected override bool HasMoreBatches(IFilterCollection filters)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		bool flag = false;
		bool flag2 = false;
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			if ((int)item.FilterDescriptor.Type == 18)
			{
				flag = flag || ((BatchingTerminationFilter)(object)item).IsTerminated;
				flag2 = true;
			}
		}
		if (flag2)
		{
			return !flag;
		}
		return base.HasMoreBatches(filters);
	}
}
