using System;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

internal class DocumentSetEventReceiver : SPItemEventReceiver
{
	public override void ItemUpdated(SPItemEventProperties properties)
	{
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("DocumentSetEventReceiver.ItemUpdated");
		monitoredScopeWrapper.RunWithMonitoredScope(delegate
		{
			if (properties.ListItem.ProgId.Equals("Sharepoint.VideoSet", StringComparison.OrdinalIgnoreCase) && PagesListCPVEventReceiver.IsApproveOrScheduled(properties))
			{
				ApproveVideosetContents(properties);
			}
			SPFolder folder = properties.ListItem.Folder;
			DocumentSet documentSet = DocumentSet.GetDocumentSet(folder, properties.ListItem);
			documentSet.SyncMetadata();
		});
	}

	private static void ApproveVideosetContents(SPItemEventProperties properties)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		SPList list = properties.List;
		if (!list.EnableModeration)
		{
			return;
		}
		VideoSet videoSet = VideoSet.GetVideoSet(properties.ListItem.Folder);
		foreach (SPFolder item in (SPBaseCollection)videoSet.Folder.SubFolders)
		{
			SPFolder folder = item;
			CommonUtility.ApproveFolderIfListRequires(list, folder);
		}
		foreach (SPFile item2 in (SPBaseCollection)videoSet.Folder.Files)
		{
			SPFile file = item2;
			CommonUtility.ApproveFileIfListRequires(list, file);
		}
		SPFolder val = videoSet.Folder.SubFolders["Preview Images"];
		foreach (SPFile item3 in (SPBaseCollection)val.Files)
		{
			SPFile file2 = item3;
			CommonUtility.ApproveFileIfListRequires(list, file2);
		}
	}
}
