using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Log;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Praise;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

[RoutePrefix("_vti_bin/DelveApi.ashx")]
public class DelveApiController : ApiController
{
	private DelveApiExecutor executor;

	private IDelveApiContext apiContext;

	private IDataAccessFactory dataAccessFactory;

	internal IDataAccessFactory DataAccessFactory
	{
		set
		{
			dataAccessFactory = value;
			apiContext = dataAccessFactory.CreateDelveApiContext();
		}
	}

	public DelveApiController()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_ControllerContructor", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			DataAccessFactory = new DataAccessFactory(HttpContext.Current);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("attachments")]
	[VersionedRoute("{version}/attachments")]
	public virtual object GetExchangeAttachmentById([FromUri] int version, [FromUri] string attachmentId = null)
	{
		return executor.GetExchangeAttachmentById(version, attachmentId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("people/profileimage")]
	[VersionedRoute("{version}/people/profileimage")]
	public Task<HttpResponseMessage> GetPersonProfileImage([FromUri] int version, [FromUri] string token = null, [FromUri] string userId = null, [FromUri] string size = null, [FromUri] bool disablePlaceholders = false)
	{
		return executor.GetPersonProfileImage(version, token, userId, size, disablePlaceholders);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("people/me/profileimage")]
	[VersionedRoute("{version}/people/me/profileimage")]
	public Task<HttpResponseMessage> SetPersonProfileImage([FromUri] int version, [FromBody] string base64StringImage)
	{
		byte[] image = Convert.FromBase64String(base64StringImage);
		return executor.SetPersonProfileImage(version, image);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userId}")]
	[VersionedRoute("{version}/people/{userId}")]
	public virtual Task<object> GetUserById([FromUri] int version, [FromUri] string userId, [FromUri] string expand = null, [FromUri] bool resolveExtraEmails = false, [FromUri] bool fetchFromAad = false)
	{
		return executor.GetUserById(version, userId, expand, resolveExtraEmails, fetchFromAad);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/settings/delveflags")]
	[VersionedRoute("{version}/people/me/settings/delveflags")]
	public Task<bool> SetUserProfileSettings([FromUri] int version, [FromBody] int flags)
	{
		return executor.SetDelveSettingsFlags(version, flags);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/me/settings/isgraphenabled")]
	[VersionedRoute("{version}/people/me/settings/isgraphenabled")]
	public Task<bool> GetOfficeGraphEnabled([FromUri] int version)
	{
		return executor.GetOfficeGraphEnabled(version);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/settings/isgraphenabled")]
	[VersionedRoute("{version}/people/me/settings/isgraphenabled")]
	public Task<int> SetOfficeGraphEnabled([FromUri] int version, [FromBody] bool enabled)
	{
		return executor.SetOfficeGraphEnabled(version, enabled);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/me/settings/graphprivacy")]
	[VersionedRoute("{version}/people/me/settings/graphprivacy")]
	public Task<object> GetOfficeGraphPrivacySettings([FromUri] int version)
	{
		return executor.GetOfficeGraphPrivacySettings(version);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/settings/graphprivacy")]
	[VersionedRoute("{version}/people/me/settings/graphprivacy")]
	public Task<object> SetOfficeGraphPrivacySettings([FromUri] int version, [FromBody] bool activitySharingDisabledForUser)
	{
		return executor.SetOfficeGraphPrivacySettings(version, activitySharingDisabledForUser);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/properties")]
	[VersionedRoute("{version}/people/me/properties")]
	public Task<List<ProfileProperty>> SetDelveProfileProperties([FromUri] int version, [FromBody] ProfileProperty[] properties)
	{
		return executor.UpdateProfileProperties(version, properties);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/properties/multivalue/{propertyName}/values/add")]
	[VersionedRoute("{version}/people/me/properties/multivalue/{propertyName}/values/add")]
	public Task<List<ProfilePropertyValue>> AddPropertyMultiValue([FromUri] int version, [FromUri] string propertyName, [FromBody] ProfilePropertyValue[] values)
	{
		return executor.AddPropertyMultiValue(version, propertyName, values);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/properties/multivalue/{propertyName}/values/delete")]
	[VersionedRoute("{version}/people/me/properties/multivalue/{propertyName}/values/delete")]
	public Task<List<ProfilePropertyValue>> DeletePropertyMultiValue([FromUri] int version, [FromUri] string propertyName, [FromBody] ProfilePropertyValue[] values)
	{
		return executor.DeletePropertyMultiValue(version, propertyName, values);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("people/me/properties/policies")]
	[VersionedRoute("{version}/people/me/properties/policies")]
	public Task<ProfileViewEditPolicies> GetProfilePropertyPolicies([FromUri] int version)
	{
		return executor.GetProfilePropertyPolicies(version);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("people/me/properties/taxonomysuggestions")]
	[VersionedRoute("{version}/people/me/properties/taxonomysuggestions")]
	public Task<IList<ProfilePropertySuggestions>> GetTaxonomySuggestions([FromUri] int version, [FromUri] string propertyName, [FromUri] string startPhrase)
	{
		return executor.GetTaxonomySuggestions(version, propertyName, startPhrase);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("people/me/properties/taxonomic")]
	[VersionedRoute("{version}/people/me/properties/taxonomic")]
	public Task<TaxonomicProperties> GetTaxonomicProperties([FromUri] int version)
	{
		return executor.GetTaxonomicProperties(version);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{emailAddress}/oofstatus")]
	[VersionedRoute("{version}/people/{emailAddress}/oofstatus")]
	public Task<OutOfOfficeStatus> GetUserOutOfOfficeStatus([FromUri] int version, [FromUri] string emailAddress)
	{
		return executor.GetUserOutOfOfficeStatusAsync(version, emailAddress);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{emailAddress}/calendar/availability")]
	[VersionedRoute("{version}/people/{emailAddress}/calendar/availability")]
	public Task<IList<CalendarAvailability>> GetUserCalendarAvailability([FromUri] int version, [FromUri] string emailAddress, [FromUri] DateTimeOffset startTimeInUtc, [FromUri] DateTimeOffset endTimeInUtc)
	{
		return executor.GetUserCalendarAvailabilityAsync(version, emailAddress, startTimeInUtc, endTimeInUtc);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/mru")]
	[VersionedRoute("{version}/people/me/mru")]
	public Task<bool> ModifyPersonMru([FromUri] int version, [FromBody] PersonMru personMru)
	{
		return executor.HandlePersonMruActions(version, personMru);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{actorId}/peers")]
	[VersionedRoute("{version}/people/{actorId}/peers")]
	public Task<object> GetPeers([FromUri] int version, [FromUri] string actorId, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string expand = null)
	{
		return executor.GetPeers(version, actorId, top, skip, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{actorId}/directs")]
	[VersionedRoute("{version}/people/{actorId}/directs")]
	public Task<object> GetDirects([FromUri] int version, [FromUri] string actorId, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string expand = null)
	{
		return executor.GetDirects(version, actorId, top, skip, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{actorId}/managers")]
	[VersionedRoute("{version}/people/{actorId}/managers")]
	public Task<object> GetManagers([FromUri] int version, [FromUri] string actorId, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string expand = null)
	{
		return executor.GetManagers(version, actorId, top, skip, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{actorId}/workingwith")]
	[VersionedRoute("{version}/people/{actorId}/workingwith")]
	public Task<object> GetWorkingWith([FromUri] int version, [FromUri] string actorId, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string expand = null)
	{
		return executor.GetWorkingWith(version, actorId, top, skip, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{actorId}/commoncolleagues")]
	[VersionedRoute("{version}/people/{actorId}/commoncolleagues")]
	public Task<object> GetCommonColleagues([FromUri] int version, [FromUri] string actorId, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string expand = null)
	{
		return executor.GetCommonColleagues(version, actorId, top, skip, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{actorId}/relatedpeople")]
	[VersionedRoute("{version}/people/{actorId}/relatedpeople")]
	public Task<object> GetRelatedPeople([FromUri] int version, [FromUri] string actorId, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string expand = null, [FromUri] string excludeTypes = null)
	{
		return executor.GetRelatedPeople(version, actorId, top, skip, expand, excludeTypes);
	}

	[CustomJsonSerializer(SerializeInternalProperties = true)]
	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userId}/profiledata")]
	[VersionedRoute("{version}/people/{userId}/profiledata")]
	public Task<object> GetDelveProfileData([FromUri] int version, [FromUri] string userId, [FromUri] string expand)
	{
		return executor.GetDelveProfileData(version, userId, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userId}/profiledata/customproperties")]
	[VersionedRoute("{version}/people/{userId}/profiledata/customproperties")]
	public Task<List<ProfileCustomProperty>> GetDelveProfileCustomProperties([FromUri] int version, [FromUri] string userId)
	{
		return executor.GetDelveProfileCustomProperties(version, userId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userId}/full")]
	[VersionedRoute("{version}/people/{userId}/full")]
	public Task<UserFullProperties> GetDelveProfilePrimary([FromUri] int version, [FromUri] string userId)
	{
		return executor.GetDelveProfilePrimary(version, userId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userId}/core")]
	[VersionedRoute("{version}/people/{userId}/core")]
	public Task<User> GetDelveProfilePrimaryCore([FromUri] int version, [FromUri] string userId)
	{
		return executor.GetDelveProfilePrimaryCore(version, userId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userId}/core/managers")]
	[VersionedRoute("{version}/people/{userId}/core/managers")]
	public Task<List<User>> GetDelveProfileManagers([FromUri] int version, [FromUri] string userId)
	{
		return executor.GetDelveProfileManagers(version, userId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userId}/core/directs")]
	[VersionedRoute("{version}/people/{userId}/core/directs")]
	public Task<List<User>> GetDelveProfileDirects([FromUri] int version, [FromUri] string userId)
	{
		return executor.GetDelveProfileDirects(version, userId);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/profile/settings")]
	[VersionedRoute("{version}/people/me/profile/settings")]
	public bool SetPersonProfileSettings([FromUri] int version, [FromBody] ProfileSettings settings)
	{
		return executor.SetPersonProfileSettings(version, settings);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userName}/profile/settings")]
	[VersionedRoute("{version}/people/{userName}/profile/settings")]
	public Task<ProfileSettings> GetPersonProfileSettings([FromUri] int version, [FromUri] string userName)
	{
		return executor.GetPersonProfileSettings(version, userName);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("people/me/profile/backgroundphoto")]
	[VersionedRoute("{version}/people/me/profile/backgroundphoto")]
	public bool SetPersonProfileBackgroundPhoto([FromUri] int version, [FromBody] byte[] photo)
	{
		return executor.SetPersonProfileBackgroundPhoto(version, photo);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/{userName}/profile/backgroundphoto")]
	[VersionedRoute("{version}/people/{userName}/profile/backgroundphoto")]
	public HttpResponseMessage GetPersonProfileBackgroundPhoto([FromUri] int version, [FromUri] string userName)
	{
		return executor.GetPersonProfileBackgroundPhoto(version, userName);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("people/tagged")]
	[VersionedRoute("{version}/people/tagged")]
	public Task<object> GetPeopleForActivityTags([FromUri] int version, [FromUri] string activityTagIds, [FromUri] string top = null, [FromUri] string skip = null)
	{
		return executor.GetPeopleForActivityTagsAsync(version, activityTagIds, top, skip);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("userprofile/delveflags/{flag}")]
	[VersionedRoute("{version}/userprofile/delveflags/{flag}")]
	public Task<bool> GetUserProfileSettings([FromUri] int version, [FromUri] int flag)
	{
		return executor.GetUserProfileSettings(version, flag);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("userprofile/delveflags/{flag}")]
	[VersionedRoute("{version}/userprofile/delveflags/{flag}")]
	public Task<bool> SetUserProfileSettings([FromUri] int version, [FromUri] int flag, [FromBody] bool flagValue)
	{
		return executor.SetUserProfileSettings(version, flag, flagValue);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("userprofile/haslegacyblog")]
	[VersionedRoute("{version}/userprofile/haslegacyblog")]
	public Task<bool> GetHasLegacyBlog([FromUri] int version, [FromUri] string oneDriveUrl)
	{
		return executor.GetHasLegacyBlog(version, oneDriveUrl);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("search/tags")]
	[VersionedRoute("{version}/search/tags")]
	public Task<object> ActivityTagSearch([FromUri] int version, [FromUri] string queryText = null, [FromUri] string top = null)
	{
		return executor.ActivityTagSearchAsync(version, queryText, top);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("userprofile/isblogenabled")]
	[VersionedRoute("{version}/userprofile/isblogenabled")]
	public Task<bool> GetIsBlogEnabled([FromUri] int version, [FromUri] string sharePointSiteUrl)
	{
		return executor.GetIsBlogEnabled(version, sharePointSiteUrl);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("boards")]
	[VersionedRoute("boards/{actorId}")]
	[VersionedRoute("boards/{actorId}/{boardName}")]
	[VersionedRoute("{version}/boards")]
	[VersionedRoute("{version}/boards/{actorId}")]
	[VersionedRoute("{version}/boards/{actorId}/{boardName}")]
	public Task<object> GetBoards([FromUri] int version, [FromUri] string actorId = "me", [FromUri] string boardName = null, [FromUri] string expand = null, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string extraProperties = null, [FromUri] string activityTagIds = null, [FromUri] string queryFilter = null, [FromUri] string excludeTypes = null, [FromUri] string includeTypes = null, [FromUri] string email = null, [FromUri] string loggedInUserEmails = null)
	{
		return executor.GetBoardsAsync(version, actorId, boardName, expand, top, skip, extraProperties, activityTagIds, queryFilter, excludeTypes, includeTypes, email, loggedInUserEmails);
	}

	[CustomJsonSerializer(WrapObjectToPreventJsonHijacking = true)]
	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("documents/modifiedby")]
	[VersionedRoute("{version}/documents/modifiedby")]
	public Task<IList<ContentItem>> GetModifiedByUsers([FromUri] int version, [FromUri] string actorIds = null, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string extraProperties = null, [FromUri] string excludeTypes = null, [FromUri] string expand = null)
	{
		return executor.GetModifiedByUsers(version, actorIds, top, skip, extraProperties, excludeTypes, expand);
	}

	[DelveApiExceptionFilter]
	[HttpDelete]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("boards/me/favorites")]
	[VersionedRoute("{version}/boards/me/favorites")]
	public Task<bool> DeleteFavorites([FromUri] int version, [FromBody] string documentUrl)
	{
		return executor.ModifyFavorites(version, documentUrl, addFavorite: false);
	}

	[DelveApiExceptionFilter]
	[HttpPut]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("boards/me/favorites")]
	[VersionedRoute("{version}/boards/me/favorites")]
	public Task<bool> AddFavorites([FromUri] int version, [FromBody] string documentUrl)
	{
		return executor.ModifyFavorites(version, documentUrl, addFavorite: true);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("search/people")]
	[VersionedRoute("{version}/search/people")]
	public Task<object> PeopleSearch([FromUri] int version, [FromUri] string queryText, [FromUri] string excludeIds = null, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string lcid = null)
	{
		return executor.PeopleSearchAsync(version, queryText, excludeIds, top, skip, lcid);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("search/documents")]
	[VersionedRoute("{version}/search/documents")]
	public Task<object> DocumentsSearch([FromUri] int version, [FromUri] string queryText, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string lcid = null, [FromUri] string extraProperties = null, [FromUri] string excludeTypes = null, [FromUri] string expand = null)
	{
		return executor.DocumentsSearchAsync(version, queryText, top, skip, lcid, extraProperties, excludeTypes, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("license/isdelveenabled")]
	[VersionedRoute("{version}/license/isdelveenabled")]
	public Task<object> GetDelveEnabled([FromUri] int version)
	{
		return executor.GetDelveEnabledAsync(version);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("license/privacysettings")]
	[VersionedRoute("{version}/license/privacysettings")]
	public UserPrivacySettings GetDelvePrivacySettings([FromUri] int version)
	{
		return executor.GetDelvePrivacySettings(version);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("groups")]
	[VersionedRoute("{version}/groups")]
	public virtual Task<object> GetGroupById([FromUri] int version, [FromUri] string groupId)
	{
		return executor.GetGroupById(version, groupId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("groups/joinedGroups")]
	[VersionedRoute("{version}/groups/joinedGroups")]
	public virtual Task<object> GetAllUserGroups([FromUri] int version, [FromUri] string userId, [FromUri] string top = null)
	{
		return executor.GetAllUserGroups(version, userId, top);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("groups")]
	[VersionedRoute("{version}/groups")]
	public virtual Task<object> GetGroupsByName([FromUri] int version, [FromUri] string startsWith, [FromUri] string top = null)
	{
		return executor.GetGroupsByName(version, startsWith, top);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("groups/isowner")]
	[VersionedRoute("{version}/groups/isowner")]
	public virtual Task<bool> IsUserGroupOwner([FromUri] int version, [FromUri] string groupId, [FromUri] string userId)
	{
		return executor.IsUserGroupOwner(version, groupId, userId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("groups/membership")]
	[VersionedRoute("{version}/groups/membership")]
	public virtual Task<bool> IsUserGroupMember([FromUri] int version, [FromUri] string groupId, [FromUri] string userId)
	{
		return executor.IsUserGroupMember(version, groupId, userId);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("groups/membership")]
	[VersionedRoute("{version}/groups/membership")]
	public virtual Task<bool> AddUserToGroup([FromUri] int version, [FromUri] string groupId, [FromUri] string userId)
	{
		return executor.AddUserToGroup(version, groupId, userId);
	}

	[DelveApiExceptionFilter]
	[HttpDelete]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("groups/membership")]
	[VersionedRoute("{version}/groups/membership")]
	public virtual Task<bool> RemoveUserFromGroup([FromUri] int version, [FromUri] string groupId, [FromUri] string userId)
	{
		return executor.RemoveUserFromGroup(version, groupId, userId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("groups/documents")]
	[VersionedRoute("{version}/groups/documents")]
	public virtual Task<object> GetGroupDocuments([FromUri] int version, [FromUri] string documentsUrl, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string extraProperties = null, [FromUri] string excludeTypes = null, [FromUri] string expand = null, [FromUri] bool includePrivate = false)
	{
		return executor.GetGroupDocuments(version, documentsUrl, top, skip, extraProperties, excludeTypes, expand, includePrivate);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("tags")]
	[VersionedRoute("{version}/tags")]
	public Task<object> GetActivityTagsForDocuments([FromUri] int version, [FromUri] string documentIds = null)
	{
		return executor.GetActivityTagsForDocuments(version, documentIds);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("tags/lookup")]
	[VersionedRoute("{version}/tags/lookup")]
	public Task<object> GetActivityTagByTitle([FromUri] int version, [FromUri] string title, [FromUri] bool onlyFollowed = false)
	{
		return executor.GetActivityTagByTitle(version, title, onlyFollowed);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("tags/followed")]
	[VersionedRoute("{version}/tags/followed")]
	public Task<object> GetFollowedActivityTags([FromUri] int version, [FromUri] string top)
	{
		return executor.GetFollowedActivityTags(version, top);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("tags/workingon")]
	[VersionedRoute("{version}/tags/workingon")]
	public Task<object> GetWorkingOnActivityTags([FromUri] int version, [FromUri] string userId, [FromUri] string top = null)
	{
		return executor.GetWorkingOnActivityTags(version, userId, top);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("signals/elevated")]
	[VersionedRoute("{version}/signals/elevated")]
	public Task<bool> SendElevatedSignal([FromUri] int version, RequestSignal requestSignal)
	{
		return executor.SendElevatedSignalAsync(version, requestSignal);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("signals/shown")]
	[VersionedRoute("{version}/signals/shown")]
	public Task<bool> SendShownSignal([FromUri] int version, RequestSignal requestSignal)
	{
		return executor.SendShownSignalAsync(version, requestSignal);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("signals/clicked")]
	[VersionedRoute("{version}/signals/clicked")]
	public Task<bool> SendClickedSignal([FromUri] int version, RequestSignal requestSignal)
	{
		return executor.SendClickedSignalAsync(version, requestSignal);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("signals/feedconsumed")]
	[VersionedRoute("{version}/signals/feedconsumed")]
	public Task<bool> SendFeedConsumedSignal([FromUri] int version)
	{
		return executor.SendFeedConsumedSignal(version);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("signals/batch")]
	[VersionedRoute("{version}/signals/batch")]
	public Task<bool> SendSignalBatch([FromUri] int version, RequestSignal[] requestSignals)
	{
		return executor.SendSignalBatchAsync(version, requestSignals);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateHeader]
	[VersionedRoute("yammer/commentcounts")]
	[VersionedRoute("{version}/yammer/commentcounts")]
	public Task<object> GetYammerCommentCounts([FromUri] int version, [FromBody] YammerCommentCountRequest yammerCommentCountRequest)
	{
		return executor.GetYammerCommentCounts(version, yammerCommentCountRequest.Urls);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("yammer/enabled")]
	[VersionedRoute("{version}/yammer/enabled")]
	public Task<bool> GetYammerEnabled([FromUri] int version)
	{
		return executor.GetYammerEnabled(version);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateHeader]
	[VersionedRoute("log/basicevents")]
	[VersionedRoute("{version}/log/basicevents")]
	public void Log([FromUri] int version, [FromBody] LogEntry[] logRequest)
	{
		executor.ProcessLogs(logRequest);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("praise/{userName}/all")]
	[VersionedRoute("{version}/praise/{userName}/all")]
	public Task<PraiseItem[]> GetAllPraise([FromUri] int version, [FromUri] string userName, [FromUri] DateTime? startDate = null, [FromUri] DateTime? endDate = null, [FromUri] bool includePostedBy = false)
	{
		return executor.GetPraiseAsync(version, userName, PraiseDirection.Given | PraiseDirection.Received, startDate, endDate);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("praise/{userName}/given")]
	[VersionedRoute("{version}/praise/{userName}/given")]
	public Task<PraiseItem[]> GetGivenPraise([FromUri] int version, [FromUri] string userName, [FromUri] DateTime? startDate = null, [FromUri] DateTime? endDate = null, [FromUri] bool includePostedBy = false)
	{
		return executor.GetPraiseAsync(version, userName, PraiseDirection.Given, startDate, endDate);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("praise/{userName}/received")]
	[VersionedRoute("{version}/praise/{userName}/received")]
	public Task<PraiseItem[]> GetReceivedPraise([FromUri] int version, [FromUri] string userName, [FromUri] DateTime? startDate = null, [FromUri] DateTime? endDate = null, [FromUri] bool includePostedBy = false)
	{
		return executor.GetPraiseAsync(version, userName, PraiseDirection.Received, startDate, endDate);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("praise/{userName}")]
	[VersionedRoute("{version}/praise/{userName}")]
	public Task<PraiseItem> PostPraise([FromUri] int version, [FromUri] string userName, [FromBody] PraisePost praise, [FromUri] bool skipEmailNotification = false)
	{
		return executor.PostPraiseAsync(version, userName, praise.BadgeId, praise.Message, skipEmailNotification);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("praise/{praiseId}/like")]
	[VersionedRoute("{version}/praise/{praiseId}/like")]
	public Task<PraiseItem> LikePraise([FromUri] int version, [FromUri] Guid praiseId)
	{
		return executor.SetPraiseLikeUnlikeAsync(version, praiseId, PraiseLikeChange.Like);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("praise/{praiseId}/unlike")]
	[VersionedRoute("{version}/praise/{praiseId}/unlike")]
	public Task<PraiseItem> UnlikePraise([FromUri] int version, [FromUri] Guid praiseId)
	{
		return executor.SetPraiseLikeUnlikeAsync(version, praiseId, PraiseLikeChange.Unlike);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("documents")]
	[VersionedRoute("{version}/documents")]
	public Task<object> GetDocuments([FromUri] int version, [FromUri] string documentIds = null, [FromUri] string paths = null, [FromUri] string uniqueIds = null, [FromUri] string extraProperties = null)
	{
		return executor.GetDocuments(version, documentIds, paths, uniqueIds, extraProperties);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("documents/recommended")]
	[VersionedRoute("{version}/documents/recommended")]
	public Task<IList<ContentItem>> GetDocumentRecommendations([FromUri] int version, [FromUri] string path = null, [FromUri] string documentIdToExclude = null, [FromUri] string top = null, [FromUri] string skip = null, [FromUri] string extraProperties = null, [FromUri] string excludeTypes = null, [FromUri] string expand = null)
	{
		return executor.GetDocumentRecommendations(version, path, documentIdToExclude, top, skip, extraProperties, excludeTypes, expand);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader(RequirePlatformHeader = false)]
	[VersionedRoute("documents/preview")]
	[VersionedRoute("{version}/documents/preview")]
	public Task<HttpResponseMessage> GetDocumentPreview([FromUri] int version, [FromUri] string siteId = null, [FromUri] string webId = null, [FromUri] string uniqueId = null, [FromUri] string token = null, [FromUri] string docId = null, [FromUri] string index = null, [FromUri] string resolution = null, [FromUri] string listItemId = null, [FromUri] string path = null)
	{
		return executor.GetDocumentPreviewAsync(version, siteId, webId, uniqueId, docId, token, listItemId, index, resolution, path);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("tags/suggestions")]
	[VersionedRoute("{version}/tags/suggestions")]
	public Task<object> GetTagSuggestions([FromUri] int version, [FromUri] string queryText, [FromUri] int limit)
	{
		return executor.GetActivityTagSuggestionsAsync(version, queryText, limit);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("tags/searchsuggestions")]
	[VersionedRoute("{version}/tags/searchsuggestions")]
	public Task<SearchTagSuggestions> GetTagSearchSuggestions([FromUri] int version, [FromUri] string queryText, [FromUri] int limit)
	{
		return executor.GetTagSearchSuggestionsAsync(version, queryText, limit);
	}

	[CustomJsonSerializer(WrapObjectToPreventJsonHijacking = true)]
	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("tags/taggedemails")]
	[VersionedRoute("{version}/tags/taggedemails")]
	public Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetTaggedEmails([FromUri] int version, [FromUri] string tag, [FromUri] int skip = 0, [FromUri] int count = 10)
	{
		return executor.GetTaggedEmailsAsync(version, tag, skip, count);
	}

	[CustomJsonSerializer(WrapObjectToPreventJsonHijacking = true)]
	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateHeader]
	[VersionedRoute("tags/emailtags")]
	[VersionedRoute("{version}/tags/emailtags")]
	public Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetAllTagsForEmails([FromUri] int version, [FromBody] List<string> emailItemIds)
	{
		return executor.GetAllTagsForEmails(version, emailItemIds);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateHeader]
	[VersionedRoute("tags/addtagtoemail")]
	[VersionedRoute("{version}/tags/addtagtoemail")]
	public Task<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> AddTagToEmail([FromUri] int version, [FromUri] string itemId, [FromUri] string changeKey, [FromBody] string tag)
	{
		return executor.AddTagToEmail(version, itemId, changeKey, tag);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[VersionedRoute("filepicker/getrecentdocs")]
	[VersionedRoute("{version}/filepicker/getrecentdocs")]
	public Task<object> GetSharePointMruData([FromUri] int version, [FromUri] string oneDrivepath)
	{
		return executor.GetSharePointMruData(version, oneDrivepath);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[VersionedRoute("filepicker/getlistviewid")]
	[VersionedRoute("{version}/filepicker/getlistviewid")]
	public Task<string> GetListDefaultViewId([FromUri] int version, [FromUri] string oneDrivepath, [FromUri] string listurl)
	{
		return executor.GetListDefaultViewId(version, oneDrivepath, listurl);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[VersionedRoute("filepicker/getlistdatastream")]
	[VersionedRoute("{version}/filepicker/getlistdatastream")]
	public Task<object> GetListDataStream([FromUri] int version, [FromUri] string oneDrivepath, [FromUri] string listurl, [FromUri] string view = null, [FromUri] string folder = null, [FromUri] string nexthref = null)
	{
		if (nexthref != null)
		{
			return executor.GetListDataStreamWithNextHref(version, oneDrivepath, listurl, nexthref);
		}
		return executor.GetListDataStream(version, oneDrivepath, listurl, view, folder);
	}

	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("notifications/register")]
	[VersionedRoute("{version}/notifications/register")]
	public bool RegisterDevice([FromUri] int version, [FromBody] DeviceRegistrationData deviceData)
	{
		return executor.RegisterDevice(version, deviceData);
	}

	[HttpPost]
	[ValidateHeader]
	[VersionedRoute("email/send/sharedocument")]
	[VersionedRoute("{version}/email/send/sharedocument")]
	public Task<bool> SendShareMessage([FromUri] int version, [FromBody] ShareMailData mailData)
	{
		return executor.SendShareMessageAsync(version, mailData);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateFormDigest]
	[ValidateHeader]
	[VersionedRoute("notifications/message")]
	[VersionedRoute("{version}/notifications/message")]
	public string GetNotificationData([FromUri] int version, [FromBody] string itemId)
	{
		return executor.GetNotificationData(version, itemId);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("weve/raw/{*queryParameters}")]
	[VersionedRoute("{version}/weve/raw/{*queryParameters}")]
	public virtual Task<HttpResponseMessage> GetWeveRawThroughProxy([FromUri] int version, [FromUri] string queryParameters, [FromUri] bool useDev = false)
	{
		return executor.GetWeveRawThroughProxy(version, queryParameters, useDev);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateHeader]
	[VersionedRoute("weve/raw/{*queryParameters}")]
	[VersionedRoute("{version}/weve/raw/{*queryParameters}")]
	public virtual Task<HttpResponseMessage> PostWeveRawThroughProxy([FromUri] int version, [FromUri] string queryParameters, [FromUri] bool useDev = false)
	{
		return executor.PostWeveRawThroughProxy(version, queryParameters, useDev);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("myanalytics")]
	[VersionedRoute("{version}/myanalytics")]
	public virtual Task<HttpResponseMessage> GetMyAnalyticsProxy([FromUri] int version)
	{
		return executor.GetMyAnalyticsThroughProxy(version);
	}

	[DelveApiExceptionFilter]
	[HttpPost]
	[ValidateHeader]
	[VersionedRoute("myanalytics")]
	[VersionedRoute("{version}/myanalytics")]
	public virtual Task<HttpResponseMessage> PostMyAnalyticsProxy([FromUri] int version)
	{
		return executor.PostMyAnalyticsThroughProxy(version);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("authtoken/loki")]
	[VersionedRoute("{version}/authtoken/loki")]
	public string GetLokiToken([FromUri] int version)
	{
		return executor.GetLokiToken(version);
	}

	[DelveApiExceptionFilter]
	[HttpGet]
	[ValidateHeader]
	[VersionedRoute("{*input}")]
	public string GetDefaultResponse([FromUri] int version, [FromUri] string input)
	{
		throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "Requested path not found.");
	}

	public override async Task<HttpResponseMessage> ExecuteAsync(HttpControllerContext controllerContext, CancellationToken cancellationToken)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_ControllerPreExecute", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			executor = new DelveApiExecutor(controllerContext, apiContext);
			executor.PreExecute();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		HttpResponseMessage responseMessage = await _003C_003En__FabricatedMethod3(controllerContext, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return executor.PostExecute(responseMessage);
	}

	public void ValidateHeader(HttpRequestMessage request, bool throwIfPlatformHeaderMissing)
	{
		apiContext.ValidateHeader(request, throwIfPlatformHeaderMissing);
	}

	[CompilerGenerated]
	private Task<HttpResponseMessage> _003C_003En__FabricatedMethod3(HttpControllerContext P_0, CancellationToken P_1)
	{
		return ((ApiController)this).ExecuteAsync(P_0, P_1);
	}
}
