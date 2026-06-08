using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ValueTypeConverter(typeof(CommunicationSiteCreationRequest), TargetTypeId = "{62bbd220-22fd-4b9c-bfce-f59e6f5988b8}")]
internal class CommunicationSiteCreationRequestValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(CommunicationSiteCreationRequest);

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.CommunicationSiteCreationRequest";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.IntrinsicRESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CommunicationSiteCreationRequest obj = new CommunicationSiteCreationRequest();
		return (object)(CommunicationSiteCreationRequest)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		CommunicationSiteCreationRequest val = (CommunicationSiteCreationRequest)((target is CommunicationSiteCreationRequest) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AllowFileSharingForGuestUsers":
						val.AllowFileSharingForGuestUsers = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Classification":
						val.Classification = DataConverter.ToString(item, proxyContext);
						break;
					case "Description":
						val.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "lcid":
						val.lcid = DataConverter.ToInt32(item, proxyContext);
						break;
					case "SiteDesignId":
						val.SiteDesignId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "Url":
						val.Url = DataConverter.ToString(item, proxyContext);
						break;
					case "WebTemplateExtensionId":
						val.WebTemplateExtensionId = DataConverter.ToGuid(item, proxyContext);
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
		CommunicationSiteCreationRequest target = new CommunicationSiteCreationRequest();
		return (object)(CommunicationSiteCreationRequest)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommunicationSiteCreationRequest val = (CommunicationSiteCreationRequest)((target is CommunicationSiteCreationRequest) ? target : null);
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
			"AllowFileSharingForGuestUsers" => val.AllowFileSharingForGuestUsers, 
			"Classification" => val.Classification, 
			"Description" => val.Description, 
			"lcid" => val.lcid, 
			"SiteDesignId" => val.SiteDesignId, 
			"Title" => val.Title, 
			"Url" => val.Url, 
			"WebTemplateExtensionId" => val.WebTemplateExtensionId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommunicationSiteCreationRequest val = (CommunicationSiteCreationRequest)((target is CommunicationSiteCreationRequest) ? target : null);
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
		case "AllowFileSharingForGuestUsers":
			val.AllowFileSharingForGuestUsers = propValue.ConvertTo<bool>();
			break;
		case "Classification":
			val.Classification = propValue.ConvertTo<string>();
			break;
		case "Description":
			val.Description = propValue.ConvertTo<string>();
			break;
		case "lcid":
			val.lcid = propValue.ConvertTo<int>();
			break;
		case "SiteDesignId":
			val.SiteDesignId = propValue.ConvertTo<Guid>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "Url":
			val.Url = propValue.ConvertTo<string>();
			break;
		case "WebTemplateExtensionId":
			val.WebTemplateExtensionId = propValue.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		CommunicationSiteCreationRequest val = (CommunicationSiteCreationRequest)((target is CommunicationSiteCreationRequest) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AllowFileSharingForGuestUsers");
			DataConverter.WriteBoolean(writer, val.AllowFileSharingForGuestUsers, proxyContext);
			writer.WriteName("Classification");
			DataConverter.WriteString(writer, val.Classification, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			writer.WriteName("lcid");
			DataConverter.WriteInt32(writer, val.lcid, proxyContext);
			writer.WriteName("SiteDesignId");
			DataConverter.WriteGuid(writer, val.SiteDesignId, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			writer.WriteName("WebTemplateExtensionId");
			DataConverter.WriteGuid(writer, val.WebTemplateExtensionId, proxyContext);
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
			Name = "AllowFileSharingForGuestUsers",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowFileSharingForGuestUsers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Classification",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Classification",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "lcid",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "lcid",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteDesignId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteDesignId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebTemplateExtensionId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebTemplateExtensionId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
