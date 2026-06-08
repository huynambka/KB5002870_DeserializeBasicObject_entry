using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Webhooks;

[ValueTypeConverter(typeof(SPWebhookSubscriptionInformation), TargetTypeId = "{552733af-ba95-4402-bfec-db7f4c32c1c4}")]
internal class SPWebhookSubscriptionInformationValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPWebhookSubscriptionInformation);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Webhooks.SubscriptionInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPWebhookSubscriptionInformation obj = new SPWebhookSubscriptionInformation();
		return (object)(SPWebhookSubscriptionInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPWebhookSubscriptionInformation val = (SPWebhookSubscriptionInformation)((target is SPWebhookSubscriptionInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "clientState":
						val.clientState = DataConverter.ToString(item, proxyContext);
						break;
					case "expirationDateTime":
						val.expirationDateTime = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "notificationUrl":
						val.notificationUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "resource":
						val.resource = DataConverter.ToString(item, proxyContext);
						break;
					case "resourceData":
						val.resourceData = DataConverter.ToString(item, proxyContext);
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
		SPWebhookSubscriptionInformation target = new SPWebhookSubscriptionInformation();
		return (object)(SPWebhookSubscriptionInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWebhookSubscriptionInformation val = (SPWebhookSubscriptionInformation)((target is SPWebhookSubscriptionInformation) ? target : null);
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
			"clientState" => val.clientState, 
			"expirationDateTime" => val.expirationDateTime, 
			"notificationUrl" => val.notificationUrl, 
			"resource" => val.resource, 
			"resourceData" => val.resourceData, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWebhookSubscriptionInformation val = (SPWebhookSubscriptionInformation)((target is SPWebhookSubscriptionInformation) ? target : null);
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
		case "clientState":
			val.clientState = propValue.ConvertTo<string>();
			break;
		case "expirationDateTime":
			val.expirationDateTime = propValue.ConvertTo<DateTime>();
			break;
		case "notificationUrl":
			val.notificationUrl = propValue.ConvertTo<string>();
			break;
		case "resource":
			val.resource = propValue.ConvertTo<string>();
			break;
		case "resourceData":
			val.resourceData = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWebhookSubscriptionInformation val = (SPWebhookSubscriptionInformation)((target is SPWebhookSubscriptionInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("clientState");
			DataConverter.WriteString(writer, val.clientState, proxyContext);
			writer.WriteName("expirationDateTime");
			DataConverter.WriteDateTime(writer, val.expirationDateTime, proxyContext);
			writer.WriteName("notificationUrl");
			DataConverter.WriteString(writer, val.notificationUrl, proxyContext);
			writer.WriteName("resource");
			DataConverter.WriteString(writer, val.resource, proxyContext);
			writer.WriteName("resourceData");
			DataConverter.WriteString(writer, val.resourceData, proxyContext);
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
			Name = "clientState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "clientState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "expirationDateTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "expirationDateTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "notificationUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "notificationUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "resource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "resource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "resourceData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "resourceData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
