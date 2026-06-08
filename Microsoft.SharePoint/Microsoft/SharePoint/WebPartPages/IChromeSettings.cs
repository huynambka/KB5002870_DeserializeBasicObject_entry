using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D81 RID: 11649
	internal interface IChromeSettings
	{
		// Token: 0x170092EA RID: 37610
		// (get) Token: 0x0601C3A8 RID: 115624
		string TitleUrl { get; }

		// Token: 0x170092EB RID: 37611
		// (get) Token: 0x0601C3A9 RID: 115625
		string TitleIconImageUrl { get; }

		// Token: 0x170092EC RID: 37612
		// (get) Token: 0x0601C3AA RID: 115626
		string HelpUrl { get; }

		// Token: 0x170092ED RID: 37613
		// (get) Token: 0x0601C3AB RID: 115627
		Unit Width { get; }

		// Token: 0x170092EE RID: 37614
		// (get) Token: 0x0601C3AC RID: 115628
		Unit Height { get; }
	}
}
