using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPAppPrincipalConfiguration_Client), TargetTypeId = "{358f59ee-7e98-4cc0-9f40-a160ccf3879f}")]
internal class SPAppPrincipalConfiguration_ClientValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPAppPrincipalConfiguration_Client);

	protected override string TargetTypeScriptClientFullName => "SP.AppPrincipalConfiguration";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPAppPrincipalConfiguration_Client obj = new SPAppPrincipalConfiguration_Client();
		return (object)(SPAppPrincipalConfiguration_Client)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPAppPrincipalConfiguration_Client val = (SPAppPrincipalConfiguration_Client)((target is SPAppPrincipalConfiguration_Client) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ApplicationEndpointAuthorities":
						val.ApplicationEndpointAuthorities = DataConverter.ToList<string>(item, proxyContext);
						break;
					case "ApplicationPrincipalNames":
						val.ApplicationPrincipalNames = DataConverter.ToList<string>(item, proxyContext);
						break;
					case "NameIdentifier":
						val.NameIdentifier = DataConverter.ToString(item, proxyContext);
						break;
					case "RedirectAddresses":
						val.RedirectAddresses = DataConverter.ToList<Uri>(item, proxyContext);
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
		SPAppPrincipalConfiguration_Client target = new SPAppPrincipalConfiguration_Client();
		return (object)(SPAppPrincipalConfiguration_Client)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppPrincipalConfiguration_Client val = (SPAppPrincipalConfiguration_Client)((target is SPAppPrincipalConfiguration_Client) ? target : null);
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
			"ApplicationEndpointAuthorities" => val.ApplicationEndpointAuthorities, 
			"ApplicationPrincipalNames" => val.ApplicationPrincipalNames, 
			"NameIdentifier" => val.NameIdentifier, 
			"RedirectAddresses" => val.RedirectAddresses, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppPrincipalConfiguration_Client val = (SPAppPrincipalConfiguration_Client)((target is SPAppPrincipalConfiguration_Client) ? target : null);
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
		case "ApplicationEndpointAuthorities":
			val.ApplicationEndpointAuthorities = propValue.ConvertTo<List<string>>();
			break;
		case "ApplicationPrincipalNames":
			val.ApplicationPrincipalNames = propValue.ConvertTo<List<string>>();
			break;
		case "NameIdentifier":
			val.NameIdentifier = propValue.ConvertTo<string>();
			break;
		case "RedirectAddresses":
			val.RedirectAddresses = propValue.ConvertTo<List<Uri>>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPAppPrincipalConfiguration_Client val = (SPAppPrincipalConfiguration_Client)((target is SPAppPrincipalConfiguration_Client) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ApplicationEndpointAuthorities");
			DataConverter.WriteList(writer, val.ApplicationEndpointAuthorities, proxyContext);
			writer.WriteName("ApplicationPrincipalNames");
			DataConverter.WriteList(writer, val.ApplicationPrincipalNames, proxyContext);
			writer.WriteName("NameIdentifier");
			DataConverter.WriteString(writer, val.NameIdentifier, proxyContext);
			writer.WriteName("RedirectAddresses");
			DataConverter.WriteList(writer, val.RedirectAddresses, proxyContext);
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
			Name = "ApplicationEndpointAuthorities",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ApplicationEndpointAuthorities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ApplicationPrincipalNames",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ApplicationPrincipalNames",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NameIdentifier",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NameIdentifier",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RedirectAddresses",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<Uri>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RedirectAddresses",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
