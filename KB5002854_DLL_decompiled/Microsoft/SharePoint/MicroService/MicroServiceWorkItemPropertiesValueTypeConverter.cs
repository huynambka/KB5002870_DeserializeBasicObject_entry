using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.MicroService;

[ValueTypeConverter(typeof(MicroServiceWorkItemProperties), TargetTypeId = "{f2e085ed-37b2-475c-a839-1e0535161589}")]
internal class MicroServiceWorkItemPropertiesValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(MicroServiceWorkItemProperties);

	protected override string TargetTypeScriptClientFullName => "SP.MicroService.MicroServiceWorkItemProperties";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		MicroServiceWorkItemProperties obj = new MicroServiceWorkItemProperties();
		return (object)(MicroServiceWorkItemProperties)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		MicroServiceWorkItemProperties val = (MicroServiceWorkItemProperties)((target is MicroServiceWorkItemProperties) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ApiPath":
						val.ApiPath = DataConverter.ToString(item, proxyContext);
						break;
					case "CustomProperties":
						val.CustomProperties = DataConverter.ToDictionary<object>(item, proxyContext);
						break;
					case "HttpHeaders":
						val.HttpHeaders = DataConverter.ToDictionary<string>(item, proxyContext);
						break;
					case "MicroServiceName":
						val.MicroServiceName = DataConverter.ToString(item, proxyContext);
						break;
					case "RequestType":
						val.RequestType = DataConverter.ToEnum<RequestType>(item, proxyContext);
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
		MicroServiceWorkItemProperties target = new MicroServiceWorkItemProperties();
		return (object)(MicroServiceWorkItemProperties)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		MicroServiceWorkItemProperties val = (MicroServiceWorkItemProperties)((target is MicroServiceWorkItemProperties) ? target : null);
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
			"ApiPath" => val.ApiPath, 
			"CustomProperties" => val.CustomProperties, 
			"HttpHeaders" => val.HttpHeaders, 
			"MicroServiceName" => val.MicroServiceName, 
			"RequestType" => val.RequestType, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		MicroServiceWorkItemProperties val = (MicroServiceWorkItemProperties)((target is MicroServiceWorkItemProperties) ? target : null);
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
		case "ApiPath":
			val.ApiPath = propValue.ConvertTo<string>();
			break;
		case "CustomProperties":
			val.CustomProperties = propValue.ConvertTo<Dictionary<string, object>>();
			break;
		case "HttpHeaders":
			val.HttpHeaders = propValue.ConvertTo<Dictionary<string, string>>();
			break;
		case "MicroServiceName":
			val.MicroServiceName = propValue.ConvertTo<string>();
			break;
		case "RequestType":
			val.RequestType = propValue.ConvertTo<RequestType>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		MicroServiceWorkItemProperties val = (MicroServiceWorkItemProperties)((target is MicroServiceWorkItemProperties) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ApiPath");
			DataConverter.WriteString(writer, val.ApiPath, proxyContext);
			writer.WriteName("CustomProperties");
			DataConverter.WriteDictionary(writer, (IDictionary<string, object>)val.CustomProperties, proxyContext);
			writer.WriteName("HttpHeaders");
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.HttpHeaders, proxyContext);
			writer.WriteName("MicroServiceName");
			DataConverter.WriteString(writer, val.MicroServiceName, proxyContext);
			writer.WriteName("RequestType");
			DataConverter.WriteEnum<RequestType>(writer, val.RequestType, proxyContext);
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
			Name = "ApiPath",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ApiPath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomProperties",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, object>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomProperties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HttpHeaders",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HttpHeaders",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MicroServiceName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MicroServiceName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(RequestType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(RequestType)0,
			OriginalName = "RequestType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
