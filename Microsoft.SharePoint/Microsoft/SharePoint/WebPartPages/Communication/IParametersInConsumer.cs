using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DA6 RID: 11686
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public interface IParametersInConsumer
	{
		// Token: 0x14000092 RID: 146
		// (add) Token: 0x0601C593 RID: 116115
		// (remove) Token: 0x0601C594 RID: 116116
		event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

		// Token: 0x0601C595 RID: 116117
		void ParametersInReady(object sender, ParametersInReadyEventArgs parametersInReadyEventArgs);

		// Token: 0x0601C596 RID: 116118
		void NoParametersIn(object sender, EventArgs e);
	}
}
