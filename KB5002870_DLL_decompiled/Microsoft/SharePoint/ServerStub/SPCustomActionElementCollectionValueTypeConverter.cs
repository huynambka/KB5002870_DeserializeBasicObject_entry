using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPCustomActionElementCollection), TargetTypeId = "{8085c8a0-ac08-44c8-ac9f-8a35540b34d1}")]
internal class SPCustomActionElementCollectionValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPCustomActionElementCollection);

	protected override string TargetTypeScriptClientFullName => "SP.CustomActionElementCollection";

	protected override Type CollectionChildItemType => typeof(SPCustomActionElement);

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPCustomActionElementCollection obj = new SPCustomActionElementCollection();
		return (object)(SPCustomActionElementCollection)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPCustomActionElementCollection val = (SPCustomActionElementCollection)((target is SPCustomActionElementCollection) ? target : null);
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
				List<SPCustomActionElement> list = DataConverter.ToList<SPCustomActionElement>(item, proxyContext);
				foreach (SPCustomActionElement item2 in list)
				{
					((List<SPCustomActionElement>)(object)val).Add(item2);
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
		SPCustomActionElementCollection target = new SPCustomActionElementCollection();
		return (object)(SPCustomActionElementCollection)InitFrom(target, values, proxyContext);
	}
}
