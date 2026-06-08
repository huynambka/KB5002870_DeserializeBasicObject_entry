using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(SharingLinkExpirationAbilityStatus), TargetTypeId = "{1f935920-81ae-4bcc-9b37-6aaea648f3fd}")]
internal class SharingLinkExpirationAbilityStatusValueTypeConverter : SharingAbilityStatusValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharingLinkExpirationAbilityStatus);

	protected override Type TargetBaseType => typeof(SharingAbilityStatus);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SharingLinkExpirationAbilityStatus";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharingLinkExpirationAbilityStatus obj = new SharingLinkExpirationAbilityStatus();
		return (object)(SharingLinkExpirationAbilityStatus)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharingLinkExpirationAbilityStatus target = new SharingLinkExpirationAbilityStatus();
		return (object)(SharingLinkExpirationAbilityStatus)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingLinkExpirationAbilityStatus val = (SharingLinkExpirationAbilityStatus)((target is SharingLinkExpirationAbilityStatus) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "defaultExpirationInDays")
		{
			return val.DefaultExpirationInDays;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SharingLinkExpirationAbilityStatus val = (SharingLinkExpirationAbilityStatus)((target is SharingLinkExpirationAbilityStatus) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("defaultExpirationInDays");
			DataConverter.WriteInt32(writer, val.DefaultExpirationInDays, proxyContext);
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
			Name = "defaultExpirationInDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DefaultExpirationInDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
