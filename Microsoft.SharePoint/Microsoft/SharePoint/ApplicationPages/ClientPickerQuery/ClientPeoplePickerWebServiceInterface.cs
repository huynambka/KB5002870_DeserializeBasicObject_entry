using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery
{
	// Token: 0x02000D7F RID: 3455
	[ClientCallableType(Name = "ClientPeoplePickerWebServiceInterface", ServerTypeId = "DE2DB963-8BAB-4fb4-8A58-611AEBC5254B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class ClientPeoplePickerWebServiceInterface
	{
		// Token: 0x060094CD RID: 38093 RVA: 0x003FD768 File Offset: 0x003FB968
		[ClientCallable]
		public static string ClientPeoplePickerSearchUser(ClientPeoplePickerQueryParameters queryParams)
		{
			if (queryParams == null)
			{
				throw new ArgumentNullException("queryParams");
			}
			if (queryParams.Web == null)
			{
				queryParams.Web = SPControl.GetContextWeb(HttpContext.Current);
			}
			ULS.SendTraceTag(1635787U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: Begin - Search user: {0}\n", new object[] { queryParams.QueryString });
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ClientPeoplePickerWebServiceInterface.SearchUser", TaggingUtilities.ReserveTag(18121543U), TaggingUtilities.ReserveTag(18121544U), TaggingUtilities.ReserveTag(18121545U), SPLogType.Engagement, ClientPeoplePicker.GetReliabilityProperties(queryParams)))
			{
				List<PickerEntity> list = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(queryParams);
				string text = ClientPeoplePicker.SerializePickerEntityListJSON(list, queryParams);
				ULS.SendTraceTag(1635788U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: End - Search user: {0}\n", new object[] { queryParams.QueryString });
				spreliabilityMonitor.Success(null);
				text2 = text;
			}
			return text2;
		}

		// Token: 0x060094CE RID: 38094 RVA: 0x003FD854 File Offset: 0x003FBA54
		[ClientCallable]
		public static string ClientPeoplePickerResolveUser(ClientPeoplePickerQueryParameters queryParams)
		{
			if (queryParams == null)
			{
				throw new ArgumentNullException("queryParams");
			}
			if (queryParams.Web == null)
			{
				queryParams.Web = SPControl.GetContextWeb(HttpContext.Current);
			}
			ULS.SendTraceTag(1635789U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: Begin - Resolve user: {0}\n", new object[] { queryParams.QueryString });
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ClientPeoplePickerWebServiceInterface.ResolveUser", TaggingUtilities.ReserveTag(18121546U), TaggingUtilities.ReserveTag(18121547U), TaggingUtilities.ReserveTag(18121548U), SPLogType.Engagement, ClientPeoplePicker.GetReliabilityProperties(queryParams)))
			{
				PickerEntity pickerEntity = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(queryParams);
				if (pickerEntity == null)
				{
					pickerEntity = new PickerEntity();
					pickerEntity.IsResolved = false;
					pickerEntity.Key = (pickerEntity.DisplayText = queryParams.QueryString);
					pickerEntity.Description = SPResource.GetString("ClientPeoplePickerEntityNotFound", new object[0]);
				}
				string text = ClientPeoplePicker.SerializePickerEntityJSON(pickerEntity, queryParams);
				ULS.SendTraceTag(1635790U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: End - Resolve user: {0}\n", new object[] { queryParams.QueryString });
				spreliabilityMonitor.Success(null);
				text2 = text;
			}
			return text2;
		}

		// Token: 0x060094CF RID: 38095 RVA: 0x003FD980 File Offset: 0x003FBB80
		[ClientCallableMethod(IsBeta = true)]
		public static PickerEntityInformation GetPickerEntityInformation(PickerEntityInformationRequest entityInformationRequest)
		{
			if (entityInformationRequest == null)
			{
				throw new ArgumentNullException("entityInformationRequest");
			}
			if (entityInformationRequest.PrincipalType == SPPrincipalType.SharePointGroup && entityInformationRequest.GroupId > 0)
			{
				return ClientPeoplePickerWebServiceInterface.GetInformationForSharePointGroup(SPContext.Current.Web, entityInformationRequest);
			}
			if (entityInformationRequest.PrincipalType == SPPrincipalType.SecurityGroup && SPUtility.IsValidEmailAddress(entityInformationRequest.EmailAddress))
			{
				return ClientPeoplePickerWebServiceInterface.GetInformationForSecurityGroups(entityInformationRequest);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060094D0 RID: 38096 RVA: 0x003FD9E0 File Offset: 0x003FBBE0
		private static PickerEntityInformation GetInformationForSharePointGroup(SPWeb web, PickerEntityInformationRequest spGroupInformationRequest)
		{
			SPGroup byID = web.SiteGroups.GetByID(spGroupInformationRequest.GroupId);
			return new PickerEntityInformation
			{
				Entity = spGroupInformationRequest,
				TotalMemberCount = byID.Users.Count
			};
		}

		// Token: 0x060094D1 RID: 38097 RVA: 0x003FDA20 File Offset: 0x003FBC20
		private static int GetUnifiedGroupMemberCount(PickerEntityInformationRequest securityGroupInformationRequest, Guid groupId)
		{
			int num = 0;
			try
			{
				string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
				string text2 = ClientPeoplePickerWebServiceInterface.GenerateRequestEndPoint(groupId, text);
				SPUserToken userToken = SPContext.Current.Web.CurrentUser.UserToken;
				string text3 = "Group.ReadWrite.All";
				ICredentials spcredentialForUser = SPExchangeUtility.GetSPCredentialForUser(userToken, text3);
				WebRequest webRequest = SPExchangeUtility.CreateWebRequest("GET", spcredentialForUser, text2);
				if (webRequest != null)
				{
					webRequest.Headers.Add("Prefer", "exchange.behavior=\"GroupMembers\"");
					try
					{
						using (HttpWebResponse httpWebResponse = (HttpWebResponse)webRequest.GetResponse())
						{
							if (httpWebResponse.StatusCode == HttpStatusCode.OK)
							{
								using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
								{
									string text4 = streamReader.ReadToEnd().Trim();
									if (!string.IsNullOrEmpty(text4))
									{
										num = int.Parse(text4, CultureInfo.InvariantCulture);
									}
									goto IL_0103;
								}
							}
							ULS.SendTraceTag(24498180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetUnifiedGroupMemberCount: Unexpected Status Code. StatusCode = [{0}] and WebResponse headers: {1}", new object[]
							{
								httpWebResponse.StatusCode,
								SPExchangeUtility.GetWebHeadersString(httpWebResponse.Headers)
							});
							IL_0103:;
						}
					}
					catch (WebException ex)
					{
						HttpWebResponse httpWebResponse2 = ex.Response as HttpWebResponse;
						ULS.SendTraceTag(24498181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetUnifiedGroupMemberCount: Web Exception when trying to get unified member count from Exchange. StatusCode = [{0}]. Web Exception = [{1}].", new object[]
						{
							(httpWebResponse2 != null) ? httpWebResponse2.StatusCode.ToString() : string.Empty,
							ex
						});
						ULS.SendTraceTag(24498182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientPickerQuery.GetUnifiedGroupMemberCount:: WebException headers: {0}", new object[] { SPExchangeUtility.GetWebHeadersString(ex.Response.Headers) });
						throw;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24498183U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetUnifiedGroupMemberCount: Exception: {0}", new object[] { ex2 });
				throw;
			}
			return num;
		}

		// Token: 0x060094D2 RID: 38098 RVA: 0x003FDC64 File Offset: 0x003FBE64
		private static PickerEntityInformation GetInformationForUnifiedGroup(PickerEntityInformationRequest securityGroupInformationRequest)
		{
			return null;
		}

		// Token: 0x060094D3 RID: 38099 RVA: 0x003FDC68 File Offset: 0x003FBE68
		private static string GenerateRequestEndPoint(Guid groupId, string realm)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(groupId).Append("@").Append(realm);
			string text = string.Format(CultureInfo.InvariantCulture, ClientPeoplePickerWebServiceInterface.GroupUrl, new object[] { stringBuilder.ToString() });
			ULS.SendTraceTag(24498189U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ClientPickerQuery.GenerateRequestEndPoint: Generated complete endpoint as: {0}", new object[] { text });
			return text;
		}

		// Token: 0x060094D4 RID: 38100 RVA: 0x003FDCDC File Offset: 0x003FBEDC
		private static PickerEntityInformation GetInformationForSecurityGroups(PickerEntityInformationRequest securityGroupInformationRequest)
		{
			if (SPContext.Current.Web.CurrentUser.IsShareByEmailGuestUser)
			{
				throw new UnauthorizedAccessException();
			}
			PickerEntityInformation pickerEntityInformation = null;
			try
			{
				pickerEntityInformation = ClientPeoplePickerWebServiceInterface.GetInformationForUnifiedGroup(securityGroupInformationRequest);
				if (pickerEntityInformation != null)
				{
					return pickerEntityInformation;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24498190U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Exception when trying to get unified groups information. Exception = [{0}]", new object[] { ex });
			}
			HttpWebRequest httpWebRequest = ClientPeoplePickerWebServiceInterface.CreateMailTipsRequest(securityGroupInformationRequest);
			try
			{
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						pickerEntityInformation = ClientPeoplePickerWebServiceInterface.CreatePickerEntityInformation(httpWebResponse, securityGroupInformationRequest);
					}
					else
					{
						ULS.SendTraceTag(17958727U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Unexpected Status Code. StatusCode = [{0}]", new object[] { httpWebResponse.StatusCode });
					}
				}
			}
			catch (WebException ex2)
			{
				HttpWebResponse httpWebResponse2 = ex2.Response as HttpWebResponse;
				ULS.SendTraceTag(17958728U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Web Exception when trying to get mail tips from Exchange. StatusCode = [{0}]. Web Exception = [{1}].", new object[]
				{
					(httpWebResponse2 != null) ? httpWebResponse2.StatusCode.ToString() : string.Empty,
					ex2
				});
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(17958729U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Exception when trying to get mail tips from Exchange. Exception = [{0}]", new object[] { ex3 });
			}
			return pickerEntityInformation;
		}

		// Token: 0x060094D5 RID: 38101 RVA: 0x003FDE68 File Offset: 0x003FC068
		private static HttpWebRequest CreateMailTipsRequest(PickerEntityInformationRequest securityGroupInformationRequest)
		{
			string text = SPContext.Current.Site.WebApplication.Properties["ExchangeAutodiscoverDomain"] as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(17958730U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.CreateMailTipsRequest: Exchange domain is not configured in the web application.");
				throw new InvalidOperationException();
			}
			string emailWithFallback = SPContext.Current.Web.CurrentUser.EmailWithFallback;
			if (string.IsNullOrWhiteSpace(emailWithFallback) || !SPUtility.IsValidEmailAddress(emailWithFallback))
			{
				ULS.SendTraceTag(17958731U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.CreateMailTipsRequest: Current user doesn't have a valid email address.");
				throw new InvalidOperationException();
			}
			UriBuilder uriBuilder = new UriBuilder
			{
				Scheme = Uri.UriSchemeHttps,
				Host = text,
				Path = "EWS/Exchange.asmx"
			};
			string text2 = emailWithFallback.Split(new char[] { '@' })[1];
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uriBuilder.Uri);
			httpWebRequest.Credentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, null, text2);
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "text/xml; charset=utf-8";
			string text3 = string.Format(CultureInfo.InvariantCulture, "<t:Mailbox>{0}</t:Mailbox>", new object[] { string.Format(CultureInfo.InvariantCulture, "<t:EmailAddress>{0}</t:EmailAddress><t:RoutingType>SMTP</t:RoutingType>", new object[] { securityGroupInformationRequest.EmailAddress }) });
			string text4 = string.Format(CultureInfo.InvariantCulture, "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:t=\"http://schemas.microsoft.com/exchange/services/2006/types\"><soap:Header><t:RequestServerVersion Version=\"Exchange2015\" /></soap:Header><soap:Body><GetMailTips xmlns=\"http://schemas.microsoft.com/exchange/services/2006/messages\" ><SendingAs>{0}</SendingAs><Recipients>{1}</Recipients><MailTipsRequested>TotalMemberCount</MailTipsRequested></GetMailTips></soap:Body></soap:Envelope>", new object[]
			{
				string.Format(CultureInfo.InvariantCulture, "<t:EmailAddress>{0}</t:EmailAddress><t:RoutingType>SMTP</t:RoutingType>", new object[] { emailWithFallback }),
				text3
			});
			using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream(), Encoding.UTF8))
			{
				streamWriter.Write(text4);
			}
			return httpWebRequest;
		}

		// Token: 0x060094D6 RID: 38102 RVA: 0x003FE054 File Offset: 0x003FC254
		private static PickerEntityInformation CreatePickerEntityInformation(HttpWebResponse webResponse, PickerEntityInformationRequest entityRequested)
		{
			PickerEntityInformation pickerEntityInformation = null;
			XElement xelement;
			using (StreamReader streamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
			{
				xelement = XElement.Load(streamReader);
			}
			if (xelement != null)
			{
				XElement xelement2 = xelement.Descendants(ClientPeoplePickerWebServiceInterface.ExchangeMessagesNamespace + "GetMailTipsResponse").FirstOrDefault<XElement>();
				if (xelement2 != null)
				{
					XElement xelement3 = xelement2.Descendants(ClientPeoplePickerWebServiceInterface.ExchangeMessagesNamespace + "MailTipsResponseMessageType").FirstOrDefault<XElement>();
					if (xelement3 != null)
					{
						XElement xelement4 = xelement3.Descendants(ClientPeoplePickerWebServiceInterface.ExchangeMessagesNamespace + "MailTips").FirstOrDefault<XElement>();
						if (xelement4 != null)
						{
							int xelementValue = ClientPeoplePickerWebServiceInterface.GetXElementValue<int>(xelement4, ClientPeoplePickerWebServiceInterface.ExchangeTypesNamespace, "TotalMemberCount");
							pickerEntityInformation = new PickerEntityInformation
							{
								Entity = entityRequested,
								TotalMemberCount = xelementValue
							};
						}
					}
				}
			}
			return pickerEntityInformation;
		}

		// Token: 0x060094D7 RID: 38103 RVA: 0x003FE12C File Offset: 0x003FC32C
		private static T GetXElementValue<T>(XElement parent, XNamespace name, string elementName)
		{
			XElement xelement = parent.Descendants(name + elementName).FirstOrDefault<XElement>();
			if (xelement == null || xelement.Value == null)
			{
				return default(T);
			}
			return (T)((object)Convert.ChangeType(xelement.Value, typeof(T), CultureInfo.InvariantCulture));
		}

		// Token: 0x040052C9 RID: 21193
		private const string EmailAddressParameter = "<t:EmailAddress>{0}</t:EmailAddress><t:RoutingType>SMTP</t:RoutingType>";

		// Token: 0x040052CA RID: 21194
		private const string MailboxParameter = "<t:Mailbox>{0}</t:Mailbox>";

		// Token: 0x040052CB RID: 21195
		private const string GetMailTipsRequest = "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:t=\"http://schemas.microsoft.com/exchange/services/2006/types\"><soap:Header><t:RequestServerVersion Version=\"Exchange2015\" /></soap:Header><soap:Body><GetMailTips xmlns=\"http://schemas.microsoft.com/exchange/services/2006/messages\" ><SendingAs>{0}</SendingAs><Recipients>{1}</Recipients><MailTipsRequested>TotalMemberCount</MailTipsRequested></GetMailTips></soap:Body></soap:Envelope>";

		// Token: 0x040052CC RID: 21196
		private static readonly XNamespace ExchangeMessagesNamespace = "http://schemas.microsoft.com/exchange/services/2006/messages";

		// Token: 0x040052CD RID: 21197
		private static readonly XNamespace ExchangeTypesNamespace = "http://schemas.microsoft.com/exchange/services/2006/types";

		// Token: 0x040052CE RID: 21198
		private static string GroupUrl = "api/beta/groups('{0}')/members/$count";
	}
}
