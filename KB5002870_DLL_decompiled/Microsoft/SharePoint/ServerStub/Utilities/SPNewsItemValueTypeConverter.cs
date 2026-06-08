using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ValueTypeConverter(typeof(SPNewsItem), TargetTypeId = "{e56c7408-c249-40f9-8209-e58c234c8403}")]
internal class SPNewsItemValueTypeConverter : SPNewsItemMetadataValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPNewsItem);

	protected override Type TargetBaseType => typeof(SPNewsItemMetadata);

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.NewsItem";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPNewsItem obj = new SPNewsItem();
		return (object)(SPNewsItem)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPNewsItem val = (SPNewsItem)((target is SPNewsItem) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "backupPictureUrl":
						val.backupPictureUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "caption":
						val.caption = DataConverter.ToString(item, proxyContext);
						break;
					case "itemId":
						val.itemId = DataConverter.ToInt32(item, proxyContext);
						break;
					case "pictureAltText":
						val.pictureAltText = DataConverter.ToString(item, proxyContext);
						break;
					case "pictureUrl":
						val.pictureUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "properties":
						val.properties = DataConverter.ToString(item, proxyContext);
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
		SPNewsItem target = new SPNewsItem();
		return (object)(SPNewsItem)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPNewsItem val = (SPNewsItem)((target is SPNewsItem) ? target : null);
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
			"backupPictureUrl" => val.backupPictureUrl, 
			"caption" => val.caption, 
			"itemId" => val.itemId, 
			"pictureAltText" => val.pictureAltText, 
			"pictureUrl" => val.pictureUrl, 
			"properties" => val.properties, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPNewsItem val = (SPNewsItem)((target is SPNewsItem) ? target : null);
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
		case "backupPictureUrl":
			val.backupPictureUrl = propValue.ConvertTo<string>();
			break;
		case "caption":
			val.caption = propValue.ConvertTo<string>();
			break;
		case "itemId":
			val.itemId = propValue.ConvertTo<int>();
			break;
		case "pictureAltText":
			val.pictureAltText = propValue.ConvertTo<string>();
			break;
		case "pictureUrl":
			val.pictureUrl = propValue.ConvertTo<string>();
			break;
		case "properties":
			val.properties = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPNewsItem val = (SPNewsItem)((target is SPNewsItem) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("backupPictureUrl");
			DataConverter.WriteString(writer, val.backupPictureUrl, proxyContext);
			writer.WriteName("caption");
			DataConverter.WriteString(writer, val.caption, proxyContext);
			writer.WriteName("itemId");
			DataConverter.WriteInt32(writer, val.itemId, proxyContext);
			writer.WriteName("pictureAltText");
			DataConverter.WriteString(writer, val.pictureAltText, proxyContext);
			writer.WriteName("pictureUrl");
			DataConverter.WriteString(writer, val.pictureUrl, proxyContext);
			writer.WriteName("properties");
			DataConverter.WriteString(writer, val.properties, proxyContext);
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
			Name = "backupPictureUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "backupPictureUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "caption",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "caption",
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
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "itemId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "pictureAltText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "pictureAltText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "pictureUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "pictureUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "properties",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "properties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
