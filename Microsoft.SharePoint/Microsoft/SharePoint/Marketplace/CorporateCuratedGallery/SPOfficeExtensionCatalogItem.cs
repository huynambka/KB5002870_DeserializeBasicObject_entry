using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB2 RID: 7346
	internal class SPOfficeExtensionCatalogItem
	{
		// Token: 0x06012321 RID: 74529 RVA: 0x006FEE80 File Offset: 0x006FD080
		internal SPOfficeExtensionCatalogItem(SPListItem listItem)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			if (listItem.File == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_ListItemNotFile", new object[0]), "listItem");
			}
			this.listItem = listItem;
		}

		// Token: 0x1700586E RID: 22638
		// (get) Token: 0x06012322 RID: 74530 RVA: 0x006FEED0 File Offset: 0x006FD0D0
		internal bool IsCheckedOut
		{
			get
			{
				return this.listItem.File.Level == SPFileLevel.Checkout;
			}
		}

		// Token: 0x1700586F RID: 22639
		// (get) Token: 0x06012323 RID: 74531 RVA: 0x006FEEE9 File Offset: 0x006FD0E9
		internal bool CanUpgrade
		{
			get
			{
				return this.listItem.File.Level == SPFileLevel.Published;
			}
		}

		// Token: 0x17005870 RID: 22640
		// (get) Token: 0x06012324 RID: 74532 RVA: 0x006FEF04 File Offset: 0x006FD104
		internal string CurrentVersionLabel
		{
			get
			{
				if (this.currentVersionLabel == null)
				{
					if (this.listItem.File.CheckOutType == SPFile.SPCheckOutType.None)
					{
						this.currentVersionLabel = this.listItem.File.UIVersionLabel;
					}
					else
					{
						foreach (object obj in this.listItem.File.Versions)
						{
							SPFileVersion spfileVersion = (SPFileVersion)obj;
							if (spfileVersion.IsCurrentVersion && spfileVersion.Level != SPFileLevel.Checkout)
							{
								this.currentVersionLabel = spfileVersion.VersionLabel;
								break;
							}
						}
					}
				}
				return this.currentVersionLabel;
			}
		}

		// Token: 0x06012325 RID: 74533 RVA: 0x006FEFC0 File Offset: 0x006FD1C0
		internal void CheckOut()
		{
			this.listItem.File.CheckOut();
		}

		// Token: 0x06012326 RID: 74534 RVA: 0x006FEFD2 File Offset: 0x006FD1D2
		internal bool UndoCheckOut()
		{
			if (this.listItem.File.CheckOutType == SPFile.SPCheckOutType.None)
			{
				return false;
			}
			this.listItem.File.UndoCheckOut();
			return true;
		}

		// Token: 0x06012327 RID: 74535 RVA: 0x006FEFFC File Offset: 0x006FD1FC
		internal void Checkin(string comment)
		{
			if (this.listItem.ParentList.EnableMinorVersions)
			{
				this.listItem.File.CheckIn(comment, SPCheckinType.MajorCheckIn);
			}
			else
			{
				this.listItem.File.CheckIn(comment);
			}
			if (this.listItem.ParentList.EnableModeration)
			{
				this.listItem.File.Approve(string.Empty);
			}
		}

		// Token: 0x06012328 RID: 74536 RVA: 0x006FF068 File Offset: 0x006FD268
		internal void RestoreToVersion(string labelVersionToBeLatest, string labelVersionToBeCurrent)
		{
			if (SPOfficeExtensionCatalogItem.CompareVersion(labelVersionToBeLatest, labelVersionToBeCurrent) <= 0)
			{
				ULS.SendTraceTag(1099734U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Version to be latest cannot be earlier than the version to be current");
				throw new SPException(SPResource.GetString(CultureInfo.InstalledUICulture, "CorpCuratedGalleryException_CannotRestoreToSpecifiedState", new object[0]));
			}
			if (!this.HasVersion(labelVersionToBeCurrent))
			{
				SPOfficeExtensionCatalogItem.HandleMissingVersion(labelVersionToBeCurrent);
			}
			if (!this.HasVersion(labelVersionToBeLatest))
			{
				if (this.listItem.ParentList.EnableMinorVersions)
				{
					this.listItem.File.UnPublish(string.Empty);
					this.Refresh();
					if (!this.HasVersion(labelVersionToBeLatest))
					{
						SPOfficeExtensionCatalogItem.HandleMissingVersion(labelVersionToBeLatest);
					}
				}
				else
				{
					SPOfficeExtensionCatalogItem.HandleMissingVersion(labelVersionToBeLatest);
				}
			}
			string text = null;
			SPFileLevel spfileLevel = SPFileLevel.Draft;
			this.GetLatestVersion(out text, out spfileLevel);
			if (SPOfficeExtensionCatalogItem.CompareVersion(text, labelVersionToBeLatest) == 0 && spfileLevel == SPFileLevel.Checkout && SPOfficeExtensionCatalogItem.CompareVersion(this.CurrentVersionLabel, labelVersionToBeCurrent) == 0)
			{
				return;
			}
			if (SPOfficeExtensionCatalogItem.CompareVersion(this.CurrentVersionLabel, labelVersionToBeLatest) == 0)
			{
				if (!this.IsCheckedOut)
				{
					this.listItem.File.CheckOut();
					this.Refresh();
				}
				this.listItem.File.Versions.RestoreByLabel(labelVersionToBeCurrent);
				this.listItem.File.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
				this.Refresh();
			}
			if (this.listItem.ParentList.EnableModeration && this.listItem.File.Level == SPFileLevel.Draft)
			{
				this.listItem.File.Approve(string.Empty);
				this.Refresh();
			}
			if (this.listItem.File.Level != SPFileLevel.Checkout)
			{
				this.listItem.File.CheckOut();
			}
			this.listItem.File.Versions.RestoreByLabel(labelVersionToBeLatest);
		}

		// Token: 0x06012329 RID: 74537 RVA: 0x006FF215 File Offset: 0x006FD415
		internal void GetLatestVersion(out string versionLabel, out SPFileLevel versionLevel)
		{
			versionLabel = this.listItem.File.UIVersionLabel;
			versionLevel = this.listItem.File.Level;
		}

		// Token: 0x0601232A RID: 74538 RVA: 0x006FF23C File Offset: 0x006FD43C
		internal void DeleteVersion(string versionLabel, bool throwException)
		{
			SPFileVersion spfileVersion = this.TryGetVersionFromLabel(versionLabel);
			if (throwException && (spfileVersion == null || spfileVersion.IsCurrentVersion))
			{
				ULS.SendTraceTag(1099735U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Version {0} cannot be deleted from list item with Id {0}", new object[] { this.listItem.UniqueId });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_VersionCannotBeDeleted", new object[0]));
			}
			if (spfileVersion != null && !spfileVersion.IsCurrentVersion)
			{
				spfileVersion.Delete();
			}
		}

		// Token: 0x0601232B RID: 74539 RVA: 0x006FF2BC File Offset: 0x006FD4BC
		internal bool HasVersion(string versionLabel)
		{
			return this.TryGetVersionFromLabel(versionLabel) != null || SPOfficeExtensionCatalogItem.CompareVersion(versionLabel, this.listItem.File.UIVersionLabel) == 0;
		}

		// Token: 0x0601232C RID: 74540 RVA: 0x006FF2EF File Offset: 0x006FD4EF
		internal void SetKillbitField(bool value)
		{
			this.listItem[GuidConstants.OfficeExtensionKillbitFieldID] = value;
			this.listItem.SystemUpdate();
		}

		// Token: 0x0601232D RID: 74541 RVA: 0x006FF314 File Offset: 0x006FD514
		private void Refresh()
		{
			Guid uniqueId = this.listItem.UniqueId;
			this.listItem = this.listItem.ParentList.GetItemByUniqueId(uniqueId);
			this.currentVersionLabel = null;
		}

		// Token: 0x0601232E RID: 74542 RVA: 0x006FF34C File Offset: 0x006FD54C
		private SPFileVersion TryGetVersionFromLabel(string versionLabel)
		{
			SPFileVersion spfileVersion = null;
			try
			{
				spfileVersion = this.listItem.File.Versions.GetVersionFromLabel(versionLabel);
			}
			catch (ArgumentException)
			{
			}
			return spfileVersion;
		}

		// Token: 0x0601232F RID: 74543 RVA: 0x006FF388 File Offset: 0x006FD588
		private static int CompareVersion(string versionLabel1, string versionLabel2)
		{
			Version version = null;
			Version version2 = null;
			return version.CompareTo(version2);
		}

		// Token: 0x06012330 RID: 74544 RVA: 0x006FF3A0 File Offset: 0x006FD5A0
		private static void HandleMissingVersion(string missingVersionLabel)
		{
			ULS.SendTraceTag(1099739U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find specified version {0} of the Agave manifest.", new object[] { missingVersionLabel });
			throw new SPException(SPResource.GetString(CultureInfo.InstalledUICulture, "CorpCuratedGalleryException_CannotFindSpecifiedVersion", new object[0]));
		}

		// Token: 0x0400BD2A RID: 48426
		private SPListItem listItem;

		// Token: 0x0400BD2B RID: 48427
		private string currentVersionLabel;
	}
}
