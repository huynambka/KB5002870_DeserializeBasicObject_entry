using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPCustomerKeyStatusInfo), TargetTypeId = "{ee8f1d43-6049-424c-bced-6145b6415c2b}")]
internal class SPCustomerKeyStatusInfoValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPCustomerKeyStatusInfo);

	protected override string TargetTypeScriptClientFullName => "SP.CustomerKeyStatusInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPCustomerKeyStatusInfo obj = new SPCustomerKeyStatusInfo();
		return (object)(SPCustomerKeyStatusInfo)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPCustomerKeyStatusInfo val = (SPCustomerKeyStatusInfo)((target is SPCustomerKeyStatusInfo) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "PrimaryKeyVaultUri":
						val.PrimaryKeyVaultUri = DataConverter.GetObject<Uri>(item, proxyContext);
						break;
					case "RecoveryEnabled":
						val.RecoveryEnabled = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "SecondaryKeyVaultUri":
						val.SecondaryKeyVaultUri = DataConverter.GetObject<Uri>(item, proxyContext);
						break;
					case "Status":
						val.Status = DataConverter.ToEnum<SPCustomerKeyStatus>(item, proxyContext);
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
		SPCustomerKeyStatusInfo target = new SPCustomerKeyStatusInfo();
		return (object)(SPCustomerKeyStatusInfo)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCustomerKeyStatusInfo val = (SPCustomerKeyStatusInfo)((target is SPCustomerKeyStatusInfo) ? target : null);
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
			"PrimaryKeyVaultUri" => val.PrimaryKeyVaultUri, 
			"RecoveryEnabled" => val.RecoveryEnabled, 
			"SecondaryKeyVaultUri" => val.SecondaryKeyVaultUri, 
			"Status" => val.Status, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCustomerKeyStatusInfo val = (SPCustomerKeyStatusInfo)((target is SPCustomerKeyStatusInfo) ? target : null);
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
		case "PrimaryKeyVaultUri":
			val.PrimaryKeyVaultUri = propValue.ConvertTo<Uri>();
			break;
		case "RecoveryEnabled":
			val.RecoveryEnabled = propValue.ConvertTo<bool>();
			break;
		case "SecondaryKeyVaultUri":
			val.SecondaryKeyVaultUri = propValue.ConvertTo<Uri>();
			break;
		case "Status":
			val.Status = propValue.ConvertTo<SPCustomerKeyStatus>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		SPCustomerKeyStatusInfo val = (SPCustomerKeyStatusInfo)((target is SPCustomerKeyStatusInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("PrimaryKeyVaultUri");
			DataConverter.WriteAsJson(writer, val.PrimaryKeyVaultUri, proxyContext);
			writer.WriteName("RecoveryEnabled");
			DataConverter.WriteBoolean(writer, val.RecoveryEnabled, proxyContext);
			writer.WriteName("SecondaryKeyVaultUri");
			DataConverter.WriteAsJson(writer, val.SecondaryKeyVaultUri, proxyContext);
			writer.WriteName("Status");
			DataConverter.WriteEnum<SPCustomerKeyStatus>(writer, val.Status, proxyContext);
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
			Name = "PrimaryKeyVaultUri",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PrimaryKeyVaultUri",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecoveryEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RecoveryEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SecondaryKeyVaultUri",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SecondaryKeyVaultUri",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Status",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPCustomerKeyStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPCustomerKeyStatus)0,
			OriginalName = "Status",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
