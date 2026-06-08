using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPFieldGeolocationValue), TargetTypeId = "{97650aff-7e7b-44be-ac6e-d559f7f897a2}")]
internal class SPFieldGeolocationValueValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPFieldGeolocationValue);

	protected override string TargetTypeScriptClientFullName => "SP.FieldGeolocationValue";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPFieldGeolocationValue obj = new SPFieldGeolocationValue();
		return (object)(SPFieldGeolocationValue)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPFieldGeolocationValue val = (SPFieldGeolocationValue)((target is SPFieldGeolocationValue) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Altitude":
						val.Altitude = DataConverter.ToDouble(item, proxyContext);
						break;
					case "Latitude":
						val.Latitude = DataConverter.ToDouble(item, proxyContext);
						break;
					case "Longitude":
						val.Longitude = DataConverter.ToDouble(item, proxyContext);
						break;
					case "Measure":
						val.Measure = DataConverter.ToDouble(item, proxyContext);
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
		SPFieldGeolocationValue target = new SPFieldGeolocationValue();
		return (object)(SPFieldGeolocationValue)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldGeolocationValue val = (SPFieldGeolocationValue)((target is SPFieldGeolocationValue) ? target : null);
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
			"Altitude" => val.Altitude, 
			"Latitude" => val.Latitude, 
			"Longitude" => val.Longitude, 
			"Measure" => val.Measure, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldGeolocationValue val = (SPFieldGeolocationValue)((target is SPFieldGeolocationValue) ? target : null);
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
		case "Altitude":
			val.Altitude = propValue.ConvertTo<double>();
			break;
		case "Latitude":
			val.Latitude = propValue.ConvertTo<double>();
			break;
		case "Longitude":
			val.Longitude = propValue.ConvertTo<double>();
			break;
		case "Measure":
			val.Measure = propValue.ConvertTo<double>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldGeolocationValue val = (SPFieldGeolocationValue)((target is SPFieldGeolocationValue) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Altitude");
			DataConverter.WriteDouble(writer, val.Altitude, proxyContext);
			writer.WriteName("Latitude");
			DataConverter.WriteDouble(writer, val.Latitude, proxyContext);
			writer.WriteName("Longitude");
			DataConverter.WriteDouble(writer, val.Longitude, proxyContext);
			writer.WriteName("Measure");
			DataConverter.WriteDouble(writer, val.Measure, proxyContext);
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
			Name = "Altitude",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "Altitude",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Latitude",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = -99999.0,
			OriginalName = "Latitude",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Longitude",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = -99999.0,
			OriginalName = "Longitude",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Measure",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "Measure",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
