using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F19 RID: 12057
	internal abstract class SPPersonalizablePropertyEntry
	{
		// Token: 0x0601D275 RID: 119413
		internal abstract object GetValue(object control);

		// Token: 0x0601D276 RID: 119414
		internal abstract void SetValue(object control, object value);

		// Token: 0x0601D277 RID: 119415
		internal abstract object GetPropertyExportValue(object control);

		// Token: 0x0601D278 RID: 119416
		internal abstract void SetPropertyImportValue(object control, object value);

		// Token: 0x0601D279 RID: 119417
		internal abstract Type GetTypeForExport(object control);

		// Token: 0x0601D27A RID: 119418
		internal abstract ManagedLinkAttribute GetManagedLinkAttribute();

		// Token: 0x0601D27B RID: 119419
		internal abstract MultilingualAttribute GetMultilingualAttribute();

		// Token: 0x0601D27C RID: 119420
		internal abstract RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute();

		// Token: 0x170096A4 RID: 38564
		// (get) Token: 0x0601D27D RID: 119421
		internal abstract string Name { get; }

		// Token: 0x170096A5 RID: 38565
		// (get) Token: 0x0601D27E RID: 119422
		internal abstract bool IsSensitive { get; }

		// Token: 0x170096A6 RID: 38566
		// (get) Token: 0x0601D27F RID: 119423
		internal abstract PersonalizationScope Scope { get; }

		// Token: 0x170096A7 RID: 38567
		// (get) Token: 0x0601D280 RID: 119424
		internal abstract bool IsWebPartBaseProperty { get; }
	}
}
