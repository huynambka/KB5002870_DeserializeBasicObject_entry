using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D5A RID: 11610
	internal class ServerRedirectedEmbedUrlFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C254 RID: 115284 RVA: 0x00996758 File Offset: 0x00994958
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			SPWeb parentWeb = navigator._listItems.List.ParentWeb;
			string serverRelativeUrl = base.GetServerRelativeUrl(fieldInfo, navigator);
			SPWOPIAction spwopiaction = SPWOPIAction.InteractivePreview;
			if (!SPWOPIHost.IsWOPIEnabled(navigator._listItems.List, spwopiaction))
			{
				return string.Empty;
			}
			return SPWOPIHost.TryGetFrameUrl(parentWeb.Url, serverRelativeUrl, base.GetUniqueId(fieldInfo, navigator), base.GetHTMLFileType(fieldInfo, navigator), spwopiaction);
		}
	}
}
