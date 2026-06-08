using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSiteHealthRule
{
	private SPFeatureManager spFeatureManager;

	private Dictionary<uint, Dictionary<string, string>> contentTypesByNameByLCID = new Dictionary<uint, Dictionary<string, string>>();

	private Dictionary<uint, Dictionary<string, string>> contentTypesByIdByLCID = new Dictionary<uint, Dictionary<string, string>>();

	private SPLog spLog;

	public SPSite Site { get; internal set; }

	public string Name { get; private set; }

	public Guid Id { get; private set; }

	public Uri HelpLink { get; private set; }

	public bool IsRepairable => this is SPSiteHealthRepairableRule;

	protected IXPathNavigable Metadata { get; set; }

	protected List<Regex> RegexExclusionFilters { get; private set; }

	protected SPSiteHealthStatusType Status { get; set; }

	protected StringBuilder Message { get; set; }

	private SPLog Log
	{
		get
		{
			if (spLog == null)
			{
				spLog = SPLog.GetInstance(GetType().Name);
			}
			return spLog;
		}
	}

	public abstract SPSiteHealthResult Test();

	protected SPSiteHealthRule(SPSite spSite, IXPathNavigable metadata, Guid id, string name, string helpKey)
	{
		Site = spSite;
		Metadata = metadata;
		Name = Resource(name);
		Id = id;
		HelpLink = new Uri("javascript:HelpWindowKey('" + helpKey + "')");
		RegexExclusionFilters = new List<Regex>();
		XmlNode xmlNode = Metadata as XmlNode;
		foreach (XmlNode item in xmlNode)
		{
			if (!item.Name.Equals(SiteHealthStrings.Tag_RegexExclusionFilters))
			{
				continue;
			}
			foreach (XmlNode item2 in item)
			{
				if (item2.Name.Equals(SiteHealthStrings.Tag_RegexExclusionFilter))
				{
					RegexExclusionFilters.Add(new Regex(item2.Attributes[SiteHealthStrings.Attribute_filter].Value));
				}
			}
		}
	}

	protected void ProcessWebs()
	{
		ProcessWebs(repair: false);
	}

	protected void ProcessWebs(bool repair)
	{
		Clear();
		ProcessWebs(Site.RootWeb);
		if (!repair)
		{
			return;
		}
		ArrayList arrayList = null;
		try
		{
			arrayList = SPSiteLockAndQuota.Disable(Site.ContentDatabase.SqlSession, Site.ID, Log);
			Repair();
		}
		finally
		{
			if (arrayList != null)
			{
				SPSiteLockAndQuota.Restore(Site.ContentDatabase.SqlSession, arrayList, Log);
			}
		}
	}

	protected virtual void Clear()
	{
	}

	protected virtual void ProcessWeb(SPWeb spWeb)
	{
	}

	protected bool RegexExclude(string item)
	{
		foreach (Regex regexExclusionFilter in RegexExclusionFilters)
		{
			if (regexExclusionFilter.IsMatch(item))
			{
				return true;
			}
		}
		return false;
	}

	protected virtual void Repair()
	{
	}

	protected SPSiteHealthResult GenerateResult(SPSiteHealthStatusType status)
	{
		return GenerateResult(status, repair: false);
	}

	protected SPSiteHealthResult GenerateResult(SPSiteHealthStatusType status, bool repair)
	{
		Status = status;
		Message = new StringBuilder();
		MessageStart();
		if (this is SPSiteHealthNonrepairableRule)
		{
			GenerateMessage();
		}
		else
		{
			GenerateMessage(repair);
		}
		MessageEnd();
		return new SPSiteHealthResult(Status, Message.ToString());
	}

	protected virtual void GenerateMessage()
	{
	}

	protected virtual void GenerateMessage(bool repair)
	{
	}

	protected void MessageStart()
	{
		Message.Append("<?xml version=\"1.0\"?>\n");
		Message.Append("<" + SiteHealthStrings.Tag_Message + ">\n");
	}

	protected void MessageEnd()
	{
		Message.Append("</" + SiteHealthStrings.Tag_Message + ">\n");
	}

	protected void MessageAppend(params string[] parameters)
	{
		foreach (string value in parameters)
		{
			Message.Append(value);
		}
	}

	protected void MessageChildrenStart()
	{
		Message.Append("<" + SiteHealthStrings.Tag_Children + ">\n");
	}

	protected void MessageChildrenEnd()
	{
		Message.Append("</" + SiteHealthStrings.Tag_Children + ">\n");
	}

	protected void MessageChildStart()
	{
		Message.Append("<" + SiteHealthStrings.Tag_Child + ">\n");
	}

	protected void MessageChildEnd()
	{
		Message.Append("</" + SiteHealthStrings.Tag_Child + ">\n");
	}

	protected string StringTag(object value)
	{
		return new XElement(SiteHealthStrings.Tag_String, new XAttribute(SiteHealthStrings.Attribute_Value, value.ToString())).ToString(SaveOptions.DisableFormatting);
	}

	protected string ResourceTag(string name)
	{
		return "<" + SiteHealthStrings.Tag_Resource + " " + SiteHealthStrings.Attribute_Name + "=\"" + name + "\"/>";
	}

	protected string FormatTag(string _format, params object[] parameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<" + SiteHealthStrings.Tag_Format + ">");
		stringBuilder.Append(_format);
		for (int i = 0; i < parameters.Length; i++)
		{
			string text = (string)parameters[i];
			stringBuilder.Append(text.ToString());
		}
		stringBuilder.Append("</" + SiteHealthStrings.Tag_Format + ">");
		return stringBuilder.ToString();
	}

	protected string HyperlinkTag(string text, string link)
	{
		return "<" + SiteHealthStrings.Tag_Hyperlink + " " + new XAttribute(SiteHealthStrings.Attribute_Url, link).ToString() + ">" + text + "</" + SiteHealthStrings.Tag_Hyperlink + ">";
	}

	protected Dictionary<string, string> GetContentTypesByName(uint lcid)
	{
		if (!contentTypesByNameByLCID.ContainsKey(lcid))
		{
			GetContentTypes(lcid);
		}
		return contentTypesByNameByLCID[lcid];
	}

	protected Dictionary<string, string> GetContentTypesById(uint lcid)
	{
		if (!contentTypesByIdByLCID.ContainsKey(lcid))
		{
			GetContentTypes(lcid);
		}
		return contentTypesByIdByLCID[lcid];
	}

	private void GetContentTypes(uint lcid)
	{
		if (spFeatureManager == null)
		{
			spFeatureManager = new SPFeatureManager();
		}
		string sContentTypesXml = null;
		bool farmJoined = false;
		spFeatureManager.GetAllContentTypeElementsForCaching(lcid, 15, out sContentTypesXml, out farmJoined);
		XmlDocument xmlDocument = new XmlDocument();
		using (StringReader input = new StringReader(sContentTypesXml))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		foreach (XmlNode item in xmlDocument.DocumentElement)
		{
			if (item.NodeType == XmlNodeType.Element && item.Name.Equals(SiteHealthStrings.Tag_ContentType))
			{
				string value = item.Attributes[SiteHealthStrings.Attribute_Name].Value;
				string key = (dictionary[value] = item.Attributes[SiteHealthStrings.Attribute_ID].Value.ToUpperInvariant());
				dictionary2[key] = value;
			}
		}
		contentTypesByNameByLCID[lcid] = dictionary;
		contentTypesByIdByLCID[lcid] = dictionary2;
	}

	private void ProcessWebs(SPWeb spWeb)
	{
		ProcessWeb(spWeb);
		foreach (SPWeb web in spWeb.Webs)
		{
			using (web)
			{
				ProcessWebs(web);
			}
		}
	}

	private string Resource(string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("$Resources:core,");
		stringBuilder.Append(name);
		stringBuilder.Append(";");
		return Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(stringBuilder.ToString(), "core", (uint)CultureInfo.CurrentUICulture.LCID);
	}
}
