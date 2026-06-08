using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D6E RID: 11630
	internal interface IConnector
	{
		// Token: 0x0601C301 RID: 115457
		InterfaceProperties GetInterfacePropertiesByName(string interfaceName);

		// Token: 0x0601C302 RID: 115458
		ConnectionRunAt CanRunAt();

		// Token: 0x0601C303 RID: 115459
		void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt);

		// Token: 0x0601C304 RID: 115460
		void PartCommunicationInit();

		// Token: 0x0601C305 RID: 115461
		void PartCommunicationMain();
	}
}
