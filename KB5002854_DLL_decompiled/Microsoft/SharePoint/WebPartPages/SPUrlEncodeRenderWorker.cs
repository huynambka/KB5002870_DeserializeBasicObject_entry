using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUrlEncodeRenderWorker : SPFieldRefRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return SPEncode.UrlEncode(base.RenderField(fieldInfo, navigator));
	}
}
