using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034B6 RID: 13494
	internal sealed class CirculationAlertHandler : IAlertUpdateHandler
	{
		// Token: 0x0601F831 RID: 129073 RVA: 0x00AF406D File Offset: 0x00AF226D
		public bool PostUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
		{
			return true;
		}

		// Token: 0x0601F832 RID: 129074 RVA: 0x00AF4070 File Offset: 0x00AF2270
		public bool PreUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
		{
			a.Filter = "<Query><Eq><FieldRef Name=\"Confidential/New\" /><Value type=\"Boolean\">0</Value></Eq></Query>";
			return true;
		}
	}
}
