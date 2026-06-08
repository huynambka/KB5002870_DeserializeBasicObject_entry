using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CreatablesInfo", ServerTypeId = "{9EC9B742-583B-4A15-B1E8-23C8E0D7B6DF}")]
internal sealed class CreatablesInfo
{
	[ClientCallableType(Name = "CreatableItemInfo", ServerTypeId = "{E9797D9D-2304-4C12-BC6B-4A4E9D7A0EA6}", ValueObject = true)]
	internal sealed class CreatableItemInfo
	{
		private SPDocumentTemplateType m_documentTemplate;

		[ClientCallableProperty(SetProperty = false)]
		internal string ItemType => m_documentTemplate.ToString();

		[ClientCallableProperty(SetProperty = false)]
		internal int DocumentTemplate => (int)m_documentTemplate;

		[ClientCallableProperty(SetProperty = false)]
		internal string FileExtension => m_documentTemplate switch
		{
			SPDocumentTemplateType.Word => "docx", 
			SPDocumentTemplateType.Excel => "xlsx", 
			SPDocumentTemplateType.PowerPoint => "pptx", 
			_ => throw new NotSupportedException(), 
		};

		public CreatableItemInfo(SPDocumentTemplateType documentTemplate, SPList list)
		{
			if (documentTemplate != SPDocumentTemplateType.Word && documentTemplate != SPDocumentTemplateType.Excel && documentTemplate != SPDocumentTemplateType.PowerPoint)
			{
				throw new NotSupportedException();
			}
			m_documentTemplate = documentTemplate;
		}
	}

	[ClientCallableType(Name = "CreatableItemInfoCollection", ServerTypeId = "{9B16C27E-29B9-46DB-ACB0-9E36D3AB244A}", CollectionChildItemType = typeof(CreatableItemInfo), ValueObject = true)]
	internal sealed class CreatableItemInfoCollection : List<CreatableItemInfo>
	{
	}

	private SPList list;

	private bool m_canCreateItems;

	private bool m_canUploadFiles;

	private CreatableItemInfoCollection m_creatablesCollection;

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCreateItems
	{
		get
		{
			return m_canCreateItems;
		}
		set
		{
			m_canCreateItems = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCreateFolders
	{
		get
		{
			if (list.DoesUserHavePermissions(SPBasePermissions.AddListItems))
			{
				return list.EnableFolderCreation;
			}
			return false;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanUploadFiles
	{
		get
		{
			return m_canUploadFiles;
		}
		set
		{
			m_canUploadFiles = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal CreatableItemInfoCollection CreatablesCollection
	{
		get
		{
			if (m_creatablesCollection == null)
			{
				m_creatablesCollection = new CreatableItemInfoCollection();
			}
			return m_creatablesCollection;
		}
	}

	internal CreatablesInfo(SPList parentList)
	{
		list = parentList;
		InitializeItemsInfo();
	}

	internal void InitializeItemsInfo()
	{
		CanCreateItems = true;
		CanUploadFiles = true;
		if (!(list is SPDocumentLibrary))
		{
			ULS.SendTraceTag(5646017u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list is not a document library.");
			CanCreateItems = false;
			CanUploadFiles = false;
			return;
		}
		if (list.BaseTemplate == SPListTemplateType.WebPageLibrary || list.TemplateFeatureId == GuidConstants.CorporateCatalogFeatureID || list.TemplateFeatureId == GuidConstants.OfficeExtensionCatalogFeatureID || list is SPPictureLibrary || list.BaseTemplate == SPListTemplateType.ThemeCatalog)
		{
			ULS.SendTraceTag(5646018u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The document library is a type that doesn't support doc creation.");
			CanCreateItems = false;
			CanUploadFiles = false;
			return;
		}
		if (list.ContentTypesEnabled)
		{
			ULS.SendTraceTag(5646019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Content types are enabled.");
			CanCreateItems = false;
			CanUploadFiles = false;
			return;
		}
		if (!list.DoesUserHavePermissions(SPBasePermissions.AddListItems))
		{
			ULS.SendTraceTag(5646020u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User doesn't have AddListItems permission.");
			CanCreateItems = false;
			CanUploadFiles = false;
			return;
		}
		foreach (SPField field in list.Fields)
		{
			if (field.Required && field.InternalName != "FileLeafRef")
			{
				ULS.SendTraceTag(5646023u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list has required properties.");
				CanCreateItems = false;
				CanUploadFiles = false;
				return;
			}
		}
		if (!list.ParentWeb.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit"))
		{
			ULS.SendTraceTag(5646021u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WAC is not licensed.");
			CanCreateItems = false;
		}
		else if (!SPWOPIHost.IsWOPIEnabled(list, SPWOPIAction.EditNew))
		{
			ULS.SendTraceTag(5646022u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WOPI is not configured for EditNew action.");
			CanCreateItems = false;
		}
		else
		{
			CreatablesCollection.Add(new CreatableItemInfo(SPDocumentTemplateType.Word, list));
			CreatablesCollection.Add(new CreatableItemInfo(SPDocumentTemplateType.Excel, list));
			CreatablesCollection.Add(new CreatableItemInfo(SPDocumentTemplateType.PowerPoint, list));
		}
	}
}
