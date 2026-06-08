using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Interfaces
{
	// Token: 0x02001BC5 RID: 7109
	internal class ContextualFlightImplementation : ISharePointFlight
	{
		// Token: 0x06011A10 RID: 72208 RVA: 0x006D4F7D File Offset: 0x006D317D
		public ContextualFlightImplementation(ExpFeatureId featureId)
		{
			this.m_featureId = featureId;
		}

		// Token: 0x06011A11 RID: 72209 RVA: 0x006D4F8C File Offset: 0x006D318C
		public virtual bool IsActive()
		{
			SPContext spcontext = SPContext.Current;
			return spcontext != null && VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, this.m_featureId);
		}

		// Token: 0x0400B966 RID: 47462
		private ExpFeatureId m_featureId;
	}
}
