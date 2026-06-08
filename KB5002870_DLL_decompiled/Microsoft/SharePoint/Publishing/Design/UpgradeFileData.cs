using Microsoft.SharePoint.Publishing.Internal.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing.Design;

internal class UpgradeFileData
{
	private string fileName;

	private string backupFileName;

	private SPListItem designItem;

	private FileWithStatus htmlDesignFile;

	private bool isItemSet;

	private bool isFileSet;

	internal SPLog upgradeLog { get; private set; }

	internal SPWeb web { get; private set; }

	internal string ServerRelativePath => CommonUtilities.ConcatUrls(web.ServerRelativeUrl, "_catalogs/masterpage", fileName);

	private SPListItem DesignItem
	{
		get
		{
			if (!isItemSet)
			{
				designItem = DesignUtilities.GetFileAtUrlIfExist(web, ServerRelativePath);
				if (designItem == null)
				{
					upgradeLog.Info("File {0} does not existed in web {1}", new object[2] { ServerRelativePath, web.Url });
				}
				isItemSet = true;
			}
			return designItem;
		}
	}

	internal FileWithStatus HtmlDesignFile
	{
		get
		{
			if (!isFileSet)
			{
				htmlDesignFile = ((DesignItem == null) ? null : DesignUtilities.GetFileWithStatus(web, DesignItem));
			}
			return htmlDesignFile;
		}
	}

	internal UpgradeFileData(SPWeb web, string fileName, string backupFileName = null)
	{
		this.web = web;
		this.fileName = fileName;
		this.backupFileName = backupFileName;
		upgradeLog = SPLog.GetInstance(typeof(PublishingFeatureHandler));
	}

	internal void BackUp()
	{
		if (DesignItem != null && DesignItem.File.Exists)
		{
			upgradeLog.Info("Backup file {0} from web {1} to {2}", new object[3] { ServerRelativePath, web.Url, backupFileName });
			DesignItem.File.CopyTo(CommonUtilities.ConcatUrls("_catalogs/masterpage", backupFileName), true);
		}
		else
		{
			upgradeLog.Info("Could not find file {0} on web {1}, skipping upgrade of this file.", new object[2] { ServerRelativePath, web.Url });
		}
	}

	internal void Delete()
	{
		if (DesignItem != null && DesignItem.File.Exists)
		{
			BaseUpgradeAction.TryDeleteFile(upgradeLog, DesignItem.File);
		}
	}

	internal void Disassociate()
	{
		if (HtmlDesignFile is AssociatedFile associatedFile)
		{
			associatedFile.Disassociate();
			associatedFile.EditableListItem.SystemUpdate();
		}
	}

	internal bool IsNoneditableFileGhosted()
	{
		if (!(HtmlDesignFile is AssociatedFile associatedFile))
		{
			upgradeLog.Info("File {0} at web {1} is not an html design. Skipping upgrade of this file.", new object[2] { ServerRelativePath, web.Url });
			return false;
		}
		if (!associatedFile.NonEditableExist)
		{
			upgradeLog.Info("Could not find the converted design of file {0} on web {1}, skipping upgrade of this file.", new object[2] { ServerRelativePath, web.Url });
			return false;
		}
		if (!DesignUtilities.IsFileUnghosted(associatedFile.NonEditableSharePointFile))
		{
			upgradeLog.Info("Upgrading file {0} on web {1}.", new object[2] { ServerRelativePath, web.Url });
			return true;
		}
		upgradeLog.Info("The converted design has been changed, skipping upgrade for file {0} on web {1}.", new object[2] { ServerRelativePath, web.Url });
		return false;
	}
}
