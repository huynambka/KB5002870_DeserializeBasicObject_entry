using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026D9 RID: 9945
	internal interface IAbstractSyntaxTreeCalculationContext
	{
		// Token: 0x170073C9 RID: 29641
		// (get) Token: 0x06017F4B RID: 98123
		bool RequestIndividualProperties { get; }

		// Token: 0x170073CA RID: 29642
		// (get) Token: 0x06017F4C RID: 98124
		bool RethrowPropertyFunctionValueException { get; }

		// Token: 0x170073CB RID: 29643
		// (get) Token: 0x06017F4D RID: 98125
		SPUser CurrentUser { get; }

		// Token: 0x06017F4E RID: 98126
		object GetCollectionItem(string name);

		// Token: 0x06017F4F RID: 98127
		object GetPropertyValue(string name);
	}
}
