using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUrlEncodeAsUrlFlightRenderWorker : SPFieldRefRenderWorker
{
	private static readonly Guid SupportPoundPercentKillSwitchId = new Guid("0BF5EE86-A0BF-4A01-8D10-BD26C5D4A0F1");

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SupportPoundPercentKillSwitchId, "2/16/2017", "Support PoundPercent for ", SPResourcePathFlight.FlightId.SupportPoundHash))
		{
			return SPHttpUtility.UrlPathEncode(base.RenderField(fieldInfo, navigator), allowHashParameter: false);
		}
		return base.RenderField(fieldInfo, navigator);
	}
}
