using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;
using System.Xml.Linq;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal sealed class ExchangeDataProvider : IExchangeDataProvider
{
	private enum SoapMethod
	{
		GetEmailTagSuggestions,
		GetEmailsByTag,
		GetTagsForEmailSOAPRequest,
		GetEmailsFromPerson,
		AddTagToEmail,
		GetUserOofSettings,
		GetUserCalenderAvailabilityEvents
	}

	private const uint MaxAttachmentFileSizeBytes = 125829120u;

	private const int MaxFoldersToSearch = 30;

	private const string DelveInitUserConfigurationClass = "Delve.InitialisationUserConfigurationClass";

	private const string DocumentPreviewAttachmentName = "DocumentPreview.jpg";

	private const string EmailFooterAttachmentName = "EmailFooterImage.png";

	private const string MugshotAttachmentName = "Mugshot.jpg";

	private readonly IDelveApiContext apiContext;

	private readonly IExchangeServiceProvider serviceProvider;

	private static readonly XNamespace TypesNamespace = "http://schemas.microsoft.com/exchange/services/2006/types";

	private static readonly XNamespace MessageNamespace = "http://schemas.microsoft.com/exchange/services/2006/messages";

	private static readonly Regex OutOfOfficeHtmlToTextRegex = new Regex("<[^>]+>|&nbsp;|&#65279;", RegexOptions.Compiled);

	public ExchangeDataProvider(IDelveApiContext apiContext)
	{
		serviceProvider = new TokenBasedExchangeServiceProvider(apiContext.EwsAccessToken, apiContext.ExchangeServerUrl);
		this.apiContext = apiContext;
	}

	public ExchangeDataProvider(IDelveApiContext apiContext, IExchangeServiceProvider serviceProvider)
	{
		this.serviceProvider = serviceProvider;
		this.apiContext = apiContext;
	}

	public IList<User> GetRelatedPeople()
	{
		return null;
	}

	public DelveAttachment GetAttachmentById(string attachmentId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			ExchangeService exchangeService = serviceProvider.GetExchangeService();
			ConstructorInfo constructor = typeof(Item).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { typeof(ExchangeService) }, null);
			object obj = constructor.Invoke(new object[1] { exchangeService });
			Type typeFromHandle = typeof(FileAttachment);
			ConstructorInfo constructor2 = typeFromHandle.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { typeof(Item) }, null);
			object obj2 = constructor2.Invoke(new object[1] { obj });
			Attachment attachment = obj2 as Attachment;
			if (attachment != null)
			{
				PropertyInfo property = typeFromHandle.GetProperty("Id", BindingFlags.Instance | BindingFlags.Public);
				property.SetValue(attachment, attachmentId);
			}
			ServiceResponseCollection<GetAttachmentResponse> attachments = exchangeService.GetAttachments(new Attachment[1] { attachment }, null, new PropertySet(BasePropertySet.FirstClassProperties, ItemSchema.MimeContent));
			if (attachments.Count == 1)
			{
				GetAttachmentResponse getAttachmentResponse = attachments[0];
				if (getAttachmentResponse.ErrorCode == ServiceError.NoError)
				{
					Type typeFromHandle2 = typeof(GetAttachmentResponse);
					PropertyInfo property2 = typeFromHandle2.GetProperty("Attachment", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					object value = property2.GetValue(getAttachmentResponse);
					if (value is FileAttachment { Content: not null } fileAttachment)
					{
						int num = fileAttachment.Content.Length;
						if (num == 0)
						{
							throw new MiddleTierException(DelveApiErrorCode.DownloadingAttachmentNoContent, "The downloaded attachment has no content.", HttpStatusCode.UnsupportedMediaType);
						}
						if ((long)num > 125829120L)
						{
							throw new MiddleTierBadRequestException(DelveApiErrorCode.EwsDownloadingAttachmentFileTooLarge, "The requested file is too large.");
						}
						ULS.SendTraceTag(8209222u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Found the attachment and returning content.");
						return new DelveAttachment(fileAttachment.Content, fileAttachment.ContentType, num);
					}
				}
				if (getAttachmentResponse.ErrorCode == ServiceError.ErrorItemNotFound)
				{
					throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.EwsDownloadingAttachmentItemNotFound, "Attachment not found.");
				}
				if (getAttachmentResponse.ErrorCode == ServiceError.ErrorInvalidIdMalformed)
				{
					throw new MiddleTierBadRequestException(DelveApiErrorCode.EwsDownloadingAttachmentMalformedId, "Message or attachment ID format is invalid.");
				}
			}
			if (attachments.Count > 1)
			{
				throw new AmbiguousMatchException("Recieved more than one attachment responses while expecting only one.");
			}
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.EwsDownloadingAttachmentError, "Attachment could not be found.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7698246u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while downloading attachment: {0}, InnerException: {1}", ex, ex.InnerException);
			if (ex is MiddleTierException)
			{
				throw;
			}
			CheckEwsInnerException(ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not download the attachment. Unexpected error occured.");
		}
		finally
		{
			ULS.SendTraceTag(7698247u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Fetching attachment finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public async Task<HttpResponseMessage> GetPersonProfileImage(string userEmailAddress, ProfileImageSize size)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		string exchangePictureSize = MapExchangePictureSize(size);
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}ews/exchange.asmx/s/GetUserPhoto?email={1}&size={2}", new object[3] { serviceProvider.ExchangeServerUrl, userEmailAddress, exchangePictureSize });
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
				requestMessage.Headers.Add("Accept", "image/*");
				IHttpClient client = serviceProvider.CreateExchangeHttpClient(apiContext);
				return await client.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8714394u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to fetch user's profile image: {0}", ex);
				if (ex is MiddleTierException || ex is HttpResponseException)
				{
					throw;
				}
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to fetch user's profile image.");
			}
		}
		finally
		{
			ULS.SendTraceTag(8714395u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "GetPersonProfileImage finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public void SetDelveInitUserConfigurationValue(string key, string value)
	{
		SetUserConfigurationValue(key, value, WellKnownFolderName.Root, "Delve.InitialisationUserConfigurationClass");
	}

	public bool TryFetchDelveInitUserConfigurationValues(IList<string> keys, out Dictionary<string, string> operationResult)
	{
		return TryFetchUserConfigurationValues(keys, WellKnownFolderName.Root, "Delve.InitialisationUserConfigurationClass", out operationResult);
	}

	public bool RegisterDevice(DeviceRegistrationData deviceData)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			ExchangeService exchangeService = serviceProvider.GetExchangeService();
			FolderId folderId = FindPaceFolderId(exchangeService);
			if (folderId == null)
			{
				ULS.SendTraceTag(8938116u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "PACE folder not found. User is not on valid checkpoint or default folder is missing.");
				return false;
			}
			ULS.SendTraceTag(8938117u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Creating message in folder {0}.", folderId);
			EmailMessage emailMessage = new EmailMessage(exchangeService);
			emailMessage.Subject = "DelveDeviceId";
			emailMessage.Body = new JavaScriptSerializer().Serialize(deviceData);
			emailMessage.ItemClass = "IPM.Configuration.PACE.PushNotificationSubscription";
			EmailMessage item = emailMessage;
			ServiceResponseCollection<ServiceResponse> serviceResponseCollection = exchangeService.CreateItems(new Collection<EmailMessage> { item }, folderId, MessageDisposition.SaveOnly, null);
			return serviceResponseCollection.OverallResult == ServiceResult.Success;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8714396u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while creating message: {0}", ex.InnerException);
			if (ex is MiddleTierException)
			{
				throw;
			}
			CheckEwsInnerException(ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not create the message item. Unexpected error occured. Error: {0}", ex);
		}
		finally
		{
			ULS.SendTraceTag(8714397u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "RegisterDevice finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public bool SendShareMessage(ShareMailData mailData)
	{
		Stopwatch stopwatch = new Stopwatch();
		try
		{
			ExchangeService exchangeService = serviceProvider.GetExchangeService();
			EmailMessage emailMessage = new EmailMessage(exchangeService);
			emailMessage.Subject = mailData.DocumentTitle;
			emailMessage.Body = new MessageBody(BodyType.HTML, mailData.MessageBody);
			emailMessage.ToRecipients.AddRange(mailData.RecipientEmailsList);
			int index = 0;
			emailMessage.Attachments.AddFileAttachment("EmailFooterImage.png", mailData.AppstoreImageBytes);
			emailMessage.Attachments[index].IsInline = true;
			emailMessage.Attachments[index++].ContentId = "EmailFooterImage.png";
			if (mailData.ImageBytes != null && mailData.ImageBytes.Length > 0)
			{
				emailMessage.Attachments.AddFileAttachment("DocumentPreview.jpg", mailData.ImageBytes);
				emailMessage.Attachments[index].IsInline = true;
				emailMessage.Attachments[index++].ContentId = "DocumentPreview.jpg";
			}
			if (mailData.SendersMugshot != null && mailData.SendersMugshot.Length > 0)
			{
				emailMessage.Attachments.AddFileAttachment("Mugshot.jpg", mailData.SendersMugshot);
				emailMessage.Attachments[index].IsInline = true;
				emailMessage.Attachments[index++].ContentId = "Mugshot.jpg";
			}
			emailMessage.SendAndSaveCopy();
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17584132u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while creating message: {0}", ex.InnerException);
			if (ex is MiddleTierException)
			{
				throw;
			}
			CheckEwsInnerException(ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not create the message item. Unexpected error occured. Error: {0}", ex);
		}
		finally
		{
			ULS.SendTraceTag(17584133u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Message copied to sent folder {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public string GetNotificationData(string itemId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			ExchangeService exchangeService = serviceProvider.GetExchangeService();
			ULS.SendTraceTag(9304002u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Getting message with id '{0}'.", itemId);
			PropertySet propertySet = new PropertySet(BasePropertySet.IdOnly, ItemSchema.Body, ItemSchema.ItemClass);
			propertySet.RequestedBodyType = BodyType.Text;
			PropertySet propertySet2 = propertySet;
			Item item = Item.Bind(exchangeService, itemId, propertySet2);
			return item.ItemClass.Contains("IPM.PACE.Notification") ? ((string)item.Body) : string.Empty;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9304003u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while getting message: {0}, InnerException: {1}", ex, ex.InnerException);
			if (ex is MiddleTierException)
			{
				throw;
			}
			CheckEwsInnerException(ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not get the message item. Unexpected error occured. Error: {0}", ex);
		}
		finally
		{
			ULS.SendTraceTag(9304004u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetNotificationData finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public Task<SearchTagSuggestions> SearchEmailTagSuggestions(string queryText, int limit)
	{
		return ExecuteSoapRequest<SearchTagSuggestions>(SoapMethod.GetEmailTagSuggestions, EWSMessages.GetSuggestionsSOAPRequest(queryText, limit));
	}

	public Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetEmailsByTag(string queryText, int skip, int count)
	{
		return ExecuteSoapRequest<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>>(SoapMethod.GetEmailsByTag, EWSMessages.GetSearchResultEmailsSOAPRequest(queryText, skip, count));
	}

	public Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetAllTagsForEmail(List<string> itemIds)
	{
		string itemsToBind = itemIds.Aggregate(null, (string current, string item) => current + "<t:ItemId Id=\"itemId\" />\n".Replace("itemId", item));
		return ExecuteSoapRequest<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>>(SoapMethod.GetTagsForEmailSOAPRequest, EWSMessages.GetTagsForEmailSOAPRequest(itemsToBind));
	}

	public Task<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> AddTagToEmail(string itemId, string changeKey, string tag)
	{
		string userPrincipalName = apiContext.UserPrincipalName;
		return ExecuteSoapRequest<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>(SoapMethod.AddTagToEmail, EWSMessages.AddTagToEmailSOAPRequest(itemId, changeKey, tag, userPrincipalName, DateTime.UtcNow.ToString("s") + "Z"));
	}

	public Task<OutOfOfficeStatus> GetUserOutOfOfficeStatus(string emailAddress)
	{
		string userPrincipalName = apiContext.UserPrincipalName;
		return ExecuteSoapRequest<OutOfOfficeStatus>(SoapMethod.GetUserOofSettings, EWSMessages.GetUserOofSettings(userPrincipalName, emailAddress));
	}

	public Task<IList<CalendarAvailability>> GetUserCalendarAvailability(string emailAddress, DateTimeOffset startTimeInUtc, DateTimeOffset endTimeInUtc)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			string calendarAvailabilitySOAPRequest = EWSMessages.GetCalendarAvailabilitySOAPRequest(emailAddress, TimeZoneInfo.Utc.Id, startTimeInUtc.ToString("yyyy-MM-ddTHH:mm:ss"), endTimeInUtc.ToString("yyyy-MM-ddTHH:mm:ss"));
			return ExecuteSoapRequest<IList<CalendarAvailability>>(SoapMethod.GetUserCalenderAvailabilityEvents, calendarAvailabilitySOAPRequest);
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException)
			{
				throw;
			}
			ULS.SendTraceTag(19772944u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while getting calendar availability.Exception stack trace: {0}", ex.StackTrace);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.GetUserCalendarAvailabilityFailed, "Could not get the user's calendar availability");
		}
		finally
		{
			ULS.SendTraceTag(19772945u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "{0} finished in {1} ms", "GetUserCalenderAvailabilityEvents", stopwatch.ElapsedMilliseconds);
		}
	}

	private async Task<T> ExecuteSoapRequest<T>(SoapMethod soapMethod, string soapMessage) where T : class
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			using HttpResponseMessage response = await ExecuteHttpRequest(soapMessage).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				XDocument xDocument = XDocument.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
				XDocument xmlResponse = xDocument;
				switch (soapMethod)
				{
				case SoapMethod.GetEmailTagSuggestions:
					return ExtractTagSuggestions(xmlResponse) as T;
				case SoapMethod.GetEmailsByTag:
				case SoapMethod.GetEmailsFromPerson:
					return ExtractSearchResultEmail(xmlResponse) as T;
				case SoapMethod.GetTagsForEmailSOAPRequest:
					return ExtractTagsForEmail(xmlResponse) as T;
				case SoapMethod.AddTagToEmail:
					return ExtractEmail(xmlResponse) as T;
				case SoapMethod.GetUserOofSettings:
					return ExtractUserOutOfOfficeStatus(xmlResponse) as T;
				case SoapMethod.GetUserCalenderAvailabilityEvents:
					return ExtractUserCalendarAvailabilityEventsFromSoapResponse(xmlResponse) as T;
				default:
					return null;
				}
			}
			if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.EwsAuthorizationError, "Failed to authorize with the Exchange server.");
			}
			string content = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			ULS.SendTraceTag(9304006u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "{0} failed with response code {1}. Response received: {2}.", soapMethod, response.StatusCode, content);
			string message = string.Format(CultureInfo.InvariantCulture, "{0} failed with response code {1}.", new object[2] { soapMethod, response.StatusCode });
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.EwsExecuteSoapRequestFailed, message);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9304007u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while getting suggestions: {0}, InnerException: {1}", ex, ex.InnerException);
			if (ex is MiddleTierException)
			{
				throw;
			}
			CheckEwsInnerException(ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not execute {0}. Unexpected error occured. Error: {1}", soapMethod, ex);
		}
		finally
		{
			ULS.SendTraceTag(9304008u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "{0} finished in {1} ms", soapMethod, stopwatch.ElapsedMilliseconds);
		}
	}

	public async Task<HttpResponseMessage> GetPreviewAsync(string attachmentId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}/owa/service.svc/s/GetAttachmentPreview?id={1}", new object[2]
		{
			serviceProvider.ExchangeServerUrl,
			WebUtility.UrlEncode(attachmentId)
		});
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
				requestMessage.Headers.Add("Accept", "image/*");
				IHttpClient client = serviceProvider.CreateExchangeHttpClient(apiContext);
				return await client.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8714398u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not fetch document preview: {0}", ex);
				if (ex is MiddleTierException || ex is HttpResponseException)
				{
					throw;
				}
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to fetch document preview.");
			}
		}
		finally
		{
			ULS.SendTraceTag(8714399u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "GetPreviewAsync finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	private async Task<HttpResponseMessage> ExecuteHttpRequest(string soapMessage)
	{
		using HttpRequestMessage requestMessage = new HttpRequestMessage(requestUri: new Uri(serviceProvider.ExchangeServerUrl, serviceProvider.EwsApiEndpoint), method: HttpMethod.Post)
		{
			Content = new StringContent(soapMessage, Encoding.UTF8, "text/xml")
		};
		requestMessage.Headers.Add("Accept", "text/xml");
		IHttpClient client = serviceProvider.CreateExchangeHttpClient(apiContext);
		return await client.SendAsync(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> ExtractTagsForEmail(XDocument xmlResponse)
	{
		IEnumerable<XElement> enumerable = xmlResponse.Descendants(MessageNamespace + "GetItemResponseMessage");
		IList<XElement> list = (enumerable as IList<XElement>) ?? enumerable.ToList();
		List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> list2 = new List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>(list.Count());
		foreach (XElement item in list)
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.Email email = new Microsoft.Office.Server.Search.DelveApi.DataModel.Email();
			email.ItemId = GetXElementAttribute(item, TypesNamespace, "ItemId", "Id");
			string xElementValue = GetXElementValue(item, TypesNamespace, "Hashtags");
			email.Hashtags = ((xElementValue != null) ? (from x in xElementValue.Split('#')
				where !string.IsNullOrEmpty(x)
				select x).ToArray() : new string[0]);
			list2.Add(email);
		}
		return list2;
	}

	private static List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> ExtractSearchResultEmail(XDocument xmlResponse)
	{
		IEnumerable<XElement> enumerable = xmlResponse.Descendants(TypesNamespace + "Item");
		IList<XElement> list = (enumerable as IList<XElement>) ?? enumerable.ToList();
		List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> list2 = new List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>(list.Count());
		foreach (XElement item in list)
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.Email email = new Microsoft.Office.Server.Search.DelveApi.DataModel.Email();
			DateTime.TryParse(GetXElementValue(item, TypesNamespace, "DateTimeReceived"), out var result);
			bool.TryParse(GetXElementValue(item, TypesNamespace, "HasAttachments"), out var result2);
			email.ItemId = GetXElementAttribute(item, TypesNamespace, "ItemId", "Id");
			email.ChangeKey = GetXElementAttribute(item, TypesNamespace, "ItemId", "ChangeKey");
			email.ConversationId = GetXElementAttribute(item, TypesNamespace, "ConversationId", "Id");
			email.Subject = GetXElementValue(item, TypesNamespace, "Subject");
			email.Timestamp = result;
			email.Importance = GetXElementValue(item, TypesNamespace, "Importance");
			email.HasAttachment = result2;
			email.Preview = GetXElementValue(item, TypesNamespace, "Preview");
			email.ItemClass = GetXElementValue(item, TypesNamespace, "ItemClass");
			email.DisplayTo = GetXElementValue(item, TypesNamespace, "DisplayTo");
			email.DisplayCc = GetXElementValue(item, TypesNamespace, "DisplayCc");
			XElement xElement = item.Descendants(TypesNamespace + "From").FirstOrDefault();
			if (xElement != null)
			{
				email.FromName = GetXElementValue(item, TypesNamespace, "Name");
				email.FromEmail = GetXElementValue(item, TypesNamespace, "EmailAddress");
			}
			list2.Add(email);
		}
		return list2;
	}

	private static Microsoft.Office.Server.Search.DelveApi.DataModel.Email ExtractEmail(XDocument xmlResponse)
	{
		IEnumerable<XElement> enumerable = xmlResponse.Descendants(TypesNamespace + "Message");
		IList<XElement> list = (enumerable as IList<XElement>) ?? enumerable.ToList();
		XElement element = list[0];
		Microsoft.Office.Server.Search.DelveApi.DataModel.Email email = new Microsoft.Office.Server.Search.DelveApi.DataModel.Email();
		email.ItemId = GetXElementAttribute(element, TypesNamespace, "ItemId", "Id");
		email.ChangeKey = GetXElementAttribute(element, TypesNamespace, "ItemId", "ChangeKey");
		return email;
	}

	private static SearchTagSuggestions ExtractTagSuggestions(XDocument xmlResponse)
	{
		XElement xElement = xmlResponse.Descendants(MessageNamespace + "SearchSuggestions").FirstOrDefault();
		SearchTagSuggestions searchTagSuggestions = new SearchTagSuggestions();
		if (xElement == null)
		{
			return searchTagSuggestions;
		}
		searchTagSuggestions.TDSuggestionsBatchId = GetXElementValue(xElement, TypesNamespace, "TDSuggestionsBatchId");
		searchTagSuggestions.TDSuggestionsInstanceId = GetXElementValue(xElement, TypesNamespace, "TDSuggestionsInstanceId");
		searchTagSuggestions.Suggestions = new List<Microsoft.Office.Server.Search.DelveApi.DataModel.Suggestion>();
		foreach (XElement item in xElement.Descendants(TypesNamespace + "Suggestion"))
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.Suggestion suggestion = new Microsoft.Office.Server.Search.DelveApi.DataModel.Suggestion();
			suggestion.SuggestedQuery = GetXElementValue(item, TypesNamespace, "SuggestedQuery");
			suggestion.TDSuggestionId = GetXElementValue(item, TypesNamespace, "TDSuggestionId");
			if (suggestion.SuggestedQuery != null)
			{
				searchTagSuggestions.Suggestions.Add(suggestion);
			}
		}
		ULS.SendTraceTag(9304005u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Retrieved tag suggestions with TDSuggestionsBatchId '{0}' and TDSuggestionsInstanceId '{1}' containing '{2}' suggestions.", searchTagSuggestions.TDSuggestionsBatchId, searchTagSuggestions.TDSuggestionsInstanceId, searchTagSuggestions.Suggestions.Count);
		return searchTagSuggestions;
	}

	private OutOfOfficeStatus ExtractUserOutOfOfficeStatus(XDocument xmlResponse)
	{
		XElement xElement = xmlResponse.Descendants(TypesNamespace + "OutOfOffice").FirstOrDefault();
		OutOfOfficeStatus outOfOfficeStatus = new OutOfOfficeStatus();
		try
		{
			if (xElement != null)
			{
				XElement xElement2 = xElement.Descendants(TypesNamespace + "ReplyBody").FirstOrDefault();
				if (xElement2 != null)
				{
					string xElementValue = GetXElementValue(xElement2, TypesNamespace, "Message");
					if (!string.IsNullOrEmpty(xElementValue))
					{
						outOfOfficeStatus.OutOfOfficeState = OutOfOfficeStateType.Enabled;
						xElementValue = OutOfOfficeHtmlToTextRegex.Replace(xElementValue, string.Empty).Trim();
						outOfOfficeStatus.InternalReplyMessage = WebUtility.HtmlDecode(xElementValue);
						XElement xElement3 = xElement.Descendants(TypesNamespace + "Duration").FirstOrDefault();
						if (xElement3 != null)
						{
							outOfOfficeStatus.OutOfOfficeState = OutOfOfficeStateType.Scheduled;
							outOfOfficeStatus.DurationStartTimeUtc = DateTimeOffset.Parse(GetXElementValue(xElement3, TypesNamespace, "StartTime"));
							outOfOfficeStatus.DurationEndTimeUtc = DateTimeOffset.Parse(GetXElementValue(xElement3, TypesNamespace, "EndTime"));
						}
					}
					else
					{
						outOfOfficeStatus.OutOfOfficeState = OutOfOfficeStateType.Disabled;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(19772946u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ExchangeDataProvider.ExtractUserOutOfOfficeStatus.NoOofStatusFound");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19772947u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to parse users out of office status.", ex, ex.InnerException);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.OutOfOfficeStatusParsingFailed, "Out of office status response parsing failed. Unexpected error occured.");
		}
		return outOfOfficeStatus;
	}

	private static IList<CalendarAvailability> ExtractUserCalendarAvailabilityEventsFromSoapResponse(XDocument xmlResponse)
	{
		IEnumerable<XElement> enumerable = xmlResponse.Descendants(TypesNamespace + "CalendarEvent");
		IList<XElement> list = (enumerable as IList<XElement>) ?? enumerable.ToList();
		IList<CalendarAvailability> list2 = new List<CalendarAvailability>(enumerable.Count());
		foreach (XElement item in list)
		{
			CalendarAvailability calendarAvailability = new CalendarAvailability();
			DateTimeOffset.TryParse(GetXElementValue(item, TypesNamespace, "StartTime"), null, DateTimeStyles.AssumeUniversal, out var result);
			calendarAvailability.StartTime = result;
			DateTimeOffset.TryParse(GetXElementValue(item, TypesNamespace, "EndTime"), null, DateTimeStyles.AssumeUniversal, out var result2);
			calendarAvailability.EndTime = result2;
			calendarAvailability.FreeBusyStatus = (DelveLegacyFreeBusyStatus)Enum.Parse(typeof(LegacyFreeBusyStatus), GetXElementValue(item, TypesNamespace, "BusyType"));
			list2.Add(calendarAvailability);
		}
		return list2;
	}

	private static string GetXElementValue(XElement element, XNamespace nameSpace, string elementName)
	{
		return element.Descendants(nameSpace + elementName).FirstOrDefault()?.Value;
	}

	private static string GetXElementAttribute(XElement element, XNamespace nameSpace, string elementName, string attributeName)
	{
		return element.Descendants(nameSpace + elementName).FirstOrDefault()?.Attribute(attributeName).Value;
	}

	private static string[] RecipientsToEmailArray(EmailAddressCollection recipientsColl)
	{
		if (recipientsColl != null && recipientsColl.Count > 0)
		{
			return recipientsColl.Select((EmailAddress item) => item.Address).ToArray();
		}
		return new List<string>().ToArray();
	}

	private string[] RecipientsToImageUriArray(EmailAddressCollection recipientsColl)
	{
		if (recipientsColl != null && recipientsColl.Count > 0)
		{
			ProfileUrlBuilder builder = new ProfileUrlBuilder(apiContext);
			return recipientsColl.Select((EmailAddress item) => builder.BuildProfileImageUrl(item.Address, ProfileImageSize.Small)).ToArray();
		}
		return new List<string>().ToArray();
	}

	private string[] AttachmentCollectionToIdArray(AttachmentCollection attachmentCollection)
	{
		if (attachmentCollection != null && attachmentCollection.Count > 0)
		{
			return attachmentCollection.Select((Attachment item) => item.Id).ToArray();
		}
		return new string[0];
	}

	private static FolderId FindPaceFolderId(ExchangeService service)
	{
		FolderView folderView = new FolderView(1);
		folderView.PropertySet = new PropertySet(BasePropertySet.IdOnly) { FolderSchema.DisplayName };
		folderView.Traversal = FolderTraversal.Shallow;
		FolderView view = folderView;
		SearchFilter searchFilter = new SearchFilter.IsEqualTo(FolderSchema.DisplayName, "PACE");
		return service.FindFolders(WellKnownFolderName.Root, searchFilter, view).FirstOrDefault()?.Id;
	}

	private bool TryFetchUserConfigurationObject(FolderId targetFolderId, string itemClass, out UserConfiguration configuration)
	{
		ExchangeService exchangeService = serviceProvider.GetExchangeService();
		try
		{
			configuration = UserConfiguration.Bind(exchangeService, itemClass, targetFolderId, UserConfigurationProperties.Dictionary);
			return true;
		}
		catch (ServiceResponseException ex)
		{
			ULS.SendTraceTag(16848960u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Could not bind to UserConfiguration: {0}", ex.Message);
			configuration = null;
			return false;
		}
	}

	private bool TryFetchUserConfigurationValues(IList<string> keys, FolderId targetFolderId, string itemClass, out Dictionary<string, string> operationResults)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			operationResults = new Dictionary<string, string>();
			if (!TryFetchUserConfigurationObject(targetFolderId, itemClass, out var configuration))
			{
				return false;
			}
			foreach (string key in keys)
			{
				object value;
				bool flag = configuration.Dictionary.TryGetValue(key, out value);
				operationResults.Add(key, flag ? ((string)value) : null);
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16848961u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while reading UserConfiguration values: {0}, InnerException: {1}", ex, ex.InnerException);
			if (ex is MiddleTierException)
			{
				throw;
			}
			CheckEwsInnerException(ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not read UserConfiguration values. Unexpected error occured. Error: {0}", ex.Message);
		}
		finally
		{
			ULS.SendTraceTag(16848962u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "TryFetchUserConfigurationValues finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	private void SetUserConfigurationValue(string key, string value, FolderId targetFolderId, string itemClass)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			ExchangeService exchangeService = serviceProvider.GetExchangeService();
			if (!TryFetchUserConfigurationObject(targetFolderId, itemClass, out var configuration))
			{
				configuration = new UserConfiguration(exchangeService);
				configuration.Dictionary.Add(key, value);
				configuration.Save(itemClass, targetFolderId);
				return;
			}
			configuration.Dictionary[key] = value;
			if (configuration.IsDirty)
			{
				configuration.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16848963u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Error while setting UserConfiguration value for '{0}': {1}, InnerException: {2}", key, ex, ex.InnerException);
			if (ex is MiddleTierException)
			{
				throw;
			}
			CheckEwsInnerException(ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Could not set UserConfiguration value for '{0}'. Unexpected error occured. Error: {1}", key, ex.Message);
		}
		finally
		{
			ULS.SendTraceTag(16848964u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SetUserConfigurationValue({0}, ...) finished in {1} ms", key, stopwatch.ElapsedMilliseconds);
		}
	}

	private static RetentionPolicyTag GetRetentionPolicyTag(ExchangeService service)
	{
		GetUserRetentionPolicyTagsResponse userRetentionPolicyTags = service.GetUserRetentionPolicyTags();
		if (userRetentionPolicyTags.RetentionPolicyTags.Any())
		{
			return (from retentionTag in userRetentionPolicyTags.RetentionPolicyTags
				where retentionTag.RetentionAction.Equals(RetentionActionType.DeleteAndAllowRecovery) || retentionTag.RetentionAction.Equals(RetentionActionType.MoveToDeletedItems) || retentionTag.RetentionAction.Equals(RetentionActionType.PermanentlyDelete)
				orderby retentionTag.RetentionPeriod
				select retentionTag).FirstOrDefault();
		}
		return null;
	}

	private static void CheckEwsInnerException(Exception ex)
	{
		if (ex.InnerException != null && ex.InnerException is WebException { Status: WebExceptionStatus.ProtocolError, Response: HttpWebResponse response } && (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden))
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.EwsAuthorizationError, "Failed to authorize with the Exchange server.");
		}
	}

	private static string MapExchangePictureSize(ProfileImageSize size)
	{
		return size switch
		{
			ProfileImageSize.Small => "HR48x48", 
			ProfileImageSize.Medium => "HR240x240", 
			ProfileImageSize.Large => "HR648x648", 
			ProfileImageSize.Default => "HR240x240", 
			_ => "HR240x240", 
		};
	}
}
