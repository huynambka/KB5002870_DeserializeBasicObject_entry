using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E9 RID: 5353
	[ClientCallableType(Name = "CreatablesInfo", ServerTypeId = "{9EC9B742-583B-4A15-B1E8-23C8E0D7B6DF}")]
	internal sealed class CreatablesInfo
	{
		// Token: 0x170042E0 RID: 17120
		// (get) Token: 0x0600D973 RID: 55667 RVA: 0x00552EA1 File Offset: 0x005510A1
		// (set) Token: 0x0600D974 RID: 55668 RVA: 0x00552EA9 File Offset: 0x005510A9
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCreateItems
		{
			get
			{
				return this.m_canCreateItems;
			}
			set
			{
				this.m_canCreateItems = value;
			}
		}

		// Token: 0x170042E1 RID: 17121
		// (get) Token: 0x0600D975 RID: 55669 RVA: 0x00552EB2 File Offset: 0x005510B2
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCreateFolders
		{
			get
			{
				return this.list.DoesUserHavePermissions(SPBasePermissions.AddListItems) && this.list.EnableFolderCreation;
			}
		}

		// Token: 0x170042E2 RID: 17122
		// (get) Token: 0x0600D976 RID: 55670 RVA: 0x00552ED0 File Offset: 0x005510D0
		// (set) Token: 0x0600D977 RID: 55671 RVA: 0x00552ED8 File Offset: 0x005510D8
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanUploadFiles
		{
			get
			{
				return this.m_canUploadFiles;
			}
			set
			{
				this.m_canUploadFiles = value;
			}
		}

		// Token: 0x170042E3 RID: 17123
		// (get) Token: 0x0600D978 RID: 55672 RVA: 0x00552EE1 File Offset: 0x005510E1
		[ClientCallableProperty(SetProperty = false)]
		internal CreatablesInfo.CreatableItemInfoCollection CreatablesCollection
		{
			get
			{
				if (this.m_creatablesCollection == null)
				{
					this.m_creatablesCollection = new CreatablesInfo.CreatableItemInfoCollection();
				}
				return this.m_creatablesCollection;
			}
		}

		// Token: 0x0600D979 RID: 55673 RVA: 0x00552EFC File Offset: 0x005510FC
		internal CreatablesInfo(SPList parentList)
		{
			this.list = parentList;
			this.InitializeItemsInfo();
		}

		// Token: 0x0600D97A RID: 55674 RVA: 0x00552F14 File Offset: 0x00551114
		internal void InitializeItemsInfo()
		{
			this.CanCreateItems = true;
			this.CanUploadFiles = true;
			if (!(this.list is SPDocumentLibrary))
			{
				ULS.SendTraceTag(5646017U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list is not a document library.");
				this.CanCreateItems = false;
				this.CanUploadFiles = false;
				return;
			}
			if (this.list.BaseTemplate == SPListTemplateType.WebPageLibrary || this.list.TemplateFeatureId == GuidConstants.CorporateCatalogFeatureID || this.list.TemplateFeatureId == GuidConstants.OfficeExtensionCatalogFeatureID || this.list is SPPictureLibrary || this.list.BaseTemplate == SPListTemplateType.ThemeCatalog)
			{
				ULS.SendTraceTag(5646018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The document library is a type that doesn't support doc creation.");
				this.CanCreateItems = false;
				this.CanUploadFiles = false;
				return;
			}
			if (this.list.ContentTypesEnabled)
			{
				ULS.SendTraceTag(5646019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Content types are enabled.");
				this.CanCreateItems = false;
				this.CanUploadFiles = false;
				return;
			}
			if (!this.list.DoesUserHavePermissions(SPBasePermissions.AddListItems))
			{
				ULS.SendTraceTag(5646020U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User doesn't have AddListItems permission.");
				this.CanCreateItems = false;
				this.CanUploadFiles = false;
				return;
			}
			foreach (object obj in this.list.Fields)
			{
				SPField spfield = (SPField)obj;
				if (spfield.Required && spfield.InternalName != "FileLeafRef")
				{
					ULS.SendTraceTag(5646023U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list has required properties.");
					this.CanCreateItems = false;
					this.CanUploadFiles = false;
					return;
				}
			}
			if (!this.list.ParentWeb.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit"))
			{
				ULS.SendTraceTag(5646021U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WAC is not licensed.");
				this.CanCreateItems = false;
			}
			else
			{
				if (!SPWOPIHost.IsWOPIEnabled(this.list, SPWOPIAction.EditNew))
				{
					ULS.SendTraceTag(5646022U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WOPI is not configured for EditNew action.");
					this.CanCreateItems = false;
					return;
				}
				this.CreatablesCollection.Add(new CreatablesInfo.CreatableItemInfo(SPDocumentTemplateType.Word, this.list));
				this.CreatablesCollection.Add(new CreatablesInfo.CreatableItemInfo(SPDocumentTemplateType.Excel, this.list));
				this.CreatablesCollection.Add(new CreatablesInfo.CreatableItemInfo(SPDocumentTemplateType.PowerPoint, this.list));
				return;
			}
		}

		// Token: 0x040089D6 RID: 35286
		private SPList list;

		// Token: 0x040089D7 RID: 35287
		private bool m_canCreateItems;

		// Token: 0x040089D8 RID: 35288
		private bool m_canUploadFiles;

		// Token: 0x040089D9 RID: 35289
		private CreatablesInfo.CreatableItemInfoCollection m_creatablesCollection;

		// Token: 0x020014EA RID: 5354
		[ClientCallableType(Name = "CreatableItemInfo", ServerTypeId = "{E9797D9D-2304-4C12-BC6B-4A4E9D7A0EA6}", ValueObject = true)]
		internal sealed class CreatableItemInfo
		{
			// Token: 0x0600D97B RID: 55675 RVA: 0x00553180 File Offset: 0x00551380
			public CreatableItemInfo(SPDocumentTemplateType documentTemplate, SPList list)
			{
				if (documentTemplate != SPDocumentTemplateType.Word && documentTemplate != SPDocumentTemplateType.Excel && documentTemplate != SPDocumentTemplateType.PowerPoint)
				{
					throw new NotSupportedException();
				}
				this.m_documentTemplate = documentTemplate;
			}

			// Token: 0x170042E4 RID: 17124
			// (get) Token: 0x0600D97C RID: 55676 RVA: 0x005531A1 File Offset: 0x005513A1
			[ClientCallableProperty(SetProperty = false)]
			internal string ItemType
			{
				get
				{
					return this.m_documentTemplate.ToString();
				}
			}

			// Token: 0x170042E5 RID: 17125
			// (get) Token: 0x0600D97D RID: 55677 RVA: 0x005531B3 File Offset: 0x005513B3
			[ClientCallableProperty(SetProperty = false)]
			internal int DocumentTemplate
			{
				get
				{
					return (int)this.m_documentTemplate;
				}
			}

			// Token: 0x170042E6 RID: 17126
			// (get) Token: 0x0600D97E RID: 55678 RVA: 0x005531BC File Offset: 0x005513BC
			[ClientCallableProperty(SetProperty = false)]
			internal string FileExtension
			{
				get
				{
					switch (this.m_documentTemplate)
					{
					case SPDocumentTemplateType.Word:
						return "docx";
					case SPDocumentTemplateType.Excel:
						return "xlsx";
					case SPDocumentTemplateType.PowerPoint:
						return "pptx";
					default:
						throw new NotSupportedException();
					}
				}
			}

			// Token: 0x040089DA RID: 35290
			private SPDocumentTemplateType m_documentTemplate;
		}

		// Token: 0x020014EB RID: 5355
		[ClientCallableType(Name = "CreatableItemInfoCollection", ServerTypeId = "{9B16C27E-29B9-46DB-ACB0-9E36D3AB244A}", CollectionChildItemType = typeof(CreatablesInfo.CreatableItemInfo), ValueObject = true)]
		internal sealed class CreatableItemInfoCollection : List<CreatablesInfo.CreatableItemInfo>
		{
		}
	}
}
