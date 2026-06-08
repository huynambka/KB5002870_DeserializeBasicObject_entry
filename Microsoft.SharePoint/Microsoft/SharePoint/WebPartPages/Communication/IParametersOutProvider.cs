using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E57 RID: 11863
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public interface IParametersOutProvider
	{
		// Token: 0x140000AE RID: 174
		// (add) Token: 0x0601CAC5 RID: 117445
		// (remove) Token: 0x0601CAC6 RID: 117446
		event ParametersOutProviderInitEventHandler ParametersOutProviderInit;

		// Token: 0x140000AF RID: 175
		// (add) Token: 0x0601CAC7 RID: 117447
		// (remove) Token: 0x0601CAC8 RID: 117448
		event ParametersOutReadyEventHandler ParametersOutReady;

		// Token: 0x140000B0 RID: 176
		// (add) Token: 0x0601CAC9 RID: 117449
		// (remove) Token: 0x0601CACA RID: 117450
		event NoParametersOutEventHandler NoParametersOut;
	}
}
