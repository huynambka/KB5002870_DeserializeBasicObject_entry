using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(DomainRestrictionSettings), TargetTypeId = "{dc0d8514-f3b7-48cd-8e21-3ff6a489b052}")]
internal class DomainRestrictionSettingsValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(DomainRestrictionSettings);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.DomainRestrictionSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		DomainRestrictionSettings obj = new DomainRestrictionSettings();
		return (object)(DomainRestrictionSettings)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		DomainRestrictionSettings val = (DomainRestrictionSettings)((target is DomainRestrictionSettings) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "domainRestrictionMode":
						val.DomainRestrictionMode = DataConverter.ToEnum<SharingDomainRestrictionMode>(item, proxyContext);
						break;
					case "domainRestrictionModeAtSite":
						val.DomainRestrictionModeAtSite = DataConverter.ToEnum<SharingDomainRestrictionMode>(item, proxyContext);
						break;
					case "restrictedDomains":
						val.RestrictedDomains = DataConverter.ToString(item, proxyContext);
						break;
					case "restrictedDomainsAtSite":
						val.RestrictedDomainsAtSite = DataConverter.ToString(item, proxyContext);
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
		DomainRestrictionSettings target = new DomainRestrictionSettings();
		return (object)(DomainRestrictionSettings)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		DomainRestrictionSettings val = (DomainRestrictionSettings)((target is DomainRestrictionSettings) ? target : null);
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
			"domainRestrictionMode" => val.DomainRestrictionMode, 
			"domainRestrictionModeAtSite" => val.DomainRestrictionModeAtSite, 
			"restrictedDomains" => val.RestrictedDomains, 
			"restrictedDomainsAtSite" => val.RestrictedDomainsAtSite, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		DomainRestrictionSettings val = (DomainRestrictionSettings)((target is DomainRestrictionSettings) ? target : null);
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
		case "domainRestrictionMode":
			val.DomainRestrictionMode = propValue.ConvertTo<SharingDomainRestrictionMode>();
			break;
		case "domainRestrictionModeAtSite":
			val.DomainRestrictionModeAtSite = propValue.ConvertTo<SharingDomainRestrictionMode>();
			break;
		case "restrictedDomains":
			val.RestrictedDomains = propValue.ConvertTo<string>();
			break;
		case "restrictedDomainsAtSite":
			val.RestrictedDomainsAtSite = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		DomainRestrictionSettings val = (DomainRestrictionSettings)((target is DomainRestrictionSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("domainRestrictionMode");
			DataConverter.WriteEnum<SharingDomainRestrictionMode>(writer, val.DomainRestrictionMode, proxyContext);
			writer.WriteName("domainRestrictionModeAtSite");
			DataConverter.WriteEnum<SharingDomainRestrictionMode>(writer, val.DomainRestrictionModeAtSite, proxyContext);
			writer.WriteName("restrictedDomains");
			DataConverter.WriteString(writer, val.RestrictedDomains, proxyContext);
			writer.WriteName("restrictedDomainsAtSite");
			DataConverter.WriteString(writer, val.RestrictedDomainsAtSite, proxyContext);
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
			Name = "domainRestrictionMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingDomainRestrictionMode),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingDomainRestrictionMode)0,
			OriginalName = "DomainRestrictionMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "domainRestrictionModeAtSite",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingDomainRestrictionMode),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingDomainRestrictionMode)0,
			OriginalName = "DomainRestrictionModeAtSite",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "restrictedDomains",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RestrictedDomains",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "restrictedDomainsAtSite",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RestrictedDomainsAtSite",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
