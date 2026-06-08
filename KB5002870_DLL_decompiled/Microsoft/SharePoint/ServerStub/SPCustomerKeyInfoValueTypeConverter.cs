using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPCustomerKeyInfo), TargetTypeId = "{cdc51c4d-1c56-41e9-8e38-d75217a70b85}")]
internal class SPCustomerKeyInfoValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPCustomerKeyInfo);

	protected override string TargetTypeScriptClientFullName => "SP.CustomerKeyInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPCustomerKeyInfo obj = new SPCustomerKeyInfo();
		return (object)(SPCustomerKeyInfo)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPCustomerKeyInfo val = (SPCustomerKeyInfo)((target is SPCustomerKeyInfo) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "PrimaryKeyVault":
						val.PrimaryKeyVault = DataConverter.GetObject<SPCustomerKeyVaultInfo>(item, proxyContext);
						break;
					case "SecondaryKeyVault":
						val.SecondaryKeyVault = DataConverter.GetObject<SPCustomerKeyVaultInfo>(item, proxyContext);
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
		SPCustomerKeyInfo target = new SPCustomerKeyInfo();
		return (object)(SPCustomerKeyInfo)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCustomerKeyInfo val = (SPCustomerKeyInfo)((target is SPCustomerKeyInfo) ? target : null);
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
			"PrimaryKeyVault" => val.PrimaryKeyVault, 
			"SecondaryKeyVault" => val.SecondaryKeyVault, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCustomerKeyInfo val = (SPCustomerKeyInfo)((target is SPCustomerKeyInfo) ? target : null);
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
		case "PrimaryKeyVault":
			val.PrimaryKeyVault = propValue.ConvertTo<SPCustomerKeyVaultInfo>();
			break;
		case "SecondaryKeyVault":
			val.SecondaryKeyVault = propValue.ConvertTo<SPCustomerKeyVaultInfo>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPCustomerKeyInfo val = (SPCustomerKeyInfo)((target is SPCustomerKeyInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("PrimaryKeyVault");
			DataConverter.WriteAsJson<SPCustomerKeyVaultInfo>(writer, val.PrimaryKeyVault, proxyContext);
			writer.WriteName("SecondaryKeyVault");
			DataConverter.WriteAsJson<SPCustomerKeyVaultInfo>(writer, val.SecondaryKeyVault, proxyContext);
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
			Name = "PrimaryKeyVault",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPCustomerKeyVaultInfo),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PrimaryKeyVault",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SecondaryKeyVault",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPCustomerKeyVaultInfo),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SecondaryKeyVault",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
