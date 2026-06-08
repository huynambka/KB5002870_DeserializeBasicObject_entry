using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPEncodeFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string text = null;
		text = HttpUtility.HtmlDecode(base.RenderField(fieldInfo, navigator));
		return SPHttpUtility.EcmaScriptStringLiteralEncode(text);
	}
}
