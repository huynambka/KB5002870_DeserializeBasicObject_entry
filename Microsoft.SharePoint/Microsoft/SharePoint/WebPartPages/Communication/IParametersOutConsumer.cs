using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E58 RID: 11864
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public interface IParametersOutConsumer
	{
		// Token: 0x0601CACB RID: 117451
		void ParametersOutProviderInit(object sender, ParametersOutProviderInitEventArgs parametersOutProviderInitEventArgs);

		// Token: 0x0601CACC RID: 117452
		void ParametersOutReady(object sender, ParametersOutReadyEventArgs parametersOutReadyEventArgs);

		// Token: 0x0601CACD RID: 117453
		void NoParametersOut(object sender, EventArgs e);
	}
}
