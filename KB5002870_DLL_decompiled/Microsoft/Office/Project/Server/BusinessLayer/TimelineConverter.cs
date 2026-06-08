using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class TimelineConverter
{
	private const string DeletedTaskUid = "4294967295";

	private static string TLPropertyPrefix = "Timeline_";

	private static string TLFirstNode = "<TLViewData";

	private static void ConvertTLNode(string nodeTitle, XmlDocument tlXml, Dictionary<string, TaskTLData> tlTaskMapping, bool fDestinationIsServer)
	{
		XmlNodeList elementsByTagName = tlXml.GetElementsByTagName(nodeTitle);
		foreach (XmlNode item in elementsByTagName)
		{
			XmlNode xmlNode2 = (fDestinationIsServer ? item.Attributes.GetNamedItem("uid") : item.Attributes.GetNamedItem("id"));
			if (xmlNode2 == null || xmlNode2.Value == null)
			{
				ULS.SendTraceTag(1572938u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.VerboseEx, "Missing id found in Timeline XML when converting to {0}: Node type {1}, value {2}", fDestinationIsServer ? "Server db" : "task list folder", nodeTitle, PIIUtility.FormatForPIIScrub(item.OuterXml));
				continue;
			}
			if (!tlTaskMapping.TryGetValue(xmlNode2.Value, out var value))
			{
				XmlAttribute xmlAttribute = tlXml.CreateAttribute("uid");
				xmlAttribute.Value = "4294967295";
				item.Attributes.SetNamedItem(xmlAttribute);
				continue;
			}
			XmlAttribute xmlAttribute2 = tlXml.CreateAttribute("id");
			if (fDestinationIsServer)
			{
				xmlAttribute2.Value = value.TaskGUID.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant();
			}
			else
			{
				xmlAttribute2.Value = value.TaskGUID.ToString("D", CultureInfo.InvariantCulture);
			}
			XmlAttribute xmlAttribute3 = tlXml.CreateAttribute("uid");
			xmlAttribute3.Value = value.TaskID.ToString();
			XmlAttribute xmlAttribute4 = tlXml.CreateAttribute("uidSrc");
			xmlAttribute4.Value = (fDestinationIsServer ? "0" : "1");
			item.Attributes.SetNamedItem(xmlAttribute2);
			item.Attributes.SetNamedItem(xmlAttribute3);
			item.Attributes.SetNamedItem(xmlAttribute4);
		}
	}

	private static Dictionary<string, TaskTLData> CreateTimelineMapping(SPList list, DataSet taskDS, bool fDestinationIsServer)
	{
		Dictionary<string, TaskTLData> dictionary = new Dictionary<string, TaskTLData>();
		foreach (DataRow row in taskDS.Tables[0].Rows)
		{
			if (row.IsNull("WSS_LISTITEM_UID"))
			{
				continue;
			}
			Guid guid = row.Field<Guid>("WSS_LISTITEM_UID");
			SPListItem val;
			try
			{
				val = list.GetItemByUniqueId(guid);
			}
			catch (ArgumentException)
			{
				val = null;
			}
			if (val != null)
			{
				Guid taskGUID = row.Field<Guid>("TASK_UID");
				Guid taskGUID2 = SPUtility.ObjectToGuid(((SPItem)val)["GUID"]);
				TaskTLData taskTLData = new TaskTLData();
				string empty = string.Empty;
				if (fDestinationIsServer)
				{
					empty = ((SPItem)val).ID.ToString();
					taskTLData.TaskID = row.Field<int>("TASK_ID");
					taskTLData.TaskGUID = taskGUID;
				}
				else
				{
					empty = taskGUID.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant();
					taskTLData.TaskID = ((SPItem)val).ID;
					taskTLData.TaskGUID = taskGUID2;
				}
				dictionary[empty] = taskTLData;
			}
		}
		return dictionary;
	}

	internal static string TranslateTLNodes(Dictionary<string, TaskTLData> tlTaskMapping, string tlData, bool fDestinationIsServer)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(tlData)))
		{
			xmlDocument.Load(reader);
		}
		ConvertTLNode("t", xmlDocument, tlTaskMapping, fDestinationIsServer);
		ConvertTLNode("ft", xmlDocument, tlTaskMapping, fDestinationIsServer);
		ConvertTLNode("m", xmlDocument, tlTaskMapping, fDestinationIsServer);
		return xmlDocument.InnerXml;
	}

	private static string CleanString(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return "";
		}
		input = input.Replace("&", string.Empty);
		return input;
	}

	private static void GetServerTimelineViewData(DataTable serverTimelineViewsTable, string timelineViewName, out string serverTimelineName, out string serverTimelineData)
	{
		string text = PSResourceManager.PSI.GetString("TIMELINESYNC_DFLT_VIEWNAME");
		string b = CleanString(text);
		serverTimelineName = (string.Equals(timelineViewName, b) ? text : timelineViewName);
		serverTimelineData = null;
		timelineViewName = CleanString(timelineViewName);
		if (string.IsNullOrEmpty(timelineViewName))
		{
			return;
		}
		foreach (DataRow row in serverTimelineViewsTable.Rows)
		{
			if (string.Equals(CleanString(row.Field<string>("PFE_OBJECT_NAME")), timelineViewName))
			{
				serverTimelineName = row.Field<string>("PFE_OBJECT_NAME");
				serverTimelineData = row.Field<string>("PFE_PROPERTIES");
				break;
			}
		}
	}

	public static void ManagedModeSync(SPList list, DataSet taskDS)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (taskDS == null)
		{
			throw new ArgumentNullException("taskDS");
		}
		IPlatformContext context = null;
		Guid empty = Guid.Empty;
		ProjectCheckOutSession session = null;
		Sync(list, taskDS, "1", context, empty, fProjectIsPublished: false, ref session, ignoreErrorsNotFatalToSynchronizer: false);
	}

	public static void VisibilityModeSync(SPList list, IPlatformContext context, Guid projectUid, ref ProjectCheckOutSession session, bool ignoreErrorsNotFatalToSynchronizer)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		DataSet taskDS = null;
		Sync(list, taskDS, "0", context, projectUid, fProjectIsPublished: true, ref session, ignoreErrorsNotFatalToSynchronizer);
	}

	private static void Sync(SPList list, DataSet taskDS, string destination, IPlatformContext context, Guid projectUid, bool fProjectIsPublished, ref ProjectCheckOutSession session, bool ignoreErrorsNotFatalToSynchronizer)
	{
		ULS.SendTraceTag(1572939u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Starting Timeline Sync");
		if (destination != "1" && destination != "0")
		{
			throw new ArgumentOutOfRangeException("destination", destination, "destination is expected to be XmlWssListSrc or XmlWinprojSrc");
		}
		bool flag = destination == "0";
		if (taskDS == null)
		{
			taskDS = context.Dal.Working.Project.ReadTasksForSyncronization(projectUid, retrieveTimelines: true);
			if (taskDS == null)
			{
				ULS.SendTraceTag(1671495u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Unable to retrieve tasks for timeline sync for project [{0}]\n", projectUid);
				return;
			}
			taskDS.Tables[0].DefaultView.Sort = "WSS_LISTITEM_UID";
		}
		if (taskDS.Tables.Count < 4)
		{
			throw new ArgumentOutOfRangeException("taskDS", taskDS.Tables.Count, "Expected at least 4 tables in the taskDS");
		}
		SPFolder rootFolder = list.RootFolder;
		string input = PSResourceManager.PSI.GetString("TIMELINESYNC_DFLT_VIEWNAME");
		string text = CleanString(input);
		if (flag)
		{
			string text2 = "";
			string[] array = null;
			if (rootFolder.Properties.ContainsKey("TimelineAllViews"))
			{
				text2 = (string)rootFolder.GetProperty((object)"TimelineAllViews");
				array = Regex.Split(text2, "\\*");
			}
			if (array == null || (array.Length == 1 && string.IsNullOrEmpty(array[0])))
			{
				array = new string[1] { text };
			}
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				if (!string.IsNullOrEmpty(text3))
				{
					GetServerTimelineViewData(taskDS.Tables[3], text3, out var serverTimelineName, out var serverTimelineData);
					SyncOneTimeline(list, taskDS, serverTimelineName, serverTimelineData, flag, context, projectUid, fProjectIsPublished, ref session, ignoreErrorsNotFatalToSynchronizer);
				}
			}
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DataRow row in taskDS.Tables[3].Rows)
			{
				string text4 = SyncOneTimeline(list, taskDS, row.Field<string>("PFE_OBJECT_NAME"), row.Field<string>("PFE_PROPERTIES"), flag, context, projectUid, fProjectIsPublished, ref session, ignoreErrorsNotFatalToSynchronizer);
				if (text4 != null)
				{
					stringBuilder.AppendFormat("{0}{1}", text4, "*");
				}
			}
			if (stringBuilder.Length > 0)
			{
				if (!rootFolder.Properties.ContainsKey("TimelineDefaultView"))
				{
					rootFolder.SetProperty((object)"TimelineDefaultView", (object)text);
				}
				if (rootFolder.Properties.ContainsKey("TimelineAllViews"))
				{
					rootFolder.SetProperty((object)"TimelineAllViews", (object)stringBuilder.ToString());
				}
				else
				{
					rootFolder.AddProperty((object)"TimelineAllViews", (object)stringBuilder.ToString());
				}
				rootFolder.Update();
			}
		}
		ULS.SendTraceTag(1572940u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Finishing Timeline Sync");
	}

	private static string TimelinePropNameFromViewName(string TLViewName)
	{
		string input = TLPropertyPrefix + TLViewName;
		return CleanString(input);
	}

	internal static bool TLDataLightVerificationAndCanonicalization(ref string candidateTLData)
	{
		if (string.IsNullOrEmpty(candidateTLData))
		{
			return false;
		}
		if (candidateTLData.IndexOf(TLFirstNode) != 0)
		{
			ULS.SendTraceTag(1967694u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Apparently not a timeline view; skipping [{0}]", PIIUtility.FormatForPIIScrub(candidateTLData));
			return false;
		}
		int num = candidateTLData.LastIndexOf(">");
		if (num >= 0)
		{
			candidateTLData = candidateTLData.Substring(0, num + 1);
		}
		return true;
	}

	private static string SyncOneTimeline(SPList list, DataSet taskDS, string timelineViewName, string serverTLData, bool fDestinationIsServer, IPlatformContext context, Guid projectUid, bool fProjectIsPublished, ref ProjectCheckOutSession session, bool ignoreErrorsNotFatalToSynchronizer)
	{
		if (string.IsNullOrEmpty(timelineViewName))
		{
			ULS.SendTraceTag(1967692u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "No viewname for PFE_PROPERTIES = [{0}]", PIIUtility.FormatForPIIScrub(serverTLData));
		}
		ULS.SendTraceTag(1967693u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Starting Timeline sync for view [{0}]", PIIUtility.FormatForPIIScrub(timelineViewName));
		string result = null;
		if (serverTLData == null || TLDataLightVerificationAndCanonicalization(ref serverTLData))
		{
			string text = null;
			SPFolder rootFolder = list.RootFolder;
			string text2 = TimelinePropNameFromViewName(timelineViewName);
			if (rootFolder.Properties.ContainsKey(text2))
			{
				text = (string)rootFolder.GetProperty((object)text2);
			}
			string text3 = (fDestinationIsServer ? text : serverTLData);
			if (string.IsNullOrEmpty(text3))
			{
				ULS.SendTraceTag(1967695u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "No timeline source data to sync", PIIUtility.FormatForPIIScrub(timelineViewName));
			}
			else
			{
				Dictionary<string, TaskTLData> tlTaskMapping = CreateTimelineMapping(list, taskDS, fDestinationIsServer);
				string text4 = TranslateTLNodes(tlTaskMapping, text3, fDestinationIsServer);
				string text5 = (fDestinationIsServer ? serverTLData : text);
				if (text4 != text5)
				{
					if (fDestinationIsServer)
					{
						if (session != null || ProjectCheckOutSession.TryCheckOutAProject(context, "Automatic visibility mode sync (Timeline)", projectUid, ignoreErrorsNotFatalToSynchronizer, out session))
						{
							context.Dal.Working.Project.SaveTimelineViewData(projectUid, timelineViewName, text4, fProjectIsPublished);
						}
						else
						{
							ULS.SendTraceTag(2155229u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Unable to checkout project; skipping sync of Timeline view [{0}]", PIIUtility.FormatForPIIScrub(timelineViewName));
						}
					}
					else if (rootFolder.Properties.ContainsKey(text2))
					{
						rootFolder.SetProperty((object)text2, (object)text4);
					}
					else
					{
						rootFolder.AddProperty((object)text2, (object)text4);
					}
				}
				result = timelineViewName;
			}
		}
		ULS.SendTraceTag(1967696u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Finished Timeline sync for view [{0}]", PIIUtility.FormatForPIIScrub(timelineViewName));
		return result;
	}

	private static void ReGuidizeTLNode(string nodeTitle, XmlDocument tlXml, Dictionary<Guid, Guid> guidMapping, bool fDestinationIsServer)
	{
		XmlNodeList elementsByTagName = tlXml.GetElementsByTagName(nodeTitle);
		foreach (XmlNode item in elementsByTagName)
		{
			XmlNode namedItem = item.Attributes.GetNamedItem("id");
			Guid result;
			Guid value;
			if (namedItem == null || namedItem.Value == null)
			{
				ULS.SendTraceTag(2360644u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Failed to find value for id");
			}
			else if (!Guid.TryParse(namedItem.Value, out result))
			{
				ULS.SendTraceTag(2360645u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Unable to make a GUID out of id = [{0}]", namedItem.Value);
			}
			else if (guidMapping.TryGetValue(result, out value))
			{
				XmlAttribute xmlAttribute = tlXml.CreateAttribute("id");
				if (fDestinationIsServer)
				{
					xmlAttribute.Value = value.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant();
				}
				else
				{
					xmlAttribute.Value = value.ToString("D", CultureInfo.InvariantCulture);
				}
				XmlAttribute xmlAttribute2 = tlXml.CreateAttribute("uidSrc");
				xmlAttribute2.Value = (fDestinationIsServer ? "0" : "1");
				item.Attributes.SetNamedItem(xmlAttribute);
				item.Attributes.SetNamedItem(xmlAttribute2);
			}
		}
	}

	public static string ReGuidizeTimelineData(string tlData, Dictionary<Guid, Guid> guidMapping)
	{
		if (!TLDataLightVerificationAndCanonicalization(ref tlData))
		{
			return tlData;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(tlData)))
		{
			xmlDocument.Load(reader);
		}
		bool fDestinationIsServer = true;
		ReGuidizeTLNode("t", xmlDocument, guidMapping, fDestinationIsServer);
		ReGuidizeTLNode("ft", xmlDocument, guidMapping, fDestinationIsServer);
		ReGuidizeTLNode("m", xmlDocument, guidMapping, fDestinationIsServer);
		return xmlDocument.InnerXml;
	}
}
