using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(CurrencyInformationCollection), TargetTypeId = "{c00c915f-131d-45ff-9ffb-8df65751b89f}")]
internal class CurrencyInformationCollectionValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(CurrencyInformationCollection);

	protected override string TargetTypeScriptClientFullName => "SP.CurrencyInformationCollection";

	protected override Type CollectionChildItemType => typeof(CurrencyInformation);

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CurrencyInformationCollection obj = new CurrencyInformationCollection();
		return (object)(CurrencyInformationCollection)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		CurrencyInformationCollection val = (CurrencyInformationCollection)((target is CurrencyInformationCollection) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute == null)
				{
					continue;
				}
				string value = xmlAttribute.Value;
				string text;
				if ((text = value) == null || !(text == "_Child_Items_"))
				{
					continue;
				}
				List<CurrencyInformation> list = DataConverter.ToList<CurrencyInformation>(item, proxyContext);
				foreach (CurrencyInformation item2 in list)
				{
					((List<CurrencyInformation>)(object)val).Add(item2);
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
		CurrencyInformationCollection target = new CurrencyInformationCollection();
		return (object)(CurrencyInformationCollection)InitFrom(target, values, proxyContext);
	}
}
