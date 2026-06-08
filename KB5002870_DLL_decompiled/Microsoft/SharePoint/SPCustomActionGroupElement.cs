using System;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPCustomActionGroupElement : SPElementDefinition, IComparable<SPCustomActionGroupElement>
{
	internal const string m_attrDescription = "Description";

	internal const string m_attrSequence = "Sequence";

	internal const string m_attrTitle = "Title";

	internal const string m_attrImageUrl = "ImageUrl";

	internal const string m_tagUrlAction = "UrlAction";

	internal const string m_attrUrl = "Url";

	internal const string m_attrRequiredAdmin = "RequiredAdmin";

	public string Description => GetRootAttrVal("Description");

	public int Sequence => GetRootAttrAsInt32("Sequence", int.MaxValue);

	public string Title => GetRootAttrVal("Title");

	public string ImageUrl => GetRootAttrVal("ImageUrl");

	public AdminType RequiredAdmin
	{
		get
		{
			AdminType result = AdminType.Farm;
			string rootAttrVal = GetRootAttrVal("RequiredAdmin");
			if (!string.IsNullOrEmpty(rootAttrVal))
			{
				result = (AdminType)Enum.Parse(typeof(AdminType), rootAttrVal, ignoreCase: true);
			}
			return result;
		}
	}

	public static string RootTag => "CustomActionGroup";

	public string UrlAction
	{
		get
		{
			string xpath = "wss:UrlAction";
			XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
			if (xmlNode == null)
			{
				return null;
			}
			return SPUtility.XmlGetAttrVal(xmlNode, "Url");
		}
	}

	internal string ServerRelativeUrlAction => SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(UrlAction, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem);

	internal string ServerRelativeImageUrl => SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(ImageUrl, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem);

	int IComparable<SPCustomActionGroupElement>.CompareTo(SPCustomActionGroupElement caOtherGroup)
	{
		int sequence = caOtherGroup.Sequence;
		return Sequence - sequence;
	}

	private static string ServerRelativeUrlFromTokenizedUrl(string sTokenizedUrl, SPWeb web, SPList list, SPListItem listItem)
	{
		string text = SPCustomActionElement.ReplaceUrlTokens(sTokenizedUrl, web, list, listItem);
		if (!string.IsNullOrEmpty(text) && !SPUtility.IsAbsoluteUrl(text) && text[0] != '/' && web != null)
		{
			string text2 = web.ServerRelativeUrl;
			if (!text2.EndsWith("/"))
			{
				text2 += "/";
			}
			text = text2 + text;
		}
		return text;
	}
}
