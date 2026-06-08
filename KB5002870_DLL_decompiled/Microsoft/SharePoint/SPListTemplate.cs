using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListTemplate", ServerTypeId = "d772ecd1-daa3-4cb1-9ea1-feea1e383fb2", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId", ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", SampleUrl = "{apiroot}/web/ListTemplates({templatename})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPListTemplate
{
	[ClientCallableType(ServerTypeId = "{a5cbd08d-0816-4c32-86f5-0b2bf81286bb}")]
	public enum QuickLaunchOptions
	{
		Off,
		On,
		[ClientCallable(Name = "DefaultValue")]
		Default
	}

	private const string SCHEMAXML = "schema.xml";

	private string m_strName;

	private string m_strInternalName;

	private string m_strDescription;

	private SPBaseType m_BaseType;

	private Guid m_featidThisTemplate;

	private SPListTemplateType m_Type;

	private string m_strImageUrl;

	private bool m_bHidden;

	private bool m_bUnique;

	private bool m_bQuickLaunch;

	private bool m_bUseRootFolderForNav;

	private string m_strFullXml;

	private string m_strDocumentTemplate;

	private bool m_bIsCustomTemplate;

	private bool m_bSupportFolder;

	private string m_strNewPage;

	private string m_strEditPage;

	private SPListCategoryType m_categoryType;

	private string m_syncType;

	private SPWeb m_web;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name => m_strName;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string InternalName => m_strInternalName;

	[ClientCallable]
	public string Description => m_strDescription;

	[ClientCallable]
	public SPBaseType BaseType => m_BaseType;

	[ClientCallable]
	public Guid FeatureId => m_featidThisTemplate;

	[ClientCallable(Name = "ListTemplateTypeKind")]
	public int Type_Client => (int)m_Type;

	public SPListTemplateType Type => m_Type;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a server-relative URL or an absolute URL.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string ImageUrl => m_strImageUrl;

	[ClientCallable]
	public bool Hidden => m_bHidden;

	[ClientCallable]
	public bool Unique => m_bUnique;

	[ClientCallable]
	public bool OnQuickLaunch => m_bQuickLaunch;

	internal bool UseRootFolderForNavigation => m_bUseRootFolderForNav;

	[ClientCallable]
	public bool AllowsFolderCreation => m_bSupportFolder;

	[ClientCallable]
	public bool IsCustomTemplate => m_bIsCustomTemplate;

	public string NewPage => m_strNewPage;

	public string EditPage => m_strEditPage;

	public string DocumentTemplate => m_strDocumentTemplate;

	public string SchemaXml
	{
		get
		{
			if (IsCustomTemplate)
			{
				throw new SPException(SPResource.GetString("CustomTemplateSchemaXmlNotSupported"));
			}
			return m_strFullXml;
		}
	}

	internal XmlDocument GlobalSchemaXmlDocument
	{
		get
		{
			XmlDocument result = null;
			if (FeatureId != Guid.Empty)
			{
				SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[FeatureId];
				if (null != sPFeatureDefinition)
				{
					string featureRelativePath = InternalName + Path.DirectorySeparatorChar + "schema.xml";
					result = sPFeatureDefinition.SPFeatureDefinitionContext.LoadFileAsXmlDocument(sPFeatureDefinition, featureRelativePath);
				}
				return result;
			}
			throw new NotImplementedException();
		}
		set
		{
			if (FeatureId != Guid.Empty)
			{
				SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[FeatureId];
				if (null != sPFeatureDefinition)
				{
					string text = InternalName + Path.DirectorySeparatorChar + "schema.xml";
					string rootDirectoryFullPath = sPFeatureDefinition.SPFeatureDefinitionContext.GetRootDirectoryFullPath(sPFeatureDefinition);
					string path = rootDirectoryFullPath + Path.DirectorySeparatorChar + text;
					try
					{
						File.WriteAllText(path, value.OuterXml);
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(862939255u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", ex.ToString());
						throw;
					}
				}
				throw new NotImplementedException();
			}
			throw new NotImplementedException();
		}
	}

	internal XmlDocument SchemaXmlDocument
	{
		get
		{
			SPWeb web = SPContext.Current.Web;
			XmlDocument xmlDocument = new XmlDocument();
			if (FeatureId != Guid.Empty)
			{
				SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(FeatureId, web.Site, web);
				if (definition == null)
				{
					throw new ArgumentException(SPResource.GetString("FeatureNotInstalled", FeatureId));
				}
				string featureRelativePath = InternalName + Path.DirectorySeparatorChar + "schema.xml";
				return definition.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(definition, featureRelativePath, web.LanguageCulture);
			}
			throw new NotImplementedException();
		}
	}

	public SPListCategoryType CategoryType => m_categoryType;

	internal string SyncType => m_syncType;

	internal SPWeb Web => m_web;

	internal SPListTemplate(SPWeb web, string name, string internalName, string description, SPBaseType baseType, Guid featidTemplate, SPListTemplateType type, string imageUrl, bool hidden, bool unique, bool onQuickLaunch, bool useRootFolderForNav, bool allowsfoldercreation, string fullXml, string documentTemplate, bool isCustomTemplate, string NewPage, string EditPage, SPListCategoryType categoryType, string syncType)
	{
		m_web = web;
		m_strName = name;
		m_strInternalName = internalName;
		m_strDescription = description;
		m_BaseType = baseType;
		m_featidThisTemplate = featidTemplate;
		m_Type = type;
		m_strImageUrl = imageUrl;
		m_bHidden = hidden;
		m_bUnique = unique;
		m_bQuickLaunch = onQuickLaunch;
		m_bUseRootFolderForNav = useRootFolderForNav;
		m_strFullXml = fullXml;
		m_strDocumentTemplate = documentTemplate;
		m_bIsCustomTemplate = isCustomTemplate;
		m_bSupportFolder = allowsfoldercreation;
		m_strNewPage = NewPage;
		m_strEditPage = EditPage;
		m_categoryType = categoryType;
		m_syncType = syncType;
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Stream GetGlobalSchemaXml()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChunkStringBuilder val = new ChunkStringBuilder();
		XmlWriter xmlWriter = val.CreateXmlWriter();
		GlobalSchemaXmlDocument?.DocumentElement.WriteTo(xmlWriter);
		if (RESTfulOperationContext.Current != null)
		{
			RESTfulOperationContext.Current.ResponseStreamContentType = "application/xml; charset=utf-8";
		}
		xmlWriter.Close();
		return val.CreateUTF8ReadonlyStream();
	}

	internal SPContentType GetDefaultDocumentContentType(SPWeb web)
	{
		if (CategoryType == SPListCategoryType.Libraries && !IsCustomTemplate && FeatureId != Guid.Empty && SchemaXmlDocument.DocumentElement.SelectSingleNode("/List/MetaData/ContentTypes/ContentTypeRef[1]") is XmlElement { HasAttributes: not false } xmlElement)
		{
			try
			{
				SPContentTypeId id = new SPContentTypeId(xmlElement.GetAttribute("ID"));
				if (id.IsChildOf(SPBuiltInContentTypeId.Document))
				{
					return web.AvailableContentTypes[id];
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return null;
	}
}
