using System.Globalization;
using System.Net;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class ProfileUrlBuilder
{
	private const string ProfileImageUrlTemplate = "{0}/people/profileimage?token={1}";

	private readonly IDelveApiContext apiContext;

	public ProfileUrlBuilder(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
	}

	public string BuildProfileImageUrl(string email, ProfileImageSize pictureSize = ProfileImageSize.Default)
	{
		string text = EncodeToken(email);
		string text2 = ((apiContext.Fabric != HostFabric.Ols && apiContext.ClientPlatform.IsAndroidOrIosMobileClient()) ? apiContext.ApiRootUrl.AbsoluteUri : apiContext.ApiRootUrl.AbsolutePath);
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}/people/profileimage?token={1}", new object[2] { text2, text });
		if (pictureSize != ProfileImageSize.Default)
		{
			text3 = text3 + "&size=" + MapUserPictureSize(pictureSize);
		}
		return text3;
	}

	public string EncodeToken(string email)
	{
		TargetPlatform profileImagesTargetPlatformOverride = apiContext.ProfileImagesTargetPlatformOverride;
		string buffer = string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[2] { profileImagesTargetPlatformOverride, email });
		return WebUtility.UrlEncode(MiddleTierUtils.CompressAndBase64EncodeString(buffer));
	}

	public string[] DecodeToken(string token)
	{
		if (string.IsNullOrEmpty(token))
		{
			return null;
		}
		string text = MiddleTierUtils.Base64DecodeAndDecompressString(WebUtility.UrlDecode(token));
		return text.Split(new char[1] { '|' }, 2);
	}

	public static string MapUserPictureSize(ProfileImageSize size)
	{
		return size switch
		{
			ProfileImageSize.Small => "S", 
			ProfileImageSize.Medium => "M", 
			ProfileImageSize.Large => "L", 
			ProfileImageSize.Default => string.Empty, 
			_ => string.Empty, 
		};
	}
}
