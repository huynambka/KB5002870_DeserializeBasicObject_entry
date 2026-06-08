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

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200208C RID: 8332
	public static class SPOutlookEmailHelper
	{
		// Token: 0x1700623F RID: 25151
		// (get) Token: 0x060147BA RID: 83898 RVA: 0x007EDBE3 File Offset: 0x007EBDE3
		private static string ProdEndPoint
		{
			get
			{
				return "https://outlook.office.com/api/v2.0/users('{0}')/sendmail";
			}
		}

		// Token: 0x060147BB RID: 83899 RVA: 0x007EDBEC File Offset: 0x007EBDEC
		public static bool SendEmailUsingOutlookRest(MailMessage mailMessage, SPUserToken userToken, string senderEmail)
		{
			bool flag = false;
			if (!SPGlobal.IsSPO || userToken == null || senderEmail == null || mailMessage == null)
			{
				ULS.SendTraceTag(20731586U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: Environment is not SPO or userToken, senderEmailID or mailMessage is null. Falling back to SMTP.");
				return flag;
			}
			try
			{
				string text = SPOutlookEmailHelper.GenerateRequestEndPoint(senderEmail);
				ICredentials spcredentialForUser = SPOutlookEmailHelper.GetSPCredentialForUser(userToken);
				WebRequest webRequest = SPOutlookEmailHelper.CreateWebRequestToOutlook("POST", mailMessage, spcredentialForUser, text);
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)webRequest.GetResponse())
				{
					HttpStatusCode statusCode = httpWebResponse.StatusCode;
					if (statusCode == HttpStatusCode.Accepted)
					{
						flag = true;
						ULS.SendTraceTag(20731587U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: User has primary mailbox. Mail Sent. StatusCode: {0}", new object[] { statusCode });
					}
					else if (statusCode == HttpStatusCode.NotFound)
					{
						flag = false;
						ULS.SendTraceTag(20731588U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: User has no primary mailbox. Falling back to SMTP. StatusCode: {0}", new object[] { statusCode });
					}
					else
					{
						flag = false;
						ULS.SendTraceTag(20731589U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: Unknown status code. Falling back to SMTP. StatusCode: {0}", new object[] { statusCode });
					}
					if (!flag)
					{
						ULS.SendTraceTag(22299075U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebResponse headers: {0}", new object[] { SPOutlookEmailHelper.GetWebHeadersString(httpWebResponse.Headers) });
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				WebException ex2 = ex as WebException;
				if (ex2 != null)
				{
					if (ex2.Response != null)
					{
						HttpStatusCode statusCode2 = ((HttpWebResponse)ex2.Response).StatusCode;
						using (StreamReader streamReader = new StreamReader(ex2.Response.GetResponseStream()))
						{
							string text2 = streamReader.ReadToEnd().Trim();
							ULS.SendTraceTag(20731590U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebException: Status={0}; Message={1}", new object[] { statusCode2, text2 });
						}
						ULS.SendTraceTag(22299076U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebException headers: {0}", new object[] { SPOutlookEmailHelper.GetWebHeadersString(ex2.Response.Headers) });
					}
					else
					{
						ULS.SendTraceTag(20731591U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: WebException with no response was thrown: Status={0}; Message={1}", new object[] { ex2.Status, ex2 });
					}
				}
				else
				{
					ULS.SendTraceTag(20731592U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.SendEmailUsingOutlookRest: Exception: {0}", new object[] { ex });
				}
			}
			return flag;
		}

		// Token: 0x060147BC RID: 83900 RVA: 0x007EDEB0 File Offset: 0x007EC0B0
		private static WebRequest CreateWebRequestToOutlook(string requestMethod, MailMessage mailMessage, ICredentials credentials, string endPoint)
		{
			ULS.SendTraceTag(20731593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.CreateWebRequestToOutlook: Creating Webrequest for Outlook endpoint");
			OutlookMessageDataContract outlookMessageDataContract = new OutlookMessageDataContract(mailMessage);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			ULS.SendTraceTag(20731594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.CreateWebRequestToOutlook: Serializing the email message to get the json for the webRequest");
			string text = javaScriptSerializer.Serialize(outlookMessageDataContract);
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			WebRequest webRequest = null;
			try
			{
				webRequest = WebRequest.Create(new Uri(endPoint));
				webRequest.Method = requestMethod;
				webRequest.Timeout = 3000;
				webRequest.ContentType = "application/json;odata=verbose";
				if (bytes != null)
				{
					using (Stream requestStream = webRequest.GetRequestStream())
					{
						requestStream.Write(bytes, 0, bytes.Length);
						requestStream.Flush();
					}
				}
				webRequest.Credentials = credentials;
				webRequest.PreAuthenticate = true;
				webRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20731595U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.CreateWebRequestToOutlook: Exception while creating WebRequest for sending email: {0}", new object[] { ex.ToString() });
				throw;
			}
			return webRequest;
		}

		// Token: 0x060147BD RID: 83901 RVA: 0x007EDFDC File Offset: 0x007EC1DC
		private static string GetWebHeadersString(WebHeaderCollection headers)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (headers != null)
			{
				foreach (string text in headers.AllKeys)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{{{0}:{1}}}", new object[]
					{
						text,
						headers[text]
					});
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060147BE RID: 83902 RVA: 0x007EE03C File Offset: 0x007EC23C
		private static ICredentials GetSPCredentialForUser(SPUserToken userToken)
		{
			ULS.SendTraceTag(20731596U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.GetCredentialForUser: Generating the token for the Auth for Outlook endpoint");
			string text = "Mail.Send";
			ICredentials credentials = null;
			try
			{
				SPServiceContext spserviceContext = SPServiceContext.Current;
				string text2;
				if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(spserviceContext, out text2))
				{
					text2 = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(spserviceContext);
				}
				SPIdentityContext spidentityContext = SPIdentityContext.Create(userToken);
				credentials = SPOAuth2BearerCredentials.CreateESTSCredential(spidentityContext, text, text2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20731597U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingOutlookEmailHelper.GetSPCredentialForUser: Exception while getting OAuth token for user: {0}", new object[] { ex.ToString() });
				throw;
			}
			return credentials;
		}

		// Token: 0x060147BF RID: 83903 RVA: 0x007EE0DC File Offset: 0x007EC2DC
		private static string GenerateRequestEndPoint(string currentUserEmail)
		{
			string text = string.Format(CultureInfo.InvariantCulture, SPOutlookEmailHelper.ProdEndPoint, new object[] { currentUserEmail });
			ULS.SendTraceTag(20731598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingOutlookEmailHelper.GenerateRequestEndPoint: Generated complete endpoint as: {0}", new object[] { text });
			return text;
		}

		// Token: 0x0400D628 RID: 54824
		private const int DefaultRequestTimeOutInMS = 3000;

		// Token: 0x0400D629 RID: 54825
		private const string DefaultContentType = "application/json;odata=verbose";

		// Token: 0x0400D62A RID: 54826
		private const string prodEndPoint = "https://outlook.office.com/api/v2.0/users('{0}')/sendmail";
	}
}
