using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageLayoutCollection : QueryBasedCollection<PageLayout>
{
	private SPFolder previewImageFolder;

	private SPFolder masterGalleryFolder;

	private SPDocumentLibrary layoutsDocumentLibrary;

	private SPSite site;

	public SPDocumentLibrary LayoutsDocumentLibrary
	{
		get
		{
			if (layoutsDocumentLibrary == null)
			{
				ref SPDocumentLibrary reference = ref layoutsDocumentLibrary;
				SPList catalog = Site.RootWeb.GetCatalog((SPListTemplateType)116);
				reference = (SPDocumentLibrary)(object)((catalog is SPDocumentLibrary) ? catalog : null);
			}
			return layoutsDocumentLibrary;
		}
	}

	protected SPFolder MasterGalleryFolder
	{
		get
		{
			if (masterGalleryFolder == null)
			{
				masterGalleryFolder = Site.RootWeb.GetCatalog((SPListTemplateType)116).RootFolder;
			}
			return masterGalleryFolder;
		}
		set
		{
			masterGalleryFolder = value;
		}
	}

	protected SPFolder PreviewImageFolder
	{
		get
		{
			if (previewImageFolder == null)
			{
				previewImageFolder = SPFolderHierarchy.GetSubFolder(MasterGalleryFolder, "Preview Images", fEnsure: false);
			}
			return previewImageFolder;
		}
	}

	protected virtual string FileExtension => ".aspx";

	protected SPSite Site => site;

	private PageLayoutCollection()
	{
	}

	internal PageLayoutCollection(SPList list, SPQuery query)
		: base(list, query)
	{
		site = list.Lists.Web.Site;
	}

	public bool Contains(string pageLayoutName, SPFolder folder)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(pageLayoutName, "pageLayoutName");
		CommonUtilities.ConfirmNotNull(folder, "folder");
		try
		{
			ULS.SendTraceTag(913323321u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BaseLayoutCollection.Contains({0}, {1})", pageLayoutName, folder.ServerRelativeUrl);
			string layoutFileName = GetLayoutFileName(pageLayoutName);
			ContentIterator.GetFileInFolder(folder, layoutFileName);
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}

	public void Delete(string pageLayoutName, SPFolder folder)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(pageLayoutName, "pageLayoutName");
		CommonUtilities.ConfirmNotNull(folder, "folder");
		CommonUtilities.ConfirmNotNull(folder.Files, "folder.Files");
		ULS.SendTraceTag(913323361u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PageLayoutCollection.Remove({0})", pageLayoutName);
		string layoutFileName = GetLayoutFileName(pageLayoutName);
		SPFile fileInFolder = ContentIterator.GetFileInFolder(folder, layoutFileName);
		fileInFolder.Delete();
	}

	public PageLayout Add(string pageLayoutName, SPContentTypeId associatedContentTypeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Add(pageLayoutName, associatedContentTypeId, null);
	}

	public PageLayout Add(string pageLayoutName, SPContentTypeId associatedContentTypeId, string pageMarkup)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Add(pageLayoutName, associatedContentTypeId, pageMarkup, string.Empty, MasterGalleryFolder);
	}

	public PageLayout[] ToArray()
	{
		PageLayout[] array = new PageLayout[base.Count];
		CopyTo(array, 0);
		return array;
	}

	internal PageLayout Add(string pageLayoutName, SPContentTypeId associatedContentTypeId, string pageMarkup, string associatedVariations, SPFolder folder)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNullOrEmpty(pageLayoutName, "pageLayoutName");
		CommonUtilities.ConfirmNotNull(folder, "folder");
		ULS.SendTraceTag(942831989u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PageLayoutCollection.Add({0})", pageLayoutName);
		GetLayoutFileNameWithOutExtension(pageLayoutName, out var masterFileNameWithoutExtension);
		masterFileNameWithoutExtension = GetLayoutFileName(masterFileNameWithoutExtension);
		SPFile val;
		if (pageMarkup != null)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
			byte[] bytes = uTF8Encoding.GetBytes(pageMarkup);
			val = folder.Files.Add(masterFileNameWithoutExtension, bytes);
		}
		else
		{
			SPFile file = Site.RootWeb.GetFile("_catalogs/masterpage/PageLayoutTemplate.aspx");
			string text = folder.Url + "/" + masterFileNameWithoutExtension;
			file.CopyTo(text, false);
			val = Site.RootWeb.GetFile(text);
			val.CheckOut();
		}
		SPListItem item = val.Item;
		item[FieldId.Hidden] = false;
		item[FieldId.Title] = masterFileNameWithoutExtension;
		item[FieldId.ContentType] = CommonUtilities.GetContentType(Site.RootWeb, ContentTypeId.PageLayout).Name;
		item[FieldId.AssociatedContentType] = new ContentTypeIdFieldValue(CommonUtilities.GetContentType(Site.RootWeb, associatedContentTypeId));
		item[FieldId.AssociatedVariations] = associatedVariations;
		((SPItem)item).Update();
		return new PageLayout(item);
	}

	internal bool GetLayoutFileNameWithOutExtension(string masterFileNameWithExtension, out string masterFileNameWithoutExtension)
	{
		return CommonUtilities.GetFileNameWithOutExtension(masterFileNameWithExtension, FileExtension, out masterFileNameWithoutExtension);
	}

	internal override PageLayout CreateItemInstance(object itemToWrap)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return new PageLayout((SPListItem)itemToWrap);
	}

	protected string GetLayoutFileName(string nameWithNoExtention)
	{
		return nameWithNoExtention + FileExtension;
	}
}
