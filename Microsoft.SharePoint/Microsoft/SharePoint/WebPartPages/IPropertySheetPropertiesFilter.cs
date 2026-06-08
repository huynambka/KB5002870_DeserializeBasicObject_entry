using System;
using System.Reflection;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E5F RID: 11871
	internal interface IPropertySheetPropertiesFilter
	{
		// Token: 0x0601CAE5 RID: 117477
		bool ShouldAddProperty(PropertyInfo pi);

		// Token: 0x0601CAE6 RID: 117478
		bool ShouldMakeExtraChecks();
	}
}
