namespace Microsoft.Office.Server.Search.Connector.BDC;

internal static class BDCProperties
{
	internal static class EntityProperties
	{
		internal const string DisplaySearchResultRightsMaskPropertyName = "DisplaySearchResultRightsMask";

		internal const string TITLEFIELDPROPERTYNAME = "Title";

		internal const string NOINDEXPROPERTYNAME = "NoIndex";
	}

	internal static class MethodInstanceProperties
	{
		internal const string ROOTFINDERPROPERTYNAME = "RootFinder";

		internal const string DIRECTORYLINKPROPERTYNAME = "DirectoryLink";

		internal const string DELETEDCOUNTFIELDPROPERTYNAME = "DeletedCountField";

		internal const string PARENTTOCHILDASSOCIATIONPROPERTYNAME = "ParentToChildAssociation";

		internal const string CHILDTOPARENTASSOCIATIONPROPERTYNAME = "ChildToParentAssociation";

		internal const string SECURITYINHERITANCEPROPERTYNAME = "SecurityInheritance";

		internal const string CHANGETYPEFIELDNAMEPROPERTYNAME = "ChangeTypeField";

		internal const string CHANGESCOPEFIELDNAMEPROPERTYNAME = "ChangeScopeField";

		internal const string DELETECHANGETYPEPROPERTYNAME = "DeleteTypeValue";

		internal const string ADDCHANGETYPEPROPERTYNAME = "AddTypeValue";

		internal const string MODIFYCHANGETYPEPROPERTYNAME = "ModifyTypeValue";

		internal const string ITEMIDFIELDPROPERTYNAME = "ItemId";

		internal const string PARENTIDFIELDPROPERTYNAME = "ParentId";

		internal const string CHANGELOGCRAWLROLEPROPERTYNAME = "ChangeLogCrawlRole";

		internal const string USESPLUGGABLEAUTHENTICATIONFIELDPROPERTYNAME = "UsesPluggableAuthentication";

		internal const string WINDOWSSECURITYDESCRIPTORFIELDPROPERTYNAME = "WindowsSecurityDescriptorField";

		internal const string DOCACLMETAFIELDPROPERTYNAME = "DocaclmetaField";

		internal const string AUTHORFIELDPROPERTYNAME = "AuthorField";

		internal const string DISPLAYURIFIELDPROPERTYNAME = "DisplayUriField";

		internal const string LASTMODIFIEDTIMESTAMPFIELDPROPERTNAME = "LastModifiedTimeStampField";

		internal const string DESCRIPTIONFIELDPROPERTYNAME = "DescriptionField";

		internal const string CULTUREFIELDPROPERTYNAME = "CultureField";

		internal const string EXTENSIONPROPERTYNAME = "Extension";

		internal const string CONTENTTYPEPROPERTYNAME = "ContentType";

		internal const string USEFORINDEXINGPROPERTYNAME = "UseClientCachingForSearch";

		internal const string ATTACHMENTACCESSORPROPERTYNAME = "AttachmentAccessor";
	}

	internal static class FilterDescriptorProperties
	{
		internal const string IDSONLYPROPERTYNAME = "EnumerateIdsOnly";

		internal const string LASTMODIFIEDSINCEPROPERTYNAME = "CrawlStartTime";

		internal const string SYNCHRONIZATIONCOOKIEPROPERTYNAME = "SynchronizationCookie";
	}

	internal static class TypeDescriptorProperties
	{
		internal const string CULTUREPROPERTYNAME = "Culture";

		internal const string ENTITYNAMEPROPERTYNAME = "EntityName";

		internal const string ENTITYNAMESPACEPROPERTYNAME = "EntityNamespace";

		internal const string PROPERTYPROPERTYNAME = "Property";

		internal const string PROPERTYNAMEPROPERTYNAME = "PropertyName";

		internal const string PROPERTYVALUEPROPERTYNAME = "PropertyValue";

		internal const string PROPERTYCULTUREPROPERTYNAME = "PropertyCulture";

		internal const string PROPERTYPROPSETGUIDNAME = "PropertyPropsetGuid";

		internal const string TEXTPROPERTYNAME = "Text";

		internal const string TEXTEXTENSIONPROPERTYNAME = "TextExtension";

		internal const string TEXTCONTENTTYPEPROPERTYNAME = "TextContentType";

		internal const string TEXTVALUEPROPERTYNAME = "TextValue";

		internal const string RENDERERDEFINITIONPROPERTYNAME = "RendererDefinition";
	}

	internal const string USEFORSEARCHPROPERTYNAME = "ShowInSearchUI";

	internal const string INPUTURIPROCESSOR = "InputUriProcessor";

	internal const string OUTPUTURIPROCESSOR = "OutputUriProcessor";

	public const string CONNECTIONCONTEXTKEYNAME = "ConnectionContext";
}
