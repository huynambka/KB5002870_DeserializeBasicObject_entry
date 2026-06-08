using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class PagingEntityInstanceEnumerator : CustomBatchedEntityInstanceEnumerator
{
	internal PagingEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executioncallBack, bool isBatchingEnabled)
		: base(entity, methodInstance, filters, lobSystemInstance, executioncallBack, isBatchingEnabled)
	{
	}

	protected override void InitializeFilterForNextBatch(IFilter filter)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		if ((int)filter.FilterDescriptor.Type == 5)
		{
			((PageNumberFilter)(object)filter).Value++;
		}
		else
		{
			base.InitializeFilterForNextBatch(filter);
		}
	}
}
