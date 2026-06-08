using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class AccessControlListParser
{
	internal static IAccessControlList ReadXml(XmlReader xmlReader, ParseContext context, bool skip)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("AccessControlList"))
		{
			xmlReader.Read();
			return null;
		}
		if (xmlReader.Name.Equals("AccessControlList"))
		{
			IAccessControlList val = null;
			if (!skip)
			{
				val = (IAccessControlList)(object)new BdcAccessControlList();
			}
			if (xmlReader.ReadToDescendant("AccessControlEntry"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("Principal");
					BdcRights rights = ReadRights(xmlReader);
					if (!skip)
					{
						string identityName = BdcAccessControlList.TranslateFriendlyStringToEncodedClaimUsingContext(attribute, context);
						IAccessControlEntry val2 = (IAccessControlEntry)(object)new IndividualAccessControlEntry(identityName, attribute, rights);
						val.Add(val2);
					}
				}
				while (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.Element);
			}
			xmlReader.Read();
			return val;
		}
		return null;
	}

	private static BdcRights ReadRights(XmlReader xmlReader)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		BdcRights val = (BdcRights)0;
		if (xmlReader.Name.Equals("AccessControlEntry"))
		{
			xmlReader.ReadToDescendant("Right");
			do
			{
				string attribute = xmlReader.GetAttribute("BdcRight");
				BdcRights val2 = (BdcRights)Enum.Parse(typeof(BdcRights), attribute);
				val |= val2;
				xmlReader.Read();
				if (xmlReader.Name.Equals("Right") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			while (xmlReader.Name.Equals("Right") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		return val;
	}

	internal static IList<Pair<IAccessControlList, string>> ReadSlicedXml(XmlReader xmlReader, bool skip, ParseContext context)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		IList<Pair<IAccessControlList, string>> list = new List<Pair<IAccessControlList, string>>();
		while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("AccessControlList"))
		{
			xmlReader.Read();
			return null;
		}
		if (xmlReader.Name.Equals("AccessControlList"))
		{
			if (xmlReader.ReadToDescendant("AccessControlEntry"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("Principal");
					string attribute2 = xmlReader.GetAttribute("Slice");
					BdcRights rights = ReadRights(xmlReader);
					if (!skip)
					{
						string identityName = BdcAccessControlList.TranslateFriendlyStringToEncodedClaimUsingContext(attribute, context);
						IAccessControlEntry val = (IAccessControlEntry)(object)new IndividualAccessControlEntry(identityName, attribute, rights);
						getAcl(list, attribute2).Add(val);
					}
				}
				while (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.Element);
			}
			xmlReader.Read();
		}
		return list;
	}

	private static IAccessControlList getAcl(IList<Pair<IAccessControlList, string>> listOfAcls, string slice)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		foreach (Pair<IAccessControlList, string> listOfAcl in listOfAcls)
		{
			if (listOfAcl.Second == slice)
			{
				return listOfAcl.First;
			}
		}
		BdcAccessControlList bdcAccessControlList = new BdcAccessControlList();
		Pair<IAccessControlList, string> item = default(Pair<IAccessControlList, string>);
		item._002Ector((IAccessControlList)(object)bdcAccessControlList, slice);
		listOfAcls.Add(item);
		return (IAccessControlList)(object)bdcAccessControlList;
	}
}
