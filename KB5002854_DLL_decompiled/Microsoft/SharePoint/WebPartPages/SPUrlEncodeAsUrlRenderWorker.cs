using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUrlEncodeAsUrlRenderWorker : SPFieldRefRenderWorker
{
	private static readonly Guid SupportPoundPercent = new Guid("A474A873-3E21-4259-8BC7-1EA86EC5A497");

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string text = base.RenderField(fieldInfo, navigator);
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SupportPoundPercent, "1/30/2017", "Support PoundPercent for DataPipe"))
		{
			return SPHttpUtility.UrlPathEncode(text, allowHashParameter: false, encodeUnicodeCharacters: false);
		}
		return SPEncode.UrlEncodeAsUrl(text);
	}
}
