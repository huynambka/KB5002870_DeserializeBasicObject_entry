using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ValueTypeConverter(typeof(JsonTheme), TargetTypeId = "{caa8f0b6-1852-4d37-9fe7-565664bd32ab}")]
internal class JsonThemeValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(JsonTheme);

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.JsonTheme";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		JsonTheme val = (JsonTheme)((target is JsonTheme) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "name":
						val.name = DataConverter.ToString(item, proxyContext);
						break;
					case "themeJson":
						val.themeJson = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		JsonTheme val = (JsonTheme)((target is JsonTheme) ? target : null);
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
			"name" => val.name, 
			"themeJson" => val.themeJson, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		JsonTheme val = (JsonTheme)((target is JsonTheme) ? target : null);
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
		case "name":
			val.name = propValue.ConvertTo<string>();
			break;
		case "themeJson":
			val.themeJson = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		JsonTheme val = (JsonTheme)((target is JsonTheme) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("name");
			DataConverter.WriteString(writer, val.name, proxyContext);
			writer.WriteName("themeJson");
			DataConverter.WriteString(writer, val.themeJson, proxyContext);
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
			Name = "name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "themeJson",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "themeJson",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
