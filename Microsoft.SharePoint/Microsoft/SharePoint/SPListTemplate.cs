using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016B1 RID: 5809
	[ClientCallableType(Name = "ListTemplate", ServerTypeId = "d772ecd1-daa3-4cb1-9ea1-feea1e383fb2", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId", ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", SampleUrl = "{apiroot}/web/ListTemplates({templatename})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPListTemplate
	{
		// Token: 0x0600EC5D RID: 60509 RVA: 0x005C7D2C File Offset: 0x005C5F2C
		internal SPListTemplate(SPWeb web, string name, string internalName, string description, SPBaseType baseType, Guid featidTemplate, SPListTemplateType type, string imageUrl, bool hidden, bool unique, bool onQuickLaunch, bool useRootFolderForNav, bool allowsfoldercreation, string fullXml, string documentTemplate, bool isCustomTemplate, string NewPage, string EditPage, SPListCategoryType categoryType, string syncType)
		{
			this.m_web = web;
			this.m_strName = name;
			this.m_strInternalName = internalName;
			this.m_strDescription = description;
			this.m_BaseType = baseType;
			this.m_featidThisTemplate = featidTemplate;
			this.m_Type = type;
			this.m_strImageUrl = imageUrl;
			this.m_bHidden = hidden;
			this.m_bUnique = unique;
			this.m_bQuickLaunch = onQuickLaunch;
			this.m_bUseRootFolderForNav = useRootFolderForNav;
			this.m_strFullXml = fullXml;
			this.m_strDocumentTemplate = documentTemplate;
			this.m_bIsCustomTemplate = isCustomTemplate;
			this.m_bSupportFolder = allowsfoldercreation;
			this.m_strNewPage = NewPage;
			this.m_strEditPage = EditPage;
			this.m_categoryType = categoryType;
			this.m_syncType = syncType;
		}

		// Token: 0x1700484C RID: 18508
		// (get) Token: 0x0600EC5E RID: 60510 RVA: 0x005C7DDC File Offset: 0x005C5FDC
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x1700484D RID: 18509
		// (get) Token: 0x0600EC5F RID: 60511 RVA: 0x005C7DE4 File Offset: 0x005C5FE4
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string InternalName
		{
			get
			{
				return this.m_strInternalName;
			}
		}

		// Token: 0x1700484E RID: 18510
		// (get) Token: 0x0600EC60 RID: 60512 RVA: 0x005C7DEC File Offset: 0x005C5FEC
		[ClientCallable]
		public string Description
		{
			get
			{
				return this.m_strDescription;
			}
		}

		// Token: 0x1700484F RID: 18511
		// (get) Token: 0x0600EC61 RID: 60513 RVA: 0x005C7DF4 File Offset: 0x005C5FF4
		[ClientCallable]
		public SPBaseType BaseType
		{
			get
			{
				return this.m_BaseType;
			}
		}

		// Token: 0x17004850 RID: 18512
		// (get) Token: 0x0600EC62 RID: 60514 RVA: 0x005C7DFC File Offset: 0x005C5FFC
		[ClientCallable]
		public Guid FeatureId
		{
			get
			{
				return this.m_featidThisTemplate;
			}
		}

		// Token: 0x17004851 RID: 18513
		// (get) Token: 0x0600EC63 RID: 60515 RVA: 0x005C7E04 File Offset: 0x005C6004
		[ClientCallable(Name = "ListTemplateTypeKind")]
		public int Type_Client
		{
			get
			{
				return (int)this.m_Type;
			}
		}

		// Token: 0x17004852 RID: 18514
		// (get) Token: 0x0600EC64 RID: 60516 RVA: 0x005C7E0C File Offset: 0x005C600C
		public SPListTemplateType Type
		{
			get
			{
				return this.m_Type;
			}
		}

		// Token: 0x17004853 RID: 18515
		// (get) Token: 0x0600EC65 RID: 60517 RVA: 0x005C7E14 File Offset: 0x005C6014
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a server-relative URL or an absolute URL.")]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string ImageUrl
		{
			get
			{
				return this.m_strImageUrl;
			}
		}

		// Token: 0x17004854 RID: 18516
		// (get) Token: 0x0600EC66 RID: 60518 RVA: 0x005C7E1C File Offset: 0x005C601C
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				return this.m_bHidden;
			}
		}

		// Token: 0x17004855 RID: 18517
		// (get) Token: 0x0600EC67 RID: 60519 RVA: 0x005C7E24 File Offset: 0x005C6024
		[ClientCallable]
		public bool Unique
		{
			get
			{
				return this.m_bUnique;
			}
		}

		// Token: 0x17004856 RID: 18518
		// (get) Token: 0x0600EC68 RID: 60520 RVA: 0x005C7E2C File Offset: 0x005C602C
		[ClientCallable]
		public bool OnQuickLaunch
		{
			get
			{
				return this.m_bQuickLaunch;
			}
		}

		// Token: 0x17004857 RID: 18519
		// (get) Token: 0x0600EC69 RID: 60521 RVA: 0x005C7E34 File Offset: 0x005C6034
		internal bool UseRootFolderForNavigation
		{
			get
			{
				return this.m_bUseRootFolderForNav;
			}
		}

		// Token: 0x17004858 RID: 18520
		// (get) Token: 0x0600EC6A RID: 60522 RVA: 0x005C7E3C File Offset: 0x005C603C
		[ClientCallable]
		public bool AllowsFolderCreation
		{
			get
			{
				return this.m_bSupportFolder;
			}
		}

		// Token: 0x17004859 RID: 18521
		// (get) Token: 0x0600EC6B RID: 60523 RVA: 0x005C7E44 File Offset: 0x005C6044
		[ClientCallable]
		public bool IsCustomTemplate
		{
			get
			{
				return this.m_bIsCustomTemplate;
			}
		}

		// Token: 0x1700485A RID: 18522
		// (get) Token: 0x0600EC6C RID: 60524 RVA: 0x005C7E4C File Offset: 0x005C604C
		public string NewPage
		{
			get
			{
				return this.m_strNewPage;
			}
		}

		// Token: 0x1700485B RID: 18523
		// (get) Token: 0x0600EC6D RID: 60525 RVA: 0x005C7E54 File Offset: 0x005C6054
		public string EditPage
		{
			get
			{
				return this.m_strEditPage;
			}
		}

		// Token: 0x1700485C RID: 18524
		// (get) Token: 0x0600EC6E RID: 60526 RVA: 0x005C7E5C File Offset: 0x005C605C
		public string DocumentTemplate
		{
			get
			{
				return this.m_strDocumentTemplate;
			}
		}

		// Token: 0x1700485D RID: 18525
		// (get) Token: 0x0600EC6F RID: 60527 RVA: 0x005C7E64 File Offset: 0x005C6064
		public string SchemaXml
		{
			get
			{
				if (this.IsCustomTemplate)
				{
					throw new SPException(SPResource.GetString("CustomTemplateSchemaXmlNotSupported", new object[0]));
				}
				return this.m_strFullXml;
			}
		}

		// Token: 0x0600EC70 RID: 60528 RVA: 0x005C7E8C File Offset: 0x005C608C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public Stream GetGlobalSchemaXml()
		{
			ChunkStringBuilder chunkStringBuilder = new ChunkStringBuilder();
			XmlWriter xmlWriter = chunkStringBuilder.CreateXmlWriter();
			XmlDocument globalSchemaXmlDocument = this.GlobalSchemaXmlDocument;
			if (globalSchemaXmlDocument != null)
			{
				globalSchemaXmlDocument.DocumentElement.WriteTo(xmlWriter);
			}
			if (RESTfulOperationContext.Current != null)
			{
				RESTfulOperationContext.Current.ResponseStreamContentType = "application/xml; charset=utf-8";
			}
			xmlWriter.Close();
			return chunkStringBuilder.CreateUTF8ReadonlyStream();
		}

		// Token: 0x1700485E RID: 18526
		// (get) Token: 0x0600EC71 RID: 60529 RVA: 0x005C7EE0 File Offset: 0x005C60E0
		// (set) Token: 0x0600EC72 RID: 60530 RVA: 0x005C7F54 File Offset: 0x005C6154
		internal XmlDocument GlobalSchemaXmlDocument
		{
			get
			{
				XmlDocument xmlDocument = null;
				if (this.FeatureId != Guid.Empty)
				{
					SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[this.FeatureId];
					if (null != spfeatureDefinition)
					{
						string text = this.InternalName + Path.DirectorySeparatorChar + "schema.xml";
						xmlDocument = spfeatureDefinition.SPFeatureDefinitionContext.LoadFileAsXmlDocument(spfeatureDefinition, text);
					}
					return xmlDocument;
				}
				throw new NotImplementedException();
			}
			set
			{
				if (this.FeatureId != Guid.Empty)
				{
					SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[this.FeatureId];
					if (null != spfeatureDefinition)
					{
						string text = this.InternalName + Path.DirectorySeparatorChar + "schema.xml";
						string rootDirectoryFullPath = spfeatureDefinition.SPFeatureDefinitionContext.GetRootDirectoryFullPath(spfeatureDefinition);
						string text2 = rootDirectoryFullPath + Path.DirectorySeparatorChar + text;
						try
						{
							global::System.IO.File.WriteAllText(text2, value.OuterXml);
							return;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(862939255U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
							throw;
						}
					}
					throw new NotImplementedException();
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700485F RID: 18527
		// (get) Token: 0x0600EC73 RID: 60531 RVA: 0x005C8028 File Offset: 0x005C6228
		internal XmlDocument SchemaXmlDocument
		{
			get
			{
				SPWeb web = SPContext.Current.Web;
				XmlDocument xmlDocument = new XmlDocument();
				if (!(this.FeatureId != Guid.Empty))
				{
					throw new NotImplementedException();
				}
				SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(this.FeatureId, web.Site, web);
				if (definition == null)
				{
					throw new ArgumentException(SPResource.GetString("FeatureNotInstalled", new object[] { this.FeatureId }));
				}
				string text = this.InternalName + Path.DirectorySeparatorChar + "schema.xml";
				return definition.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(definition, text, web.LanguageCulture);
			}
		}

		// Token: 0x17004860 RID: 18528
		// (get) Token: 0x0600EC74 RID: 60532 RVA: 0x005C80D5 File Offset: 0x005C62D5
		public SPListCategoryType CategoryType
		{
			get
			{
				return this.m_categoryType;
			}
		}

		// Token: 0x17004861 RID: 18529
		// (get) Token: 0x0600EC75 RID: 60533 RVA: 0x005C80DD File Offset: 0x005C62DD
		internal string SyncType
		{
			get
			{
				return this.m_syncType;
			}
		}

		// Token: 0x17004862 RID: 18530
		// (get) Token: 0x0600EC76 RID: 60534 RVA: 0x005C80E5 File Offset: 0x005C62E5
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600EC77 RID: 60535 RVA: 0x005C80F0 File Offset: 0x005C62F0
		internal SPContentType GetDefaultDocumentContentType(SPWeb web)
		{
			if (this.CategoryType == SPListCategoryType.Libraries && !this.IsCustomTemplate && this.FeatureId != Guid.Empty)
			{
				XmlElement xmlElement = this.SchemaXmlDocument.DocumentElement.SelectSingleNode("/List/MetaData/ContentTypes/ContentTypeRef[1]") as XmlElement;
				if (xmlElement != null && xmlElement.HasAttributes)
				{
					try
					{
						SPContentTypeId spcontentTypeId = new SPContentTypeId(xmlElement.GetAttribute("ID"));
						if (spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.Document))
						{
							return web.AvailableContentTypes[spcontentTypeId];
						}
					}
					catch (ArgumentException)
					{
					}
				}
			}
			return null;
		}

		// Token: 0x0400947A RID: 38010
		private const string SCHEMAXML = "schema.xml";

		// Token: 0x0400947B RID: 38011
		private string m_strName;

		// Token: 0x0400947C RID: 38012
		private string m_strInternalName;

		// Token: 0x0400947D RID: 38013
		private string m_strDescription;

		// Token: 0x0400947E RID: 38014
		private SPBaseType m_BaseType;

		// Token: 0x0400947F RID: 38015
		private Guid m_featidThisTemplate;

		// Token: 0x04009480 RID: 38016
		private SPListTemplateType m_Type;

		// Token: 0x04009481 RID: 38017
		private string m_strImageUrl;

		// Token: 0x04009482 RID: 38018
		private bool m_bHidden;

		// Token: 0x04009483 RID: 38019
		private bool m_bUnique;

		// Token: 0x04009484 RID: 38020
		private bool m_bQuickLaunch;

		// Token: 0x04009485 RID: 38021
		private bool m_bUseRootFolderForNav;

		// Token: 0x04009486 RID: 38022
		private string m_strFullXml;

		// Token: 0x04009487 RID: 38023
		private string m_strDocumentTemplate;

		// Token: 0x04009488 RID: 38024
		private bool m_bIsCustomTemplate;

		// Token: 0x04009489 RID: 38025
		private bool m_bSupportFolder;

		// Token: 0x0400948A RID: 38026
		private string m_strNewPage;

		// Token: 0x0400948B RID: 38027
		private string m_strEditPage;

		// Token: 0x0400948C RID: 38028
		private SPListCategoryType m_categoryType;

		// Token: 0x0400948D RID: 38029
		private string m_syncType;

		// Token: 0x0400948E RID: 38030
		private SPWeb m_web;

		// Token: 0x020016B2 RID: 5810
		[ClientCallableType(ServerTypeId = "{a5cbd08d-0816-4c32-86f5-0b2bf81286bb}")]
		public enum QuickLaunchOptions
		{
			// Token: 0x04009490 RID: 38032
			Off,
			// Token: 0x04009491 RID: 38033
			On,
			// Token: 0x04009492 RID: 38034
			[ClientCallable(Name = "DefaultValue")]
			Default
		}
	}
}
