using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPExternalAppPrincipalCreationParameters_Client), TargetTypeId = "{5d3a2eae-4870-414e-b9ae-8f1904b28408}")]
internal class SPExternalAppPrincipalCreationParameters_ClientValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPExternalAppPrincipalCreationParameters_Client);

	protected override string TargetTypeScriptClientFullName => "SP.ExternalAppPrincipalCreationParameters";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPExternalAppPrincipalCreationParameters_Client obj = new SPExternalAppPrincipalCreationParameters_Client();
		return (object)(SPExternalAppPrincipalCreationParameters_Client)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPExternalAppPrincipalCreationParameters_Client val = (SPExternalAppPrincipalCreationParameters_Client)((target is SPExternalAppPrincipalCreationParameters_Client) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AppIdentifier":
						val.AppIdentifier = DataConverter.ToString(item, proxyContext);
						break;
					case "ApplicationEndpointAuthorities":
						val.ApplicationEndpointAuthorities = DataConverter.ToList<string>(item, proxyContext);
						break;
					case "Credential":
						val.Credential = DataConverter.GetObject<SPAppPrincipalCredential>(item, proxyContext);
						break;
					case "DisplayName":
						val.DisplayName = DataConverter.ToString(item, proxyContext);
						break;
					case "RedirectAddresses":
						val.RedirectAddresses = DataConverter.ToList<Uri>(item, proxyContext);
						break;
					case "TrustedForDelegation":
						val.TrustedForDelegation = DataConverter.ToBoolean(item, proxyContext);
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
		SPExternalAppPrincipalCreationParameters_Client target = new SPExternalAppPrincipalCreationParameters_Client();
		return (object)(SPExternalAppPrincipalCreationParameters_Client)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPExternalAppPrincipalCreationParameters_Client val = (SPExternalAppPrincipalCreationParameters_Client)((target is SPExternalAppPrincipalCreationParameters_Client) ? target : null);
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
			"AppIdentifier" => val.AppIdentifier, 
			"ApplicationEndpointAuthorities" => val.ApplicationEndpointAuthorities, 
			"Credential" => val.Credential, 
			"DisplayName" => val.DisplayName, 
			"RedirectAddresses" => val.RedirectAddresses, 
			"TrustedForDelegation" => val.TrustedForDelegation, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPExternalAppPrincipalCreationParameters_Client val = (SPExternalAppPrincipalCreationParameters_Client)((target is SPExternalAppPrincipalCreationParameters_Client) ? target : null);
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
		case "AppIdentifier":
			val.AppIdentifier = propValue.ConvertTo<string>();
			break;
		case "ApplicationEndpointAuthorities":
			val.ApplicationEndpointAuthorities = propValue.ConvertTo<List<string>>();
			break;
		case "Credential":
			val.Credential = propValue.ConvertTo<SPAppPrincipalCredential>();
			break;
		case "DisplayName":
			val.DisplayName = propValue.ConvertTo<string>();
			break;
		case "RedirectAddresses":
			val.RedirectAddresses = propValue.ConvertTo<List<Uri>>();
			break;
		case "TrustedForDelegation":
			val.TrustedForDelegation = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPExternalAppPrincipalCreationParameters_Client val = (SPExternalAppPrincipalCreationParameters_Client)((target is SPExternalAppPrincipalCreationParameters_Client) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AppIdentifier");
			DataConverter.WriteString(writer, val.AppIdentifier, proxyContext);
			writer.WriteName("ApplicationEndpointAuthorities");
			DataConverter.WriteList(writer, val.ApplicationEndpointAuthorities, proxyContext);
			writer.WriteName("DisplayName");
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			writer.WriteName("RedirectAddresses");
			DataConverter.WriteList(writer, val.RedirectAddresses, proxyContext);
			writer.WriteName("TrustedForDelegation");
			DataConverter.WriteBoolean(writer, val.TrustedForDelegation, proxyContext);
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
			Name = "AppIdentifier",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppIdentifier",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
			Name = "Credential",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAppPrincipalCredential),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Credential",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayName",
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
		yield return new PropertyInformation
		{
			Name = "TrustedForDelegation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TrustedForDelegation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
