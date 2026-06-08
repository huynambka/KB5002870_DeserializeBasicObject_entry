using System;

namespace Microsoft.SharePoint.SoapServer;

public interface IMeetings
{
	SoapXmlElement CreateWorkspace(string title, string templateName, uint lcid, TimeZoneInf timeZoneInformation);

	void DeleteWorkspace();

	SoapXmlElement GetMeetingWorkspaces(bool recurring);

	void SetWorkspaceTitle(string title);

	SoapXmlElement AddMeetingFromICal(string organizerEmail, string icalText);

	SoapXmlElement AddMeeting(string organizerEmail, string uid, uint sequence, DateTime utcDateStamp, string title, string location, DateTime utcDateStart, DateTime utcDateEnd, bool nonGregorian);

	SoapXmlElement UpdateMeetingFromICal(string icalText, bool ignoreAttendees);

	void UpdateMeeting(string uid, uint sequence, DateTime utcDateStamp, string title, string location, DateTime utcDateStart, DateTime utcDateEnd, bool nonGregorian);

	void RemoveMeeting(uint recurrenceId, string uid, uint sequence, DateTime utcDateStamp, bool cancelMeeting);

	void SetAttendeeResponse(string attendeeEmail, uint recurrenceId, string uid, uint sequence, DateTime utcDateTimeOrganizerCriticalChange, DateTime utcDateTimeAttendeeCriticalChange, AttendeeResponse response);

	SoapXmlElement GetMeetingsInformation(uint requestFlags, uint lcid);

	void RestoreMeeting(string uid);
}
