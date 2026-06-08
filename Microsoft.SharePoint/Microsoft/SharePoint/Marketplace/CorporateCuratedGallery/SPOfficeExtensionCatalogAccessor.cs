using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB1 RID: 7345
	internal class SPOfficeExtensionCatalogAccessor
	{
		// Token: 0x06012310 RID: 74512 RVA: 0x006FE8B9 File Offset: 0x006FCAB9
		internal SPOfficeExtensionCatalogAccessor(SPSite site)
		{
			this.site = site;
		}

		// Token: 0x1700586C RID: 22636
		// (get) Token: 0x06012311 RID: 74513 RVA: 0x006FE8C8 File Offset: 0x006FCAC8
		internal bool IsOfficeExtensionCatalogExistOnRootWeb
		{
			get
			{
				if (this.isOfficeExtensionCatalogExistOnRootWeb == null)
				{
					this.isOfficeExtensionCatalogExistOnRootWeb = new bool?(this.OfficeExtensionCatalog != null);
				}
				return this.isOfficeExtensionCatalogExistOnRootWeb.Value;
			}
		}

		// Token: 0x1700586D RID: 22637
		// (get) Token: 0x06012312 RID: 74514 RVA: 0x006FE8F9 File Offset: 0x006FCAF9
		internal SPList OfficeExtensionCatalog
		{
			get
			{
				if (this.officeExtensionCatalog == null)
				{
					this.officeExtensionCatalog = SPCorporateCuratedGalleryHelper.GetOfficeExtensionCatalog(this.site.RootWeb);
				}
				return this.officeExtensionCatalog;
			}
		}

		// Token: 0x06012313 RID: 74515 RVA: 0x006FE920 File Offset: 0x006FCB20
		[PoundPercentUnsafe(Message = "Use UploadOfficeExtensionManifest(SPResourcePath filePath, SPResourcePath pathToSourceFile, Guid appInstanceID, Guid productID", ID = "77f53000-0976-4989-a33e-a1565a36823a")]
		internal Guid UploadOfficeExtensionManifest(string fileName, string pathToSourceFile, Guid appInstanceID, Guid productID)
		{
			Guid guid;
			using (Stream stream = File.Open(pathToSourceFile, FileMode.Open))
			{
				guid = this.UploadOfficeExtensionManifest(fileName, stream, appInstanceID, productID);
			}
			return guid;
		}

		// Token: 0x06012314 RID: 74516 RVA: 0x006FE960 File Offset: 0x006FCB60
		internal Guid UploadOfficeExtensionManifest(SPResourcePath filePath, string pathToSourceFile, Guid appInstanceID, Guid productID)
		{
			Guid guid;
			using (Stream stream = File.Open(pathToSourceFile, FileMode.Open))
			{
				guid = this.UploadOfficeExtensionManifest(filePath, stream, appInstanceID, productID);
			}
			return guid;
		}

		// Token: 0x06012315 RID: 74517 RVA: 0x006FE9A0 File Offset: 0x006FCBA0
		[PoundPercentUnsafe(Message = "Use UploadOfficeExtenstionManifest(SPResourcePath filePath, Stream stream, Guid AppInstanceID, Guid productID)", ID = "b151e826-ce3a-43d8-a162-3f3b65a6ec42")]
		internal Guid UploadOfficeExtensionManifest(string fileName, Stream stream, Guid appInstanceID, Guid productID)
		{
			this.CheckOfficeExtensionCatalog();
			string text = SPUrlUtility.CombineUrl(this.OfficeExtensionCatalog.RootFolderUrl, fileName);
			SPFile spfile = null;
			Guid uniqueId;
			try
			{
				spfile = this.OfficeExtensionCatalog.RootFolder.Files.Add(text, stream, false);
				SPListItem item = spfile.Item;
				item[GuidConstants.OfficeExtensionAppInstanceIDFieldID] = appInstanceID;
				item[GuidConstants.OfficeExtensionProductIDFieldID] = productID;
				item.SystemUpdate();
				if (spfile.CheckOutType != SPFile.SPCheckOutType.None)
				{
					spfile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
				}
				else if (this.OfficeExtensionCatalog.EnableMinorVersions)
				{
					spfile.Publish(string.Empty);
				}
				if (this.OfficeExtensionCatalog.EnableModeration)
				{
					spfile.Approve(string.Empty);
				}
				uniqueId = spfile.UniqueId;
			}
			catch
			{
				if (spfile != null)
				{
					spfile.Delete();
				}
				throw;
			}
			return uniqueId;
		}

		// Token: 0x06012316 RID: 74518 RVA: 0x006FEA80 File Offset: 0x006FCC80
		internal Guid UploadOfficeExtensionManifest(SPResourcePath filePath, Stream stream, Guid appInstanceID, Guid productID)
		{
			this.CheckOfficeExtensionCatalog();
			SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(this.OfficeExtensionCatalog.RootFolderPath, filePath);
			SPFile spfile = null;
			Guid uniqueId;
			try
			{
				SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
				spfileCollectionAddParameters.Overwrite = false;
				spfile = this.OfficeExtensionCatalog.RootFolder.Files.Add(spresourcePath, stream, spfileCollectionAddParameters);
				SPListItem item = spfile.Item;
				item[GuidConstants.OfficeExtensionAppInstanceIDFieldID] = appInstanceID;
				item[GuidConstants.OfficeExtensionProductIDFieldID] = productID;
				item.SystemUpdate();
				if (spfile.CheckOutType != SPFile.SPCheckOutType.None)
				{
					spfile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
				}
				else if (this.OfficeExtensionCatalog.EnableMinorVersions)
				{
					spfile.Publish(string.Empty);
				}
				if (this.OfficeExtensionCatalog.EnableModeration)
				{
					spfile.Approve(string.Empty);
				}
				uniqueId = spfile.UniqueId;
			}
			catch
			{
				if (spfile != null)
				{
					spfile.Delete();
				}
				throw;
			}
			return uniqueId;
		}

		// Token: 0x06012317 RID: 74519 RVA: 0x006FEB6C File Offset: 0x006FCD6C
		[PoundPercentUnsafe(Message = "Use DeleteItem(SPResourcePath filePath)", ID = "b7c9c4c0-91b9-47e6-b23d-7dc5b2869b3b")]
		internal void DeleteItem(string fileName)
		{
			if (this.OfficeExtensionCatalog != null)
			{
				string text = SPUrlUtility.CombineUrl(this.OfficeExtensionCatalog.RootFolderUrl, fileName);
				SPFile file = this.OfficeExtensionCatalog.ParentWeb.GetFile(text);
				if (file.Exists)
				{
					file.Item.Delete();
				}
			}
		}

		// Token: 0x06012318 RID: 74520 RVA: 0x006FEBB8 File Offset: 0x006FCDB8
		internal void DeleteItem(SPResourcePath filePath)
		{
			if (this.OfficeExtensionCatalog != null)
			{
				SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(this.OfficeExtensionCatalog.RootFolderPath, filePath);
				SPFile file = this.OfficeExtensionCatalog.ParentWeb.GetFile(spresourcePath);
				if (file.Exists)
				{
					file.Item.Delete();
				}
			}
		}

		// Token: 0x06012319 RID: 74521 RVA: 0x006FEC04 File Offset: 0x006FCE04
		internal void DeleteItem(Guid uniqueID)
		{
			try
			{
				if (this.OfficeExtensionCatalog != null)
				{
					SPListItem itemByUniqueId = this.OfficeExtensionCatalog.GetItemByUniqueId(uniqueID);
					itemByUniqueId.Delete();
				}
			}
			catch (ArgumentException)
			{
			}
		}

		// Token: 0x0601231A RID: 74522 RVA: 0x006FEC44 File Offset: 0x006FCE44
		internal void EnsureVersioning()
		{
			if (!this.OfficeExtensionCatalog.EnableVersioning)
			{
				this.OfficeExtensionCatalog.EnableVersioning = true;
				this.OfficeExtensionCatalog.Update();
			}
		}

		// Token: 0x0601231B RID: 74523 RVA: 0x006FEC6C File Offset: 0x006FCE6C
		internal SPOfficeExtensionCatalogItem GetItem(Guid uniqueId, bool throwException)
		{
			SPOfficeExtensionCatalogItem spofficeExtensionCatalogItem = null;
			SPListItem listItem = this.GetListItem(uniqueId, throwException);
			if (throwException && (listItem == null || listItem.File == null))
			{
				SPOfficeExtensionCatalogAccessor.HandleOfficeExtensionNotExist(uniqueId);
			}
			else if (listItem != null && listItem.File != null)
			{
				spofficeExtensionCatalogItem = new SPOfficeExtensionCatalogItem(listItem);
			}
			return spofficeExtensionCatalogItem;
		}

		// Token: 0x0601231C RID: 74524 RVA: 0x006FECB0 File Offset: 0x006FCEB0
		internal void UpdateOfficeExtensionManifest(Guid listItemId, string pathToSourceFile, Guid appInstanceID, Guid productID)
		{
			using (Stream stream = File.Open(pathToSourceFile, FileMode.Open))
			{
				this.UpdateOfficeExtensionManifest(listItemId, stream, appInstanceID, productID);
			}
		}

		// Token: 0x0601231D RID: 74525 RVA: 0x006FECEC File Offset: 0x006FCEEC
		internal void UpdateOfficeExtensionManifest(Guid listItemId, Stream stream, Guid appInstanceID, Guid productID)
		{
			this.CheckOfficeExtensionCatalog();
			SPListItem listItem = this.GetListItem(listItemId, true);
			if (listItem != null && listItem.File != null)
			{
				listItem.File.SaveBinary(stream);
				SPListItem listItem2 = this.GetListItem(listItemId, true);
				listItem2[GuidConstants.OfficeExtensionAppInstanceIDFieldID] = appInstanceID;
				listItem2[GuidConstants.OfficeExtensionProductIDFieldID] = productID;
				listItem2.SystemUpdate();
			}
		}

		// Token: 0x0601231E RID: 74526 RVA: 0x006FED54 File Offset: 0x006FCF54
		private static void HandleOfficeExtensionNotExist(Guid uniqueId)
		{
			ULS.SendTraceTag(1099732U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Agave manifest with specified Id {0} does not exist", new object[] { uniqueId });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_OfficeExtensionManifestNotExist", new object[0]));
		}

		// Token: 0x0601231F RID: 74527 RVA: 0x006FEDA4 File Offset: 0x006FCFA4
		private SPListItem GetListItem(Guid uniqueId, bool throwException)
		{
			SPListItem splistItem = null;
			if (this.OfficeExtensionCatalog != null)
			{
				try
				{
					splistItem = this.OfficeExtensionCatalog.GetItemByUniqueId(uniqueId);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1099733U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Item with Id {0} does not exist in Agave Catalog at {1}", new object[]
					{
						uniqueId,
						this.OfficeExtensionCatalog.RootFolderUrl
					});
					splistItem = null;
				}
			}
			if (splistItem == null && throwException)
			{
				SPOfficeExtensionCatalogAccessor.HandleOfficeExtensionNotExist(uniqueId);
			}
			return splistItem;
		}

		// Token: 0x06012320 RID: 74528 RVA: 0x006FEE24 File Offset: 0x006FD024
		private void CheckOfficeExtensionCatalog()
		{
			if (!this.IsOfficeExtensionCatalogExistOnRootWeb)
			{
				ULS.SendTraceTag(876941U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Agave Catalog does not exist on root web of current site collection {0}", new object[] { this.site.Url });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CorpCuratedGalleryException_OfficeExtensionCatalogNotExistOnRootWeb", new object[0]));
			}
		}

		// Token: 0x0400BD27 RID: 48423
		private SPSite site;

		// Token: 0x0400BD28 RID: 48424
		private SPList officeExtensionCatalog;

		// Token: 0x0400BD29 RID: 48425
		private bool? isOfficeExtensionCatalogExistOnRootWeb;
	}
}
