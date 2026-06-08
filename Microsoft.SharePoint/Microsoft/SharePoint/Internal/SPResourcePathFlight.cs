using System;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x020015F7 RID: 5623
	public class SPResourcePathFlight
	{
		// Token: 0x0600E52C RID: 58668 RVA: 0x005A05AC File Offset: 0x0059E7AC
		public static bool UsePathAPIWithInactiveKillSwitch(Guid killSwitchId, string killSwitchCreationDate, string killSwitchName)
		{
			return SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(killSwitchId, killSwitchCreationDate, killSwitchName, SPResourcePathFlight.FlightId.SupportPoundHash);
		}

		// Token: 0x0600E52D RID: 58669 RVA: 0x005A05B7 File Offset: 0x0059E7B7
		public static bool UsePathAPIWithInactiveKillSwitch(Guid killSwitchId, string killSwitchCreationDate, string killSwitchName, SPResourcePathFlight.FlightId flight)
		{
			return !SPKillSwitch.IsActivated(killSwitchId, killSwitchCreationDate, killSwitchName);
		}

		// Token: 0x020015F8 RID: 5624
		public enum FlightId
		{
			// Token: 0x04009031 RID: 36913
			SupportPoundHash,
			// Token: 0x04009032 RID: 36914
			SupportPoundHash2
		}
	}
}
