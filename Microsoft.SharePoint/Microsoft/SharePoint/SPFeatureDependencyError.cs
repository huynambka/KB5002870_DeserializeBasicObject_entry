using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013CE RID: 5070
	internal class SPFeatureDependencyError
	{
		// Token: 0x0600CAC2 RID: 51906 RVA: 0x005135C0 File Offset: 0x005117C0
		internal SPFeatureDependencyError(SPFeatureScope featureScope, Guid featureId, string featureDescription, SPFeatureDependencyError.SPFeatureDependencyErrorType errorType)
		{
			this.FeatureScope = featureScope;
			this.FeatureId = featureId;
			this.FeatureDescription = featureDescription;
			this.ErrorType = errorType;
		}

		// Token: 0x0600CAC3 RID: 51907 RVA: 0x005135E8 File Offset: 0x005117E8
		internal string ToTableRow()
		{
			return string.Concat(new object[]
			{
				"<div class=\"ms-tableRow ms-verticalAlignTop ms-alignLeft \"> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ",
				SPHttpUtility.HtmlEncode(this.FeatureDescription),
				"</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ",
				SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_SPFeatureScope_" + this.FeatureScope, new object[0])),
				"</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ",
				this.FeatureId,
				"</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ",
				SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_SPFeatureDependencyErrorType_" + this.ErrorType, new object[0])),
				"</div> </div> "
			});
		}

		// Token: 0x040082AC RID: 33452
		internal readonly SPFeatureScope FeatureScope;

		// Token: 0x040082AD RID: 33453
		internal readonly Guid FeatureId;

		// Token: 0x040082AE RID: 33454
		internal readonly string FeatureDescription;

		// Token: 0x040082AF RID: 33455
		internal readonly SPFeatureDependencyError.SPFeatureDependencyErrorType ErrorType;

		// Token: 0x020013CF RID: 5071
		internal enum SPFeatureDependencyErrorType
		{
			// Token: 0x040082B1 RID: 33457
			AutomaticNotInstalled,
			// Token: 0x040082B2 RID: 33458
			AutomaticNotActivated,
			// Token: 0x040082B3 RID: 33459
			Critcal = 100,
			// Token: 0x040082B4 RID: 33460
			ExplicitNotInstalled,
			// Token: 0x040082B5 RID: 33461
			ExplicitNotActivated,
			// Token: 0x040082B6 RID: 33462
			NotInSubscription,
			// Token: 0x040082B7 RID: 33463
			ScopeMismatch
		}
	}
}
