using System;
using System.Web.Services;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/meetings/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Meetings : GenericService, IMeetings
{
	[WebMethod]
	public SoapXmlElement CreateWorkspace(string title, string templateName, uint lcid, TimeZoneInf timeZoneInformation)
	{
		try
		{
			ULS.SendTraceTag(926251626u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: CreateWorkspace method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			return meetings.CreateWorkspace(title, templateName, lcid, timeZoneInformation);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926251628u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in CreateWorkspace method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteWorkspace()
	{
		try
		{
			ULS.SendTraceTag(926251629u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin DeleteWorkspace method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			meetings.DeleteWorkspace();
			ULS.SendTraceTag(926251630u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End DeleteWorkspace method" });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926251632u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in DeleteWorkspace method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetMeetingWorkspaces(bool recurring)
	{
		try
		{
			ULS.SendTraceTag(926251633u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: GetMeetingWorkspaces method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			return meetings.GetMeetingWorkspaces(recurring);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926251635u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in GetMeetingWorkspaces method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void SetWorkspaceTitle(string title)
	{
		try
		{
			ULS.SendTraceTag(926251636u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin SetWorkspaceTitle method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			meetings.SetWorkspaceTitle(title);
			ULS.SendTraceTag(926251637u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End SetWorkspaceTitle method" });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926251639u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in SetWorkspaceTitle method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement AddMeetingFromICal(string organizerEmail, string icalText)
	{
		try
		{
			ULS.SendTraceTag(926251640u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: AddMeetingFromICal method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			return meetings.AddMeetingFromICal(organizerEmail, icalText);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926251642u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in AddMeetingFromICal method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement AddMeeting(string organizerEmail, string uid, uint sequence, DateTime utcDateStamp, string title, string location, DateTime utcDateStart, DateTime utcDateEnd, bool nonGregorian)
	{
		try
		{
			ULS.SendTraceTag(926298209u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: AddMeeting method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			return meetings.AddMeeting(organizerEmail, uid, sequence, utcDateStamp, title, location, utcDateStart, utcDateEnd, nonGregorian);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926298211u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in AddMeeting method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateMeetingFromICal(string icalText, bool ignoreAttendees)
	{
		try
		{
			ULS.SendTraceTag(926298212u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: UpdateMeetingFromICal method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			return meetings.UpdateMeetingFromICal(icalText, ignoreAttendees);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926298214u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in UpdateMeetingFromICal method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void UpdateMeeting(string uid, uint sequence, DateTime utcDateStamp, string title, string location, DateTime utcDateStart, DateTime utcDateEnd, bool nonGregorian)
	{
		try
		{
			ULS.SendTraceTag(926298215u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: UpdateMeeting method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			meetings.UpdateMeeting(uid, sequence, utcDateStamp, title, location, utcDateStart, utcDateEnd, nonGregorian);
			ULS.SendTraceTag(926298216u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End UpdateMeeting method" });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926298218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in UpdateMeeting method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveMeeting(uint recurrenceId, string uid, uint sequence, DateTime utcDateStamp, bool cancelMeeting)
	{
		try
		{
			ULS.SendTraceTag(926298219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin RemoveMeeting method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			meetings.RemoveMeeting(recurrenceId, uid, sequence, utcDateStamp, cancelMeeting);
			ULS.SendTraceTag(926298220u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End RemoveMeeting method" });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926298222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in RemoveMeeting method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void SetAttendeeResponse(string attendeeEmail, uint recurrenceId, string uid, uint sequence, DateTime utcDateTimeOrganizerCriticalChange, DateTime utcDateTimeAttendeeCriticalChange, AttendeeResponse response)
	{
		try
		{
			ULS.SendTraceTag(926298223u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin SetAttendeeResponse method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			meetings.SetAttendeeResponse(attendeeEmail, recurrenceId, uid, sequence, utcDateTimeOrganizerCriticalChange, utcDateTimeAttendeeCriticalChange, response);
			ULS.SendTraceTag(926298224u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End SetAttendeeResponse method" });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926298226u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in SetAttendeeResponse method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetMeetingsInformation(uint requestFlags, uint lcid)
	{
		try
		{
			ULS.SendTraceTag(926298227u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin GetMeetingsInformation method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			return meetings.GetMeetingsInformation(requestFlags, lcid);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926298229u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in GetMeetingsInformation method" });
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RestoreMeeting(string uid)
	{
		try
		{
			ULS.SendTraceTag(926298230u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: Begin RestoreMeeting method" });
			IMeetings meetings = base.Factory.CreateMeetings();
			meetings.RestoreMeeting(uid);
			ULS.SendTraceTag(926298231u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "MWS: End RestoreMeeting method" });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926298233u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "MWS: Exception in RestoreMeeting method" });
			throw SoapServerException.HandleException(ex);
		}
	}
}
