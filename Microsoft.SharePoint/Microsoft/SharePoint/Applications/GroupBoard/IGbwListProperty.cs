using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034E2 RID: 13538
	internal interface IGbwListProperty
	{
		// Token: 0x1700A265 RID: 41573
		string this[string key] { get; set; }

		// Token: 0x0601F925 RID: 129317
		void Update();
	}
}
