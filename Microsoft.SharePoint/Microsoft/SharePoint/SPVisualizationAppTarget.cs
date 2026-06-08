using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011D4 RID: 4564
	[ClientCallableType(ServerTypeId = "2A051FDE-94FE-4F02-BA65-1C528BEDEA57", ValueObject = true, IsBeta = true, Name = "VisualizationAppTarget")]
	internal enum SPVisualizationAppTarget
	{
		// Token: 0x04006B1B RID: 27419
		RichClient,
		// Token: 0x04006B1C RID: 27420
		Browser
	}
}
