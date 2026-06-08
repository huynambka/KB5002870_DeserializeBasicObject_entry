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

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;

[ClientCallableType(Name = "ClientPeoplePickerWebServiceInterface", ServerTypeId = "DE2DB963-8BAB-4fb4-8A58-611AEBC5254B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ClientPeoplePickerWebServiceInterface
{
	private const string EmailAddressParameter = "<t:EmailAddress>{0}</t:EmailAddress><t:RoutingType>SMTP</t:RoutingType>";

	private const string MailboxParameter = "<t:Mailbox>{0}</t:Mailbox>";

	private const string GetMailTipsRequest = "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:t=\"http://schemas.microsoft.com/exchange/services/2006/types\"><soap:Header><t:RequestServerVersion Version=\"Exchange2015\" /></soap:Header><soap:Body><GetMailTips xmlns=\"http://schemas.microsoft.com/exchange/services/2006/messages\" ><SendingAs>{0}</SendingAs><Recipients>{1}</Recipients><MailTipsRequested>TotalMemberCount</MailTipsRequested></GetMailTips></soap:Body></soap:Envelope>";

	private static readonly XNamespace ExchangeMessagesNamespace = "http://schemas.microsoft.com/exchange/services/2006/messages";

	private static readonly XNamespace ExchangeTypesNamespace = "http://schemas.microsoft.com/exchange/services/2006/types";

	private static string GroupUrl = "api/beta/groups('{0}')/members/$count";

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
		ULS.SendTraceTag(1635787u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: Begin - Search user: {0}\n", queryParams.QueryString);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ClientPeoplePickerWebServiceInterface.SearchUser", TaggingUtilities.ReserveTag(18121543u), TaggingUtilities.ReserveTag(18121544u), TaggingUtilities.ReserveTag(18121545u), SPLogType.Engagement, ClientPeoplePicker.GetReliabilityProperties(queryParams));
		List<PickerEntity> entities = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(queryParams);
		string result = ClientPeoplePicker.SerializePickerEntityListJSON(entities, queryParams);
		ULS.SendTraceTag(1635788u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: End - Search user: {0}\n", queryParams.QueryString);
		sPReliabilityMonitor.Success();
		return result;
	}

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
		ULS.SendTraceTag(1635789u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: Begin - Resolve user: {0}\n", queryParams.QueryString);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ClientPeoplePickerWebServiceInterface.ResolveUser", TaggingUtilities.ReserveTag(18121546u), TaggingUtilities.ReserveTag(18121547u), TaggingUtilities.ReserveTag(18121548u), SPLogType.Engagement, ClientPeoplePicker.GetReliabilityProperties(queryParams));
		PickerEntity pickerEntity = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(queryParams);
		if (pickerEntity == null)
		{
			pickerEntity = new PickerEntity();
			pickerEntity.IsResolved = false;
			PickerEntity pickerEntity2 = pickerEntity;
			string key = (pickerEntity.DisplayText = queryParams.QueryString);
			pickerEntity2.Key = key;
			pickerEntity.Description = SPResource.GetString("ClientPeoplePickerEntityNotFound");
		}
		string result = ClientPeoplePicker.SerializePickerEntityJSON(pickerEntity, queryParams);
		ULS.SendTraceTag(1635790u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePickerWebServiceInterface: End - Resolve user: {0}\n", queryParams.QueryString);
		sPReliabilityMonitor.Success();
		return result;
	}

	[ClientCallableMethod(IsBeta = true)]
	public static PickerEntityInformation GetPickerEntityInformation(PickerEntityInformationRequest entityInformationRequest)
	{
		if (entityInformationRequest == null)
		{
			throw new ArgumentNullException("entityInformationRequest");
		}
		if (entityInformationRequest.PrincipalType == SPPrincipalType.SharePointGroup && entityInformationRequest.GroupId > 0)
		{
			return GetInformationForSharePointGroup(SPContext.Current.Web, entityInformationRequest);
		}
		if (entityInformationRequest.PrincipalType == SPPrincipalType.SecurityGroup && SPUtility.IsValidEmailAddress(entityInformationRequest.EmailAddress))
		{
			return GetInformationForSecurityGroups(entityInformationRequest);
		}
		throw new InvalidOperationException();
	}

	private static PickerEntityInformation GetInformationForSharePointGroup(SPWeb web, PickerEntityInformationRequest spGroupInformationRequest)
	{
		SPGroup byID = web.SiteGroups.GetByID(spGroupInformationRequest.GroupId);
		PickerEntityInformation pickerEntityInformation = new PickerEntityInformation();
		pickerEntityInformation.Entity = spGroupInformationRequest;
		pickerEntityInformation.TotalMemberCount = byID.Users.Count;
		return pickerEntityInformation;
	}

	private static int GetUnifiedGroupMemberCount(PickerEntityInformationRequest securityGroupInformationRequest, Guid groupId)
	{
		int result = 0;
		try
		{
			string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
			string path = GenerateRequestEndPoint(groupId, realm);
			SPUserToken userToken = SPContext.Current.Web.CurrentUser.UserToken;
			string scopes = "Group.ReadWrite.All";
			ICredentials sPCredentialForUser = SPExchangeUtility.GetSPCredentialForUser(userToken, scopes);
			WebRequest webRequest = SPExchangeUtility.CreateWebRequest("GET", sPCredentialForUser, path);
			if (webRequest != null)
			{
				webRequest.Headers.Add("Prefer", "exchange.behavior=\"GroupMembers\"");
				try
				{
					using HttpWebResponse httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
					if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
						string text = streamReader.ReadToEnd().Trim();
						if (!string.IsNullOrEmpty(text))
						{
							result = int.Parse(text, CultureInfo.InvariantCulture);
						}
					}
					else
					{
						ULS.SendTraceTag(24498180u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetUnifiedGroupMemberCount: Unexpected Status Code. StatusCode = [{0}] and WebResponse headers: {1}", httpWebResponse.StatusCode, SPExchangeUtility.GetWebHeadersString(httpWebResponse.Headers));
					}
				}
				catch (WebException ex)
				{
					HttpWebResponse httpWebResponse2 = ex.Response as HttpWebResponse;
					ULS.SendTraceTag(24498181u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetUnifiedGroupMemberCount: Web Exception when trying to get unified member count from Exchange. StatusCode = [{0}]. Web Exception = [{1}].", (httpWebResponse2 != null) ? httpWebResponse2.StatusCode.ToString() : string.Empty, ex);
					ULS.SendTraceTag(24498182u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientPickerQuery.GetUnifiedGroupMemberCount:: WebException headers: {0}", SPExchangeUtility.GetWebHeadersString(ex.Response.Headers));
					throw;
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24498183u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetUnifiedGroupMemberCount: Exception: {0}", ex2);
			throw;
		}
		return result;
	}

	private static PickerEntityInformation GetInformationForUnifiedGroup(PickerEntityInformationRequest securityGroupInformationRequest)
	{
		return null;
	}

	private static string GenerateRequestEndPoint(Guid groupId, string realm)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(groupId).Append("@").Append(realm);
		string text = string.Format(CultureInfo.InvariantCulture, GroupUrl, new object[1] { stringBuilder.ToString() });
		ULS.SendTraceTag(24498189u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ClientPickerQuery.GenerateRequestEndPoint: Generated complete endpoint as: {0}", text);
		return text;
	}

	private static PickerEntityInformation GetInformationForSecurityGroups(PickerEntityInformationRequest securityGroupInformationRequest)
	{
		if (SPContext.Current.Web.CurrentUser.IsShareByEmailGuestUser)
		{
			throw new UnauthorizedAccessException();
		}
		PickerEntityInformation pickerEntityInformation = null;
		try
		{
			pickerEntityInformation = GetInformationForUnifiedGroup(securityGroupInformationRequest);
			if (pickerEntityInformation != null)
			{
				return pickerEntityInformation;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24498190u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Exception when trying to get unified groups information. Exception = [{0}]", ex);
		}
		HttpWebRequest httpWebRequest = CreateMailTipsRequest(securityGroupInformationRequest);
		try
		{
			using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			if (httpWebResponse.StatusCode == HttpStatusCode.OK)
			{
				pickerEntityInformation = CreatePickerEntityInformation(httpWebResponse, securityGroupInformationRequest);
			}
			else
			{
				ULS.SendTraceTag(17958727u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Unexpected Status Code. StatusCode = [{0}]", httpWebResponse.StatusCode);
			}
		}
		catch (WebException ex2)
		{
			HttpWebResponse httpWebResponse2 = ex2.Response as HttpWebResponse;
			ULS.SendTraceTag(17958728u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Web Exception when trying to get mail tips from Exchange. StatusCode = [{0}]. Web Exception = [{1}].", (httpWebResponse2 != null) ? httpWebResponse2.StatusCode.ToString() : string.Empty, ex2);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17958729u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.GetInformationForSecurityGroups: Exception when trying to get mail tips from Exchange. Exception = [{0}]", ex3);
		}
		return pickerEntityInformation;
	}

	private static HttpWebRequest CreateMailTipsRequest(PickerEntityInformationRequest securityGroupInformationRequest)
	{
		string text = SPContext.Current.Site.WebApplication.Properties["ExchangeAutodiscoverDomain"] as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(17958730u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.CreateMailTipsRequest: Exchange domain is not configured in the web application.");
			throw new InvalidOperationException();
		}
		string emailWithFallback = SPContext.Current.Web.CurrentUser.EmailWithFallback;
		if (string.IsNullOrWhiteSpace(emailWithFallback) || !SPUtility.IsValidEmailAddress(emailWithFallback))
		{
			ULS.SendTraceTag(17958731u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPickerQuery.CreateMailTipsRequest: Current user doesn't have a valid email address.");
			throw new InvalidOperationException();
		}
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = Uri.UriSchemeHttps;
		uriBuilder.Host = text;
		uriBuilder.Path = "EWS/Exchange.asmx";
		UriBuilder uriBuilder2 = uriBuilder;
		string realm = emailWithFallback.Split('@')[1];
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uriBuilder2.Uri);
		httpWebRequest.Credentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, null, realm);
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.Method = "POST";
		httpWebRequest.ContentType = "text/xml; charset=utf-8";
		string text2 = string.Format(CultureInfo.InvariantCulture, "<t:Mailbox>{0}</t:Mailbox>", new object[1] { string.Format(CultureInfo.InvariantCulture, "<t:EmailAddress>{0}</t:EmailAddress><t:RoutingType>SMTP</t:RoutingType>", new object[1] { securityGroupInformationRequest.EmailAddress }) });
		string value = string.Format(CultureInfo.InvariantCulture, "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:t=\"http://schemas.microsoft.com/exchange/services/2006/types\"><soap:Header><t:RequestServerVersion Version=\"Exchange2015\" /></soap:Header><soap:Body><GetMailTips xmlns=\"http://schemas.microsoft.com/exchange/services/2006/messages\" ><SendingAs>{0}</SendingAs><Recipients>{1}</Recipients><MailTipsRequested>TotalMemberCount</MailTipsRequested></GetMailTips></soap:Body></soap:Envelope>", new object[2]
		{
			string.Format(CultureInfo.InvariantCulture, "<t:EmailAddress>{0}</t:EmailAddress><t:RoutingType>SMTP</t:RoutingType>", new object[1] { emailWithFallback }),
			text2
		});
		using StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream(), Encoding.UTF8);
		streamWriter.Write(value);
		return httpWebRequest;
	}

	private static PickerEntityInformation CreatePickerEntityInformation(HttpWebResponse webResponse, PickerEntityInformationRequest entityRequested)
	{
		PickerEntityInformation result = null;
		XElement xElement;
		using (StreamReader textReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
		{
			xElement = XElement.Load(textReader);
		}
		if (xElement != null)
		{
			XElement xElement2 = xElement.Descendants(ExchangeMessagesNamespace + "GetMailTipsResponse").FirstOrDefault();
			if (xElement2 != null)
			{
				XElement xElement3 = xElement2.Descendants(ExchangeMessagesNamespace + "MailTipsResponseMessageType").FirstOrDefault();
				if (xElement3 != null)
				{
					XElement xElement4 = xElement3.Descendants(ExchangeMessagesNamespace + "MailTips").FirstOrDefault();
					if (xElement4 != null)
					{
						int xElementValue = GetXElementValue<int>(xElement4, ExchangeTypesNamespace, "TotalMemberCount");
						PickerEntityInformation pickerEntityInformation = new PickerEntityInformation();
						pickerEntityInformation.Entity = entityRequested;
						pickerEntityInformation.TotalMemberCount = xElementValue;
						result = pickerEntityInformation;
					}
				}
			}
		}
		return result;
	}

	private static T GetXElementValue<T>(XElement parent, XNamespace name, string elementName)
	{
		XElement xElement = parent.Descendants(name + elementName).FirstOrDefault();
		if (xElement == null || xElement.Value == null)
		{
			return default(T);
		}
		return (T)Convert.ChangeType(xElement.Value, typeof(T), CultureInfo.InvariantCulture);
	}
}
