using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class ProjectPolicyTeamMailBoxActionTimerJobUtility
{
	internal const string DefaultSeparatorString = ";";

	internal const string DefaultKeyValueSeparatorString = "|";

	internal static char[] DefaultSeparatorCharArray = ";".ToCharArray();

	internal static bool IsSiteExisting(Guid siteId, out SPSite site)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		bool result = true;
		site = null;
		try
		{
			site = new SPSite(siteId);
		}
		catch (FileNotFoundException)
		{
			result = false;
		}
		return result;
	}

	internal static bool IsWebExisting(SPSite site, Guid webId, out SPWeb web)
	{
		bool flag = true;
		web = null;
		try
		{
			web = site.OpenWeb(webId);
			return web != null && web.Exists;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
	}

	internal static Dictionary<string, string> GetTeamMailBoxIds(SPSite site)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SPWebCollection allWebs = site.AllWebs;
		for (int i = 0; i < ((SPBaseCollection)allWebs).Count; i++)
		{
			SPWeb val = allWebs[i];
			try
			{
				string teamMailBoxId = string.Empty;
				if (TryGetTeamMailBoxId(val, out teamMailBoxId))
				{
					dictionary.Add(val.Url, teamMailBoxId);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return dictionary;
	}

	internal static bool TryGetTeamMailBoxId(SPWeb web, out string teamMailBoxId)
	{
		bool result = false;
		teamMailBoxId = string.Empty;
		if (web.AllProperties.ContainsKey("ExchangeTeamMailboxEmailAddress"))
		{
			teamMailBoxId = web.AllProperties["ExchangeTeamMailboxEmailAddress"] as string;
			result = !string.IsNullOrEmpty(teamMailBoxId);
		}
		return result;
	}

	internal static Guid GetSiteSubscriptionId(SPSite site)
	{
		Guid result = Guid.Empty;
		if (site.SiteSubscription != null)
		{
			result = site.SiteSubscription.Id.Id;
		}
		return result;
	}

	internal static Guid SubmitTeamMailBoxWorkItemInElevatedMode(Guid siteGuid, ProjectPolicyTeamMailBoxActionWorkItem pptmbawi)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Guid workItemGuid = Guid.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteGuid);
			try
			{
				workItemGuid = SubmitTeamMailBoxWorkItem(val, pptmbawi);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return workItemGuid;
	}

	internal static Guid SubmitTeamMailBoxWorkItem(SPSite site, ProjectPolicyTeamMailBoxActionWorkItem pptmbawi)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SubmitTeamMailBoxWorkItem", TaggingUtilities.ReserveTag(21631043u), TaggingUtilities.ReserveTag(21631044u), TaggingUtilities.ReserveTag(21631045u), (SPLogType)0);
		Guid result = site.AddWorkItem(Guid.Empty, DateTime.UtcNow, ProjectPolicyTeamMailBoxJobDefinition.WorkItemTypeGuid, site.RootWeb.ID, site.ID, 1, false, Guid.Empty, Guid.Empty, ((SPMember)site.RootWeb.CurrentUser).ID, (byte[])null, pptmbawi.Serialize(), Guid.Empty);
		sPReliabilityMonitor.Success();
		return result;
	}

	internal static Guid GetGuidXmlElement(XmlDocument doc, string defaultXPath, string name, Guid defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode(defaultXPath + name);
		Guid result = defaultValue;
		if (xmlNode != null && !Guid.TryParse(xmlNode.InnerText, out result))
		{
			result = defaultValue;
		}
		return result;
	}

	internal static void AddGuidXmlElement(XmlDocument doc, XmlElement element, string name, Guid value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = value.ToString();
		element.AppendChild(xmlNode);
	}

	internal static string GetStringXmlElement(XmlDocument doc, string defaultXPath, string name, string defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode(defaultXPath + name);
		string result = defaultValue;
		if (xmlNode != null)
		{
			result = xmlNode.InnerText;
		}
		return result;
	}

	internal static void AddStringXmlElement(XmlDocument doc, XmlElement element, string name, string value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = value ?? string.Empty;
		element.AppendChild(xmlNode);
	}

	internal static int GetIntegerXmlElement(XmlDocument doc, string defaultXPath, string name, int defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode(defaultXPath + name);
		int result = defaultValue;
		if (xmlNode != null && !int.TryParse(xmlNode.InnerText, out result))
		{
			result = defaultValue;
		}
		return result;
	}

	internal static void AddIntegerXmlElement(XmlDocument doc, XmlElement element, string name, int value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = value.ToString(NumberFormatInfo.InvariantInfo);
		element.AppendChild(xmlNode);
	}

	internal static ProjectPolicyTeamMailBoxActionOption GetTeamMailBoxActionOptionXmlElement(XmlDocument doc, string defaultXPath, string name, ProjectPolicyTeamMailBoxActionOption defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode(defaultXPath + name);
		ProjectPolicyTeamMailBoxActionOption result = defaultValue;
		if (xmlNode != null)
		{
			result = (ProjectPolicyTeamMailBoxActionOption)Enum.Parse(typeof(ProjectPolicyTeamMailBoxActionOption), xmlNode.InnerText);
		}
		return result;
	}

	internal static void AddTeamMailBoxActionOptionXmlElement(XmlDocument doc, XmlElement element, string name, ProjectPolicyTeamMailBoxActionOption value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = Enum.Format(typeof(ProjectPolicyTeamMailBoxActionOption), value, "g");
		element.AppendChild(xmlNode);
	}

	internal static Dictionary<string, string> PayLoadToTeamMailBoxIds(string payLoad)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(payLoad))
		{
			string[] array = payLoad.Split(DefaultSeparatorCharArray);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf("|", StringComparison.OrdinalIgnoreCase);
					if (num > 0 && num < text.Length - 1)
					{
						string key = text.Substring(0, num);
						string value = text.Substring(num + 1);
						dictionary.Add(key, value);
					}
				}
			}
		}
		return dictionary;
	}

	internal static string TeamMailBoxIdsToPayLoad(Dictionary<string, string> ids)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> id in ids)
		{
			stringBuilder.Append(id.Key);
			stringBuilder.Append("|");
			stringBuilder.Append(id.Value);
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}

	internal static KeyValuePair<string, string> PayLoadToTeamMailBoxId(string payLoad)
	{
		KeyValuePair<string, string> result = default(KeyValuePair<string, string>);
		if (!string.IsNullOrEmpty(payLoad))
		{
			int num = payLoad.IndexOf("|", StringComparison.OrdinalIgnoreCase);
			if (num > 0 && num < payLoad.Length - 1)
			{
				string key = payLoad.Substring(0, num);
				string value = payLoad.Substring(num + 1);
				result = new KeyValuePair<string, string>(key, value);
			}
		}
		return result;
	}

	internal static string TeamMailBoxIdToPayLoad(string webUrl, string teamMailBoxId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(webUrl);
		stringBuilder.Append("|");
		stringBuilder.Append(teamMailBoxId);
		return stringBuilder.ToString();
	}
}
