using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal;

internal class SPSharingLinkParsedParameters
{
	private string m_authKey;

	internal string AuthKey => m_authKey;

	internal string EmailAddress { get; private set; }

	internal SPSharingLinkHandler.ErrorReason ParsingError { get; private set; }

	internal DateTime ExpirationTime { get; private set; }

	internal string GuestAccessToken { get; private set; }

	internal bool IsForceDownloadUrl { get; private set; }

	internal bool IsFolder { get; private set; }

	internal bool IsFormsEnabledLink { get; private set; }

	internal bool IsPreAuthUrl { get; private set; }

	internal bool IsReadWrite { get; private set; }

	internal bool IsShareByLinkRequest { get; private set; }

	internal bool IsShareTokenEnabledLink { get; private set; }

	internal SharingLinkKind LinkKind { get; private set; }

	internal SPShareByLinkHelper.SharingType SharingType { get; private set; }

	internal int TokenSchemaRevision { get; private set; }

	internal string UniqueIdString { get; private set; }

	internal Uri Url { get; private set; }

	internal string UserId { get; private set; }

	internal SPSharingLinkObjectParam SharedObject { get; private set; }

	internal SPSharingLinkObjectParam LinkTarget { get; private set; }

	internal SPSharingLinkParsedParameters()
	{
		Url = null;
		IsShareByLinkRequest = false;
		LinkKind = SharingLinkKind.Uninitialized;
		SharingType = SPShareByLinkHelper.SharingType.Default;
		ExpirationTime = DateTime.MinValue;
		ParsingError = SPSharingLinkHandler.ErrorReason.Unknown;
	}

	internal SPSharingLinkHandler.ErrorReason ParseFrom(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		Url = context.Request.Url;
		NameValueCollection queryString = context.Request.QueryString;
		ParsingError = Initialize(queryString);
		return ParsingError;
	}

	internal SPSharingLinkHandler.ErrorReason ParseFrom(Uri url)
	{
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		Url = url;
		NameValueCollection parsedQueryString = ((!string.IsNullOrEmpty(url.Query)) ? HttpUtility.ParseQueryString(url.Query) : new NameValueCollection());
		ParsingError = Initialize(parsedQueryString);
		return ParsingError;
	}

