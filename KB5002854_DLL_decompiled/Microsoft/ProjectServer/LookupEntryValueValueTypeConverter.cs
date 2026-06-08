using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(LookupEntryValue), TargetTypeId = "{25dbc933-6b0b-4efe-8e18-a64de9149266}")]
internal class LookupEntryValueValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(LookupEntryValue);

	protected override string TargetTypeScriptClientFullName => "PS.LookupEntryValue";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		LookupEntryValue obj = new LookupEntryValue();
		return (LookupEntryValue)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		LookupEntryValue lookupEntryValue = target as LookupEntryValue;
		if (lookupEntryValue != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "DateValue":
						lookupEntryValue.DateValue = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "DurationValue":
						lookupEntryValue.DurationValue = DataConverter.ToString(item, proxyContext);
						break;
					case "NumberValue":
						lookupEntryValue.NumberValue = DataConverter.ToDecimal(item, proxyContext);
						break;
					case "TextValue":
						lookupEntryValue.TextValue = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return lookupEntryValue;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		LookupEntryValue target = new LookupEntryValue();
		return (LookupEntryValue)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupEntryValue lookupEntryValue))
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
			"DateValue" => lookupEntryValue.DateValue, 
			"DurationValue" => lookupEntryValue.DurationValue, 
			"NumberValue" => lookupEntryValue.NumberValue, 
			"TextValue" => lookupEntryValue.TextValue, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupEntryValue lookupEntryValue))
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
		case "DateValue":
			lookupEntryValue.DateValue = propValue.ConvertTo<DateTime>();
			break;
		case "DurationValue":
			lookupEntryValue.DurationValue = propValue.ConvertTo<string>();
			break;
		case "NumberValue":
			lookupEntryValue.NumberValue = propValue.ConvertTo<decimal>();
			break;
		case "TextValue":
			lookupEntryValue.TextValue = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupEntryValue lookupEntryValue)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("DateValue");
			DataConverter.WriteDateTime(writer, lookupEntryValue.DateValue, proxyContext);
			writer.WriteName("DurationValue");
			DataConverter.WriteString(writer, lookupEntryValue.DurationValue, proxyContext);
			writer.WriteName("NumberValue");
			DataConverter.WriteDecimal(writer, lookupEntryValue.NumberValue, proxyContext);
			writer.WriteName("TextValue");
			DataConverter.WriteString(writer, lookupEntryValue.TextValue, proxyContext);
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
			Name = "DateValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "DateValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DurationValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DurationValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NumberValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(decimal),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0m,
			OriginalName = "NumberValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TextValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TextValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
