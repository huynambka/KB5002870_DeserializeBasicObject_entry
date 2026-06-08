using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.Internal;

public static class SPOutlookEmailHelper
{
	private const int DefaultRequestTimeOutInMS = 3000;

	private const string DefaultContentType = "application/json;odata=verbose";

	private const string prodEndPoint = "https://outlook.office.com/api/v2.0/users('{0}')/sendmail";

	private static string ProdEndPoint => "https://outlook.office.com/api/v2.0/users('{0}')/sendmail";

	public static bool SendEmailUsingOutlookRest(System.Net.Mail.MailMessage mailMessage, SPUserToken userToken, string senderEmail)
	{
		bool flag = false;
		if (!SPGlobal.IsSPO || userToken == null || senderEmail == null || mailMessage == null)
		{
			ULS.SendTraceTag(20731586u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: Environment is not SPO or userToken, senderEmailID or mailMessage is null. Falling back to SMTP.");
			return flag;
		}
		try
		{
			string endPoint = GenerateRequestEndPoint(senderEmail);
			ICredentials sPCredentialForUser = GetSPCredentialForUser(userToken);
			WebRequest webRequest = CreateWebRequestToOutlook("POST", mailMessage, sPCredentialForUser, endPoint);
			using HttpWebResponse httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
			HttpStatusCode statusCode = httpWebResponse.StatusCode;
			switch (statusCode)
			{
			case HttpStatusCode.Accepted:
				flag = true;
				ULS.SendTraceTag(20731587u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: User has primary mailbox. Mail Sent. StatusCode: {0}", statusCode);
				break;
			case HttpStatusCode.NotFound:
				flag = false;
				ULS.SendTraceTag(20731588u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: User has no primary mailbox. Falling back to SMTP. StatusCode: {0}", statusCode);
				break;
			default:
				flag = false;
				ULS.SendTraceTag(20731589u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: Unknown status code. Falling back to SMTP. StatusCode: {0}", statusCode);
				break;
			}
			if (!flag)
			{
				ULS.SendTraceTag(22299075u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebResponse headers: {0}", GetWebHeadersString(httpWebResponse.Headers));
			}
		}
		catch (Exception ex)
		{
			flag = false;
			if (ex is WebException ex2)
			{
				if (ex2.Response != null)
				{
					HttpStatusCode statusCode2 = ((HttpWebResponse)ex2.Response).StatusCode;
					using (StreamReader streamReader = new StreamReader(ex2.Response.GetResponseStream()))
					{
						string text = streamReader.ReadToEnd().Trim();
						ULS.SendTraceTag(20731590u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebException: Status={0}; Message={1}", statusCode2, text);
					}
					ULS.SendTraceTag(22299076u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebException headers: {0}", GetWebHeadersString(ex2.Response.Headers));
				}
				else
				{
					ULS.SendTraceTag(20731591u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebException with no response was thrown: Status={0}; Message={1}", ex2.Status, ex2);
				}
			}
			else
			{
				ULS.SendTraceTag(20731592u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: Exception: {0}", ex);
			}
		}
		return flag;
	}

	private static WebRequest CreateWebRequestToOutlook(string requestMethod, System.Net.Mail.MailMessage mailMessage, ICredentials credentials, string endPoint)
	{
		ULS.SendTraceTag(20731593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.CreateWebRequestToOutlook: Creating Webrequest for Outlook endpoint");
		OutlookMessageDataContract obj = new OutlookMessageDataContract(mailMessage);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		ULS.SendTraceTag(20731594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.CreateWebRequestToOutlook: Serializing the email message to get the json for the webRequest");
		string s = javaScriptSerializer.Serialize(obj);
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		WebRequest webRequest = null;
		try
		{
			webRequest = WebRequest.Create(new Uri(endPoint));
			webRequest.Method = requestMethod;
			webRequest.Timeout = 3000;
			webRequest.ContentType = "application/json;odata=verbose";
			if (bytes != null)
			{
				using Stream stream = webRequest.GetRequestStream();
				stream.Write(bytes, 0, bytes.Length);
				stream.Flush();
			}
			webRequest.Credentials = credentials;
			webRequest.PreAuthenticate = true;
			webRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			return webRequest;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20731595u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.CreateWebRequestToOutlook: Exception while creating WebRequest for sending email: {0}", ex.ToString());
			throw;
		}
	}

	private static string GetWebHeadersString(WebHeaderCollection headers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (headers != null)
		{
			string[] allKeys = headers.AllKeys;
			foreach (string text in allKeys)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{{{0}:{1}}}", new object[2]
				{
					text,
					headers[text]
				});
			}
		}
		return stringBuilder.ToString();
	}

	private static ICredentials GetSPCredentialForUser(SPUserToken userToken)
	{
		ULS.SendTraceTag(20731596u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.GetCredentialForUser: Generating the token for the Auth for Outlook endpoint");
		string scopes = "Mail.Send";
		ICredentials credentials = null;
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(current, out var authenticationRealm))
			{
				authenticationRealm = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(current);
			}
			SPIdentityContext identity = SPIdentityContext.Create(userToken);
			return SPOAuth2BearerCredentials.CreateESTSCredential(identity, scopes, authenticationRealm);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20731597u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.GetSPCredentialForUser: Exception while getting OAuth token for user: {0}", ex.ToString());
			throw;
		}
	}

	private static string GenerateRequestEndPoint(string currentUserEmail)
	{
		string text = string.Format(CultureInfo.InvariantCulture, ProdEndPoint, new object[1] { currentUserEmail });
		ULS.SendTraceTag(20731598u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.GenerateRequestEndPoint: Generated complete endpoint as: {0}", text);
		return text;
	}
}
