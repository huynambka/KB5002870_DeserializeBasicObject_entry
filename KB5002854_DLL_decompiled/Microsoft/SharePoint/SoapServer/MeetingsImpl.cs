using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class MeetingsImpl : SPBaseImpl, IMeetings
{
	private enum MeetingInformationOptions : uint
	{
		canCreateMeetings = 1u,
		templateLanguages = 2u,
		templateList = 4u,
		workspaceStatus = 8u
	}

	private const int MEET_TEMPLATE_ID = 2;

	private const int TP_E_MTGINSTANCE_INVALID = -2130575298;

	private const int TP_E_MTGRECURRING_LINKONLYIFEMPTY = -2130575236;

	private const int TP_E_MTGNOUPDATEIFPAST = -2130575235;

	private const int TP_E_MTGATTENDEES_ALLUSERSNOTRESOLVED = -2130575232;

	private const int TP_E_MTGATTENDEES_ADDATTENDEESOVERQUOTA = -2130575231;

	private const int TP_E_MTGATTENDEES_ADDORGANIZERFAILED = -2130575230;

	private const int TP_E_MTGEXCESSATTENDEES = -2130575229;

	private const int MWS_E_CREATEMWS_BADURL = 1;

	private const int MWS_E_URL_NOTEXIST = 2;

	private const int MWS_E_ADDRECURTOMWS = 3;

	private const int MWS_E_DELETE_NOTNMWS = 4;

	private const int MWS_E_INVALID_ICAL = 5;

	private const int MWS_E_NOT_MWS = 6;

	private const int MWS_E_ADDMEETING = 7;

	private const int MWS_E_UPDATEMEETINGPAST = 8;

	private const int MWS_E_UPDATEMEETINGINVALID = 9;

	private const int MWS_E_ADDORGANIZERFAILED = 10;

	private const int MWS_E_ADDATTENDEESOVERQUOTA = 11;

	private const int MWS_E_ALLUSERSNOTRESOLVED = 12;

	private const int MWS_E_MTGEXCESSATTENDEES = 13;

	internal const short MeetingCountInvalid = -2;

	internal const int MAX_ICAL_LENGTH = 131072;

	public MeetingsImpl(WebService webService)
		: base(webService)
	{
	}

	private void SetTimeZone(SPWeb spWeb, TimeZoneInf tzi)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		SPTimeZoneInformation val = default(SPTimeZoneInformation);
		((SPTimeZoneInformation)(ref val))._002Ector(tzi.bias, new SPSystemTime(tzi.standardDate.year, tzi.standardDate.month, tzi.standardDate.dayOfWeek, tzi.standardDate.day, tzi.standardDate.hour, tzi.standardDate.minute, tzi.standardDate.second, tzi.standardDate.milliseconds), tzi.standardBias, new SPSystemTime(tzi.daylightDate.year, tzi.daylightDate.month, tzi.daylightDate.dayOfWeek, tzi.daylightDate.day, tzi.daylightDate.hour, tzi.daylightDate.minute, tzi.daylightDate.second, tzi.daylightDate.milliseconds), tzi.daylightBias);
		SPContext.GetContext(base.Context).RegionalSettings.TimeZone.ID = SPContext.GetContext(base.Context).RegionalSettings.GetTimeZoneID(val);
		spWeb.Update();
	}

	private string DateToISO8601BasicDATE(DateTime dt)
	{
		string text = "yyyyMMdd'T'HHmmss'Z'";
		return dt.ToUniversalTime().ToString(text, DateTimeFormatInfo.InvariantInfo);
	}

	private SoapXmlElement AddMeetingCore(string organizerEmail, string icalText, string uid, uint sequence, string dateStamp, string title, string location, string dateStart, string dateEnd, bool nonGregorian)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Invalid comparison between Unknown and I4
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		bool flag = icalText != null;
		SPWeb web = base.Web;
		if (!SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			ULS.SendTraceTag(926247523u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: AddMeetingCore call failed. Subweb is not a MWS." });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSNotWorkspace", new object[0]), 6);
		}
		int num = -1;
		short num2 = -2;
		int nAttendeeStatusCode = 0;
		string errorMsg = "";
		string[] strAttendeeEmailsUnresolved = null;
		try
		{
			num = ((!flag) ? SPMeeting.GetMeetingInformation(base.Web).Add(organizerEmail, uid, sequence, dateStamp, title, location, dateStart, dateEnd, nonGregorian, ref num2) : SPMeeting.GetMeetingInformation(base.Web).Add(icalText, organizerEmail, ref num2, ref nAttendeeStatusCode, ref errorMsg, ref strAttendeeEmailsUnresolved));
		}
		catch (Exception e)
		{
			HandleException(e, "MWS: AddMeetingCore call failed");
		}
		if (num == -1)
		{
			ULS.SendTraceTag(926247524u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: AddMeetingCore call failed; Invalid Instance of MWS" });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSAddMeetingError", new object[0]), 7);
		}
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			if (flag)
			{
				((XmlWriter)(object)val2).WriteStartElement("AddMeetingFromICal");
			}
			else
			{
				((XmlWriter)(object)val2).WriteStartElement("AddMeeting");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.Web.Url);
			if (num > 0)
			{
				stringBuilder.Append("?InstanceID=");
				stringBuilder.Append(num.ToString());
				if (base.Web.IsADAccountCreationMode)
				{
					stringBuilder.Append("&AdMode=1");
				}
			}
			else if (base.Web.IsADAccountCreationMode)
			{
				stringBuilder.Append("?AdMode=1");
			}
			((XmlWriter)(object)val2).WriteAttributeString("Url", stringBuilder.ToString());
			SPWeb val3 = null;
			string text = "";
			try
			{
				val3 = base.Web.ParentWeb;
				text = val3.Title;
				if (text == "")
				{
					text = val3.Url;
				}
			}
			catch (Exception)
			{
			}
			if (text != "")
			{
				((XmlWriter)(object)val2).WriteAttributeString("HostTitle", text);
			}
			else
			{
				((XmlWriter)(object)val2).WriteAttributeString("HostTitle", base.Site.HostName);
			}
			((XmlWriter)(object)val2).WriteAttributeString("UniquePermissions", ((SPSecurableObject)base.Web).HasUniqueRoleAssignments ? "true" : "false");
			((XmlWriter)(object)val2).WriteAttributeString("MeetingCount", num2.ToString());
			((XmlWriter)(object)val2).WriteAttributeString("AnonymousAccess", ((int)base.Web.AnonymousState == 2) ? "true" : "false");
			bool flag2 = AllowAuthenticatedUsers();
			((XmlWriter)(object)val2).WriteAttributeString("AllowAuthenticatedUsers", flag2 ? "true" : "false");
			if (flag)
			{
				AddAttendeeResultDetails(nAttendeeStatusCode, errorMsg, strAttendeeEmailsUnresolved, (XmlTextWriter)(object)val2);
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return new SoapXmlElement(val);
	}

	private void GetListTemplateLanguages(XmlTextWriter w)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		w.WriteStartElement("ListTemplateLanguages");
		SPWeb web = base.Web;
		SPLanguageCollection installedLanguages = web.RegionalSettings.InstalledLanguages;
		foreach (SPLanguage item in (SPBaseCollection)installedLanguages)
		{
			SPLanguage val = item;
			w.WriteElementString("LCID", Convert.ToString(val.LCID));
		}
		w.WriteEndElement();
	}

	private void GenerateTemplateResults(string url, SPWebTemplate template, XmlTextWriter w)
	{
		w.WriteStartElement("Template");
		w.WriteAttributeString("Name", template.Name);
		w.WriteAttributeString("Title", template.Title);
		w.WriteAttributeString("Id", template.ID.ToString());
		w.WriteAttributeString("Description", template.Description);
		w.WriteAttributeString("ImageUrl", url + template.ImageUrl);
		w.WriteEndElement();
	}

	private void GetListTemplates(uint lcid, XmlTextWriter w)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		w.WriteStartElement("ListTemplates");
		string url = base.Web.Url;
		SPWebTemplateCollection availableWebTemplates = base.Web.GetAvailableWebTemplates(lcid);
		foreach (SPWebTemplate item in (SPBaseCollection)availableWebTemplates)
		{
			SPWebTemplate val = item;
			if (!val.IsHidden && 2 == val.ID)
			{
				GenerateTemplateResults(url, val, w);
			}
		}
		w.WriteEndElement();
	}

	private void AddAttendeeResultDetails(int nAttendeeStatusCode, string errorMsg, string[] strAttendeeEmailsUnresolved, XmlTextWriter w)
	{
		int num = 0;
		switch (nAttendeeStatusCode)
		{
		case -2130575232:
			num = 12;
			break;
		case -2130575231:
			num = 11;
			break;
		default:
			errorMsg = "";
			strAttendeeEmailsUnresolved = null;
			break;
		}
		w.WriteStartElement("AttendeeUpdateStatus");
		w.WriteAttributeString("Code", num.ToString());
		w.WriteAttributeString("Detail", errorMsg);
		if (num == 11)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(base.Web.Url);
				stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/");
				stringBuilder.Append("user.aspx");
				w.WriteAttributeString("ManageUserPage", stringBuilder.ToString());
			}
			catch
			{
				w.WriteAttributeString("ManageUserPage", "");
			}
		}
		else if (num == 12 && strAttendeeEmailsUnresolved != null && strAttendeeEmailsUnresolved.Length > 0)
		{
			try
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(base.Web.Url);
				stringBuilder2.Append("/" + SPUtility.ContextLayoutsFolder + "/");
				stringBuilder2.Append("aclinv.aspx?users=");
				int num2 = strAttendeeEmailsUnresolved.Length;
				for (int i = 0; i < num2 - 1; i++)
				{
					stringBuilder2.Append(strAttendeeEmailsUnresolved[i].ToString());
					stringBuilder2.Append(",");
				}
				stringBuilder2.Append(strAttendeeEmailsUnresolved[num2 - 1].ToString());
				try
				{
					SPRoleDefinition byType = base.Web.RoleDefinitions.GetByType((SPRoleType)3);
					stringBuilder2.Append("&rights=");
					stringBuilder2.Append(byType.Name);
				}
				catch
				{
				}
				w.WriteAttributeString("ManageUserPage", stringBuilder2.ToString());
			}
			catch
			{
				w.WriteAttributeString("ManageUserPage", "");
			}
		}
		else
		{
			w.WriteAttributeString("ManageUserPage", "");
		}
		w.WriteEndElement();
	}

	private void HandleException(Exception e, string traceText)
	{
		SPException ex = (SPException)(object)((e is SPException) ? e : null);
		if (ex != null)
		{
			COMException ex2 = ((Exception)(object)ex).InnerException as COMException;
			if (ex2.ErrorCode == -2130575298)
			{
				ULS.SendTraceTag(926247525u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { traceText + " meeting does not exist in MWS." });
				SoapServerException.ThrowSoapException(e.Message, 9);
				return;
			}
			if (ex2.ErrorCode == -2130575235)
			{
				ULS.SendTraceTag(926247526u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { traceText + " meeting is past." });
				SoapServerException.ThrowSoapException(e.Message, 8);
				return;
			}
			if (ex2.ErrorCode == -2130575236)
			{
				ULS.SendTraceTag(926247527u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { traceText + " linking recurring meeting to non-empty MWS." });
				SoapServerException.ThrowSoapException(e.Message, 3);
				return;
			}
			if (ex2.ErrorCode == -2130575230)
			{
				ULS.SendTraceTag(926247528u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { traceText + " adding organizer failed." });
				SoapServerException.ThrowSoapException(e.Message, 10);
				return;
			}
			if (ex2.ErrorCode == -2130575229)
			{
				ULS.SendTraceTag(926247529u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { traceText + " too many attendees in iCAL." });
				SoapServerException.ThrowSoapException(e.Message, 13);
				return;
			}
			ULS.SendTraceTag(926247530u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { traceText });
			throw e;
		}
		throw e;
	}

	private bool AllowAuthenticatedUsers()
	{
		bool result = false;
		try
		{
			string allAuthenticatedUsers = SPUtility.GetAllAuthenticatedUsers(base.Web);
			SPUser val = base.Web.Users[allAuthenticatedUsers];
			result = val != null;
		}
		catch (Exception)
		{
		}
		return result;
	}

	public SoapXmlElement CreateWorkspace(string title, string templateName, uint lcid, TimeZoneInf tzi)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		ULS.SendTraceTag(926247531u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin CreateWorkspace implementation method" });
		if (SPMeeting.IsMeetingWorkspaceWeb(base.Web))
		{
			ULS.SendTraceTag(926247532u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Failed CreateWorkspace posted to a MWS" });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSInvalidLocation", new object[0]), 1);
		}
		if (title == "")
		{
			title = SPResource.GetString("MWSUntitled", new object[0]);
		}
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("CreateWorkspace");
			SPWeb web = base.Web;
			SPWeb val3 = null;
			string strSubWebIn = title.Replace(";", "").Replace("'", "");
			string text = MakeSubwebUnique(web, ref strSubWebIn);
			string text2 = ((templateName == "" || templateName == null) ? "MPS" : templateName);
			uint num = ((lcid == 0) ? web.Language : lcid);
			val3 = web.Webs.Add(text, title, "", num, text2, true, false);
			if (base.Web.IsADAccountCreationMode)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(val3.Url);
				stringBuilder.Append("?AdMode=1");
				((XmlWriter)(object)val2).WriteAttributeString("Url", stringBuilder.ToString());
			}
			else
			{
				((XmlWriter)(object)val2).WriteAttributeString("Url", val3.Url);
			}
			SetTimeZone(val3, tzi);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULS.SendTraceTag(926247533u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End CreateWorkspace implementation method" });
		return new SoapXmlElement(val);
	}

	public void DeleteWorkspace()
	{
		ULS.SendTraceTag(926247534u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin DeleteWorkspace implementation method" });
		SPWeb web = base.Web;
		if (!SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			ULS.SendTraceTag(926247535u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: DeleteWorkspace call failed; Subweb being deleted is not a MWS" });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSCantDelete", new object[0]), 4);
		}
		web.Delete();
		ULS.SendTraceTag(926247536u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End DeleteWorkspace implementation method" });
	}

	public SoapXmlElement GetMeetingWorkspaces(bool recurring)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		ULS.SendTraceTag(926247537u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin GetMeetingWorkspaces implementation method" });
		SPWeb web = base.Web;
		SPUtility.EnsureAuthentication(web);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("MeetingWorkspaces");
			SPWebCollection workspacesToLinkTo = SPMeeting.GetMeetingInformation(web).GetWorkspacesToLinkTo(recurring);
			foreach (SPWeb item in (SPBaseCollection)workspacesToLinkTo)
			{
				SPWeb val3 = item;
				((XmlWriter)(object)val2).WriteStartElement("Workspace");
				((XmlWriter)(object)val2).WriteAttributeString("Url", val3.Url);
				((XmlWriter)(object)val2).WriteAttributeString("Title", val3.Title);
				((XmlWriter)(object)val2).WriteEndElement();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULS.SendTraceTag(926247538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End GetMeetingWorkspaces implementation method" });
		return new SoapXmlElement(val);
	}

	public void SetWorkspaceTitle(string title)
	{
		ULS.SendTraceTag(926247539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin SetWorkspaceTitle implementation method" });
		if (!SPMeeting.IsMeetingWorkspaceWeb(base.Web))
		{
			ULS.SendTraceTag(926247540u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: SetWorkspaceTitle call failed. Subweb is not a MWS." });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSNotWorkspace", new object[0]), 6);
		}
		SPWeb web = base.Web;
		web.Title = title;
		web.Update();
		ULS.SendTraceTag(926247541u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End SetWorkspaceTitle implementation method" });
	}

	public SoapXmlElement AddMeetingFromICal(string organizerEmail, string iCal)
	{
		ULS.SendTraceTag(926247542u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin AddMeetingFromICal implementation method" });
		if (iCal.Length > 131072)
		{
			throw new ArgumentException();
		}
		SoapXmlElement result = AddMeetingCore(organizerEmail, iCal, null, 0u, null, null, null, null, null, nonGregorian: false);
		ULS.SendTraceTag(926247543u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End AddMeetingFromICal implementation method" });
		return result;
	}

	public SoapXmlElement AddMeeting(string organizerEmail, string uid, uint sequence, DateTime dateStamp, string title, string location, DateTime dateStart, DateTime dateEnd, bool nonGregorian)
	{
		ULS.SendTraceTag(926247544u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin AddMeeting implementation method" });
		SoapXmlElement result = AddMeetingCore(organizerEmail, null, uid, sequence, DateToISO8601BasicDATE(dateStamp), title, location, DateToISO8601BasicDATE(dateStart), DateToISO8601BasicDATE(dateEnd), nonGregorian);
		ULS.SendTraceTag(926247545u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End AddMeeting implementation method" });
		return result;
	}

	public SoapXmlElement UpdateMeetingFromICal(string icalText, bool ignoreAttendees)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		ULS.SendTraceTag(926247546u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin UpdateMeetingFromICal implementation method" });
		if (icalText.Length > 131072)
		{
			throw new ArgumentException();
		}
		if (icalText == "")
		{
			ULS.SendTraceTag(926247728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: UpdateMeetingFromICal call failed; ICAL string is empty" });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSInvalidICal", new object[0]), 5);
		}
		if (!SPMeeting.IsMeetingWorkspaceWeb(base.Web))
		{
			ULS.SendTraceTag(926247729u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: UpdateMeetingFromICal call failed; Subweb is not a MWS." });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSNotWorkspace", new object[0]), 6);
		}
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("UpdateMeetingFromICal");
			int nAttendeeStatusCode = 0;
			string errorMsg = "";
			string[] strAttendeeEmailsUnresolved = null;
			try
			{
				SPMeeting.GetMeetingInformation(base.Web).Update(icalText, ignoreAttendees, ref nAttendeeStatusCode, ref errorMsg, ref strAttendeeEmailsUnresolved);
			}
			catch (Exception e)
			{
				HandleException(e, "MWS: UpdateMeeting call failed:");
			}
			AddAttendeeResultDetails(nAttendeeStatusCode, errorMsg, strAttendeeEmailsUnresolved, (XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULS.SendTraceTag(926247730u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End UpdateMeetingFromICal implementation method" });
		return new SoapXmlElement(val);
	}

	public void UpdateMeeting(string uid, uint sequence, DateTime dateStamp, string title, string location, DateTime dateStart, DateTime dateEnd, bool nonGregorian)
	{
		ULS.SendTraceTag(926247731u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin UpdateMeeting implementation method" });
		if (!SPMeeting.IsMeetingWorkspaceWeb(base.Web))
		{
			ULS.SendTraceTag(926247732u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: UpdateMeeting call failed; Subweb is not a MWS." });
			SoapServerException.ThrowSoapException(SPResource.GetString("MWSNotWorkspace", new object[0]), 6);
		}
		try
		{
			SPMeeting.GetMeetingInformation(base.Web).Update(uid, sequence, DateToISO8601BasicDATE(dateStamp), title, location, DateToISO8601BasicDATE(dateStart), DateToISO8601BasicDATE(dateEnd), nonGregorian);
		}
		catch (Exception e)
		{
			HandleException(e, "MWS: UpdateMeeting call failed:");
		}
		ULS.SendTraceTag(926247733u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End UpdateMeeting implementation method" });
	}

	public void RemoveMeeting(uint recurrenceId, string uid, uint sequence, DateTime dateStamp, bool cancelMeeting)
	{
		ULS.SendTraceTag(926247734u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin RemoveMeeting implementation method" });
		try
		{
			SPMeeting.GetMeetingInformation(base.Web).Cancel(uid, recurrenceId, sequence, DateToISO8601BasicDATE(dateStamp), cancelMeeting);
		}
		catch (Exception e)
		{
			HandleException(e, "MWS: RemoveMeeting call failed:");
		}
		ULS.SendTraceTag(926247735u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End RemoveMeeting implementation method" });
	}

	public void SetAttendeeResponse(string attendeeEmail, uint recurrenceId, string uid, uint sequence, DateTime utcDateTimeOrganizerCriticalChange, DateTime utcDateTimeAttendeeCriticalChange, AttendeeResponse response)
	{
		ULS.SendTraceTag(926247736u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin SetAttendeeResponse implementation method" });
		SPMeeting.GetMeetingInformation(base.Web).SetAttendeeResponse(attendeeEmail, uid, recurrenceId, sequence, DateToISO8601BasicDATE(utcDateTimeAttendeeCriticalChange), (uint)response);
		ULS.SendTraceTag(926247737u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End SetAttendeeResponse implementation method" });
	}

	public SoapXmlElement GetMeetingsInformation(uint requestFlags, uint lcid)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Invalid comparison between Unknown and I4
		SPMeeting.GetMeetingInformation(base.Web);
		SPWeb web = base.Web;
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("MeetingsInformation");
			bool flag = SPMeeting.IsMeetingWorkspaceWeb(web);
			if ((requestFlags & 1) != 0)
			{
				if (flag)
				{
					SoapServerException.ThrowSoapException(SPResource.GetString("MWSInvalidLocation", new object[0]), 1);
				}
				SPUtility.EnsureAuthentication(web);
				bool flag2 = ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)8388608);
				((XmlWriter)(object)val2).WriteStartElement("AllowCreate");
				if (flag2)
				{
					((XmlWriter)(object)val2).WriteString("True");
				}
				else
				{
					((XmlWriter)(object)val2).WriteString("False");
				}
				((XmlWriter)(object)val2).WriteEndElement();
			}
			if ((requestFlags & 2) != 0)
			{
				GetListTemplateLanguages((XmlTextWriter)(object)val2);
			}
			if ((requestFlags & 4) != 0)
			{
				GetListTemplates(lcid, (XmlTextWriter)(object)val2);
			}
			if ((requestFlags & 8) != 0)
			{
				((XmlWriter)(object)val2).WriteStartElement("WorkspaceStatus");
				if (flag)
				{
					((XmlWriter)(object)val2).WriteAttributeString("UniquePermissions", ((SPSecurableObject)web).HasUniqueRoleAssignments ? "true" : "false");
					((XmlWriter)(object)val2).WriteAttributeString("MeetingCount", SPMeeting.GetMeetingInformation(web).MeetingCount.ToString());
					((XmlWriter)(object)val2).WriteAttributeString("AnonymousAccess", ((int)base.Web.AnonymousState == 2) ? "true" : "false");
					bool flag3 = AllowAuthenticatedUsers();
					((XmlWriter)(object)val2).WriteAttributeString("AllowAuthenticatedUsers", flag3 ? "true" : "false");
				}
				else
				{
					((XmlWriter)(object)val2).WriteAttributeString("UniquePermissions", "");
					((XmlWriter)(object)val2).WriteAttributeString("MeetingCount", "");
					((XmlWriter)(object)val2).WriteAttributeString("AnonymousAccess", "");
					((XmlWriter)(object)val2).WriteAttributeString("AllowAuthenticatedUsers", "");
				}
				((XmlWriter)(object)val2).WriteEndElement();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return new SoapXmlElement(val);
	}

	public void RestoreMeeting(string uid)
	{
		ULS.SendTraceTag(926247777u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin RestoreMeeting implementation method" });
		SPMeeting.GetMeetingInformation(base.Web).Restore(uid);
		ULS.SendTraceTag(926247778u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End RestoreMeeting implementation method" });
	}
}
