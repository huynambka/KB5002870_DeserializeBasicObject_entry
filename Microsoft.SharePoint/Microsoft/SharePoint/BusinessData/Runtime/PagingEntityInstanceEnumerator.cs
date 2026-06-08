using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003716 RID: 14102
	internal class PagingEntityInstanceEnumerator : CustomBatchedEntityInstanceEnumerator
	{
		// Token: 0x060209EC RID: 133612 RVA: 0x00B5446C File Offset: 0x00B5266C
		internal PagingEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executioncallBack, bool isBatchingEnabled)
			: base(entity, methodInstance, filters, lobSystemInstance, executioncallBack, isBatchingEnabled)
		{
		}

		// Token: 0x060209ED RID: 133613 RVA: 0x00B5447D File Offset: 0x00B5267D
		protected override void InitializeFilterForNextBatch(IFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			if (filter.FilterDescriptor.Type == FilterType.PageNumber)
			{
				((PageNumberFilter)filter).Value += 1U;
				return;
			}
			base.InitializeFilterForNextBatch(filter);
		}
	}
}
