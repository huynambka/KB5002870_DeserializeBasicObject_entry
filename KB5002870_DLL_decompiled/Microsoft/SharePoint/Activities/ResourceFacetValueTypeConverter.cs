using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ValueTypeConverter(typeof(ResourceFacet), TargetTypeId = "{bedb24af-dbde-4f2e-b9ca-97150485711d}")]
internal class ResourceFacetValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(ResourceFacet);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Activities.ResourceFacet";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		ResourceFacet obj = new ResourceFacet();
		return (object)(ResourceFacet)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		ResourceFacet val = (ResourceFacet)((target is ResourceFacet) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "contentTypeId":
						val.ContentTypeId = DataConverter.ToString(item, proxyContext);
						break;
					case "fileSystemObjectType":
						val.FileSystemObjectType = DataConverter.ToEnum<SPFileSystemObjectType>(item, proxyContext);
						break;
					case "fileType":
						val.FileType = DataConverter.ToString(item, proxyContext);
						break;
					case "itemId":
						val.ItemId = DataConverter.ToString(item, proxyContext);
						break;
					case "itemUniqueId":
						val.ItemUniqueId = DataConverter.ToString(item, proxyContext);
						break;
					case "listId":
						val.ListId = DataConverter.ToString(item, proxyContext);
						break;
					case "orgId":
						val.OrgId = DataConverter.ToString(item, proxyContext);
						break;
					case "serverRelativePath":
						val.ServerRelativePath = DataConverter.GetObject<SPResourcePath>(item, proxyContext);
						break;
					case "siteId":
						val.SiteId = DataConverter.ToString(item, proxyContext);
						break;
					case "title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "webId":
						val.WebId = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		ResourceFacet target = new ResourceFacet();
		return (object)(ResourceFacet)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ResourceFacet val = (ResourceFacet)((target is ResourceFacet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		return propName switch
		{
			"contentTypeId" => val.ContentTypeId, 
			"fileSystemObjectType" => val.FileSystemObjectType, 
			"fileType" => val.FileType, 
			"itemId" => val.ItemId, 
			"itemUniqueId" => val.ItemUniqueId, 
			"listId" => val.ListId, 
			"orgId" => val.OrgId, 
			"serverRelativePath" => val.ServerRelativePath, 
			"siteId" => val.SiteId, 
			"title" => val.Title, 
			"webId" => val.WebId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ResourceFacet val = (ResourceFacet)((target is ResourceFacet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (propValue == null)
		{
			throw new ArgumentNullException("propValue");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "contentTypeId":
			val.ContentTypeId = propValue.ConvertTo<string>();
			break;
		case "fileSystemObjectType":
			val.FileSystemObjectType = propValue.ConvertTo<SPFileSystemObjectType>();
			break;
		case "fileType":
			val.FileType = propValue.ConvertTo<string>();
			break;
		case "itemId":
			val.ItemId = propValue.ConvertTo<string>();
			break;
		case "itemUniqueId":
			val.ItemUniqueId = propValue.ConvertTo<string>();
			break;
		case "listId":
			val.ListId = propValue.ConvertTo<string>();
			break;
		case "orgId":
			val.OrgId = propValue.ConvertTo<string>();
			break;
		case "serverRelativePath":
			val.ServerRelativePath = propValue.ConvertTo<SPResourcePath>();
			break;
		case "siteId":
			val.SiteId = propValue.ConvertTo<string>();
			break;
		case "title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "webId":
			val.WebId = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		ResourceFacet val = (ResourceFacet)((target is ResourceFacet) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("contentTypeId");
			DataConverter.WriteString(writer, val.ContentTypeId, proxyContext);
			writer.WriteName("fileSystemObjectType");
			DataConverter.WriteEnum<SPFileSystemObjectType>(writer, val.FileSystemObjectType, proxyContext);
			writer.WriteName("fileType");
			DataConverter.WriteString(writer, val.FileType, proxyContext);
			writer.WriteName("itemId");
			DataConverter.WriteString(writer, val.ItemId, proxyContext);
			writer.WriteName("itemUniqueId");
			DataConverter.WriteString(writer, val.ItemUniqueId, proxyContext);
			writer.WriteName("listId");
			DataConverter.WriteString(writer, val.ListId, proxyContext);
			writer.WriteName("orgId");
			DataConverter.WriteString(writer, val.OrgId, proxyContext);
			writer.WriteName("serverRelativePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ServerRelativePath, proxyContext);
			writer.WriteName("siteId");
			DataConverter.WriteString(writer, val.SiteId, proxyContext);
			writer.WriteName("title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("webId");
			DataConverter.WriteString(writer, val.WebId, proxyContext);
		}
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "contentTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "fileSystemObjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileSystemObjectType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFileSystemObjectType)0,
			OriginalName = "FileSystemObjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "fileType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FileType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "itemId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ItemId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "itemUniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ItemUniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "listId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "orgId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OrgId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "serverRelativePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "siteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "webId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