	private SPSharingLinkHandler.ErrorReason Initialize(NameValueCollection parsedQueryString)
	{
		Guid objectUniqueId = Guid.Empty;
		SPSharedObjectType objectType = SPSharedObjectType.Unknown;
		string text = parsedQueryString["docid"];
		string text2 = parsedQueryString["folderid"];
		string text3 = parsedQueryString["download"];
		string text4 = parsedQueryString["expiration"];
		string value = parsedQueryString["authurl"];
		string text5 = parsedQueryString["rev"];
		string text6 = parsedQueryString["share"];
		EmailAddress = parsedQueryString["email"];
		m_authKey = parsedQueryString["authkey"];
		GuestAccessToken = parsedQueryString["guestaccesstoken"];
		IsForceDownloadUrl = !string.IsNullOrEmpty(text3) && text3.Equals("1", StringComparison.OrdinalIgnoreCase);
		UserId = parsedQueryString["userid"];
		if (string.IsNullOrEmpty(GuestAccessToken) && string.IsNullOrEmpty(AuthKey) && string.IsNullOrEmpty(text6))
		{
			ULS.SendTraceTag(23696514u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkParsedParameters.Initialize: Not a ShareByLink request - missing access token, share token, or authkey");
			return SPSharingLinkHandler.ErrorReason.NoGuestAccessToken;
		}
		if (!string.IsNullOrEmpty(text6))
		{
			IsShareTokenEnabledLink = true;
			if (!SPShareTokenConverter.GetValuesFromShareToken(text6, out objectType, out objectUniqueId, out m_authKey))
			{
				ULS.SendTraceTag(23696515u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkParsedParameters.Initialize: Not a ShareByLink request - share token is invalid");
				return SPSharingLinkHandler.ErrorReason.InvalidShareToken;
			}
			SharedObject = new SPSharingLinkObjectParam(objectType, objectUniqueId);
		}
		else
		{
			if (!string.IsNullOrWhiteSpace(GuestAccessToken) && GuestAccessToken.Contains(" "))
			{
				ULS.SendTraceTag(23696516u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: GuestAccessToken is partially decoded, fixing up decoding on GuestAccessToken.");
				GuestAccessToken = GuestAccessToken.Replace(" ", "+");
			}
			if (!string.IsNullOrEmpty(text))
			{
				UniqueIdString = text;
				objectType = SPSharedObjectType.File;
			}
			else
			{
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(23696517u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Invalid URL format - missing unique id");
					return SPSharingLinkHandler.ErrorReason.NoUniqueID;
				}
				UniqueIdString = text2;
				objectType = SPSharedObjectType.Folder;
			}
			try
			{
				Regex regex = new Regex("[0-9\\-]+T[0-9\\.\\:]+Z", RegexOptions.IgnoreCase);
				if (string.IsNullOrEmpty(text4))
				{
					ExpirationTime = DateTime.MaxValue;
				}
				else if (regex.IsMatch(text4))
				{
					ExpirationTime = DateTime.Parse(text4, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
				}
				else
				{
					ExpirationTime = DateTime.Parse(text4);
					ExpirationTime = DateTime.SpecifyKind(ExpirationTime, DateTimeKind.Utc);
				}
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(23696518u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to parse the Expiration parameter. Exception: '{0}'.", ex);
				return SPSharingLinkHandler.ErrorReason.ExpirationParseError;
			}
			if (string.IsNullOrEmpty(text5))
			{
				TokenSchemaRevision = 0;
			}
			else
			{
				int result = 0;
				if (!int.TryParse(text5, out result))
				{
					ULS.SendTraceTag(23696519u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to parse the TokenSchemaRevision parameter.");
					return SPSharingLinkHandler.ErrorReason.SchemaRevisionParseError;
				}
				TokenSchemaRevision = result;
			}
			if (string.IsNullOrEmpty(value))
			{
				IsPreAuthUrl = false;
			}
			else
			{
				try
				{
					IsPreAuthUrl = bool.Parse(value);
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(23696520u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to parse the isPreAuthUrl parameter. Exception: '{0}'.", ex2);
					return SPSharingLinkHandler.ErrorReason.PreauthParseError;
				}
			}
			string text7 = UniqueIdString;
			int num = text7.IndexOf('_');
			if (num != -1)
			{
				try
				{
					int num2 = int.Parse(text7.Substring(0, num), CultureInfo.InvariantCulture);
					if (num2 < 0 || num2 >= 3)
					{
						ULS.SendTraceTag(23696521u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinkParsedParameters.Initialize: Link is not valid format.");
						throw new FormatException();
					}
					SharingType = (SPShareByLinkHelper.SharingType)num2;
					IsFormsEnabledLink = SharingType == SPShareByLinkHelper.SharingType.Forms;
				}
				catch (FormatException ex3)
				{
					ULS.SendTraceTag(23696522u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to find a valid type in unique id. Exception: '{0}'.", ex3);
					return SPSharingLinkHandler.ErrorReason.NoValidTypeInUniqueID;
				}
				if (text7.Length > num + 1)
				{
					text7 = text7.Substring(num + 1);
				}
			}
			else
			{
				SharingType = SPShareByLinkHelper.SharingType.Default;
			}
			if (text7.Length < 33)
			{
				ULS.SendTraceTag(23696523u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unexpectedly small size of unique id string");
				return SPSharingLinkHandler.ErrorReason.UniqueIDTooSmall;
			}
			if (text7.StartsWith("0", StringComparison.OrdinalIgnoreCase))
			{
				IsReadWrite = false;
			}
			else
			{
				if (!text7.StartsWith("1", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(23696524u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to read the read-write bit");
					return SPSharingLinkHandler.ErrorReason.NoReadWriteBit;
				}
				IsReadWrite = true;
			}
			try
			{
				objectUniqueId = Guid.Parse(text7.Substring(1));
			}
			catch (FormatException ex4)
			{
				ULS.SendTraceTag(23696525u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Unable to find a valid guid in unique id. Exception: '{0}'.", ex4);
				return SPSharingLinkHandler.ErrorReason.NoValidGUID;
			}
			SharedObject = new SPSharingLinkObjectParam(objectType, objectUniqueId);
		}
		LinkTarget = SharedObject;
		if (SPShareByLinkHelper.SharingLinkSupportsDeepLinkFlightEnabled())
		{
			string text8 = parsedQueryString["tdid"];
			string text9 = parsedQueryString["tfid"];
			SPSharedObjectType sPSharedObjectType = SPSharedObjectType.Unknown;
			string text10 = null;
			if (!string.IsNullOrWhiteSpace(text8))
			{
				sPSharedObjectType = SPSharedObjectType.File;
				text10 = text8;
			}
			else if (!string.IsNullOrWhiteSpace(text9))
			{
				sPSharedObjectType = SPSharedObjectType.Folder;
				text10 = text9;
			}
			if (text10 != null)
			{
				if (SPUtility.TryGetGuidFromShortOrFull(text10, out var guid))
				{
					LinkTarget = new SPSharingLinkObjectParam(sPSharedObjectType, guid);
					ULS.SendTraceTag(35673474u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkParsedParameters.Initialize: Url has link target, {0} ID: ({0})", sPSharedObjectType.ToString(), guid);
				}
				else
				{
					ULS.SendTraceTag(35673475u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinkParsedParameters.Initialize: Invalid value in target parameter [{0}={1}].", (sPSharedObjectType == SPSharedObjectType.File) ? "tdid" : "tfid", text10);
				}
			}
		}
		IsShareByLinkRequest = true;
		return SPSharingLinkHandler.ErrorReason.Success;
	}
}
