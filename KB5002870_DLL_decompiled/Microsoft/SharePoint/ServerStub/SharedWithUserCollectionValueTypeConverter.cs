using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SharedWithUserCollection), TargetTypeId = "{c60fa59c-1de9-4b4f-a6ed-2b4b625ff300}")]
internal class SharedWithUserCollectionValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SharedWithUserCollection);

	protected override string TargetTypeScriptClientFullName => "SP.SharedWithUserCollection";

	protected override Type CollectionChildItemType => typeof(SharedWithUser);

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharedWithUserCollection obj = new SharedWithUserCollection();
		return (object)(SharedWithUserCollection)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SharedWithUserCollection val = (SharedWithUserCollection)((target is SharedWithUserCollection) ? target : null);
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
				List<SharedWithUser> list = DataConverter.ToList<SharedWithUser>(item, proxyContext);
				foreach (SharedWithUser item2 in list)
				{
					((List<SharedWithUser>)(object)val).Add(item2);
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
		SharedWithUserCollection target = new SharedWithUserCollection();
		return (object)(SharedWithUserCollection)InitFrom(target, values, proxyContext);
	}
}
