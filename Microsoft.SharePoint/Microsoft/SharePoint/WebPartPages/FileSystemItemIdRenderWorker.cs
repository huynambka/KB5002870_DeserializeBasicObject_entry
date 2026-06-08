using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D5E RID: 11614
	internal class FileSystemItemIdRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C25D RID: 115293 RVA: 0x00996C1C File Offset: 0x00994E1C
		public FileSystemItemIdRenderWorker(Guid siteId, Guid webId)
		{
			this._siteId = siteId;
			this._webId = webId;
		}

		// Token: 0x0601C25E RID: 115294 RVA: 0x00996C48 File Offset: 0x00994E48
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			SPListItem splistItem = navigator.ListItems[navigator._rowIndex];
			string text = navigator.GetRowValue(fieldInfo) as string;
			Guid guid;
			if (Guid.TryParse(text, out guid) && guid != Guid.Empty)
			{
				return FileServiceHelper.EncodeId(this._siteId, this._webId, guid);
			}
			return string.Empty;
		}

		// Token: 0x0401778B RID: 96139
		private Guid _siteId = Guid.Empty;

		// Token: 0x0401778C RID: 96140
		private Guid _webId = Guid.Empty;
	}
}
