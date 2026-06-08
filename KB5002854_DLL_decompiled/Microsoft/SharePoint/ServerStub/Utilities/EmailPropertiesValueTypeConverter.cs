using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ValueTypeConverter(typeof(EmailProperties), TargetTypeId = "{fab1608d-fdfb-4c8c-bb0a-9b9cc3618a15}")]
internal class EmailPropertiesValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EmailProperties);

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.EmailProperties";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		EmailProperties obj = new EmailProperties();
		return (object)(EmailProperties)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EmailProperties val = (EmailProperties)((target is EmailProperties) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AdditionalHeaders":
						val.AdditionalHeaders = DataConverter.ToDictionary<string>(item, proxyContext);
						break;
					case "BCC":
						val.BCC = DataConverter.ToCollection<string>(item, proxyContext);
						break;
					case "Body":
						val.Body = DataConverter.ToString(item, proxyContext);
						break;
					case "CC":
						val.CC = DataConverter.ToCollection<string>(item, proxyContext);
						break;
					case "From":
						val.From = DataConverter.ToString(item, proxyContext);
						break;
					case "Subject":
						val.Subject = DataConverter.ToString(item, proxyContext);
						break;
					case "To":
						val.To = DataConverter.ToCollection<string>(item, proxyContext);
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
		EmailProperties target = new EmailProperties();
		return (object)(EmailProperties)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		EmailProperties val = (EmailProperties)((target is EmailProperties) ? target : null);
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
			"AdditionalHeaders" => val.AdditionalHeaders, 
			"BCC" => val.BCC, 
			"Body" => val.Body, 
			"CC" => val.CC, 
			"From" => val.From, 
			"Subject" => val.Subject, 
			"To" => val.To, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		EmailProperties val = (EmailProperties)((target is EmailProperties) ? target : null);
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
		case "AdditionalHeaders":
			val.AdditionalHeaders = propValue.ConvertTo<Dictionary<string, string>>();
			break;
		case "BCC":
			val.BCC = propValue.ConvertTo<Collection<string>>();
			break;
		case "Body":
			val.Body = propValue.ConvertTo<string>();
			break;
		case "CC":
			val.CC = propValue.ConvertTo<Collection<string>>();
			break;
		case "From":
			val.From = propValue.ConvertTo<string>();
			break;
		case "Subject":
			val.Subject = propValue.ConvertTo<string>();
			break;
		case "To":
			val.To = propValue.ConvertTo<Collection<string>>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		EmailProperties val = (EmailProperties)((target is EmailProperties) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AdditionalHeaders");
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.AdditionalHeaders, proxyContext);
			writer.WriteName("BCC");
			DataConverter.WriteAsJsonArray(writer, val.BCC, proxyContext);
			writer.WriteName("Body");
			DataConverter.WriteString(writer, val.Body, proxyContext);
			writer.WriteName("CC");
			DataConverter.WriteAsJsonArray(writer, val.CC, proxyContext);
			writer.WriteName("From");
			DataConverter.WriteString(writer, val.From, proxyContext);
			writer.WriteName("Subject");
			DataConverter.WriteString(writer, val.Subject, proxyContext);
			writer.WriteName("To");
			DataConverter.WriteAsJsonArray(writer, val.To, proxyContext);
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
			Name = "AdditionalHeaders",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AdditionalHeaders",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BCC",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Collection<string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BCC",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Body",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Body",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CC",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Collection<string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CC",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "From",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "From",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Subject",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Subject",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "To",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Collection<string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "To",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
