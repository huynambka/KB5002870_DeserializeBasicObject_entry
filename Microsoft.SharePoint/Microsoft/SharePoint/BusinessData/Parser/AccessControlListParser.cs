using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x0200369C RID: 13980
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class AccessControlListParser
	{
		// Token: 0x060206D3 RID: 132819 RVA: 0x00B3A670 File Offset: 0x00B38870
		internal static IAccessControlList ReadXml(XmlReader xmlReader, ParseContext context, bool skip)
		{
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
				IAccessControlList accessControlList = null;
				if (!skip)
				{
					accessControlList = new BdcAccessControlList();
				}
				if (xmlReader.ReadToDescendant("AccessControlEntry"))
				{
					do
					{
						string attribute = xmlReader.GetAttribute("Principal");
						BdcRights bdcRights = AccessControlListParser.ReadRights(xmlReader);
						if (!skip)
						{
							string text = BdcAccessControlList.TranslateFriendlyStringToEncodedClaimUsingContext(attribute, context);
							IAccessControlEntry accessControlEntry = new IndividualAccessControlEntry(text, attribute, bdcRights);
							accessControlList.Add(accessControlEntry);
						}
					}
					while (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.Element);
				}
				xmlReader.Read();
				return accessControlList;
			}
			return null;
		}

		// Token: 0x060206D4 RID: 132820 RVA: 0x00B3A74C File Offset: 0x00B3894C
		private static BdcRights ReadRights(XmlReader xmlReader)
		{
			BdcRights bdcRights = BdcRights.None;
			if (xmlReader.Name.Equals("AccessControlEntry"))
			{
				xmlReader.ReadToDescendant("Right");
				do
				{
					string attribute = xmlReader.GetAttribute("BdcRight");
					BdcRights bdcRights2 = (BdcRights)Enum.Parse(typeof(BdcRights), attribute);
					bdcRights |= bdcRights2;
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
			return bdcRights;
		}

		// Token: 0x060206D5 RID: 132821 RVA: 0x00B3A80C File Offset: 0x00B38A0C
		internal static IList<Pair<IAccessControlList, string>> ReadSlicedXml(XmlReader xmlReader, bool skip, ParseContext context)
		{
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
						BdcRights bdcRights = AccessControlListParser.ReadRights(xmlReader);
						if (!skip)
						{
							string text = BdcAccessControlList.TranslateFriendlyStringToEncodedClaimUsingContext(attribute, context);
							IAccessControlEntry accessControlEntry = new IndividualAccessControlEntry(text, attribute, bdcRights);
							AccessControlListParser.getAcl(list, attribute2).Add(accessControlEntry);
						}
					}
					while (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.Element);
				}
				xmlReader.Read();
			}
			return list;
		}

		// Token: 0x060206D6 RID: 132822 RVA: 0x00B3A8F4 File Offset: 0x00B38AF4
		private static IAccessControlList getAcl(IList<Pair<IAccessControlList, string>> listOfAcls, string slice)
		{
			foreach (Pair<IAccessControlList, string> pair in listOfAcls)
			{
				if (pair.Second == slice)
				{
					return pair.First;
				}
			}
			BdcAccessControlList bdcAccessControlList = new BdcAccessControlList();
			Pair<IAccessControlList, string> pair2 = new Pair<IAccessControlList, string>(bdcAccessControlList, slice);
			listOfAcls.Add(pair2);
			return bdcAccessControlList;
		}
	}
}
