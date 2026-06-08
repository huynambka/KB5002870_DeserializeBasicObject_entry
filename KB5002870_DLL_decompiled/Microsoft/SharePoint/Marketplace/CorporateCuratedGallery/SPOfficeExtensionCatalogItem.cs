using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPOfficeExtensionCatalogItem
{
	private SPListItem listItem;

	private string currentVersionLabel;

	internal bool IsCheckedOut => listItem.File.Level == SPFileLevel.Checkout;

	internal bool CanUpgrade
	{
		get
		{
			if (listItem.File.Level == SPFileLevel.Published)
			{
				return true;
			}
			return false;
		}
	}

	internal string CurrentVersionLabel
	{
		get
		{
			if (currentVersionLabel == null)
			{
				if (listItem.File.CheckOutType == SPFile.SPCheckOutType.None)
				{
					currentVersionLabel = listItem.File.UIVersionLabel;
				}
				else
				{
					foreach (SPFileVersion version in listItem.File.Versions)
					{
						if (version.IsCurrentVersion && version.Level != SPFileLevel.Checkout)
						{
							currentVersionLabel = version.VersionLabel;
							break;
						}
					}
				}
			}
			return currentVersionLabel;
		}
	}

	internal SPOfficeExtensionCatalogItem(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (listItem.File == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_ListItemNotFile"), "listItem");
		}
		this.listItem = listItem;
	}

	internal void CheckOut()
	{
		listItem.File.CheckOut();
	}

	internal bool UndoCheckOut()
	{
		if (listItem.File.CheckOutType == SPFile.SPCheckOutType.None)
		{
			return false;
		}
		listItem.File.UndoCheckOut();
		return true;
	}

	internal void Checkin(string comment)
	{
		if (listItem.ParentList.EnableMinorVersions)
		{
			listItem.File.CheckIn(comment, SPCheckinType.MajorCheckIn);
		}
		else
		{
			listItem.File.CheckIn(comment);
		}
		if (listItem.ParentList.EnableModeration)
		{
			listItem.File.Approve(string.Empty);
		}
	}

	internal void RestoreToVersion(string labelVersionToBeLatest, string labelVersionToBeCurrent)
	{
		if (CompareVersion(labelVersionToBeLatest, labelVersionToBeCurrent) <= 0)
		{
			ULS.SendTraceTag(1099734u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Version to be latest cannot be earlier than the version to be current");
			throw new SPException(SPResource.GetString(CultureInfo.InstalledUICulture, "CorpCuratedGalleryException_CannotRestoreToSpecifiedState"));
		}
		if (!HasVersion(labelVersionToBeCurrent))
		{
			HandleMissingVersion(labelVersionToBeCurrent);
		}
		if (!HasVersion(labelVersionToBeLatest))
		{
			if (listItem.ParentList.EnableMinorVersions)
			{
				listItem.File.UnPublish(string.Empty);
				Refresh();
				if (!HasVersion(labelVersionToBeLatest))
				{
					HandleMissingVersion(labelVersionToBeLatest);
				}
			}
			else
			{
				HandleMissingVersion(labelVersionToBeLatest);
			}
		}
		string versionLabel = null;
		SPFileLevel versionLevel = SPFileLevel.Draft;
		GetLatestVersion(out versionLabel, out versionLevel);
		if (CompareVersion(versionLabel, labelVersionToBeLatest) == 0 && versionLevel == SPFileLevel.Checkout && CompareVersion(CurrentVersionLabel, labelVersionToBeCurrent) == 0)
		{
			return;
		}
		if (CompareVersion(CurrentVersionLabel, labelVersionToBeLatest) == 0)
		{
			if (!IsCheckedOut)
			{
				listItem.File.CheckOut();
				Refresh();
			}
			listItem.File.Versions.RestoreByLabel(labelVersionToBeCurrent);
			listItem.File.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
			Refresh();
		}
		if (listItem.ParentList.EnableModeration && listItem.File.Level == SPFileLevel.Draft)
		{
			listItem.File.Approve(string.Empty);
			Refresh();
		}
		if (listItem.File.Level != SPFileLevel.Checkout)
		{
			listItem.File.CheckOut();
		}
		listItem.File.Versions.RestoreByLabel(labelVersionToBeLatest);
	}

	internal void GetLatestVersion(out string versionLabel, out SPFileLevel versionLevel)
	{
		versionLabel = listItem.File.UIVersionLabel;
		versionLevel = listItem.File.Level;
	}

	internal void DeleteVersion(string versionLabel, bool throwException)
	{
		SPFileVersion sPFileVersion = TryGetVersionFromLabel(versionLabel);
		if (throwException && (sPFileVersion == null || sPFileVersion.IsCurrentVersion))
		{
			ULS.SendTraceTag(1099735u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Version {0} cannot be deleted from list item with Id {0}", listItem.UniqueId);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_VersionCannotBeDeleted"));
		}
		if (sPFileVersion != null && !sPFileVersion.IsCurrentVersion)
		{
			sPFileVersion.Delete();
		}
	}

	internal bool HasVersion(string versionLabel)
	{
		SPFileVersion sPFileVersion = TryGetVersionFromLabel(versionLabel);
		if (sPFileVersion != null || CompareVersion(versionLabel, listItem.File.UIVersionLabel) == 0)
		{
			return true;
		}
		return false;
	}

	internal void SetKillbitField(bool value)
	{
		listItem[GuidConstants.OfficeExtensionKillbitFieldID] = value;
		listItem.SystemUpdate();
	}

	private void Refresh()
	{
		Guid uniqueId = listItem.UniqueId;
		listItem = listItem.ParentList.GetItemByUniqueId(uniqueId);
		currentVersionLabel = null;
	}

	private SPFileVersion TryGetVersionFromLabel(string versionLabel)
	{
		SPFileVersion result = null;
		try
		{
			result = listItem.File.Versions.GetVersionFromLabel(versionLabel);
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	private static int CompareVersion(string versionLabel1, string versionLabel2)
	{
		Version version = null;
		Version value = null;
		return version.CompareTo(value);
	}

	private static void HandleMissingVersion(string missingVersionLabel)
	{
		ULS.SendTraceTag(1099739u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find specified version {0} of the Agave manifest.", missingVersionLabel);
		throw new SPException(SPResource.GetString(CultureInfo.InstalledUICulture, "CorpCuratedGalleryException_CannotFindSpecifiedVersion"));
	}
}
