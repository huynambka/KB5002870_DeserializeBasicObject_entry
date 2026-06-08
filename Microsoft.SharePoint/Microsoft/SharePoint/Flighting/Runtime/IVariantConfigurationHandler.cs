using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AA8 RID: 6824
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface IVariantConfigurationHandler
	{
		// Token: 0x060110BB RID: 69819
		bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext);

		// Token: 0x060110BC RID: 69820
		T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature;

		// Token: 0x060110BD RID: 69821
		VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext);

		// Token: 0x060110BE RID: 69822
		VariantConfigurationSnapshot GetGlobalSnapshot();

		// Token: 0x060110BF RID: 69823
		VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext);

		// Token: 0x060110C0 RID: 69824
		bool Refresh();
	}
}
