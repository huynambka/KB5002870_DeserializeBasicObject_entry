using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPFileSaveBinaryInformation), TargetTypeId = "{c3de0784-43e6-4f12-bd0c-f0d9a34ebf93}")]
internal class SPFileSaveBinaryInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPFileSaveBinaryInformation);

	protected override string TargetTypeScriptClientFullName => "SP.FileSaveBinaryInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPFileSaveBinaryInformation obj = new SPFileSaveBinaryInformation();
		return (object)(SPFileSaveBinaryInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPFileSaveBinaryInformation val = (SPFileSaveBinaryInformation)((target is SPFileSaveBinaryInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "CheckRequiredFields":
						val.CheckRequiredFields = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Content":
						val.Content = DataConverter.ToByteArray(item, proxyContext);
						break;
					case "ContentStream":
						val.ContentStream = DataConverter.ToStream(item, proxyContext);
						break;
					case "ETag":
						val.ETag = DataConverter.ToString(item, proxyContext);
						break;
					case "FieldValues":
						val.FieldValues = DataConverter.ToDictionary<object>(item, proxyContext);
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
		SPFileSaveBinaryInformation target = new SPFileSaveBinaryInformation();
		return (object)(SPFileSaveBinaryInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileSaveBinaryInformation val = (SPFileSaveBinaryInformation)((target is SPFileSaveBinaryInformation) ? target : null);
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
			"CheckRequiredFields" => val.CheckRequiredFields, 
			"Content" => val.Content, 
			"ContentStream" => val.ContentStream, 
			"ETag" => val.ETag, 
			"FieldValues" => val.FieldValues, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileSaveBinaryInformation val = (SPFileSaveBinaryInformation)((target is SPFileSaveBinaryInformation) ? target : null);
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
		case "CheckRequiredFields":
			val.CheckRequiredFields = propValue.ConvertTo<bool>();
			break;
		case "Content":
			val.Content = propValue.ConvertTo<byte[]>();
			break;
		case "ContentStream":
			val.ContentStream = propValue.ConvertTo<Stream>();
			break;
		case "ETag":
			val.ETag = propValue.ConvertTo<string>();
			break;
		case "FieldValues":
			val.FieldValues = propValue.ConvertTo<Dictionary<string, object>>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFileSaveBinaryInformation val = (SPFileSaveBinaryInformation)((target is SPFileSaveBinaryInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("CheckRequiredFields");
			DataConverter.WriteBoolean(writer, val.CheckRequiredFields, proxyContext);
			writer.WriteName("Content");
			DataConverter.WriteByteArray(writer, val.Content, proxyContext);
			writer.WriteName("ContentStream");
			DataConverter.WriteStream(writer, val.ContentStream, proxyContext);
			writer.WriteName("ETag");
			DataConverter.WriteString(writer, val.ETag, proxyContext);
			writer.WriteName("FieldValues");
			DataConverter.WriteDictionary(writer, (IDictionary<string, object>)val.FieldValues, proxyContext);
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
			Name = "CheckRequiredFields",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CheckRequiredFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Content",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(byte[]),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Content",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentStream",
			IsStatic = false,
			PropertyODataType = ODataType.Invalid,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Stream),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentStream",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ETag",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ETag",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldValues",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, object>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldValues",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
