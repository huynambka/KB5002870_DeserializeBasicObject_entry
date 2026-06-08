using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPAppPrincipalCredentialReference_Client), TargetTypeId = "{aaf308b2-ebdd-4a5b-be65-01bb0ec8c5be}")]
internal class SPAppPrincipalCredentialReference_ClientValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPAppPrincipalCredentialReference_Client);

	protected override string TargetTypeScriptClientFullName => "SP.AppPrincipalCredentialReference";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPAppPrincipalCredentialReference_Client obj = new SPAppPrincipalCredentialReference_Client();
		return (object)(SPAppPrincipalCredentialReference_Client)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPAppPrincipalCredentialReference_Client val = (SPAppPrincipalCredentialReference_Client)((target is SPAppPrincipalCredentialReference_Client) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Id":
						val.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "NameIdentifier":
						val.NameIdentifier = DataConverter.ToString(item, proxyContext);
						break;
					case "NotAfter":
						val.NotAfter = DataConverter.ToDateTime(item, proxyContext);
						break;
					case "NotBefore":
						val.NotBefore = DataConverter.ToDateTime(item, proxyContext);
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
		SPAppPrincipalCredentialReference_Client target = new SPAppPrincipalCredentialReference_Client();
		return (object)(SPAppPrincipalCredentialReference_Client)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppPrincipalCredentialReference_Client val = (SPAppPrincipalCredentialReference_Client)((target is SPAppPrincipalCredentialReference_Client) ? target : null);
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
			"Id" => val.Id, 
			"NameIdentifier" => val.NameIdentifier, 
			"NotAfter" => val.NotAfter, 
			"NotBefore" => val.NotBefore, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppPrincipalCredentialReference_Client val = (SPAppPrincipalCredentialReference_Client)((target is SPAppPrincipalCredentialReference_Client) ? target : null);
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
		case "Id":
			val.Id = propValue.ConvertTo<Guid>();
			break;
		case "NameIdentifier":
			val.NameIdentifier = propValue.ConvertTo<string>();
			break;
		case "NotAfter":
			val.NotAfter = propValue.ConvertTo<DateTime>();
			break;
		case "NotBefore":
			val.NotBefore = propValue.ConvertTo<DateTime>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPAppPrincipalCredentialReference_Client val = (SPAppPrincipalCredentialReference_Client)((target is SPAppPrincipalCredentialReference_Client) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			writer.WriteName("NameIdentifier");
			DataConverter.WriteString(writer, val.NameIdentifier, proxyContext);
			writer.WriteName("NotAfter");
			DataConverter.WriteDateTime(writer, val.NotAfter, proxyContext);
			writer.WriteName("NotBefore");
			DataConverter.WriteDateTime(writer, val.NotBefore, proxyContext);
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
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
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
			Name = "NotAfter",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "NotAfter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NotBefore",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "NotBefore",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
