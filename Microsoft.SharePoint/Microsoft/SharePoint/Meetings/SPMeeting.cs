using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02001D06 RID: 7430
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMeeting
	{
		// Token: 0x060125FB RID: 75259 RVA: 0x0070D186 File Offset: 0x0070B386
		private SPMeeting()
		{
		}

		// Token: 0x060125FC RID: 75260 RVA: 0x0070D196 File Offset: 0x0070B396
		internal SPMeeting(SPWeb web)
		{
			this.m_Web = web;
		}

		// Token: 0x060125FD RID: 75261 RVA: 0x0070D1AD File Offset: 0x0070B3AD
		public static SPMeeting GetMeetingInformation(SPWeb web)
		{
			return web.MeetingInformation;
		}

		// Token: 0x060125FE RID: 75262 RVA: 0x0070D1B5 File Offset: 0x0070B3B5
		public static bool IsMeetingWorkspaceWeb(SPWeb web)
		{
			return web != null && web.WebTemplateId == 2;
		}

		// Token: 0x060125FF RID: 75263 RVA: 0x0070D1C8 File Offset: 0x0070B3C8
		public static string GetItemMeetingInstanceId(SPListItem item)
		{
			string text = null;
			if (SPMeeting.IsMeetingWorkspaceWeb(item.Web))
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
						string text3;
						string text4;
						Utility.SplitUrl(text2, out text3, out text4);
						if (text3 != null)
						{
							int num = text3.IndexOf('/');
							if (num == -1 && text3.Length == 8)
							{
								text = text3;
							}
							else if (num == 8)
							{
								text = text3.Substring(0, 8);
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

		// Token: 0x1700593E RID: 22846
		// (get) Token: 0x06012600 RID: 75264 RVA: 0x0070D298 File Offset: 0x0070B498
		public short MeetingCount
		{
			get
			{
				return this.m_Web.MeetingCount;
			}
		}

		// Token: 0x06012601 RID: 75265 RVA: 0x0070D2A8 File Offset: 0x0070B4A8
		internal void InitInstanceInfo()
		{
			if (this.m_fInitInstanceInfo)
			{
				return;
			}
			if (!SPMeeting.IsMeetingWorkspaceWeb(this.m_Web))
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			int num = -3;
			NameValueCollection queryString = httpContext.Request.QueryString;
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
						if (this.m_Web.MeetingCount == -1)
						{
							num = int.Parse(values[1]);
						}
						else
						{
							num = int.Parse(values[0]);
						}
					}
				}
			}
			string text = null;
			HttpCookieCollection cookies = httpContext.Request.Cookies;
			if (cookies != null)
			{
				HttpCookie httpCookie = cookies["MtgInstance"];
				if (httpCookie != null)
				{
					text = HttpUtility.UrlDecode(httpCookie.Value);
					if (text != null)
					{
						this.m_Web.Request.SetVar(this.m_Web.Url, "MtgInstance", text);
					}
				}
			}
			if (num != -3 || text != null)
			{
				this.m_Web.Request.SetMtgInstanceID(this.m_Web.Url, num);
			}
			this.m_fInitInstanceInfo = true;
		}

		// Token: 0x1700593F RID: 22847
		// (get) Token: 0x06012602 RID: 75266 RVA: 0x0070D3D4 File Offset: 0x0070B5D4
		// (set) Token: 0x06012603 RID: 75267 RVA: 0x0070D428 File Offset: 0x0070B628
		public int InstanceId
		{
			get
			{
				if (!SPMeeting.IsMeetingWorkspaceWeb(this.m_Web))
				{
					return -3;
				}
				if (this.m_nMtgInstanceID == -3)
				{
					this.InitInstanceInfo();
					this.m_Web.Request.GetMtgInstanceID(this.m_Web.Url, out this.m_nMtgInstanceID);
				}
				return this.m_nMtgInstanceID;
			}
			set
			{
				this.m_Web.Request.SetMtgInstanceID(this.m_Web.Url, value);
				this.m_nMtgInstanceID = -3;
			}
		}

		// Token: 0x06012604 RID: 75268 RVA: 0x0070D450 File Offset: 0x0070B650
		internal string MakeInstanceFolder(string strFolder)
		{
			if (strFolder == null)
			{
				return null;
			}
			if (this.InstanceId != -3)
			{
				return strFolder + "/" + this.InstanceId.ToString();
			}
			return strFolder;
		}

		// Token: 0x06012605 RID: 75269 RVA: 0x0070D487 File Offset: 0x0070B687
		internal void SetMultipleMeetingDoclibRootFolders(object[,] arrMultipleMeetingDoclibRootFolders, string strPageOwningListId)
		{
			if (arrMultipleMeetingDoclibRootFolders == null || arrMultipleMeetingDoclibRootFolders.Length == 0)
			{
				return;
			}
			this.m_arrMultipleMeetingDoclibRootFolders = arrMultipleMeetingDoclibRootFolders;
			this.m_strPageOwningListId = strPageOwningListId;
		}

		// Token: 0x06012606 RID: 75270 RVA: 0x0070D4A4 File Offset: 0x0070B6A4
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
			if (this.m_arrMultipleMeetingDoclibRootFolders == null)
			{
				return null;
			}
			if (strListId == null)
			{
				strListId = this.m_strPageOwningListId;
			}
			if (strListId != null)
			{
				string text = null;
				int length = this.m_arrMultipleMeetingDoclibRootFolders.GetLength(1);
				for (int i = 0; i < length; i++)
				{
					if (SPUtility.StsCompareStrings((string)this.m_arrMultipleMeetingDoclibRootFolders[0, i], strListId))
					{
						text = (string)this.m_arrMultipleMeetingDoclibRootFolders[1, i];
						break;
					}
				}
				if (text != null && text != string.Empty)
				{
					return this.MakeInstanceFolder(text);
				}
			}
			return null;
		}

		// Token: 0x06012607 RID: 75271 RVA: 0x0070D550 File Offset: 0x0070B750
		public int Add(string icalText, string organizer, out short nMeetingCount, out int attendeeUpdateStatus, out string attendeeUpdateMessage, out string[] AttendeeEmailsUnresolved)
		{
			int num = -1;
			object obj;
			this.m_Web.Request.AddMeetingFromICal(this.m_Web.Url, icalText, organizer, out num, out nMeetingCount, out attendeeUpdateStatus, out attendeeUpdateMessage, out obj);
			AttendeeEmailsUnresolved = (string[])obj;
			return num;
		}

		// Token: 0x06012608 RID: 75272 RVA: 0x0070D590 File Offset: 0x0070B790
		public int Add(string organizer, string uid, uint sequence, string dateStamp, string title, string location, string dateStart, string dateEnd, bool nonGregorian, out short nMeetingCount)
		{
			int num = -1;
			this.m_Web.Request.AddMeeting(this.m_Web.Url, organizer, uid, sequence, dateStamp, title, location, dateStart, dateEnd, nonGregorian, out num, out nMeetingCount);
			return num;
		}

		// Token: 0x06012609 RID: 75273 RVA: 0x0070D5D0 File Offset: 0x0070B7D0
		public void Update(string icalText, bool ignoreAttendees, out int attendeeUpdateStatus, out string attendeeUpdateMessage, out string[] AttendeeEmailsUnresolved)
		{
			object obj;
			this.m_Web.Request.UpdateMeetingFromICal(this.m_Web.Url, icalText, ignoreAttendees, out attendeeUpdateStatus, out attendeeUpdateMessage, out obj);
			AttendeeEmailsUnresolved = (string[])obj;
		}

		// Token: 0x0601260A RID: 75274 RVA: 0x0070D608 File Offset: 0x0070B808
		public void Update(string uid, uint sequence, string dateStamp, string title, string location, string dateStart, string dateEnd, bool nonGregorian)
		{
			this.m_Web.Request.UpdateMeeting(this.m_Web.Url, uid, sequence, dateStamp, title, location, dateStart, dateEnd, nonGregorian);
		}

		// Token: 0x0601260B RID: 75275 RVA: 0x0070D63D File Offset: 0x0070B83D
		public void Cancel(string uid, uint recurrenceID, uint sequence, string dateStamp, bool cancelMeeting)
		{
			this.m_Web.Request.CancelMeeting(this.m_Web.Url, uid, (int)recurrenceID, sequence, dateStamp, cancelMeeting);
		}

		// Token: 0x0601260C RID: 75276 RVA: 0x0070D661 File Offset: 0x0070B861
		public void Restore(string uid)
		{
			this.m_Web.Request.RelinkMeeting(this.m_Web.Url, uid);
		}

		// Token: 0x0601260D RID: 75277 RVA: 0x0070D67F File Offset: 0x0070B87F
		public void SetAttendeeResponse(string attendeeId, string uid, uint recurrenceId, uint sequence, string dateStamp, uint response)
		{
			this.m_Web.Request.SetAttendeeResponse(this.m_Web.Url, attendeeId, uid, (int)recurrenceId, sequence, dateStamp, response);
		}

		// Token: 0x0601260E RID: 75278 RVA: 0x0070D6A5 File Offset: 0x0070B8A5
		public SPWebCollection GetWorkspacesToLinkTo(bool bToLinkRecurringMeeting)
		{
			return this.m_Web.GetSubwebsFiltered(SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManagePermissions | SPBasePermissions.BrowseDirectories | SPBasePermissions.ManageWeb, SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ManageSubwebs, 2, -1, bToLinkRecurringMeeting ? SPMeeting.MeetingCountFilter.ToLinkRecurringMeeting : SPMeeting.MeetingCountFilter.ToLinkSingleMeeting);
		}

		// Token: 0x0601260F RID: 75279 RVA: 0x0070D6C8 File Offset: 0x0070B8C8
		public string LinkWithEvent(SPWeb eventWeb, string strEventListId, int eventItemId, string strEventWorkspaceLinkField, string strEventWorkspaceLinkURLField)
		{
			string text = this.m_Web.Url;
			if (strEventListId != null)
			{
				int num = SPMeeting.GetMeetingInformation(eventWeb).AddFromEvent(text, strEventListId, eventItemId);
				if (num > 0)
				{
					text = text + "?InstanceID=" + num.ToString();
				}
				if (strEventWorkspaceLinkField != null && strEventWorkspaceLinkURLField != null)
				{
					string title = this.m_Web.Title;
					this.UpdateEventCPL(eventWeb, text, title, strEventListId, eventItemId, strEventWorkspaceLinkField, strEventWorkspaceLinkURLField);
				}
			}
			return text;
		}

		// Token: 0x06012610 RID: 75280 RVA: 0x0070D730 File Offset: 0x0070B930
		private int AddFromEvent(string mwsUrl, string listId, int itemId)
		{
			return this.m_Web.Request.AddMeetingFromEvent(this.m_Web.Url, mwsUrl, listId, itemId);
		}

		// Token: 0x06012611 RID: 75281 RVA: 0x0070D760 File Offset: 0x0070B960
		private void UpdateEventCPL(SPWeb web, string mwsUrl, string urlDescription, string listId, int itemId, string fieldSource, string cpLinkSource)
		{
			Guid guid = new Guid(listId);
			SPList splist = web.Lists[guid];
			SPListItemCollection items = splist.GetItems(new SPQuery
			{
				IncludeMandatoryColumns = true,
				ViewXml = "<View ModerationType=\"Moderator\"><Query><Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\"> |0</Value></Eq></Where></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"GUID\" /><FieldRef Name=\"WorkspaceLink\" /><FieldRef Name=\"Workspace\" /></ViewFields></View>".Replace("|0", itemId.ToString())
			});
			SPListItem splistItem = items[0];
			string text = mwsUrl.Replace(",", ",,") + ", " + urlDescription;
			splistItem.SetValue(fieldSource, true, false);
			splistItem.SetValue(cpLinkSource, text, false);
			splistItem.Update();
		}

		// Token: 0x06012612 RID: 75282 RVA: 0x0070D800 File Offset: 0x0070BA00
		public void AddPage(string title, int instanceId, out string newPageUrl)
		{
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(this.m_Web);
			string text = homepageLib.RootFolder.Url;
			if (instanceId > 0)
			{
				this.InstanceId = instanceId;
				text = this.MakeInstanceFolder(text);
			}
			this.m_Web.Request.AddWebPartPageToLibrary(this.m_Web.Url, title, homepageLib.ID.ToString("B"), instanceId <= 0);
			string text2 = title + ".aspx";
			newPageUrl = MtgUtility.GetServerRelativeUrl(this.m_Web) + text + "/" + text2;
			try
			{
				SPListCollection lists = this.m_Web.Lists;
				foreach (object obj in lists)
				{
					SPList splist = (SPList)obj;
					if (splist.BaseTemplate == SPListTemplateType.Meetings)
					{
						Uri fullUrlFromUrl = this.m_Web.GetFullUrlFromUrl(text + "/" + text2);
						using (SPLimitedWebPartManager limitedWebPartManagerInternal = this.m_Web.GetLimitedWebPartManagerInternal(fullUrlFromUrl, PageView.Shared, false, true))
						{
							SPWebPartManager webPartManager = limitedWebPartManagerInternal.WebPartManager;
							SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(new ListViewWebPart
							{
								ChromeType = PartChromeType.None,
								ListName = splist.InternalName,
								Title = splist.Title
							}, "MeetingSummary", 0);
							webPartManager.AddWebPartInternal(spsupersetWebPart, 0, null, false);
							spsupersetWebPart = new SPSupersetWebPart(new ListViewWebPart
							{
								ChromeType = PartChromeType.None,
								ListName = splist.InternalName,
								Title = splist.Title
							}, "MeetingNavigator", 0);
							webPartManager.AddWebPartInternal(spsupersetWebPart, 2, null, false);
							break;
						}
					}
				}
			}
			catch
			{
				SPFolder folder = this.m_Web.GetFolder(text);
				folder.Files.Delete(text2);
				newPageUrl = null;
				throw;
			}
		}

		// Token: 0x0400C1BB RID: 49595
		public const short MeetingCountRecurring = -1;

		// Token: 0x0400C1BC RID: 49596
		internal const short MeetingCountInvalid = -2;

		// Token: 0x0400C1BD RID: 49597
		private const string m_strItemQuery = "<View ModerationType=\"Moderator\"><Query><Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\"> |0</Value></Eq></Where></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"GUID\" /><FieldRef Name=\"WorkspaceLink\" /><FieldRef Name=\"Workspace\" /></ViewFields></View>";

		// Token: 0x0400C1BE RID: 49598
		private SPWeb m_Web;

		// Token: 0x0400C1BF RID: 49599
		private bool m_fInitInstanceInfo;

		// Token: 0x0400C1C0 RID: 49600
		private int m_nMtgInstanceID = -3;

		// Token: 0x0400C1C1 RID: 49601
		private object[,] m_arrMultipleMeetingDoclibRootFolders;

		// Token: 0x0400C1C2 RID: 49602
		private string m_strPageOwningListId;

		// Token: 0x02001D07 RID: 7431
		public enum SpecialInstance
		{
			// Token: 0x0400C1C4 RID: 49604
			UnSpecified = -3,
			// Token: 0x0400C1C5 RID: 49605
			AllWithSeries,
			// Token: 0x0400C1C6 RID: 49606
			AllButSeries,
			// Token: 0x0400C1C7 RID: 49607
			Series
		}

		// Token: 0x02001D08 RID: 7432
		internal enum MeetingCountFilter
		{
			// Token: 0x0400C1C9 RID: 49609
			None = -1,
			// Token: 0x0400C1CA RID: 49610
			ToLinkSingleMeeting,
			// Token: 0x0400C1CB RID: 49611
			ToLinkRecurringMeeting
		}
	}
}
