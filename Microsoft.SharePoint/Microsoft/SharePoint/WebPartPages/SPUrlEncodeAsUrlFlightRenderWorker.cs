using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D49 RID: 11593
	internal class SPUrlEncodeAsUrlFlightRenderWorker : SPFieldRefRenderWorker
	{
		// Token: 0x0601C22D RID: 115245 RVA: 0x00995DF1 File Offset: 0x00993FF1
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPUrlEncodeAsUrlFlightRenderWorker.SupportPoundPercentKillSwitchId, "2/16/2017", "Support PoundPercent for ", SPResourcePathFlight.FlightId.SupportPoundHash))
			{
				return SPHttpUtility.UrlPathEncode(base.RenderField(fieldInfo, navigator), false);
			}
			return base.RenderField(fieldInfo, navigator);
		}

		// Token: 0x04017776 RID: 96118
		private static readonly Guid SupportPoundPercentKillSwitchId = new Guid("0BF5EE86-A0BF-4A01-8D10-BD26C5D4A0F1");
	}
}
