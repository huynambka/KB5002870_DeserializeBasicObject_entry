using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class FileSystemItemIdRenderWorker : SPFieldRenderWorker
{
	private Guid _siteId = Guid.Empty;

	private Guid _webId = Guid.Empty;

	public FileSystemItemIdRenderWorker(Guid siteId, Guid webId)
	{
		_siteId = siteId;
		_webId = webId;
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		_ = navigator.ListItems[navigator._rowIndex];
		string input = navigator.GetRowValue(fieldInfo) as string;
		if (Guid.TryParse(input, out var result) && result != Guid.Empty)
		{
			return FileServiceHelper.EncodeId(_siteId, _webId, result);
		}
		return string.Empty;
	}
}
