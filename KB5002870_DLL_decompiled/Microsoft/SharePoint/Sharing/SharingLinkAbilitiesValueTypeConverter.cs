using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(SharingLinkAbilities), TargetTypeId = "{c6da9a62-b159-43b8-8c38-144f3e70d14f}")]
internal class SharingLinkAbilitiesValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharingLinkAbilities);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SharingLinkAbilities";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharingLinkAbilities obj = new SharingLinkAbilities();
		return (object)(SharingLinkAbilities)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharingLinkAbilities target = new SharingLinkAbilities();
		return (object)(SharingLinkAbilities)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingLinkAbilities val = (SharingLinkAbilities)((target is SharingLinkAbilities) ? target : null);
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
			"canGetEditLink" => val.CanGetEditLink, 
			"canGetReadLink" => val.CanGetReadLink, 
			"canHaveExternalUsers" => val.CanHaveExternalUsers, 
			"canManageEditLink" => val.CanManageEditLink, 
			"canManageReadLink" => val.CanManageReadLink, 
			"linkExpiration" => val.LinkExpiration, 
			"passwordProtected" => val.PasswordProtected, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SharingLinkAbilities val = (SharingLinkAbilities)((target is SharingLinkAbilities) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("canGetEditLink");
			DataConverter.WriteAsJson<SharingAbilityStatus>(writer, val.CanGetEditLink, proxyContext);
			writer.WriteName("canGetReadLink");
			DataConverter.WriteAsJson<SharingAbilityStatus>(writer, val.CanGetReadLink, proxyContext);
			writer.WriteName("canHaveExternalUsers");
			DataConverter.WriteAsJson<SharingAbilityStatus>(writer, val.CanHaveExternalUsers, proxyContext);
			writer.WriteName("canManageEditLink");
			DataConverter.WriteAsJson<SharingAbilityStatus>(writer, val.CanManageEditLink, proxyContext);
			writer.WriteName("canManageReadLink");
			DataConverter.WriteAsJson<SharingAbilityStatus>(writer, val.CanManageReadLink, proxyContext);
			writer.WriteName("linkExpiration");
			DataConverter.WriteAsJson<SharingLinkExpirationAbilityStatus>(writer, val.LinkExpiration, proxyContext);
			writer.WriteName("passwordProtected");
			DataConverter.WriteAsJson<SharingLinkPasswordAbilityStatus>(writer, val.PasswordProtected, proxyContext);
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
			Name = "canGetEditLink",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingAbilityStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanGetEditLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "canGetReadLink",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingAbilityStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanGetReadLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "canHaveExternalUsers",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingAbilityStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanHaveExternalUsers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "canManageEditLink",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingAbilityStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanManageEditLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "canManageReadLink",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingAbilityStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanManageReadLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "linkExpiration",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingLinkExpirationAbilityStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkExpiration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "passwordProtected",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingLinkPasswordAbilityStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PasswordProtected",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
