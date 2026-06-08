using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMeeting
{
	public enum SpecialInstance
	{
		UnSpecified = -3,
		AllWithSeries,
		AllButSeries,
		Series
	}

	internal enum MeetingCountFilter
	{
		None = -1,
		ToLinkSingleMeeting,
		ToLinkRecurringMeeting
	}

	public const short MeetingCountRecurring = -1;

	internal const short MeetingCountInvalid = -2;

	private const string m_strItemQuery = "<View ModerationType=\"Moderator\"><Query><Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\"> |0</Value></Eq></Where></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"GUID\" /><FieldRef Name=\"WorkspaceLink\" /><FieldRef Name=\"Workspace\" /></ViewFields></View>";

	private SPWeb m_Web;

	private bool m_fInitInstanceInfo;

	private int m_nMtgInstanceID = -3;

	private object[,] m_arrMultipleMeetingDoclibRootFolders;

	private string m_strPageOwningListId;

	public short MeetingCount => m_Web.MeetingCount;

	public int InstanceId
	{
		get
		{
			if (!IsMeetingWorkspaceWeb(m_Web))
			{
				return -3;
			}
			if (m_nMtgInstanceID == -3)
			{
				InitInstanceInfo();
				m_Web.Request.GetMtgInstanceID(m_Web.Url, out m_nMtgInstanceID);
			}
			return m_nMtgInstanceID;
		}
		set
		{
			m_Web.Request.SetMtgInstanceID(m_Web.Url, value);
			m_nMtgInstanceID = -3;
		}
	}

	private SPMeeting()
	{
	}

	internal SPMeeting(SPWeb web)
	{
		m_Web = web;
	}

	public static SPMeeting GetMeetingInformation(SPWeb web)
	{
		return web.MeetingInformation;
	}

	public static bool IsMeetingWorkspaceWeb(SPWeb web)
	{
		if (web != null)
		{
			return web.WebTemplateId == 2;
		}
		return false;
	}

	public static string GetItemMeetingInstanceId(SPListItem item)
	{
		string text = null;
		if (IsMeetingWorkspaceWeb(item.Web))
		{
			try
			{
				SPList parentList = item.ParentList;
				if (parentList.BaseType != SPBaseType.DocumentLibrary)
				{
					text = item[SPBuiltInFieldId.InstanceID].ToString();
				}
				else
				{
					string text2 = (string)item[SPBuiltInFieldId.FileRef];
					text2 = text2.Remove(0, parentList.RootFolderUrl.Length);
					Utility.SplitUrl(text2, out var dirName, out var _);
					if (dirName != null)
					{
						int num = dirName.IndexOf('/');
						if (num == -1 && dirName.Length == 8)
						{
							text = dirName;
						}
						else if (num == 8)
						{
							text = dirName.Substring(0, 8);
						}
					}
				}
			}
			catch (InvalidCastException)
			{
				text = null;
			}
			catch (ArgumentException)
			{
				text = null;
			}
			if (text == null)
			{
				text = string.Empty;
			}
		}
		return text;
	}

	internal void InitInstanceInfo()
	{
		if (m_fInitInstanceInfo || !IsMeetingWorkspaceWeb(m_Web))
		{
			return;
		}
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		int num = -3;
		NameValueCollection queryString = current.Request.QueryString;
		if (queryString != null)
		{
			string[] values = queryString.GetValues("InstanceID");
			if (values != null)
			{
				if (values.Length == 1 && values[0] != string.Empty && !SPUtility.StsCompareStrings(values[0], "ALL"))
				{
					num = int.Parse(values[0]);
				}
				else if (values.Length > 1)
				{
					num = ((m_Web.MeetingCount != -1) ? int.Parse(values[0]) : int.Parse(values[1]));
				}
			}
		}
		string text = null;
		HttpCookieCollection cookies = current.Request.Cookies;
		if (cookies != null)
		{
			HttpCookie httpCookie = cookies["MtgInstance"];
			if (httpCookie != null)
			{
				text = HttpUtility.UrlDecode(httpCookie.Value);
				if (text != null)
				{
					m_Web.Request.SetVar(m_Web.Url, "MtgInstance", text);
				}
			}
		}
		if (num != -3 || text != null)
		{
			m_Web.Request.SetMtgInstanceID(m_Web.Url, num);
		}
		m_fInitInstanceInfo = true;
	}

	internal string MakeInstanceFolder(string strFolder)
	{
		if (strFolder == null)
		{
			return null;
		}
		if (InstanceId != -3)
		{
			return strFolder + "/" + InstanceId;
		}
		return strFolder;
	}

	internal void SetMultipleMeetingDoclibRootFolders(object[,] arrMultipleMeetingDoclibRootFolders, string strPageOwningListId)
	{
		if (arrMultipleMeetingDoclibRootFolders != null && arrMultipleMeetingDoclibRootFolders.Length != 0)
		{
			m_arrMultipleMeetingDoclibRootFolders = arrMultipleMeetingDoclibRootFolders;
			m_strPageOwningListId = strPageOwningListId;
		}
	}

	internal string GetListViewRootFolder(string strListId, string strRootFolderParameter, string strViewInstanceID)
	{
		if (strRootFolderParameter != null && strRootFolderParameter != string.Empty)
		{
			return strRootFolderParameter;
		}
		if (SPUtility.StsCompareStrings(strViewInstanceID, "ALL"))
		{
			return null;
		}
		if (m_arrMultipleMeetingDoclibRootFolders == null)
		{
			return null;
		}
		if (strListId == null)
		{
			strListId = m_strPageOwningListId;
		}
		if (strListId != null)
		{
			string text = null;
			int length = m_arrMultipleMeetingDoclibRootFolders.GetLength(1);
			for (int i = 0; i < length; i++)
			{
				if (SPUtility.StsCompareStrings((string)m_arrMultipleMeetingDoclibRootFolders[0, i], strListId))
				{
					text = (string)m_arrMultipleMeetingDoclibRootFolders[1, i];
					break;
				}
			}
			if (text != null && text != string.Empty)
			{
				return MakeInstanceFolder(text);
			}
		}
		return null;
	}

	public int Add(string icalText, string organizer, out short nMeetingCount, out int attendeeUpdateStatus, out string attendeeUpdateMessage, out string[] AttendeeEmailsUnresolved)
	{
		int plInstanceID = -1;
		m_Web.Request.AddMeetingFromICal(m_Web.Url, icalText, organizer, out plInstanceID, out nMeetingCount, out attendeeUpdateStatus, out attendeeUpdateMessage, out var pvarAttendeeEmailsUnresolved);
		AttendeeEmailsUnresolved = (string[])pvarAttendeeEmailsUnresolved;
		return plInstanceID;
	}

	public int Add(string organizer, string uid, uint sequence, string dateStamp, string title, string location, string dateStart, string dateEnd, bool nonGregorian, out short nMeetingCount)
	{
		int plInstanceID = -1;
		m_Web.Request.AddMeeting(m_Web.Url, organizer, uid, sequence, dateStamp, title, location, dateStart, dateEnd, nonGregorian, out plInstanceID, out nMeetingCount);
		return plInstanceID;
	}

	public void Update(string icalText, bool ignoreAttendees, out int attendeeUpdateStatus, out string attendeeUpdateMessage, out string[] AttendeeEmailsUnresolved)
	{
		m_Web.Request.UpdateMeetingFromICal(m_Web.Url, icalText, ignoreAttendees, out attendeeUpdateStatus, out attendeeUpdateMessage, out var pvarAttendeeEmailsUnresolved);
		AttendeeEmailsUnresolved = (string[])pvarAttendeeEmailsUnresolved;
	}

	public void Update(string uid, uint sequence, string dateStamp, string title, string location, string dateStart, string dateEnd, bool nonGregorian)
	{
		m_Web.Request.UpdateMeeting(m_Web.Url, uid, sequence, dateStamp, title, location, dateStart, dateEnd, nonGregorian);
	}

	public void Cancel(string uid, uint recurrenceID, uint sequence, string dateStamp, bool cancelMeeting)
	{
		m_Web.Request.CancelMeeting(m_Web.Url, uid, (int)recurrenceID, sequence, dateStamp, cancelMeeting);
	}

	public void Restore(string uid)
	{
		m_Web.Request.RelinkMeeting(m_Web.Url, uid);
	}

	public void SetAttendeeResponse(string attendeeId, string uid, uint recurrenceId, uint sequence, string dateStamp, uint response)
	{
		m_Web.Request.SetAttendeeResponse(m_Web.Url, attendeeId, uid, (int)recurrenceId, sequence, dateStamp, response);
	}

	public SPWebCollection GetWorkspacesToLinkTo(bool bToLinkRecurringMeeting)
	{
		return m_Web.GetSubwebsFiltered(SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManagePermissions | SPBasePermissions.BrowseDirectories | SPBasePermissions.ManageWeb, SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ManageSubwebs, 2, -1, bToLinkRecurringMeeting ? MeetingCountFilter.ToLinkRecurringMeeting : MeetingCountFilter.ToLinkSingleMeeting);
	}

	public string LinkWithEvent(SPWeb eventWeb, string strEventListId, int eventItemId, string strEventWorkspaceLinkField, string strEventWorkspaceLinkURLField)
	{
		string text = m_Web.Url;
		if (strEventListId != null)
		{
			int num = GetMeetingInformation(eventWeb).AddFromEvent(text, strEventListId, eventItemId);
			if (num > 0)
			{
				text = text + "?InstanceID=" + num;
			}
			if (strEventWorkspaceLinkField != null && strEventWorkspaceLinkURLField != null)
			{
				string title = m_Web.Title;
				UpdateEventCPL(eventWeb, text, title, strEventListId, eventItemId, strEventWorkspaceLinkField, strEventWorkspaceLinkURLField);
			}
		}
		return text;
	}

	private int AddFromEvent(string mwsUrl, string listId, int itemId)
	{
		int num = -1;
		return m_Web.Request.AddMeetingFromEvent(m_Web.Url, mwsUrl, listId, itemId);
	}

	private void UpdateEventCPL(SPWeb web, string mwsUrl, string urlDescription, string listId, int itemId, string fieldSource, string cpLinkSource)
	{
		Guid uniqueID = new Guid(listId);
		SPList sPList = web.Lists[uniqueID];
		SPQuery sPQuery = new SPQuery();
		sPQuery.IncludeMandatoryColumns = true;
		sPQuery.ViewXml = "<View ModerationType=\"Moderator\"><Query><Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\"> |0</Value></Eq></Where></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"GUID\" /><FieldRef Name=\"WorkspaceLink\" /><FieldRef Name=\"Workspace\" /></ViewFields></View>".Replace("|0", itemId.ToString());
		SPListItemCollection items = sPList.GetItems(sPQuery);
		SPListItem sPListItem = items[0];
		string value = mwsUrl.Replace(",", ",,") + ", " + urlDescription;
		sPListItem.SetValue(fieldSource, true, protectFields: false);
		sPListItem.SetValue(cpLinkSource, value, protectFields: false);
		sPListItem.Update();
	}

	public void AddPage(string title, int instanceId, out string newPageUrl)
	{
		SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(m_Web);
		string text = homepageLib.RootFolder.Url;
		if (instanceId > 0)
		{
			InstanceId = instanceId;
			text = MakeInstanceFolder(text);
		}
		m_Web.Request.AddWebPartPageToLibrary(m_Web.Url, title, homepageLib.ID.ToString("B"), instanceId <= 0);
		string text2 = title + ".aspx";
		newPageUrl = MtgUtility.GetServerRelativeUrl(m_Web) + text + "/" + text2;
		try
		{
			SPListCollection lists = m_Web.Lists;
			foreach (SPList item in lists)
			{
				if (item.BaseTemplate == SPListTemplateType.Meetings)
				{
					Uri fullUrlFromUrl = m_Web.GetFullUrlFromUrl(text + "/" + text2);
					using SPLimitedWebPartManager sPLimitedWebPartManager = m_Web.GetLimitedWebPartManagerInternal(fullUrlFromUrl, PageView.Shared, forRender: false, includeHidden: true);
					SPWebPartManager webPartManager = sPLimitedWebPartManager.WebPartManager;
					ListViewWebPart listViewWebPart = new ListViewWebPart();
					listViewWebPart.ChromeType = PartChromeType.None;
					listViewWebPart.ListName = item.InternalName;
					listViewWebPart.Title = item.Title;
					SPSupersetWebPart superset = new SPSupersetWebPart(listViewWebPart, "MeetingSummary", 0);
					webPartManager.AddWebPartInternal(superset, 0, null, throwIfLocked: false);
					ListViewWebPart listViewWebPart2 = new ListViewWebPart();
					listViewWebPart2.ChromeType = PartChromeType.None;
					listViewWebPart2.ListName = item.InternalName;
					listViewWebPart2.Title = item.Title;
					superset = new SPSupersetWebPart(listViewWebPart2, "MeetingNavigator", 0);
					webPartManager.AddWebPartInternal(superset, 2, null, throwIfLocked: false);
					break;
				}
			}
		}
		catch
		{
			SPFolder folder = m_Web.GetFolder(text);
			folder.Files.Delete(text2);
			newPageUrl = null;
			throw;
		}
	}
}
