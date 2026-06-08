using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F4D RID: 8013
	internal class SPUserCodeFlighting
	{
		// Token: 0x17005F9B RID: 24475
		// (get) Token: 0x06013D1E RID: 81182 RVA: 0x007AF0E4 File Offset: 0x007AD2E4
		internal bool ExtendUserCodeTimeOutForLongRunningOperations
		{
			get
			{
				return this.m_ExtendUserCodeTimeOutForLongRunningOperations;
			}
		}

		// Token: 0x06013D1F RID: 81183 RVA: 0x007AF0EC File Offset: 0x007AD2EC
		private SPUserCodeFlighting()
		{
			this.TryGetFlights();
		}

		// Token: 0x06013D20 RID: 81184 RVA: 0x007AF0FA File Offset: 0x007AD2FA
		internal static SPUserCodeFlighting GetFlights()
		{
			return new SPUserCodeFlighting();
		}

		// Token: 0x17005F9C RID: 24476
		// (get) Token: 0x06013D21 RID: 81185 RVA: 0x007AF101 File Offset: 0x007AD301
		internal NameValueCollection Flights
		{
			get
			{
				return this.m_flights;
			}
		}

		// Token: 0x06013D22 RID: 81186 RVA: 0x007AF10C File Offset: 0x007AD30C
		private void TryGetFlights()
		{
			try
			{
				this.m_flights = null;
				this.m_ExtendUserCodeTimeOutForLongRunningOperations = DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.ExtendUserCodeTimeOutForLongRunningOperations, null);
				if (this.m_ExtendUserCodeTimeOutForLongRunningOperations)
				{
					this.m_flights = new NameValueCollection();
					ULS.SendTraceTag(17929486U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "ExtendUserCodeTimeOutForLongRunningOperations flight is enabled.");
					this.m_flights.Add("ExtendUserCodeTimeOutForLongRunningOperations", "1");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17929487U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to get flights. Failure will be ignored and operation will continue. Exception is {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0400CF72 RID: 53106
		private bool m_ExtendUserCodeTimeOutForLongRunningOperations;

		// Token: 0x0400CF73 RID: 53107
		private NameValueCollection m_flights;
	}
}
