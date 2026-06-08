using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal interface IExchangeDataProvider
{
	DelveAttachment GetAttachmentById(string attachmentId);

	Task<HttpResponseMessage> GetPreviewAsync(string attachmentId);

	Task<HttpResponseMessage> GetPersonProfileImage(string userEmailAddress, ProfileImageSize size);

	bool RegisterDevice(DeviceRegistrationData deviceData);

	bool SendShareMessage(ShareMailData messageData);

	void SetDelveInitUserConfigurationValue(string key, string value);

	bool TryFetchDelveInitUserConfigurationValues(IList<string> keys, out Dictionary<string, string> operationResult);

	string GetNotificationData(string itemId);

	Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetAllTagsForEmail(List<string> itemIds);

	Task<SearchTagSuggestions> SearchEmailTagSuggestions(string queryText, int limit);

	Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetEmailsByTag(string tag, int skip, int count);

	IList<User> GetRelatedPeople();

	Task<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> AddTagToEmail(string itemId, string changeKey, string tag);

	Task<OutOfOfficeStatus> GetUserOutOfOfficeStatus(string emailAddress);

	Task<IList<CalendarAvailability>> GetUserCalendarAvailability(string emailAddress, DateTimeOffset startTimeInUtc, DateTimeOffset endTimeInUtc);
}
