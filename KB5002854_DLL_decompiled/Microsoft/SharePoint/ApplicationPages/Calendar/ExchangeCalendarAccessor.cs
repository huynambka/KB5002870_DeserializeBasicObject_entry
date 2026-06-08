using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class ExchangeCalendarAccessor : CalendarAccessorBase
{
	private class ExchangeCalendarClientInspector : IEndpointBehavior, IClientMessageInspector
	{
		public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{
		}

		public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
			clientRuntime.MessageInspectors.Add(this);
		}

		public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
		{
		}

		public void Validate(ServiceEndpoint endpoint)
		{
		}

		public void AfterReceiveReply(ref Message reply, object correlationState)
		{
		}

		public object BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			HttpRequestMessageProperty httpRequestMessageProperty;
			if (request.Properties.ContainsKey(HttpRequestMessageProperty.Name))
			{
				httpRequestMessageProperty = (HttpRequestMessageProperty)request.Properties[HttpRequestMessageProperty.Name];
			}
			else
			{
				httpRequestMessageProperty = new HttpRequestMessageProperty();
				request.Properties.Add(HttpRequestMessageProperty.Name, httpRequestMessageProperty);
			}
			httpRequestMessageProperty.Headers.Add(HttpRequestHeader.UserAgent, "SharePoint/15/ExchangeCalendarClient");
			return null;
		}
	}

	private const int MAX_ENTRIES_RETURNED_PER_DAY = 100;

	internal static string PropertyKey_ServiceUrl = "ServiceUrl";

	private string m_serviceUrl;

	private string m_targetEmail;

	private DateTime m_rangeStartDate;

	private DateTime m_rangeEndDate;

	private static readonly Guid addSharePointUserAgent = new Guid("38D134A0-5629-47FC-AE1C-1D031AAE6288");

	private ExchangeServicePortTypeClient ExchangeService
	{
		get
		{
			if (!string.IsNullOrEmpty(m_serviceUrl))
			{
				Uri uri = new Uri(m_serviceUrl);
				if (uri.Scheme != "https" || !SPFarm.Local.AllowedSafeDomain.Contains(uri.Host) || !"/EWS/Exchange.asmx".Equals(uri.AbsolutePath, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(529125760u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ExchangeAccess: Preventing an invalid call. ServiceURL='{0}'.", ULSSanitizer.UriForLogging(m_serviceUrl));
					throw new SPException($"Invalid EWS URL: {m_serviceUrl}.");
				}
			}
			BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
			basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
			basicHttpBinding.MaxReceivedMessageSize = 2147483646L;
			basicHttpBinding.UseDefaultWebProxy = false;
			EndpointAddress remoteAddress = new EndpointAddress(m_serviceUrl);
			ExchangeServicePortTypeClient exchangeServicePortTypeClient = new ExchangeServicePortTypeClient(basicHttpBinding, remoteAddress);
			if (!SPKillSwitch.IsActivated(addSharePointUserAgent, "4/10/2018", "Add SharePoint user agent."))
			{
				exchangeServicePortTypeClient.Endpoint.Behaviors.Add(new ExchangeCalendarClientInspector());
			}
			exchangeServicePortTypeClient.ClientCredentials.Windows.AllowedImpersonationLevel = TokenImpersonationLevel.Impersonation;
			return exchangeServicePortTypeClient;
		}
	}

	private static SPTimeZone TimeZone => SPContext.Current.RegionalSettings.TimeZone;

	public ExchangeCalendarAccessor(Guid id)
		: base(id)
	{
	}

	public override string GetFormUrl()
	{
		return base.LinkUrl + "?ae=PreFormAction&a=Open&t=IPM.Appointment";
	}

	public override void AfterLoad()
	{
		m_serviceUrl = base.Properties[PropertyKey_ServiceUrl];
	}

	public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string viewType, Dictionary<string, string> entityInfo)
	{
		EnsureParameters(viewType, selectedDate, entityInfo);
		if (string.IsNullOrEmpty(m_targetEmail))
		{
			return null;
		}
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		if (currentUser != null && currentUser.Email == m_targetEmail)
		{
			try
			{
				return RetrieveItems();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1698249058u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExchangeAccess: Failed to retrieve item detail. {0}.\n{1}", ex.Message, ex.StackTrace);
				return RetrieveFreeBusy();
			}
		}
		return RetrieveFreeBusy();
	}

	private void EnsureParameters(string viewType, string selectedDate, Dictionary<string, string> entityInfo)
	{
		CalendarRange calendarRange = CalendarRange.CreateRange(viewType, selectedDate);
		SimpleDate di = default(SimpleDate);
		SimpleDate di2 = default(SimpleDate);
		SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.StartJulianDay, ref di);
		SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.EndJulianDay, ref di2);
		m_rangeStartDate = new DateTime(di.Year, di.Month, di.Day);
		m_rangeEndDate = new DateTime(di2.Year, di2.Month, di2.Day).AddDays(1.0);
		switch (entityInfo["EntityType"])
		{
		case "0":
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser != null)
			{
				m_targetEmail = currentUser.Email;
			}
			break;
		}
		case "2":
			return;
		case "1":
		case "3":
			if (entityInfo.ContainsKey("Email"))
			{
				m_targetEmail = entityInfo["Email"];
			}
			break;
		}
		if (string.IsNullOrEmpty(m_targetEmail))
		{
			throw new SPException(SPResource.GetString("CalendarAggregationEmailEmpty"));
		}
	}

	private IEnumerable<ISPCalendarItem> RetrieveItems()
	{
		FindItemType findItem = BuildFindItemRequest();
		FindItemResponseType FindItemResponse = null;
		RequestServerVersion requestServerVersion = new RequestServerVersion();
		requestServerVersion.Version = ExchangeVersionType.Exchange2007_SP1;
		if (SPSecurityContext.IsWindowsIdentityAvailable)
		{
			using WindowsIdentity windowsIdentity = SPSecurityContext.GetWindowsIdentity();
			using (windowsIdentity.Impersonate())
			{
				ExchangeService.FindItem(null, null, null, requestServerVersion, findItem, out FindItemResponse);
			}
		}
		else
		{
			ExchangeService.FindItem(null, null, null, requestServerVersion, findItem, out FindItemResponse);
		}
		IList<SPCalendarItem> list = new List<SPCalendarItem>();
		if (FindItemResponse != null && FindItemResponse.ResponseMessages.Items.Length > 0)
		{
			FindItemResponseMessageType findItemResponseMessageType = FindItemResponse.ResponseMessages.Items[0] as FindItemResponseMessageType;
			if (findItemResponseMessageType.ResponseClass != ResponseClassType.Success)
			{
				ULS.SendTraceTag(946106673u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExchangeAccess: Failed to retrieve item detail. {0}.", findItemResponseMessageType.MessageText);
				throw new SPException(findItemResponseMessageType.MessageText);
			}
			if (findItemResponseMessageType.RootFolder.Item is ArrayOfRealItemsType { Items: not null } arrayOfRealItemsType)
			{
				list = ConvertExchangeItemsToCalendarItems(arrayOfRealItemsType.Items);
				ConvertEwsItemIdFormatToOwaItemIdFormat(list);
			}
		}
		return list.Cast<ISPCalendarItem>();
	}

	public IEnumerable<ISPCalendarItem> RetrieveFreeBusy()
	{
		GetUserAvailabilityRequestType getUserAvailabilityRequest = BuildFreeBusyRequest();
		GetUserAvailabilityResponseType GetUserAvailabilityResponse = null;
		using (SecurityContext.RevertToSelf())
		{
			ExchangeService.GetUserAvailability(null, AvailabilityProxyRequestType.CrossSite, getUserAvailabilityRequest, out GetUserAvailabilityResponse);
		}
		IList<SPCalendarItem> source = new List<SPCalendarItem>();
		if (GetUserAvailabilityResponse != null || GetUserAvailabilityResponse.FreeBusyResponseArray.Length > 0)
		{
			FreeBusyResponseType freeBusyResponseType = GetUserAvailabilityResponse.FreeBusyResponseArray[0];
			if (freeBusyResponseType.ResponseMessage.ResponseClass == ResponseClassType.Error)
			{
				ULS.SendTraceTag(909732203u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ExchangeAccess: Failed to retrieve free busy. {0}.", freeBusyResponseType.ResponseMessage.MessageText);
				throw new SPException(freeBusyResponseType.ResponseMessage.MessageText);
			}
			if (freeBusyResponseType.FreeBusyView.CalendarEventArray != null)
			{
				source = ConvertFreeBusyToCalendarItems(freeBusyResponseType.FreeBusyView.CalendarEventArray);
			}
		}
		return source.Cast<ISPCalendarItem>();
	}

	private IList<SPCalendarItem> ConvertFreeBusyToCalendarItems(CalendarEvent[] calendarEvent)
	{
		IList<SPCalendarItem> list = new List<SPCalendarItem>();
		foreach (CalendarEvent calendarEvent2 in calendarEvent)
		{
			DateTime startTime = calendarEvent2.StartTime;
			DateTime endTime = calendarEvent2.EndTime;
			bool recurrence = false;
			bool recurrenceException = false;
			string title;
			string location;
			if (calendarEvent2.CalendarEventDetails == null)
			{
				title = calendarEvent2.BusyType switch
				{
					LegacyFreeBusyType.Free => SPResource.GetString("CalendarAvailabilityStateFree"), 
					LegacyFreeBusyType.Tentative => SPResource.GetString("CalendarAvailabilityStateTentative"), 
					LegacyFreeBusyType.Busy => SPResource.GetString("CalendarAvailabilityStateBusy"), 
					LegacyFreeBusyType.OOF => SPResource.GetString("CalendarAvailabilityStateOutOfOffice"), 
					_ => SPResource.GetString("CalendarAvailabilityStateNoData"), 
				};
				location = string.Empty;
			}
			else
			{
				title = calendarEvent2.CalendarEventDetails.Subject;
				location = calendarEvent2.CalendarEventDetails.Location;
				recurrence = calendarEvent2.CalendarEventDetails.IsRecurring;
				recurrenceException = calendarEvent2.CalendarEventDetails.IsException;
			}
			SPCalendarItem item = CreateSPCalendarItem(startTime, endTime, isAllDayEvent: false, title, string.Empty, location, recurrence, recurrenceException);
			list.Add(item);
		}
		return list;
	}

	private IList<SPCalendarItem> ConvertExchangeItemsToCalendarItems(ItemType[] exchangeItems)
	{
		IList<SPCalendarItem> list = new List<SPCalendarItem>();
		SPTimeZone timeZone = TimeZone;
		foreach (ItemType itemType in exchangeItems)
		{
			if (itemType is CalendarItemType { Start: var start, End: var end } calendarItemType)
			{
				DateTime begin = timeZone.UTCToLocalTime(start);
				DateTime end2 = timeZone.UTCToLocalTime(end);
				SPCalendarItem item = CreateSPCalendarItem(begin, end2, calendarItemType.IsAllDayEventSpecified && calendarItemType.IsAllDayEvent, calendarItemType.Subject, calendarItemType.ItemId.Id, calendarItemType.Location, calendarItemType.IsRecurringSpecified && calendarItemType.IsRecurring, recurrenceException: false);
				list.Add(item);
			}
		}
		return list;
	}

	private SPCalendarItem CreateSPCalendarItem(DateTime begin, DateTime end, bool isAllDayEvent, string title, string itemId, string location, bool recurrence, bool recurrenceException)
	{
		return new SPCalendarItem(1, begin, end, hasEndDate: true, isAllDayEvent, title, itemId, null, location, recurrence, recurrenceException, null, null, null);
	}

	private void ConvertEwsItemIdFormatToOwaItemIdFormat(IList<SPCalendarItem> sourceItems)
	{
		List<AlternateIdType> list = new List<AlternateIdType>();
		foreach (SPCalendarItem sourceItem in sourceItems)
		{
			AlternateIdType alternateIdType = new AlternateIdType();
			alternateIdType.Id = ((ISPCalendarItem)sourceItem).ItemID;
			alternateIdType.Format = IdFormatType.EwsId;
			alternateIdType.Mailbox = m_targetEmail;
			list.Add(alternateIdType);
		}
		AlternateIdType[] array = ConvertItemIdFormat(list.ToArray(), IdFormatType.OwaId);
		for (int i = 0; i < sourceItems.Count; i++)
		{
			SPCalendarItem sPCalendarItem = sourceItems[i];
			sPCalendarItem.ItemID = array[i].Id;
		}
	}

	private AlternateIdType[] ConvertItemIdFormat(AlternateIdType[] sourceIds, IdFormatType targetIdFormat)
	{
		ConvertIdType convertIdType = new ConvertIdType();
		convertIdType.SourceIds = sourceIds;
		convertIdType.DestinationFormat = targetIdFormat;
		ConvertIdResponseType ConvertIdResponse = null;
		RequestServerVersion requestServerVersion = new RequestServerVersion();
		requestServerVersion.Version = ExchangeVersionType.Exchange2007_SP1;
		ExchangeService.ConvertId(requestServerVersion, convertIdType, out ConvertIdResponse);
		if (ConvertIdResponse == null || ConvertIdResponse.ResponseMessages.Items.Length <= 0)
		{
			return null;
		}
		List<AlternateIdType> list = new List<AlternateIdType>();
		ResponseMessageType[] items = ConvertIdResponse.ResponseMessages.Items;
		for (int i = 0; i < items.Length; i++)
		{
			ConvertIdResponseMessageType convertIdResponseMessageType = (ConvertIdResponseMessageType)items[i];
			if (convertIdResponseMessageType.ResponseClass != ResponseClassType.Success)
			{
				ULS.SendTraceTag(1651139382u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ExchangeAccess: Failed to convert item id. %s.", convertIdResponseMessageType.MessageText);
				list.Add(null);
			}
			else
			{
				AlternateIdType item = convertIdResponseMessageType.AlternateId as AlternateIdType;
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	private FindItemType BuildFindItemRequest()
	{
		FindItemType findItemType = new FindItemType();
		findItemType.Traversal = ItemQueryTraversalType.Shallow;
		ItemResponseShapeType itemResponseShapeType = new ItemResponseShapeType();
		itemResponseShapeType.BaseShape = DefaultShapeNamesType.Default;
		findItemType.ItemShape = itemResponseShapeType;
		EmailAddressType[] array = BuildEmailAddressTypes();
		List<DistinguishedFolderIdType> list = new List<DistinguishedFolderIdType>();
		EmailAddressType[] array2 = array;
		foreach (EmailAddressType mailbox in array2)
		{
			DistinguishedFolderIdType distinguishedFolderIdType = new DistinguishedFolderIdType();
			distinguishedFolderIdType.Id = DistinguishedFolderIdNameType.calendar;
			distinguishedFolderIdType.Mailbox = mailbox;
			list.Add(distinguishedFolderIdType);
		}
		findItemType.ParentFolderIds = list.ToArray();
		int maxEntriesReturned = (m_rangeEndDate - m_rangeStartDate).Days * 100;
		CalendarViewType calendarViewType = new CalendarViewType();
		calendarViewType.StartDate = m_rangeStartDate;
		calendarViewType.EndDate = m_rangeEndDate;
		calendarViewType.MaxEntriesReturned = maxEntriesReturned;
		findItemType.Item = calendarViewType;
		return findItemType;
	}

	private GetUserAvailabilityRequestType BuildFreeBusyRequest()
	{
		FreeBusyViewOptionsType freeBusyViewOptions = BuildFreeBusyViewOptions();
		SerializableTimeZone serializableTimeZone = null;
		MailboxData[] array = null;
		serializableTimeZone = BuildTimeZone();
		array = BuildMailboxData();
		GetUserAvailabilityRequestType getUserAvailabilityRequestType = new GetUserAvailabilityRequestType();
		getUserAvailabilityRequestType.TimeZone = serializableTimeZone;
		getUserAvailabilityRequestType.MailboxDataArray = array;
		getUserAvailabilityRequestType.FreeBusyViewOptions = freeBusyViewOptions;
		return getUserAvailabilityRequestType;
	}

	private FreeBusyViewOptionsType BuildFreeBusyViewOptions()
	{
		Duration duration = new Duration();
		duration.StartTime = m_rangeStartDate;
		duration.EndTime = m_rangeEndDate;
		FreeBusyViewOptionsType freeBusyViewOptionsType = new FreeBusyViewOptionsType();
		freeBusyViewOptionsType.TimeWindow = duration;
		freeBusyViewOptionsType.RequestedView = FreeBusyViewType.Detailed;
		freeBusyViewOptionsType.RequestedViewSpecified = true;
		return freeBusyViewOptionsType;
	}

	private SerializableTimeZone BuildTimeZone()
	{
		SerializableTimeZone serializableTimeZone = new SerializableTimeZone();
		SPTimeZoneInformation information = TimeZone.Information;
		serializableTimeZone.Bias = information.Bias;
		serializableTimeZone.StandardTime = new SerializableTimeZoneTime();
		serializableTimeZone.StandardTime.Bias = information.StandardBias;
		serializableTimeZone.StandardTime.DayOfWeek = ConvertDayOfWeekToString(information.StandardDate.DayOfWeek);
		serializableTimeZone.StandardTime.DayOrder = (short)information.StandardDate.Day;
		serializableTimeZone.StandardTime.Month = (short)information.StandardDate.Month;
		serializableTimeZone.StandardTime.Time = GetTimeComponentAsString(information.StandardDate);
		serializableTimeZone.DaylightTime = new SerializableTimeZoneTime();
		serializableTimeZone.DaylightTime.Bias = information.DaylightBias;
		serializableTimeZone.DaylightTime.DayOfWeek = ConvertDayOfWeekToString(information.DaylightDate.DayOfWeek);
		serializableTimeZone.DaylightTime.DayOrder = (short)information.DaylightDate.Day;
		serializableTimeZone.DaylightTime.Month = (short)information.DaylightDate.Month;
		serializableTimeZone.DaylightTime.Time = GetTimeComponentAsString(information.DaylightDate);
		return serializableTimeZone;
	}

	private string ConvertDayOfWeekToString(uint dayOfWeekNumber)
	{
		DayOfWeek dayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dayOfWeekNumber.ToString(CultureInfo.InvariantCulture));
		return dayOfWeek.ToString();
	}

	private string GetTimeComponentAsString(SPSystemTime datetime)
	{
		return datetime.Hour.ToString("00", CultureInfo.InvariantCulture) + ":" + datetime.Minute.ToString("00", CultureInfo.InvariantCulture) + ":" + datetime.Second.ToString("00", CultureInfo.InvariantCulture);
	}

	private MailboxData[] BuildMailboxData()
	{
		MailboxData mailboxData = new MailboxData();
		mailboxData.Email = new EmailAddress();
		mailboxData.Email.Name = string.Empty;
		mailboxData.Email.Address = m_targetEmail;
		return new MailboxData[1] { mailboxData };
	}

	private EmailAddressType[] BuildEmailAddressTypes()
	{
		EmailAddressType emailAddressType = new EmailAddressType();
		emailAddressType.EmailAddress = m_targetEmail;
		return new EmailAddressType[1] { emailAddressType };
	}
}
