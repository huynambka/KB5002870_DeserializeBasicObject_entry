using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ValueTypeConverter(typeof(AcronymInformation), TargetTypeId = "{df8f1d94-c876-4325-8584-95861846041c}")]
internal class AcronymInformationValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(AcronymInformation);

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.AcronymInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		AcronymInformation obj = new AcronymInformation();
		return (object)(AcronymInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		AcronymInformation val = (AcronymInformation)((target is AcronymInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Acronym":
						val.Acronym = DataConverter.ToString(item, proxyContext);
						break;
					case "Color":
						val.Color = DataConverter.ToString(item, proxyContext);
						break;
					case "Lcid":
						val.Lcid = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Text":
						val.Text = DataConverter.ToString(item, proxyContext);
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
		AcronymInformation target = new AcronymInformation();
		return (object)(AcronymInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		AcronymInformation val = (AcronymInformation)((target is AcronymInformation) ? target : null);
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
			"Acronym" => val.Acronym, 
			"Color" => val.Color, 
			"Lcid" => val.Lcid, 
			"Text" => val.Text, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		AcronymInformation val = (AcronymInformation)((target is AcronymInformation) ? target : null);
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
		case "Acronym":
			val.Acronym = propValue.ConvertTo<string>();
			break;
		case "Color":
			val.Color = propValue.ConvertTo<string>();
			break;
		case "Lcid":
			val.Lcid = propValue.ConvertTo<int>();
			break;
		case "Text":
			val.Text = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		AcronymInformation val = (AcronymInformation)((target is AcronymInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Acronym");
			DataConverter.WriteString(writer, val.Acronym, proxyContext);
			writer.WriteName("Color");
			DataConverter.WriteString(writer, val.Color, proxyContext);
			writer.WriteName("Lcid");
			DataConverter.WriteInt32(writer, val.Lcid, proxyContext);
			writer.WriteName("Text");
			DataConverter.WriteString(writer, val.Text, proxyContext);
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
			Name = "Acronym",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Acronym",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Color",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Color",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Lcid",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Lcid",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Text",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Text",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
