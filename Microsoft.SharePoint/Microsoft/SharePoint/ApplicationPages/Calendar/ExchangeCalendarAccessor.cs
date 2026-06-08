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

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000F5C RID: 3932
	internal class ExchangeCalendarAccessor : CalendarAccessorBase
	{
		// Token: 0x06009F9D RID: 40861 RVA: 0x0040E1F8 File Offset: 0x0040C3F8
		public ExchangeCalendarAccessor(Guid id)
			: base(id)
		{
		}

		// Token: 0x06009F9E RID: 40862 RVA: 0x0040E201 File Offset: 0x0040C401
		public override string GetFormUrl()
		{
			return base.LinkUrl + "?ae=PreFormAction&a=Open&t=IPM.Appointment";
		}

		// Token: 0x06009F9F RID: 40863 RVA: 0x0040E213 File Offset: 0x0040C413
		public override void AfterLoad()
		{
			this.m_serviceUrl = base.Properties[ExchangeCalendarAccessor.PropertyKey_ServiceUrl];
		}

		// Token: 0x06009FA0 RID: 40864 RVA: 0x0040E22C File Offset: 0x0040C42C
		public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string viewType, Dictionary<string, string> entityInfo)
		{
			this.EnsureParameters(viewType, selectedDate, entityInfo);
			if (string.IsNullOrEmpty(this.m_targetEmail))
			{
				return null;
			}
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser != null && currentUser.Email == this.m_targetEmail)
			{
				try
				{
					return this.RetrieveItems();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1698249058U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExchangeAccess: Failed to retrieve item detail. {0}.\n{1}", new object[] { ex.Message, ex.StackTrace });
					return this.RetrieveFreeBusy();
				}
			}
			return this.RetrieveFreeBusy();
		}

		// Token: 0x06009FA1 RID: 40865 RVA: 0x0040E2D4 File Offset: 0x0040C4D4
		private void EnsureParameters(string viewType, string selectedDate, Dictionary<string, string> entityInfo)
		{
			CalendarRange calendarRange = CalendarRange.CreateRange(viewType, selectedDate);
			SimpleDate simpleDate = default(SimpleDate);
			SimpleDate simpleDate2 = default(SimpleDate);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.StartJulianDay, ref simpleDate);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.EndJulianDay, ref simpleDate2);
			this.m_rangeStartDate = new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day);
			this.m_rangeEndDate = new DateTime(simpleDate2.Year, simpleDate2.Month, simpleDate2.Day).AddDays(1.0);
			string text;
			if ((text = entityInfo["EntityType"]) != null)
			{
				if (!(text == "0"))
				{
					if (text == "2")
					{
						return;
					}
					if (text == "1" || text == "3")
					{
						if (entityInfo.ContainsKey("Email"))
						{
							this.m_targetEmail = entityInfo["Email"];
						}
					}
				}
				else
				{
					SPUser currentUser = SPContext.Current.Web.CurrentUser;
					if (currentUser != null)
					{
						this.m_targetEmail = currentUser.Email;
					}
				}
			}
			if (string.IsNullOrEmpty(this.m_targetEmail))
			{
				throw new SPException(SPResource.GetString("CalendarAggregationEmailEmpty", new object[0]));
			}
		}

		// Token: 0x06009FA2 RID: 40866 RVA: 0x0040E414 File Offset: 0x0040C614
		private IEnumerable<ISPCalendarItem> RetrieveItems()
		{
			FindItemType findItemType = this.BuildFindItemRequest();
			FindItemResponseType findItemResponseType = null;
			RequestServerVersion requestServerVersion = new RequestServerVersion();
			requestServerVersion.Version = ExchangeVersionType.Exchange2007_SP1;
			if (SPSecurityContext.IsWindowsIdentityAvailable)
			{
				using (WindowsIdentity windowsIdentity = SPSecurityContext.GetWindowsIdentity())
				{
					using (windowsIdentity.Impersonate())
					{
						this.ExchangeService.FindItem(null, null, null, requestServerVersion, findItemType, out findItemResponseType);
					}
					goto IL_006B;
				}
			}
			this.ExchangeService.FindItem(null, null, null, requestServerVersion, findItemType, out findItemResponseType);
			IL_006B:
			IList<SPCalendarItem> list = new List<SPCalendarItem>();
			if (findItemResponseType != null && findItemResponseType.ResponseMessages.Items.Length > 0)
			{
				FindItemResponseMessageType findItemResponseMessageType = findItemResponseType.ResponseMessages.Items[0] as FindItemResponseMessageType;
				if (findItemResponseMessageType.ResponseClass != ResponseClassType.Success)
				{
					ULS.SendTraceTag(946106673U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExchangeAccess: Failed to retrieve item detail. {0}.", new object[] { findItemResponseMessageType.MessageText });
					throw new SPException(findItemResponseMessageType.MessageText);
				}
				ArrayOfRealItemsType arrayOfRealItemsType = findItemResponseMessageType.RootFolder.Item as ArrayOfRealItemsType;
				if (arrayOfRealItemsType != null && arrayOfRealItemsType.Items != null)
				{
					list = this.ConvertExchangeItemsToCalendarItems(arrayOfRealItemsType.Items);
					this.ConvertEwsItemIdFormatToOwaItemIdFormat(list);
				}
			}
			return list.Cast<ISPCalendarItem>();
		}

		// Token: 0x06009FA3 RID: 40867 RVA: 0x0040E55C File Offset: 0x0040C75C
		public IEnumerable<ISPCalendarItem> RetrieveFreeBusy()
		{
			GetUserAvailabilityRequestType getUserAvailabilityRequestType = this.BuildFreeBusyRequest();
			GetUserAvailabilityResponseType getUserAvailabilityResponseType = null;
			using (SecurityContext.RevertToSelf())
			{
				this.ExchangeService.GetUserAvailability(null, AvailabilityProxyRequestType.CrossSite, getUserAvailabilityRequestType, out getUserAvailabilityResponseType);
			}
			IList<SPCalendarItem> list = new List<SPCalendarItem>();
			if (getUserAvailabilityResponseType != null || getUserAvailabilityResponseType.FreeBusyResponseArray.Length > 0)
			{
				FreeBusyResponseType freeBusyResponseType = getUserAvailabilityResponseType.FreeBusyResponseArray[0];
				if (freeBusyResponseType.ResponseMessage.ResponseClass == ResponseClassType.Error)
				{
					ULS.SendTraceTag(909732203U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ExchangeAccess: Failed to retrieve free busy. {0}.", new object[] { freeBusyResponseType.ResponseMessage.MessageText });
					throw new SPException(freeBusyResponseType.ResponseMessage.MessageText);
				}
				if (freeBusyResponseType.FreeBusyView.CalendarEventArray != null)
				{
					list = this.ConvertFreeBusyToCalendarItems(freeBusyResponseType.FreeBusyView.CalendarEventArray);
				}
			}
			return list.Cast<ISPCalendarItem>();
		}

		// Token: 0x06009FA4 RID: 40868 RVA: 0x0040E63C File Offset: 0x0040C83C
		private IList<SPCalendarItem> ConvertFreeBusyToCalendarItems(CalendarEvent[] calendarEvent)
		{
			IList<SPCalendarItem> list = new List<SPCalendarItem>();
			foreach (CalendarEvent calendarEvent2 in calendarEvent)
			{
				DateTime startTime = calendarEvent2.StartTime;
				DateTime endTime = calendarEvent2.EndTime;
				bool flag = false;
				bool flag2 = false;
				string text;
				string text2;
				if (calendarEvent2.CalendarEventDetails == null)
				{
					switch (calendarEvent2.BusyType)
					{
					case LegacyFreeBusyType.Free:
						text = SPResource.GetString("CalendarAvailabilityStateFree", new object[0]);
						break;
					case LegacyFreeBusyType.Tentative:
						text = SPResource.GetString("CalendarAvailabilityStateTentative", new object[0]);
						break;
					case LegacyFreeBusyType.Busy:
						text = SPResource.GetString("CalendarAvailabilityStateBusy", new object[0]);
						break;
					case LegacyFreeBusyType.OOF:
						text = SPResource.GetString("CalendarAvailabilityStateOutOfOffice", new object[0]);
						break;
					case LegacyFreeBusyType.NoData:
						goto IL_00AB;
					default:
						goto IL_00AB;
					}
					IL_00BD:
					text2 = string.Empty;
					goto IL_00FA;
					IL_00AB:
					text = SPResource.GetString("CalendarAvailabilityStateNoData", new object[0]);
					goto IL_00BD;
				}
				text = calendarEvent2.CalendarEventDetails.Subject;
				text2 = calendarEvent2.CalendarEventDetails.Location;
				flag = calendarEvent2.CalendarEventDetails.IsRecurring;
				flag2 = calendarEvent2.CalendarEventDetails.IsException;
				IL_00FA:
				SPCalendarItem spcalendarItem = this.CreateSPCalendarItem(startTime, endTime, false, text, string.Empty, text2, flag, flag2);
				list.Add(spcalendarItem);
			}
			return list;
		}

		// Token: 0x06009FA5 RID: 40869 RVA: 0x0040E778 File Offset: 0x0040C978
		private IList<SPCalendarItem> ConvertExchangeItemsToCalendarItems(ItemType[] exchangeItems)
		{
			IList<SPCalendarItem> list = new List<SPCalendarItem>();
			SPTimeZone timeZone = ExchangeCalendarAccessor.TimeZone;
			foreach (ItemType itemType in exchangeItems)
			{
				CalendarItemType calendarItemType = itemType as CalendarItemType;
				if (calendarItemType != null)
				{
					DateTime dateTime = calendarItemType.Start;
					DateTime dateTime2 = calendarItemType.End;
					dateTime = timeZone.UTCToLocalTime(dateTime);
					dateTime2 = timeZone.UTCToLocalTime(dateTime2);
					SPCalendarItem spcalendarItem = this.CreateSPCalendarItem(dateTime, dateTime2, calendarItemType.IsAllDayEventSpecified && calendarItemType.IsAllDayEvent, calendarItemType.Subject, calendarItemType.ItemId.Id, calendarItemType.Location, calendarItemType.IsRecurringSpecified && calendarItemType.IsRecurring, false);
					list.Add(spcalendarItem);
				}
			}
			return list;
		}

		// Token: 0x06009FA6 RID: 40870 RVA: 0x0040E830 File Offset: 0x0040CA30
		private SPCalendarItem CreateSPCalendarItem(DateTime begin, DateTime end, bool isAllDayEvent, string title, string itemId, string location, bool recurrence, bool recurrenceException)
		{
			return new SPCalendarItem(1, begin, end, true, isAllDayEvent, title, itemId, null, location, recurrence, recurrenceException, null, null, null);
		}

		// Token: 0x06009FA7 RID: 40871 RVA: 0x0040E858 File Offset: 0x0040CA58
		private void ConvertEwsItemIdFormatToOwaItemIdFormat(IList<SPCalendarItem> sourceItems)
		{
			List<AlternateIdType> list = new List<AlternateIdType>();
			foreach (ISPCalendarItem ispcalendarItem in sourceItems)
			{
				list.Add(new AlternateIdType
				{
					Id = ispcalendarItem.ItemID,
					Format = IdFormatType.EwsId,
					Mailbox = this.m_targetEmail
				});
			}
			AlternateIdType[] array = this.ConvertItemIdFormat(list.ToArray(), IdFormatType.OwaId);
			for (int i = 0; i < sourceItems.Count; i++)
			{
				SPCalendarItem spcalendarItem = sourceItems[i];
				spcalendarItem.ItemID = array[i].Id;
			}
		}

		// Token: 0x06009FA8 RID: 40872 RVA: 0x0040E910 File Offset: 0x0040CB10
		private AlternateIdType[] ConvertItemIdFormat(AlternateIdType[] sourceIds, IdFormatType targetIdFormat)
		{
			ConvertIdType convertIdType = new ConvertIdType();
			convertIdType.SourceIds = sourceIds;
			convertIdType.DestinationFormat = targetIdFormat;
			ConvertIdResponseType convertIdResponseType = null;
			RequestServerVersion requestServerVersion = new RequestServerVersion();
			requestServerVersion.Version = ExchangeVersionType.Exchange2007_SP1;
			this.ExchangeService.ConvertId(requestServerVersion, convertIdType, out convertIdResponseType);
			if (convertIdResponseType == null || convertIdResponseType.ResponseMessages.Items.Length <= 0)
			{
				return null;
			}
			List<AlternateIdType> list = new List<AlternateIdType>();
			foreach (ConvertIdResponseMessageType convertIdResponseMessageType in convertIdResponseType.ResponseMessages.Items)
			{
				if (convertIdResponseMessageType.ResponseClass != ResponseClassType.Success)
				{
					ULS.SendTraceTag(1651139382U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ExchangeAccess: Failed to convert item id. %s.", new object[] { convertIdResponseMessageType.MessageText });
					list.Add(null);
				}
				else
				{
					AlternateIdType alternateIdType = convertIdResponseMessageType.AlternateId as AlternateIdType;
					list.Add(alternateIdType);
				}
			}
			return list.ToArray();
		}

		// Token: 0x170030A3 RID: 12451
		// (get) Token: 0x06009FA9 RID: 40873 RVA: 0x0040E9F0 File Offset: 0x0040CBF0
		private ExchangeServicePortTypeClient ExchangeService
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_serviceUrl))
				{
					Uri uri = new Uri(this.m_serviceUrl);
					if (uri.Scheme != "https" || !SPFarm.Local.AllowedSafeDomain.Contains(uri.Host) || !"/EWS/Exchange.asmx".Equals(uri.AbsolutePath, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(529125760U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ExchangeAccess: Preventing an invalid call. ServiceURL='{0}'.", new object[] { ULSSanitizer.UriForLogging(this.m_serviceUrl) });
						throw new SPException(string.Format("Invalid EWS URL: {0}.", this.m_serviceUrl));
					}
				}
				BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
				basicHttpBinding.MaxReceivedMessageSize = 2147483646L;
				basicHttpBinding.UseDefaultWebProxy = false;
				EndpointAddress endpointAddress = new EndpointAddress(this.m_serviceUrl);
				ExchangeServicePortTypeClient exchangeServicePortTypeClient = new ExchangeServicePortTypeClient(basicHttpBinding, endpointAddress);
				if (!SPKillSwitch.IsActivated(ExchangeCalendarAccessor.addSharePointUserAgent, "4/10/2018", "Add SharePoint user agent."))
				{
					exchangeServicePortTypeClient.Endpoint.Behaviors.Add(new ExchangeCalendarAccessor.ExchangeCalendarClientInspector());
				}
				exchangeServicePortTypeClient.ClientCredentials.Windows.AllowedImpersonationLevel = TokenImpersonationLevel.Impersonation;
				return exchangeServicePortTypeClient;
			}
		}

		// Token: 0x06009FAA RID: 40874 RVA: 0x0040EB18 File Offset: 0x0040CD18
		private FindItemType BuildFindItemRequest()
		{
			FindItemType findItemType = new FindItemType();
			findItemType.Traversal = ItemQueryTraversalType.Shallow;
			findItemType.ItemShape = new ItemResponseShapeType
			{
				BaseShape = DefaultShapeNamesType.Default
			};
			EmailAddressType[] array = this.BuildEmailAddressTypes();
			List<DistinguishedFolderIdType> list = new List<DistinguishedFolderIdType>();
			foreach (EmailAddressType emailAddressType in array)
			{
				list.Add(new DistinguishedFolderIdType
				{
					Id = DistinguishedFolderIdNameType.calendar,
					Mailbox = emailAddressType
				});
			}
			findItemType.ParentFolderIds = list.ToArray();
			int num = (this.m_rangeEndDate - this.m_rangeStartDate).Days * 100;
			findItemType.Item = new CalendarViewType
			{
				StartDate = this.m_rangeStartDate,
				EndDate = this.m_rangeEndDate,
				MaxEntriesReturned = num
			};
			return findItemType;
		}

		// Token: 0x06009FAB RID: 40875 RVA: 0x0040EBF0 File Offset: 0x0040CDF0
		private GetUserAvailabilityRequestType BuildFreeBusyRequest()
		{
			FreeBusyViewOptionsType freeBusyViewOptionsType = this.BuildFreeBusyViewOptions();
			SerializableTimeZone serializableTimeZone = this.BuildTimeZone();
			MailboxData[] array = this.BuildMailboxData();
			return new GetUserAvailabilityRequestType
			{
				TimeZone = serializableTimeZone,
				MailboxDataArray = array,
				FreeBusyViewOptions = freeBusyViewOptionsType
			};
		}

		// Token: 0x06009FAC RID: 40876 RVA: 0x0040EC34 File Offset: 0x0040CE34
		private FreeBusyViewOptionsType BuildFreeBusyViewOptions()
		{
			Duration duration = new Duration();
			duration.StartTime = this.m_rangeStartDate;
			duration.EndTime = this.m_rangeEndDate;
			return new FreeBusyViewOptionsType
			{
				TimeWindow = duration,
				RequestedView = FreeBusyViewType.Detailed,
				RequestedViewSpecified = true
			};
		}

		// Token: 0x06009FAD RID: 40877 RVA: 0x0040EC7C File Offset: 0x0040CE7C
		private SerializableTimeZone BuildTimeZone()
		{
			SerializableTimeZone serializableTimeZone = new SerializableTimeZone();
			SPTimeZoneInformation information = ExchangeCalendarAccessor.TimeZone.Information;
			serializableTimeZone.Bias = information.Bias;
			serializableTimeZone.StandardTime = new SerializableTimeZoneTime();
			serializableTimeZone.StandardTime.Bias = information.StandardBias;
			serializableTimeZone.StandardTime.DayOfWeek = this.ConvertDayOfWeekToString((uint)information.StandardDate.DayOfWeek);
			serializableTimeZone.StandardTime.DayOrder = (short)information.StandardDate.Day;
			serializableTimeZone.StandardTime.Month = (short)information.StandardDate.Month;
			serializableTimeZone.StandardTime.Time = this.GetTimeComponentAsString(information.StandardDate);
			serializableTimeZone.DaylightTime = new SerializableTimeZoneTime();
			serializableTimeZone.DaylightTime.Bias = information.DaylightBias;
			serializableTimeZone.DaylightTime.DayOfWeek = this.ConvertDayOfWeekToString((uint)information.DaylightDate.DayOfWeek);
			serializableTimeZone.DaylightTime.DayOrder = (short)information.DaylightDate.Day;
			serializableTimeZone.DaylightTime.Month = (short)information.DaylightDate.Month;
			serializableTimeZone.DaylightTime.Time = this.GetTimeComponentAsString(information.DaylightDate);
			return serializableTimeZone;
		}

		// Token: 0x170030A4 RID: 12452
		// (get) Token: 0x06009FAE RID: 40878 RVA: 0x0040EDC2 File Offset: 0x0040CFC2
		private static SPTimeZone TimeZone
		{
			get
			{
				return SPContext.Current.RegionalSettings.TimeZone;
			}
		}

		// Token: 0x06009FAF RID: 40879 RVA: 0x0040EDD4 File Offset: 0x0040CFD4
		private string ConvertDayOfWeekToString(uint dayOfWeekNumber)
		{
			DayOfWeek dayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dayOfWeekNumber.ToString(CultureInfo.InvariantCulture));
			return dayOfWeek.ToString();
		}

		// Token: 0x06009FB0 RID: 40880 RVA: 0x0040EE10 File Offset: 0x0040D010
		private string GetTimeComponentAsString(SPSystemTime datetime)
		{
			return string.Concat(new string[]
			{
				datetime.Hour.ToString("00", CultureInfo.InvariantCulture),
				":",
				datetime.Minute.ToString("00", CultureInfo.InvariantCulture),
				":",
				datetime.Second.ToString("00", CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x06009FB1 RID: 40881 RVA: 0x0040EE94 File Offset: 0x0040D094
		private MailboxData[] BuildMailboxData()
		{
			return new MailboxData[]
			{
				new MailboxData
				{
					Email = new EmailAddress(),
					Email = 
					{
						Name = string.Empty,
						Address = this.m_targetEmail
					}
				}
			};
		}

		// Token: 0x06009FB2 RID: 40882 RVA: 0x0040EEE0 File Offset: 0x0040D0E0
		private EmailAddressType[] BuildEmailAddressTypes()
		{
			return new EmailAddressType[]
			{
				new EmailAddressType
				{
					EmailAddress = this.m_targetEmail
				}
			};
		}

		// Token: 0x04005BBA RID: 23482
		private const int MAX_ENTRIES_RETURNED_PER_DAY = 100;

		// Token: 0x04005BBB RID: 23483
		internal static string PropertyKey_ServiceUrl = "ServiceUrl";

		// Token: 0x04005BBC RID: 23484
		private string m_serviceUrl;

		// Token: 0x04005BBD RID: 23485
		private string m_targetEmail;

		// Token: 0x04005BBE RID: 23486
		private DateTime m_rangeStartDate;

		// Token: 0x04005BBF RID: 23487
		private DateTime m_rangeEndDate;

		// Token: 0x04005BC0 RID: 23488
		private static readonly Guid addSharePointUserAgent = new Guid("38D134A0-5629-47FC-AE1C-1D031AAE6288");

		// Token: 0x02000F5D RID: 3933
		private class ExchangeCalendarClientInspector : IEndpointBehavior, IClientMessageInspector
		{
			// Token: 0x06009FB4 RID: 40884 RVA: 0x0040EF26 File Offset: 0x0040D126
			public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
			{
			}

			// Token: 0x06009FB5 RID: 40885 RVA: 0x0040EF28 File Offset: 0x0040D128
			public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
			{
				clientRuntime.MessageInspectors.Add(this);
			}

			// Token: 0x06009FB6 RID: 40886 RVA: 0x0040EF36 File Offset: 0x0040D136
			public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
			{
			}

			// Token: 0x06009FB7 RID: 40887 RVA: 0x0040EF38 File Offset: 0x0040D138
			public void Validate(ServiceEndpoint endpoint)
			{
			}

			// Token: 0x06009FB8 RID: 40888 RVA: 0x0040EF3A File Offset: 0x0040D13A
			public void AfterReceiveReply(ref Message reply, object correlationState)
			{
			}

			// Token: 0x06009FB9 RID: 40889 RVA: 0x0040EF3C File Offset: 0x0040D13C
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
	}
}
