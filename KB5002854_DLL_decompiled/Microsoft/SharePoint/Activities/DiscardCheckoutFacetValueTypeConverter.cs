using System;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ValueTypeConverter(typeof(DiscardCheckoutFacet), TargetTypeId = "{a4bfa718-0797-4c81-9c9e-e0c69e858ad8}")]
internal class DiscardCheckoutFacetValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(DiscardCheckoutFacet);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Activities.DiscardCheckoutFacet";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		DiscardCheckoutFacet obj = new DiscardCheckoutFacet();
		return (object)(DiscardCheckoutFacet)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		DiscardCheckoutFacet target = new DiscardCheckoutFacet();
		return (object)(DiscardCheckoutFacet)InitFrom(target, values, proxyContext);
	}
}
