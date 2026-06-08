using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DA9 RID: 11689
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public interface IParametersInProvider
	{
		// Token: 0x14000096 RID: 150
		// (add) Token: 0x0601C5B2 RID: 116146
		// (remove) Token: 0x0601C5B3 RID: 116147
		event ParametersInReadyEventHandler ParametersInReady;

		// Token: 0x14000097 RID: 151
		// (add) Token: 0x0601C5B4 RID: 116148
		// (remove) Token: 0x0601C5B5 RID: 116149
		event NoParametersInEventHandler NoParametersIn;

		// Token: 0x0601C5B6 RID: 116150
		void ParametersInConsumerInit(object sender, ParametersInConsumerInitEventArgs parametersInConsumerInitEventArgs);
	}
}
