using System;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(SharingLinkPasswordAbilityStatus), TargetTypeId = "{5fa2ca32-318d-44a4-9811-6e0ca65351b9}")]
internal class SharingLinkPasswordAbilityStatusValueTypeConverter : SharingAbilityStatusValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharingLinkPasswordAbilityStatus);

	protected override Type TargetBaseType => typeof(SharingAbilityStatus);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SharingLinkPasswordAbilityStatus";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharingLinkPasswordAbilityStatus obj = new SharingLinkPasswordAbilityStatus();
		return (object)(SharingLinkPasswordAbilityStatus)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharingLinkPasswordAbilityStatus target = new SharingLinkPasswordAbilityStatus();
		return (object)(SharingLinkPasswordAbilityStatus)InitFrom(target, values, proxyContext);
	}
}
