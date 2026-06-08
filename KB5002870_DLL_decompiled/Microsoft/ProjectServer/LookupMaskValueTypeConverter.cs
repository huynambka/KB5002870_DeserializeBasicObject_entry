using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(LookupMask), TargetTypeId = "{2aeb3d46-6e78-4035-b908-9e0a55f5c56d}")]
internal class LookupMaskValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(LookupMask);

	protected override string TargetTypeScriptClientFullName => "PS.LookupMask";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		LookupMask obj = new LookupMask();
		return (LookupMask)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		LookupMask lookupMask = target as LookupMask;
		if (lookupMask != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Length":
						lookupMask.Length = DataConverter.ToInt32(item, proxyContext);
						break;
					case "MaskType":
						lookupMask.MaskType = DataConverter.ToEnum<LookupTables.MaskSequence>(item, proxyContext);
						break;
					case "Separator":
						lookupMask.Separator = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return lookupMask;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		LookupMask target = new LookupMask();
		return (LookupMask)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupMask lookupMask))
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
			"Length" => lookupMask.Length, 
			"MaskType" => lookupMask.MaskType, 
			"Separator" => lookupMask.Separator, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupMask lookupMask))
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
		case "Length":
			lookupMask.Length = propValue.ConvertTo<int>();
			break;
		case "MaskType":
			lookupMask.MaskType = propValue.ConvertTo<LookupTables.MaskSequence>();
			break;
		case "Separator":
			lookupMask.Separator = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupMask lookupMask)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Length");
			DataConverter.WriteInt32(writer, lookupMask.Length, proxyContext);
			writer.WriteName("MaskType");
			DataConverter.WriteEnum(writer, lookupMask.MaskType, proxyContext);
			writer.WriteName("Separator");
			DataConverter.WriteString(writer, lookupMask.Separator, proxyContext);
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
			Name = "Length",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Length",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaskType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupTables.MaskSequence),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = LookupTables.MaskSequence.NUMBER_TEXT,
			OriginalName = "MaskType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Separator",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Separator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
