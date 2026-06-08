using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ValueTypeConverter(typeof(SPNewsItemMetadata), TargetTypeId = "{97fd8a65-2b4d-4d93-a8bf-f2e9952ab5a0}")]
internal class SPNewsItemMetadataValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPNewsItemMetadata);

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.NewsItemMetaData";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPNewsItemMetadata obj = new SPNewsItemMetadata();
		return (object)(SPNewsItemMetadata)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPNewsItemMetadata val = (SPNewsItemMetadata)((target is SPNewsItemMetadata) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "fileExtension":
						val.fileExtension = DataConverter.ToString(item, proxyContext);
						break;
					case "newsType":
						val.newsType = DataConverter.ToEnum<SPNewsItemType>(item, proxyContext);
						break;
					case "progId":
						val.progId = DataConverter.ToString(item, proxyContext);
						break;
					case "siteId":
						val.siteId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "title":
						val.title = DataConverter.ToString(item, proxyContext);
						break;
					case "uniqueId":
						val.uniqueId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "url":
						val.url = DataConverter.ToString(item, proxyContext);
						break;
					case "webId":
						val.webId = DataConverter.ToGuid(item, proxyContext);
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
		SPNewsItemMetadata target = new SPNewsItemMetadata();
		return (object)(SPNewsItemMetadata)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPNewsItemMetadata val = (SPNewsItemMetadata)((target is SPNewsItemMetadata) ? target : null);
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
			"fileExtension" => val.fileExtension, 
			"newsType" => val.newsType, 
			"progId" => val.progId, 
			"siteId" => val.siteId, 
			"title" => val.title, 
			"uniqueId" => val.uniqueId, 
			"url" => val.url, 
			"webId" => val.webId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPNewsItemMetadata val = (SPNewsItemMetadata)((target is SPNewsItemMetadata) ? target : null);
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
		case "fileExtension":
			val.fileExtension = propValue.ConvertTo<string>();
			break;
		case "newsType":
			val.newsType = propValue.ConvertTo<SPNewsItemType>();
			break;
		case "progId":
			val.progId = propValue.ConvertTo<string>();
			break;
		case "siteId":
			val.siteId = propValue.ConvertTo<Guid>();
			break;
		case "title":
			val.title = propValue.ConvertTo<string>();
			break;
		case "uniqueId":
			val.uniqueId = propValue.ConvertTo<Guid>();
			break;
		case "url":
			val.url = propValue.ConvertTo<string>();
			break;
		case "webId":
			val.webId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SPNewsItemMetadata val = (SPNewsItemMetadata)((target is SPNewsItemMetadata) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("fileExtension");
			DataConverter.WriteString(writer, val.fileExtension, proxyContext);
			writer.WriteName("newsType");
			DataConverter.WriteEnum<SPNewsItemType>(writer, val.newsType, proxyContext);
			writer.WriteName("progId");
			DataConverter.WriteString(writer, val.progId, proxyContext);
			writer.WriteName("siteId");
			DataConverter.WriteGuid(writer, val.siteId, proxyContext);
			writer.WriteName("title");
			DataConverter.WriteString(writer, val.title, proxyContext);
			writer.WriteName("uniqueId");
			DataConverter.WriteGuid(writer, val.uniqueId, proxyContext);
			writer.WriteName("url");
			DataConverter.WriteString(writer, val.url, proxyContext);
			writer.WriteName("webId");
			DataConverter.WriteGuid(writer, val.webId, proxyContext);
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
			Name = "fileExtension",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "fileExtension",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "newsType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPNewsItemType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPNewsItemType)0,
			OriginalName = "newsType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "progId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "progId",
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
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "siteId",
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
			OriginalName = "title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "uniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "uniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "url",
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
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "webId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
