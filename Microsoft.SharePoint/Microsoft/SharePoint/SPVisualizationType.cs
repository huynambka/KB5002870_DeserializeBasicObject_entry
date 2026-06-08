using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F6 RID: 5878
	[ClientCallableType(ServerTypeId = "124CDC1E-873C-45B1-89B8-08E32540536E", ValueObject = true, IsBeta = true, Name = "VisualizationType")]
	internal enum SPVisualizationType
	{
		// Token: 0x04009601 RID: 38401
		Standard,
		// Token: 0x04009602 RID: 38402
		Custom,
		// Token: 0x04009603 RID: 38403
		VisualizationApp
	}
}
