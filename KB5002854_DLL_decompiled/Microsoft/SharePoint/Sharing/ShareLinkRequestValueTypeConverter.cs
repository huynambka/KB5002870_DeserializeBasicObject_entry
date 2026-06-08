using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(ShareLinkRequest), TargetTypeId = "{3fe76f3e-cabd-4aa2-8091-d0345e2eac74}")]
internal class ShareLinkRequestValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(ShareLinkRequest);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.ShareLinkRequest";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		ShareLinkRequest obj = new ShareLinkRequest();
		return (object)(ShareLinkRequest)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		ShareLinkRequest val = (ShareLinkRequest)((target is ShareLinkRequest) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "createLink":
						val.CreateLink = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "emailData":
						val.EmailData = DataConverter.GetObject<EmailData>(item, proxyContext);
						break;
					case "expiration":
						val.Expiration = DataConverter.ToString(item, proxyContext);
						break;
					case "linkKind":
						val.LinkKind = DataConverter.ToEnum<SharingLinkKind>(item, proxyContext);
						break;
					case "peoplePickerInput":
						val.PeoplePickerInput = DataConverter.ToString(item, proxyContext);
						break;
					case "settings":
						val.Settings = DataConverter.GetObject<ShareLinkSettings>(item, proxyContext);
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
		ShareLinkRequest target = new ShareLinkRequest();
		return (object)(ShareLinkRequest)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ShareLinkRequest val = (ShareLinkRequest)((target is ShareLinkRequest) ? target : null);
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
			"createLink" => val.CreateLink, 
			"emailData" => val.EmailData, 
			"expiration" => val.Expiration, 
			"linkKind" => val.LinkKind, 
			"peoplePickerInput" => val.PeoplePickerInput, 
			"settings" => val.Settings, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ShareLinkRequest val = (ShareLinkRequest)((target is ShareLinkRequest) ? target : null);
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
		case "createLink":
			val.CreateLink = propValue.ConvertTo<bool>();
			break;
		case "emailData":
			val.EmailData = propValue.ConvertTo<EmailData>();
			break;
		case "expiration":
			val.Expiration = propValue.ConvertTo<string>();
			break;
		case "linkKind":
			val.LinkKind = propValue.ConvertTo<SharingLinkKind>();
			break;
		case "peoplePickerInput":
			val.PeoplePickerInput = propValue.ConvertTo<string>();
			break;
		case "settings":
			val.Settings = propValue.ConvertTo<ShareLinkSettings>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		ShareLinkRequest val = (ShareLinkRequest)((target is ShareLinkRequest) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("createLink");
			DataConverter.WriteBoolean(writer, val.CreateLink, proxyContext);
			writer.WriteName("emailData");
			DataConverter.WriteAsJson<EmailData>(writer, val.EmailData, proxyContext);
			writer.WriteName("expiration");
			DataConverter.WriteString(writer, val.Expiration, proxyContext);
			writer.WriteName("linkKind");
			DataConverter.WriteEnum<SharingLinkKind>(writer, val.LinkKind, proxyContext);
			writer.WriteName("peoplePickerInput");
			DataConverter.WriteString(writer, val.PeoplePickerInput, proxyContext);
			writer.WriteName("settings");
			DataConverter.WriteAsJson<ShareLinkSettings>(writer, val.Settings, proxyContext);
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
			Name = "createLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CreateLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "emailData",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EmailData),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EmailData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "expiration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Expiration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "linkKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingLinkKind),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingLinkKind)0,
			OriginalName = "LinkKind",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "peoplePickerInput",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PeoplePickerInput",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "settings",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ShareLinkSettings),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Settings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
