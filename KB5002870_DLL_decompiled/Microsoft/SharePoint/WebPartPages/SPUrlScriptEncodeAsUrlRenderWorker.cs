using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUrlScriptEncodeAsUrlRenderWorker : SPFieldRefRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return SPHttpUtility.EcmaScriptStringLiteralEncode(base.RenderField(fieldInfo, navigator));
	}
}
