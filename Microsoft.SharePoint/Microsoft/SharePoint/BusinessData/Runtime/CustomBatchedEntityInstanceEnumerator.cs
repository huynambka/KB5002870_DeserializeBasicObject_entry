using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036F6 RID: 14070
	internal class CustomBatchedEntityInstanceEnumerator : BatchableEntityInstanceEnumerator
	{
		// Token: 0x0602087B RID: 133243 RVA: 0x00B443FC File Offset: 0x00B425FC
		internal CustomBatchedEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executioncallBack, bool isBatchingEnabled)
			: base(entity, methodInstance, filters, lobSystemInstance, executioncallBack, isBatchingEnabled)
		{
		}

		// Token: 0x0602087C RID: 133244 RVA: 0x00B44410 File Offset: 0x00B42610
		protected override void InitializeFilterForNextBatch(IFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			if (filter.FilterDescriptor.Type == FilterType.InputOutput || filter.FilterDescriptor.Type == FilterType.Batching)
			{
				InputOutputFilter inputOutputFilter = (InputOutputFilter)filter;
				inputOutputFilter[0] = inputOutputFilter.Value;
			}
		}

		// Token: 0x0602087D RID: 133245 RVA: 0x00B44460 File Offset: 0x00B42660
		protected override bool HasMoreBatches(IFilterCollection filters)
		{
			if (filters == null)
			{
				throw new ArgumentNullException("filters");
			}
			bool flag = false;
			bool flag2 = false;
			foreach (IFilter filter in filters)
			{
				if (filter.FilterDescriptor.Type == FilterType.BatchingTermination)
				{
					flag = flag || ((BatchingTerminationFilter)filter).IsTerminated;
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
}
