using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034B5 RID: 13493
	internal sealed class CallTrackingAlertHandler : IAlertUpdateHandler
	{
		// Token: 0x0601F82E RID: 129070 RVA: 0x00AF4054 File Offset: 0x00AF2254
		public bool PostUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
		{
			return true;
		}

		// Token: 0x0601F82F RID: 129071 RVA: 0x00AF4057 File Offset: 0x00AF2257
		public bool PreUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
		{
			a.Filter = "<Query><Eq><FieldRef Name=\"Confidential/New\" /><Value type=\"Boolean\">0</Value></Eq></Query>";
			return true;
		}
	}
}
