using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal sealed class UserProfileApplicationRestApi : SharePointRestApiBase, IUserProfileApplication
{
	private const string SharePointApiDelveSettingsFlag = "userprofile/delveflags/{0}";

	private const string SharePointApiSaveUserProfileSettings = "people/me/settings/delveflags";

	private const string SharePointApiOfficeGraphEnabledFlag = "people/me/settings/isgraphenabled";

	private const string SharePointApiPersonMru = "people/me/mru";

	private const string SharePointApiPersonProperties = "people/me/properties";

	private const string SharePointApiDeleteMultiValue = "people/me/properties/multivalue/{0}/delete";

	private const string SharePointApiAddMultiValue = "people/me/properties/multivalue/{0}/add";

	private const string SharePointApiYammerEnabled = "yammer/enabled";

	private const string SharePointPersonMagazinePrefix = "_api/SP.Publishing.PersonMagazine.";

	public const string SharePointPersonMagazineProfileData = "_api/SP.Publishing.PersonMagazine.GetPersonMagazineUserProfileDataForUser";

	public const string SharePointPersonMagazineProfileDirectsData = "_api/SP.Publishing.PersonMagazine.GetPersonMagazineUserProfileDirectsDataForUser";

	public const string SharePointProfileData = "_api/SP.Publishing.PersonMagazine.GetProfileDataForUser";

	public const string SharePointProfileProfilePrimary = "_api/SP.Publishing.PersonMagazine.GetPrimary";

	public const string SharePointProfileProfileManagers = "_api/SP.Publishing.PersonMagazine.GetManagers";

	public const string SharePointProfileProfileDirects = "_api/SP.Publishing.PersonMagazine.GetDirects";

	public const string SharePointProfileProfilePrimaryCore = "_api/SP.Publishing.PersonMagazine.GetPrimaryCore";

	public const string SharePointUserProfileCustomProperties = "_api/SP.Publishing.PersonMagazine.GetProfileCustomProperties";

	public const string SharePointProfileAccountNameQuery = "?accountName='{0}'";

	public const string SharePointUserProfile = "_api/SP.UserProfiles.PeopleManager/GetMyProperties";

	private const string SharePointProfileProfilePrimaryViewEditPolicies = "_api/SP.Publishing.PersonMagazine.GetViewEditPoliciesForPrimary";

	private const string SharePointProfileProfilePrimaryTaxonomicProperties = "_api/SP.Publishing.PersonMagazine.GetTaxonomicPropertiesForPrimary";

	private ProfileUrlBuilder profileUrlBuilder;

	protected override Func<HttpResponseMessage, Task<MiddleTierException>> SharePointInternalServerErrorHandler => async delegate(HttpResponseMessage response)
	{
		SPRestErrorWrapper.SPRestError error = (await HttpContentExtensions.ReadAsAsync<SPRestErrorWrapper>(response.Content).ConfigureAwait(continueOnCapturedContext: false)).Error;
		if (error.Code != null && error.Code.EndsWith("Microsoft.Office.Server.UserProfiles.UserNotFoundException"))
		{
			DelveApiErrorCode errorCode = DelveApiErrorCode.UserNotFound;
			if (response.RequestMessage.RequestUri.AbsolutePath.Contains("_api/SP.Publishing.PersonMagazine."))
			{
				errorCode = DelveApiErrorCode.ProfileUserNotFound;
			}
			return new MiddleTierNotFoundException(errorCode, "User not found");
		}
		if (response.RequestMessage.RequestUri.AbsolutePath.Contains("_api/SP.Publishing.PersonMagazine."))
		{
			if (response.StatusCode == HttpStatusCode.Unauthorized || (error.Code != null && error.Code.EndsWith("System.UnauthorizedAccessException")))
			{
				string message = ((error.Message != null) ? error.Message.Message : "Unauthorized");
				return new MiddleTierInternalServerErrorException(DelveApiErrorCode.UserProfileUnauthorized, true, message);
			}
			if (response.StatusCode == HttpStatusCode.Forbidden)
			{
				string message2 = ((error.Message != null) ? error.Message.Message : "Forbidden");
				return new MiddleTierInternalServerErrorException(DelveApiErrorCode.UserProfileForbidden, true, message2);
			}
		}
		return (MiddleTierException)null;
	};

	private ProfileUrlBuilder ProfileUrlBuider => profileUrlBuilder ?? (profileUrlBuilder = new ProfileUrlBuilder(apiContext));

	public UserProfileApplicationRestApi(IDelveApiContext apiContext, IHttpClient httpClient)
		: base(apiContext, httpClient, DelveApiErrorCode.UserProfileApplicationAuthorizationError, DelveApiErrorCode.UserProfileApplicationForbiddenError, DelveApiErrorCode.UserProfileApplicationFailed)
	{
	}

	public Task<bool> GetDelveSettingsFlag(int flag)
	{
		string query = string.Format(CultureInfo.InvariantCulture, "userprofile/delveflags/{0}", new object[1] { flag });
		return PerformSharePointGetRequestAsync<bool>(CreateRequestUri(query), "GetDelveSettingsFlag");
	}

	public Task<bool> SetDelveSettingsFlag(int flag, bool state)
	{
		string query = string.Format(CultureInfo.InvariantCulture, "userprofile/delveflags/{0}", new object[1] { flag });
		HttpContent content = new StringContent(state.ToString());
		return PerformSharePointPostRequestAsync<bool>(CreateRequestUri(query), content, "SetDelveSettingsFlag");
	}

	public Task<bool> SetDelveSettingsFlags(int flags)
	{
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)flags));
		return PerformSharePointPostRequestAsync<bool>(CreateRequestUri("people/me/settings/delveflags"), content, "SetDelveSettingsFlags");
	}

	public Task<int> SetOfficeGraphEnabled(bool enabled)
	{
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)enabled));
		return PerformSharePointPostRequestAsync<int>(CreateRequestUri("people/me/settings/isgraphenabled"), content, "SetOfficeGraphEnabled");
	}

	public Task<List<ProfileProperty>> UpdateProfileProperties(ProfileProperty[] properties)
	{
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)properties));
		return PerformSharePointPostRequestAsync<List<ProfileProperty>>(CreateRequestUri("people/me/properties"), content, "UpdateProfileProperties");
	}

	public Task<List<ProfilePropertyValue>> AddPropertyMultiValue(string propertyName, ProfilePropertyValue[] values)
	{
		string query = string.Format(CultureInfo.InvariantCulture, "people/me/properties/multivalue/{0}/add", new object[1] { propertyName });
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)values));
		return PerformSharePointPostRequestAsync<List<ProfilePropertyValue>>(CreateRequestUri(query), content, "AddPropertyMultiValue");
	}

	public Task<List<ProfilePropertyValue>> DeletePropertyMultiValue(string propertyName, ProfilePropertyValue[] valuesToRemove)
	{
		string query = string.Format(CultureInfo.InvariantCulture, "people/me/properties/multivalue/{0}/delete", new object[1] { propertyName });
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)valuesToRemove));
		return PerformSharePointPostRequestAsync<List<ProfilePropertyValue>>(CreateRequestUri(query), content, "DeletePropertyMultiValue");
	}

	public Task<TaxonomicProperties> GetTaxonomicProperties()
	{
		return PerformSharePointGetRequestAsync<TaxonomicProperties>(CreateRequestUri("_api/SP.Publishing.PersonMagazine.GetTaxonomicPropertiesForPrimary"), "GetTaxonomicProperties");
	}

	public Task<bool> AddToPersonMru(string name, string email)
	{
		return ModifyPersonMru(name, email, "AddToPersonMru");
	}

	public Task<bool> RemoveFromPersonMru(string name, string email)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("X-HTTP-Method-Override", "DELETE");
		NameValueCollection headers = nameValueCollection;
		return ModifyPersonMru(name, email, "RemoveFromPersonMru", headers);
	}

	public Task<bool> GetOfficeGraphEnabled()
	{
		return PerformSharePointGetRequestAsync<bool>(CreateRequestUri("people/me/settings/isgraphenabled"), "GetOfficeGraphEnabled");
	}

	public async Task<object> GetDelveProfileData(string userId, ProfileDataQueryOptions options)
	{
		object result;
		if (options.IsDirectOnly)
		{
			result = await MakeSharePointProfileQuery<object>(userId, "_api/SP.Publishing.PersonMagazine.GetPersonMagazineUserProfileDirectsDataForUser", TaggingUtilities.ReserveTag(8754584u), "SharePoint Get person magazine profile directs data REST call failed with exception: {0}.", "Failed to fetch Delve person magazine profile direct data.", "GetDelveProfileData").ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			if (!options.IsFullProfile)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "Invalid expand options: {0}.", string.Join(",", options.Expands));
			}
			result = await MakeSharePointProfileQuery<object>(userId, "_api/SP.Publishing.PersonMagazine.GetPersonMagazineUserProfileDataForUser", TaggingUtilities.ReserveTag(8754583u), "SharePoint Get person magazine profile full data REST call failed with exception: {0}.", "Failed to fetch Delve person magazine full profile data.", "GetDelveProfileData").ConfigureAwait(continueOnCapturedContext: false);
		}
		return ConvertImageUrlsToDMTUrls(result?.ToString());
	}

	public async Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty>> GetCustomPropertyData(string userId)
	{
		List<Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult.ProfileCustomProperty> listResult = new List<Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult.ProfileCustomProperty>((await MakeSharePointProfileQuery<JsonResponseWrapper<JsonArrayWrapper<Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult.ProfileCustomProperty>>>(userId, "_api/SP.Publishing.PersonMagazine.GetProfileCustomProperties", TaggingUtilities.ReserveTag(16848970u), "SharePoint Get custom property REST call failed with exception: {0}.", "Failed to fetch Delve custom property data.", "GetCustomPropertyData").ConfigureAwait(continueOnCapturedContext: false)).D.Array);
		return listResult.ConvertAll<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty>(ConvertCustomProperty);
	}

	private Task<bool> ModifyPersonMru(string name, string email, string method, NameValueCollection headers = null)
	{
		PersonMru personMru = new PersonMru();
		personMru.Name = name;
		personMru.Email = email;
		PersonMru personMru2 = personMru;
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)personMru2));
		HttpRequestExecutor<bool> sharePointRequestExecutor = GetSharePointRequestExecutor<bool>(headers, "ModifyPersonMru");
		return sharePointRequestExecutor.PerformPostRequestAsync(CreateRequestUri("people/me/mru"), content);
	}

	public async Task<User> GetUserAndOrganization(string userId, bool includeManagerChain, bool includeDirects, bool includePeers)
	{
		UserProfileDataContainer profileContainer = (await MakeSharePointProfileQuery<JsonResponseWrapper<UserProfileDataContainer>>(userId, "_api/SP.Publishing.PersonMagazine.GetPersonMagazineUserProfileDataForUser", TaggingUtilities.ReserveTag(9304023u), "SharePoint Get profile data REST call failed with exception: {0}.", "Failed to fetch Delve profile data.", "GetUserAndOrganization").ConfigureAwait(continueOnCapturedContext: false)).D;
		PersonMagazineUserProfileDataForUser profile = profileContainer.PersonMagazineUserProfileDataForUser;
		User user = CreateUserFromPersonMagazine(profile, includeManagerChain, includeDirects);
		if (includePeers && profile.ManagerChain != null && profile.ManagerChain.Results != null)
		{
			PersonMagazineUserProfile manager = profile.ManagerChain.Results.LastOrDefault();
			if (manager != null)
			{
				IList<User> peers = await GetUsersDirects(manager.Email).ConfigureAwait(continueOnCapturedContext: false);
				user.Peers = peers.Where((User x) => x.Email != user.Email).ToList();
			}
		}
		return user;
	}

	public async Task<IList<User>> GetUsersDirects(string userId)
	{
		UserProfileDataContainer profileContainer = (await MakeSharePointProfileQuery<JsonResponseWrapper<UserProfileDataContainer>>(userId, "_api/SP.Publishing.PersonMagazine.GetPersonMagazineUserProfileDirectsDataForUser", TaggingUtilities.ReserveTag(9304024u), "SharePoint Get profile data REST call failed with exception: {0}.", "Failed to fetch Delve profile data.", "GetUsersDirects").ConfigureAwait(continueOnCapturedContext: false)).D;
		ProfileDirectsData<PersonMagazineUserProfile> profile = profileContainer.PersonMagazineUserProfileDirectsDataForUser;
		return profile.DirectReports.Results.ConvertAll<User>(ConvertPersonMagazineUserProfileToUser<User>);
	}

	public async Task<DelveCultureData> GetDelveCultureData()
	{
		return DelveCultureDataJsonParser.ParseDelveCultureDataFromRestResponse(await MakeSharePointProfileQuery<string>(apiContext.UserName, "_api/SP.UserProfiles.PeopleManager/GetMyProperties", TaggingUtilities.ReserveTag(9304025u), "Get DelveCultureData REST call failed with exception: {0}.", "Failed to fetch SharePoint User DelveConfigData.", "GetDelveCultureData").ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<List<User>> GetDelveProfileManagers(string userId)
	{
		UserProfileDataContainer managersResultContainer = (await MakeSharePointProfileQuery<JsonResponseWrapper<UserProfileDataContainer>>(userId, "_api/SP.Publishing.PersonMagazine.GetManagers", TaggingUtilities.ReserveTag(9304027u), "SharePoint Get profile managers list REST call failed with exception: {0}.", "Failed to fetch Delve profile managers list data.", "GetDelveProfileManagers").ConfigureAwait(continueOnCapturedContext: false)).D;
		List<ProfileCoreProperties> managersResult = managersResultContainer.Managers.Results;
		return managersResult.ConvertAll<User>(ConvertProfileCorePropertiesToUser<User>);
	}

	public async Task<List<User>> GetDelveProfileDirects(string userId)
	{
		UserProfileDataContainer directsResultContainer = (await MakeSharePointProfileQuery<JsonResponseWrapper<UserProfileDataContainer>>(userId, "_api/SP.Publishing.PersonMagazine.GetDirects", TaggingUtilities.ReserveTag(9304028u), "SharePoint Get profile direct reports list REST call failed with exception: {0}.", "Failed to fetch Delve profile direct reports list data.", "GetDelveProfileDirects").ConfigureAwait(continueOnCapturedContext: false)).D;
		List<ProfileCoreProperties> directsResult = directsResultContainer.Directs.Results;
		return directsResult.ConvertAll<User>(ConvertProfileCorePropertiesToUser<User>);
	}

	public async Task<UserFullProperties> GetDelveProfilePrimary(string userId)
	{
		UserProfileDataContainer profileResultContainer = (await MakeSharePointProfileQuery<JsonResponseWrapper<UserProfileDataContainer>>(userId, "_api/SP.Publishing.PersonMagazine.GetPrimary", TaggingUtilities.ReserveTag(9304029u), "SharePoint Get primary profile REST call failed with exception: {0}.", "Failed to fetch Delve primary profile data.", "GetDelveProfilePrimary").ConfigureAwait(continueOnCapturedContext: false)).D;
		ProfileFullProperties profileResult = profileResultContainer.Primary;
		return ConvertProfileFullPropertiesToUserFullProperties(profileResult);
	}

	public async Task<User> GetDelveProfilePrimaryCore(string userId)
	{
		UserProfileDataContainer profileResultContainer = (await MakeSharePointProfileQuery<JsonResponseWrapper<UserProfileDataContainer>>(userId, "_api/SP.Publishing.PersonMagazine.GetPrimaryCore", TaggingUtilities.ReserveTag(9304030u), "SharePoint Get primary core profile REST call failed with exception: {0}.", "Failed to fetch Delve primary core profile data.", "GetDelveProfilePrimaryCore").ConfigureAwait(continueOnCapturedContext: false)).D;
		ProfileCoreProperties profileResult = profileResultContainer.PrimaryCore;
		return ConvertProfileCorePropertiesToUser<User>(profileResult);
	}

	public Task<bool> GetYammerEnabled()
	{
		return PerformSharePointGetRequestAsync<bool>(CreateRequestUri("yammer/enabled"), "GetYammerEnabled");
	}

	private async Task<TResult> MakeSharePointProfileQuery<TResult>(string userId, string queryPath, uint ulsExceptionTag, string ulsExceptionCompositeString, string exceptionMessage, [CallerMemberName] string memberName = "")
	{
		string profileQuery = GetSharePointProfileQuery(userId, queryPath);
		try
		{
			Uri queryUrl = new Uri(profileQuery);
			return await PerformSharePointGetRequestAsync<TResult>(queryUrl, memberName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(ulsExceptionTag, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, ulsExceptionCompositeString, ex);
			if (ex is MiddleTierException || ex is HttpResponseException)
			{
				throw;
			}
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, exceptionMessage);
		}
	}

	private string GetSharepointProfileDataPath(string userId, string dataPath)
	{
		string text = "";
		if (userId.ToLower() != "me")
		{
			text += string.Format(CultureInfo.InvariantCulture, dataPath, new object[1] { userId });
		}
		return text;
	}

	private string GetSharePointProfileQuery(string userId, string queryPath)
	{
		return base.SharePointServerUrl.Append(queryPath + GetSharepointProfileDataPath(userId, "?accountName='{0}'")).AbsoluteUri;
	}

	private Uri CreateRequestUri(string query)
	{
		return base.SharePointDelveApiServerUrl.Append(query);
	}

	public User CreateUserFromPersonMagazine(PersonMagazineUserProfileDataForUser profileData, bool includeManagerChain, bool includeDirects)
	{
		PersonMagazineUserProfile primary = profileData.Primary;
		User user = ConvertPersonMagazineUserProfileToUser<User>(primary);
		if (includeManagerChain)
		{
			user.Managers = profileData.ManagerChain.Results.ConvertAll<User>(ConvertPersonMagazineUserProfileToUser<User>);
		}
		if (includeDirects)
		{
			user.Directs = profileData.DirectReports.Results.ConvertAll<User>(ConvertPersonMagazineUserProfileToUser<User>);
		}
		return user;
	}

	private TUser ConvertPersonMagazineUserProfileToUser<TUser>(PersonMagazineUserProfile userProfile) where TUser : User, new()
	{
		if (userProfile == null)
		{
			return null;
		}
		string workEmail = ((userProfile.Email != userProfile.UserName) ? userProfile.Email : null);
		string profileImageAddress = ProfileUrlBuider.BuildProfileImageUrl(userProfile.Email, ProfileImageSize.Medium);
		TUser result = new TUser();
		string displayName = userProfile.DisplayName;
		result.FullName = displayName;
		string title = userProfile.Title;
		result.JobTitle = title;
		result.ProfileImageAddress = profileImageAddress;
		string userName = userProfile.UserName;
		result.Email = userName;
		string office = userProfile.Office;
		result.OfficeLocation = office;
		string departmentName = userProfile.DepartmentName;
		result.Department = departmentName;
		string lync = userProfile.Lync;
		result.SipAddress = lync;
		string phone = userProfile.Phone;
		result.WorkPhone = phone;
		result.WorkEmail = workEmail;
		return result;
	}

	private static TUser ConvertPersonIdentityToUser<TUser>(PersonIdentity userProfile) where TUser : User, new()
	{
		if (userProfile != null)
		{
			TUser result = new TUser();
			string displayName = userProfile.DisplayName;
			result.FullName = displayName;
			Guid? aadObjectId = MiddleTierUtils.TryParseGuid(userProfile.AadObjectId);
			result.AadObjectId = aadObjectId;
			string userName = userProfile.UserName;
			result.UserName = userName;
			return result;
		}
		return null;
	}

	private static Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileDateTime ConvertProfileDateTime(Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult.ProfileDateTime profileDateTime)
	{
		if (profileDateTime == null)
		{
			return null;
		}
		Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileDateTime profileDateTime2 = new Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileDateTime();
		profileDateTime2.DateTimeType = profileDateTime.DateTimeType;
		profileDateTime2.DateTimeValue = profileDateTime.DateTimeValue;
		return profileDateTime2;
	}

	private UserFullProperties ConvertProfileFullPropertiesToUserFullProperties(ProfileFullProperties userProfile)
	{
		if (userProfile == null)
		{
			return null;
		}
		string workEmail = ((userProfile.Email != userProfile.UserName) ? userProfile.Email : null);
		User assistant = ConvertPersonIdentityToUser<User>(userProfile.Assistant);
		UserFullProperties userFullProperties = ConvertProfileCorePropertiesToUser<UserFullProperties>(userProfile);
		userFullProperties.Department = userProfile.DepartmentName;
		userFullProperties.HasEditPermission = userProfile.HasEditPermission;
		userFullProperties.AboutMe = userProfile.AboutMe;
		userFullProperties.AboutMeTruncated = userProfile.AboutMeTruncated;
		userFullProperties.UserName = userProfile.UserName;
		userFullProperties.Email = userProfile.Email;
		userFullProperties.WorkEmail = workEmail;
		userFullProperties.SipAddress = userProfile.Lync;
		userFullProperties.WorkPhone = userProfile.Phone;
		userFullProperties.OfficeLocation = userProfile.Office;
		userFullProperties.PastProjects = userProfile.PastProjects;
		userFullProperties.Skills = userProfile.Skills;
		userFullProperties.Schools = userProfile.Schools;
		userFullProperties.Responsibilities = userProfile.Responsibilities;
		userFullProperties.Interest = userProfile.Interest;
		userFullProperties.OneDriveUrl = userProfile.OneDriveUrl;
		userFullProperties.PointPublishingPersonalSiteUrl = userProfile.PointPublishingPersonalSiteUrl;
		userFullProperties.Assistant = assistant;
		userFullProperties.MobilePhone = userProfile.MobilePhone;
		userFullProperties.Fax = userProfile.Fax;
		userFullProperties.HomePhone = userProfile.HomePhone;
		userFullProperties.BirthDate = ConvertProfileDateTime(userProfile.BirthDate);
		userFullProperties.HireDate = ConvertProfileDateTime(userProfile.HireDate);
		return userFullProperties;
	}

	private TUser ConvertProfileCorePropertiesToUser<TUser>(ProfileCoreProperties userProfile) where TUser : User, new()
	{
		if (userProfile == null)
		{
			return null;
		}
		TUser result = ConvertPersonIdentityToUser<TUser>(userProfile);
		string title = userProfile.Title;
		result.JobTitle = title;
		string profileImageAddress = ProfileUrlBuider.BuildProfileImageUrl(userProfile.UserName, ProfileImageSize.Medium);
		result.ProfileImageAddress = profileImageAddress;
		return result;
	}

	private Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty ConvertCustomProperty(Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult.ProfileCustomProperty rawCustomProperty)
	{
		switch (rawCustomProperty.PropertyType)
		{
		case "Person":
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.Person person = CreateCustomPropertyObject<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.Person>(rawCustomProperty);
			ProfileCoreProperties valueObject2 = rawCustomProperty.GetValueObject<ProfileCoreProperties>();
			person.Value = ConvertProfileCorePropertiesToUser<User>(valueObject2);
			return person;
		}
		case "date time":
		case "date":
		case "datenoyear":
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.DateTime dateTime = CreateCustomPropertyObject<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.DateTime>(rawCustomProperty);
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileDateTime profileDateTime = new Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileDateTime();
			profileDateTime.DateTimeValue = rawCustomProperty.GetValueObject<DateTime>();
			switch (rawCustomProperty.PropertyType)
			{
			case "date time":
				profileDateTime.DateTimeType = 1;
				break;
			case "date":
				profileDateTime.DateTimeType = 2;
				break;
			case "datenoyear":
				profileDateTime.DateTimeType = 3;
				break;
			}
			dateTime.Value = profileDateTime;
			return dateTime;
		}
		case "big integer":
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.BigInteger bigInteger = CreateCustomPropertyObject<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.BigInteger>(rawCustomProperty);
			bigInteger.Value = rawCustomProperty.GetValueObject<long>();
			return bigInteger;
		}
		case "integer":
		case "float":
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.Number number = CreateCustomPropertyObject<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.Number>(rawCustomProperty);
			number.Value = rawCustomProperty.GetValueObject<double>();
			return number;
		}
		case "boolean":
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.Boolean boolean = CreateCustomPropertyObject<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.Boolean>(rawCustomProperty);
			boolean.Value = rawCustomProperty.GetValueObject<bool>();
			return boolean;
		}
		case "MultiValueString":
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.MultiValueString multiValueString = CreateCustomPropertyObject<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.MultiValueString>(rawCustomProperty);
			JsonArrayWrapper<string> valueObject = rawCustomProperty.GetValueObject<JsonArrayWrapper<string>>();
			multiValueString.Value = valueObject.Array;
			return multiValueString;
		}
		default:
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.String obj = CreateCustomPropertyObject<Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty.String>(rawCustomProperty);
			obj.Value = rawCustomProperty.Value.ToString();
			obj.StringType = rawCustomProperty.PropertyType;
			return obj;
		}
		}
	}

	private static TObject CreateCustomPropertyObject<TObject>(Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult.ProfileCustomProperty rawCustomProperty) where TObject : Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileCustomProperty, new()
	{
		return new TObject
		{
			Name = rawCustomProperty.Name
		};
	}

	private string ConvertImageUrlsToDMTUrls(string jsonProfileData)
	{
		if (jsonProfileData == null)
		{
			return null;
		}
		try
		{
			JsonResponseWrapper<UserProfileDataContainer> jsonResponseWrapper = JsonConvert.DeserializeObject<JsonResponseWrapper<UserProfileDataContainer>>(jsonProfileData);
			if (jsonResponseWrapper == null || jsonResponseWrapper.D == null)
			{
				return jsonProfileData;
			}
			if (jsonResponseWrapper.D.PersonMagazineUserProfileDataForUser != null)
			{
				ChangeImageUrlsToDMTImageEndpoint(jsonResponseWrapper.D.PersonMagazineUserProfileDataForUser.ManagerChain);
				ChangeImageUrlsToDMTImageEndpoint(jsonResponseWrapper.D.PersonMagazineUserProfileDataForUser.Primary);
				ChangeImageUrlsToDMTImageEndpoint(jsonResponseWrapper.D.PersonMagazineUserProfileDataForUser.DirectReports);
			}
			if (jsonResponseWrapper.D.PersonMagazineUserProfileDirectsDataForUser != null)
			{
				ChangeImageUrlsToDMTImageEndpoint(jsonResponseWrapper.D.PersonMagazineUserProfileDirectsDataForUser.DirectReports);
			}
			return JsonConvert.SerializeObject((object)jsonResponseWrapper);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(20048027u), ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to parse or replace image urls. {0}", ex);
			return jsonProfileData;
		}
	}

	private void ChangeImageUrlsToDMTImageEndpoint(UserProfileCollection<PersonMagazineUserProfile> userCollection)
	{
		if (userCollection == null || userCollection.Count == 0)
		{
			return;
		}
		foreach (PersonMagazineUserProfile item in userCollection)
		{
			ChangeImageUrlsToDMTImageEndpoint(item);
		}
	}

	private void ChangeImageUrlsToDMTImageEndpoint(PersonMagazineUserProfile user)
	{
		if (user != null)
		{
			user.PictureUrl = ProfileUrlBuider.BuildProfileImageUrl(user.Email ?? user.UserName);
		}
	}

	private ProfileViewEditPolicies MapViewEditPolicies(ProfileViewEditPolicies policy)
	{
		ProfileViewEditPolicies profileViewEditPolicies = new ProfileViewEditPolicies();
		if (policy == null)
		{
			return profileViewEditPolicies;
		}
		profileViewEditPolicies.Schools = MapViewEditPolicy(policy.Schools);
		profileViewEditPolicies.AboutMe = MapViewEditPolicy(policy.AboutMe);
		profileViewEditPolicies.BirthDate = MapViewEditPolicy(policy.BirthDate);
		profileViewEditPolicies.Department = MapViewEditPolicy(policy.Department);
		profileViewEditPolicies.Fax = MapViewEditPolicy(policy.Fax);
		profileViewEditPolicies.DisplayName = MapViewEditPolicy(policy.DisplayName);
		profileViewEditPolicies.HireDate = MapViewEditPolicy(policy.HireDate);
		profileViewEditPolicies.HomePhone = MapViewEditPolicy(policy.HomePhone);
		profileViewEditPolicies.Interests = MapViewEditPolicy(policy.Interests);
		profileViewEditPolicies.Responsibilities = MapViewEditPolicy(policy.Responsibilities);
		profileViewEditPolicies.Schools = MapViewEditPolicy(policy.Schools);
		profileViewEditPolicies.MobilePhone = MapViewEditPolicy(policy.MobilePhone);
		profileViewEditPolicies.OfficeLocation = MapViewEditPolicy(policy.OfficeLocation);
		profileViewEditPolicies.Office = MapViewEditPolicy(policy.Office);
		profileViewEditPolicies.JobTitle = MapViewEditPolicy(policy.JobTitle);
		profileViewEditPolicies.PersonalSiteUrl = MapViewEditPolicy(policy.PersonalSiteUrl);
		profileViewEditPolicies.PictureUrl = MapViewEditPolicy(policy.PictureUrl);
		profileViewEditPolicies.Projects = MapViewEditPolicy(policy.Projects);
		profileViewEditPolicies.SipAddress = MapViewEditPolicy(policy.SipAddress);
		profileViewEditPolicies.Skills = MapViewEditPolicy(policy.Skills);
		profileViewEditPolicies.WorkPhone = MapViewEditPolicy(policy.WorkPhone);
		profileViewEditPolicies.WorkEmail = MapViewEditPolicy(policy.WorkEmail);
		profileViewEditPolicies.Email = MapViewEditPolicy(policy.Email);
		profileViewEditPolicies.OneDriveUrl = MapViewEditPolicy(policy.OneDriveUrl);
		return profileViewEditPolicies;
	}

	private ProfilePropertyViewEditPolicy MapViewEditPolicy(ProfilePropertyViewEditPolicy policy)
	{
		if (policy == null)
		{
			return null;
		}
		ProfilePropertyViewEditPolicy profilePropertyViewEditPolicy = new ProfilePropertyViewEditPolicy();
		profilePropertyViewEditPolicy.Privacy = policy.Privacy;
		profilePropertyViewEditPolicy.IsDisabled = policy.IsDisabled;
		profilePropertyViewEditPolicy.IsRequired = policy.IsRequired;
		profilePropertyViewEditPolicy.IsTaxonomic = policy.IsTaxonomic;
		profilePropertyViewEditPolicy.IsVisibleOnEditor = policy.IsVisibleOnEditor;
		profilePropertyViewEditPolicy.IsUserEditable = policy.IsUserEditable;
		profilePropertyViewEditPolicy.UserOverridePrivacy = policy.UserOverridePrivacy;
		return profilePropertyViewEditPolicy;
	}

	public async Task<ProfileViewEditPolicies> GetProfilePropertyPolicies()
	{
		UserProfileDataContainer profileResultContainer = (await MakeSharePointProfileQuery<JsonResponseWrapper<UserProfileDataContainer>>("me", "_api/SP.Publishing.PersonMagazine.GetViewEditPoliciesForPrimary", TaggingUtilities.ReserveTag(19772949u), "SharePoint fetch Delve primary profile view edit policies call failed with exception: {0}.", "Failed to fetch Delve primary profile view edit policies.", "GetProfilePropertyPolicies").ConfigureAwait(continueOnCapturedContext: false)).D;
		ProfileViewEditPolicies policiesResult = profileResultContainer.ViewEditPolicies;
		return MapViewEditPolicies(policiesResult);
	}
}
