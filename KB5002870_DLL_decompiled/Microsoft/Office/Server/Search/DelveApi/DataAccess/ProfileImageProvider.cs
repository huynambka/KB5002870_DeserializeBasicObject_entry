using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal sealed class ProfileImageProvider
{
	private readonly IDelveApiContext apiContext;

	private IExchangeDataProvider ExchangeDataProvider => apiContext.DataAccessFactory.CreateExchangeDataProvider();

	private OfficeGraphDataProvider OfficeGraphDataProvider => apiContext.DataAccessFactory.CreateOfficeGraphDataProvider();

	private SharePointProfileProvider SharePointProfileProvider => new SharePointProfileProvider(apiContext.DataAccessFactory.CreateSharePointHttpClient(), apiContext);

	public ProfileImageProvider(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
	}

	public async Task<HttpResponseMessage> GetPersonProfileImage(string token, string email, string size, bool disablePlaceholders)
	{
		ProfileImageSize pictureSize = ConvertProfileImageSize(size);
		ProfileUrlBuilder profileUrlBuilder = new ProfileUrlBuilder(apiContext);
		string platform = null;
		string userId = null;
		if (token == null && email != null)
		{
			platform = apiContext.ProfileImagesTargetPlatformOverride.ToString();
			userId = email;
		}
		else if (token != null)
		{
			try
			{
				string[] array = profileUrlBuilder.DecodeToken(token);
				if (array != null && array.Length == 2)
				{
					platform = array[0];
					userId = array[1];
				}
			}
			catch (Exception)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.ProfileImageInvalidToken, "Invalid profile image token specified.");
			}
		}
		if (platform != null && userId != null)
		{
			try
			{
				if (string.Equals(platform, TargetPlatform.Ews.ToString(), StringComparison.InvariantCultureIgnoreCase))
				{
					return await ExchangeDataProvider.GetPersonProfileImage(userId, pictureSize).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (string.Equals(platform, TargetPlatform.Spo.ToString(), StringComparison.InvariantCultureIgnoreCase))
				{
					return await SharePointProfileProvider.GetPersonProfileImage(userId, pictureSize, disablePlaceholders).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (string.Equals(platform, TargetPlatform.OfficeGraph.ToString(), StringComparison.InvariantCultureIgnoreCase))
				{
					return await OfficeGraphDataProvider.GetPersonProfileImage(userId).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception ex2)
			{
				if (!disablePlaceholders)
				{
					HttpResponseException ex3 = (HttpResponseException)(object)((ex2 is HttpResponseException) ? ex2 : null);
					if (ex3 != null && ex3.Response != null)
					{
						switch (ex3.Response.StatusCode)
						{
						case HttpStatusCode.NotModified:
							throw;
						default:
							ULS.SendTraceTag(17106973u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Profile image request failed, returning placeholder. Exception: {0}", ex2);
							break;
						case HttpStatusCode.NotFound:
							break;
						}
					}
					return GetPlaceholderImage(pictureSize);
				}
				throw;
			}
		}
		throw new MiddleTierBadRequestException(DelveApiErrorCode.ProfileImageInvalidToken, "Invalid profile image token specified.");
	}

	public Task<HttpResponseMessage> SetPersonProfileImage(byte[] image)
	{
		if (image == null)
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString(null, "image");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, message);
		}
		return OfficeGraphDataProvider.SetPersonProfileImage(image);
	}

	private static HttpResponseMessage GetPlaceholderImage(ProfileImageSize pictureSize)
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
		HttpResponseHeaders headers = httpResponseMessage.Headers;
		headers.Date = DateTimeOffset.UtcNow;
		headers.CacheControl = new CacheControlHeaderValue
		{
			Private = true,
			MaxAge = DelveConstants.CacheControlMaxAgeForImages,
			SharedMaxAge = DelveConstants.CacheControlMaxAgeForImages
		};
		httpResponseMessage.Content = new ByteArrayContent(ProfileImagePlaceholders.GetImage(pictureSize));
		httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
		return httpResponseMessage;
	}

	private ProfileImageSize ConvertProfileImageSize(string size)
	{
		if (string.IsNullOrEmpty(size))
		{
			return ProfileImageSize.Default;
		}
		return size.ToUpper() switch
		{
			"L" => ProfileImageSize.Large, 
			"M" => ProfileImageSize.Medium, 
			"S" => ProfileImageSize.Small, 
			_ => ProfileImageSize.Default, 
		};
	}
}
