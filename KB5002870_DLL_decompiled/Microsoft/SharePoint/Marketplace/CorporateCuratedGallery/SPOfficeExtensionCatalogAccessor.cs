using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPOfficeExtensionCatalogAccessor
{
	private SPSite site;

	private SPList officeExtensionCatalog;

	private bool? isOfficeExtensionCatalogExistOnRootWeb;

	internal bool IsOfficeExtensionCatalogExistOnRootWeb
	{
		get
		{
			if (!isOfficeExtensionCatalogExistOnRootWeb.HasValue)
			{
				isOfficeExtensionCatalogExistOnRootWeb = OfficeExtensionCatalog != null;
			}
			return isOfficeExtensionCatalogExistOnRootWeb.Value;
		}
	}

	internal SPList OfficeExtensionCatalog
	{
		get
		{
			if (officeExtensionCatalog == null)
			{
				officeExtensionCatalog = SPCorporateCuratedGalleryHelper.GetOfficeExtensionCatalog(site.RootWeb);
			}
			return officeExtensionCatalog;
		}
	}

	internal SPOfficeExtensionCatalogAccessor(SPSite site)
	{
		this.site = site;
	}

	[PoundPercentUnsafe(Message = "Use UploadOfficeExtensionManifest(SPResourcePath filePath, SPResourcePath pathToSourceFile, Guid appInstanceID, Guid productID", ID = "77f53000-0976-4989-a33e-a1565a36823a")]
	internal Guid UploadOfficeExtensionManifest(string fileName, string pathToSourceFile, Guid appInstanceID, Guid productID)
	{
		using Stream stream = File.Open(pathToSourceFile, FileMode.Open);
		return UploadOfficeExtensionManifest(fileName, stream, appInstanceID, productID);
	}

	internal Guid UploadOfficeExtensionManifest(SPResourcePath filePath, string pathToSourceFile, Guid appInstanceID, Guid productID)
	{
		using Stream stream = File.Open(pathToSourceFile, FileMode.Open);
		return UploadOfficeExtensionManifest(filePath, stream, appInstanceID, productID);
	}

	[PoundPercentUnsafe(Message = "Use UploadOfficeExtenstionManifest(SPResourcePath filePath, Stream stream, Guid AppInstanceID, Guid productID)", ID = "b151e826-ce3a-43d8-a162-3f3b65a6ec42")]
	internal Guid UploadOfficeExtensionManifest(string fileName, Stream stream, Guid appInstanceID, Guid productID)
	{
		CheckOfficeExtensionCatalog();
		string urlOfFile = SPUrlUtility.CombineUrl(OfficeExtensionCatalog.RootFolderUrl, fileName);
		SPFile sPFile = null;
		try
		{
			sPFile = OfficeExtensionCatalog.RootFolder.Files.Add(urlOfFile, stream, overwrite: false);
			SPListItem item = sPFile.Item;
			item[GuidConstants.OfficeExtensionAppInstanceIDFieldID] = appInstanceID;
			item[GuidConstants.OfficeExtensionProductIDFieldID] = productID;
			item.SystemUpdate();
			if (sPFile.CheckOutType != SPFile.SPCheckOutType.None)
			{
				sPFile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
			}
			else if (OfficeExtensionCatalog.EnableMinorVersions)
			{
				sPFile.Publish(string.Empty);
			}
			if (OfficeExtensionCatalog.EnableModeration)
			{
				sPFile.Approve(string.Empty);
			}
			return sPFile.UniqueId;
		}
		catch
		{
			sPFile?.Delete();
			throw;
		}
	}

	internal Guid UploadOfficeExtensionManifest(SPResourcePath filePath, Stream stream, Guid appInstanceID, Guid productID)
	{
		CheckOfficeExtensionCatalog();
		SPResourcePath filePath2 = SPUrlUtility.CombineUrl(OfficeExtensionCatalog.RootFolderPath, filePath);
		SPFile sPFile = null;
		try
		{
			SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
			sPFileCollectionAddParameters.Overwrite = false;
			sPFile = OfficeExtensionCatalog.RootFolder.Files.Add(filePath2, stream, sPFileCollectionAddParameters);
			SPListItem item = sPFile.Item;
			item[GuidConstants.OfficeExtensionAppInstanceIDFieldID] = appInstanceID;
			item[GuidConstants.OfficeExtensionProductIDFieldID] = productID;
			item.SystemUpdate();
			if (sPFile.CheckOutType != SPFile.SPCheckOutType.None)
			{
				sPFile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
			}
			else if (OfficeExtensionCatalog.EnableMinorVersions)
			{
				sPFile.Publish(string.Empty);
			}
			if (OfficeExtensionCatalog.EnableModeration)
			{
				sPFile.Approve(string.Empty);
			}
			return sPFile.UniqueId;
		}
		catch
		{
			sPFile?.Delete();
			throw;
		}
	}

	[PoundPercentUnsafe(Message = "Use DeleteItem(SPResourcePath filePath)", ID = "b7c9c4c0-91b9-47e6-b23d-7dc5b2869b3b")]
	internal void DeleteItem(string fileName)
	{
		if (OfficeExtensionCatalog != null)
		{
			string strUrl = SPUrlUtility.CombineUrl(OfficeExtensionCatalog.RootFolderUrl, fileName);
			SPFile file = OfficeExtensionCatalog.ParentWeb.GetFile(strUrl);
			if (file.Exists)
			{
				file.Item.Delete();
			}
		}
	}

	internal void DeleteItem(SPResourcePath filePath)
	{
		if (OfficeExtensionCatalog != null)
		{
			SPResourcePath path = SPUrlUtility.CombineUrl(OfficeExtensionCatalog.RootFolderPath, filePath);
			SPFile file = OfficeExtensionCatalog.ParentWeb.GetFile(path);
			if (file.Exists)
			{
				file.Item.Delete();
			}
		}
	}

	internal void DeleteItem(Guid uniqueID)
	{
		try
		{
			if (OfficeExtensionCatalog != null)
			{
				SPListItem itemByUniqueId = OfficeExtensionCatalog.GetItemByUniqueId(uniqueID);
				itemByUniqueId.Delete();
			}
		}
		catch (ArgumentException)
		{
		}
	}

	internal void EnsureVersioning()
	{
		if (!OfficeExtensionCatalog.EnableVersioning)
		{
			OfficeExtensionCatalog.EnableVersioning = true;
			OfficeExtensionCatalog.Update();
		}
	}

	internal SPOfficeExtensionCatalogItem GetItem(Guid uniqueId, bool throwException)
	{
		SPOfficeExtensionCatalogItem result = null;
		SPListItem listItem = GetListItem(uniqueId, throwException);
		if (throwException && (listItem == null || listItem.File == null))
		{
			HandleOfficeExtensionNotExist(uniqueId);
		}
		else if (listItem != null && listItem.File != null)
		{
			result = new SPOfficeExtensionCatalogItem(listItem);
		}
		return result;
	}

	internal void UpdateOfficeExtensionManifest(Guid listItemId, string pathToSourceFile, Guid appInstanceID, Guid productID)
	{
		using Stream stream = File.Open(pathToSourceFile, FileMode.Open);
		UpdateOfficeExtensionManifest(listItemId, stream, appInstanceID, productID);
	}

	internal void UpdateOfficeExtensionManifest(Guid listItemId, Stream stream, Guid appInstanceID, Guid productID)
	{
		CheckOfficeExtensionCatalog();
		SPListItem listItem = GetListItem(listItemId, throwException: true);
		if (listItem != null && listItem.File != null)
		{
			listItem.File.SaveBinary(stream);
			SPListItem listItem2 = GetListItem(listItemId, throwException: true);
			listItem2[GuidConstants.OfficeExtensionAppInstanceIDFieldID] = appInstanceID;
			listItem2[GuidConstants.OfficeExtensionProductIDFieldID] = productID;
			listItem2.SystemUpdate();
		}
	}

	private static void HandleOfficeExtensionNotExist(Guid uniqueId)
	{
		ULS.SendTraceTag(1099732u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Agave manifest with specified Id {0} does not exist", uniqueId);
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_OfficeExtensionManifestNotExist"));
	}

	private SPListItem GetListItem(Guid uniqueId, bool throwException)
	{
		SPListItem sPListItem = null;
		if (OfficeExtensionCatalog != null)
		{
			try
			{
				sPListItem = OfficeExtensionCatalog.GetItemByUniqueId(uniqueId);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1099733u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Item with Id {0} does not exist in Agave Catalog at {1}", uniqueId, OfficeExtensionCatalog.RootFolderUrl);
				sPListItem = null;
			}
		}
		if (sPListItem == null && throwException)
		{
			HandleOfficeExtensionNotExist(uniqueId);
		}
		return sPListItem;
	}

	private void CheckOfficeExtensionCatalog()
	{
		if (!IsOfficeExtensionCatalogExistOnRootWeb)
		{
			ULS.SendTraceTag(876941u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Agave Catalog does not exist on root web of current site collection {0}", site.Url);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CorpCuratedGalleryException_OfficeExtensionCatalogNotExistOnRootWeb"));
		}
	}
}
