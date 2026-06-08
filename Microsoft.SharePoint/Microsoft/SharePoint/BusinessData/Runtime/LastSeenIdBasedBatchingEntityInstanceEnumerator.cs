using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200370E RID: 14094
	internal class LastSeenIdBasedBatchingEntityInstanceEnumerator : CustomBatchedEntityInstanceEnumerator
	{
		// Token: 0x060209B7 RID: 133559 RVA: 0x00B53098 File Offset: 0x00B51298
		internal LastSeenIdBasedBatchingEntityInstanceEnumerator(IEntity entity, IMethodInstance methodInstance, IFilterCollection filters, ILobSystemInstance lobSystemInstance, ExecutionCallBack executioncallBack, bool isBatchingEnabled)
			: base(entity, methodInstance, filters, lobSystemInstance, executioncallBack, isBatchingEnabled)
		{
		}

		// Token: 0x060209B8 RID: 133560 RVA: 0x00B530AC File Offset: 0x00B512AC
		protected override void InitializeFilterForNextBatch(IFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			if (filter.FilterDescriptor.Type == FilterType.LastId && this.lastSeenIdentity != null)
			{
				List<object> list = new List<object>(this.lastSeenIdentity.GetIdentifierValues());
				((LastIdFilter)filter)[0] = list;
				return;
			}
			base.InitializeFilterForNextBatch(filter);
		}

		// Token: 0x060209B9 RID: 133561 RVA: 0x00B53103 File Offset: 0x00B51303
		protected override void ProcessEntityInstanceEnumerated(IEntityInstance iei)
		{
			base.ProcessEntityInstanceEnumerated(iei);
			if (iei == null)
			{
				throw new ArgumentNullException("iei");
			}
			this.lastSeenIdentity = iei.GetIdentity();
		}

		// Token: 0x0401A9DC RID: 109020
		private Identity lastSeenIdentity;
	}
}
