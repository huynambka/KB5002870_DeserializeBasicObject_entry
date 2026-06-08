using System;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ValueTypeConverter(typeof(CheckoutFacet), TargetTypeId = "{403aceb1-86ca-48e5-8978-6df7d24e9ef8}")]
internal class CheckoutFacetValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(CheckoutFacet);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Activities.CheckoutFacet";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CheckoutFacet obj = new CheckoutFacet();
		return (object)(CheckoutFacet)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CheckoutFacet target = new CheckoutFacet();
		return (object)(CheckoutFacet)InitFrom(target, values, proxyContext);
	}
}
