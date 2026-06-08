using System;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPAppLicenseCollection), TargetTypeId = "{47beb529-4c4b-41ba-b717-28d18fbdf258}")]
internal class SPAppLicenseCollectionValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPAppLicenseCollection);

	protected override string TargetTypeScriptClientFullName => "SP.AppLicenseCollection";

	protected override Type CollectionChildItemType => typeof(SPAppLicense);

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}
}
