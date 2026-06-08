using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ValueTypeConverter(typeof(CommunicationSiteCreationResponse), TargetTypeId = "{5943daac-f1f4-4952-86ab-b99988465db0}")]
internal class CommunicationSiteCreationResponseValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(CommunicationSiteCreationResponse);

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.CommunicationSiteCreationResponse";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.IntrinsicRESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CommunicationSiteCreationResponse obj = new CommunicationSiteCreationResponse();
		return (object)(CommunicationSiteCreationResponse)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		CommunicationSiteCreationResponse val = (CommunicationSiteCreationResponse)((target is CommunicationSiteCreationResponse) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "SiteStatus":
						val.SiteStatus = DataConverter.ToEnum<SiteStatus>(item, proxyContext);
						break;
					case "SiteUrl":
						val.SiteUrl = DataConverter.ToString(item, proxyContext);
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
		CommunicationSiteCreationResponse target = new CommunicationSiteCreationResponse();
		return (object)(CommunicationSiteCreationResponse)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommunicationSiteCreationResponse val = (CommunicationSiteCreationResponse)((target is CommunicationSiteCreationResponse) ? target : null);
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
			"SiteStatus" => val.SiteStatus, 
			"SiteUrl" => val.SiteUrl, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommunicationSiteCreationResponse val = (CommunicationSiteCreationResponse)((target is CommunicationSiteCreationResponse) ? target : null);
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
		case "SiteStatus":
			val.SiteStatus = propValue.ConvertTo<SiteStatus>();
			break;
		case "SiteUrl":
			val.SiteUrl = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		CommunicationSiteCreationResponse val = (CommunicationSiteCreationResponse)((target is CommunicationSiteCreationResponse) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("SiteStatus");
			DataConverter.WriteEnum<SiteStatus>(writer, val.SiteStatus, proxyContext);
			writer.WriteName("SiteUrl");
			DataConverter.WriteString(writer, val.SiteUrl, proxyContext);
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
			Name = "SiteStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SiteStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SiteStatus)0,
			OriginalName = "SiteStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
