using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(CreatableItemInfoCollection), TargetTypeId = "{9b16c27e-29b9-46db-acb0-9e36d3ab244a}")]
internal class CreatableItemInfoCollectionValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(CreatableItemInfoCollection);

	protected override string TargetTypeScriptClientFullName => "SP.CreatableItemInfoCollection";

	protected override Type CollectionChildItemType => typeof(CreatableItemInfo);

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CreatableItemInfoCollection obj = new CreatableItemInfoCollection();
		return (object)(CreatableItemInfoCollection)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		CreatableItemInfoCollection val = (CreatableItemInfoCollection)((target is CreatableItemInfoCollection) ? target : null);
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
				List<CreatableItemInfo> list = DataConverter.ToList<CreatableItemInfo>(item, proxyContext);
				foreach (CreatableItemInfo item2 in list)
				{
					((List<CreatableItemInfo>)(object)val).Add(item2);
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
		CreatableItemInfoCollection target = new CreatableItemInfoCollection();
		return (object)(CreatableItemInfoCollection)InitFrom(target, values, proxyContext);
	}
}
