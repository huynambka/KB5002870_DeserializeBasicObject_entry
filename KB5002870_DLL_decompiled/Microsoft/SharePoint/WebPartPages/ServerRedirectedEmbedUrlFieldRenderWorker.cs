using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class ServerRedirectedEmbedUrlFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		SPWeb parentWeb = navigator._listItems.List.ParentWeb;
		string serverRelativeUrl = GetServerRelativeUrl(fieldInfo, navigator);
		SPWOPIAction sPWOPIAction = SPWOPIAction.InteractivePreview;
		if (!SPWOPIHost.IsWOPIEnabled(navigator._listItems.List, sPWOPIAction))
		{
			return string.Empty;
		}
		return SPWOPIHost.TryGetFrameUrl(parentWeb.Url, serverRelativeUrl, GetUniqueId(fieldInfo, navigator), GetHTMLFileType(fieldInfo, navigator), sPWOPIAction);
	}
}
