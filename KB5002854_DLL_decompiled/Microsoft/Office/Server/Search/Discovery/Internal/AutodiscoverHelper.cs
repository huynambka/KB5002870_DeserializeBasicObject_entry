using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Permissions;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Exchange.WebServices.Autodiscover;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AutodiscoverHelper
{
	internal sealed class AutodiscoverClient
	{
		private class AutodiscoverTraceListener : ITraceListener
		{
			public void Trace(string traceType, string traceMessage)
			{
				ULS.SendTraceTag(1978528u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.VerboseEx, "{0}: {1}", traceType, traceMessage);
			}
		}

		private AutodiscoverService service;

		private WebHeaderCollection responseHeaders;

		internal AutodiscoverClient()
		{
			service = new AutodiscoverService(ExchangeVersion.Exchange2013);
			service.UseDefaultCredentials = false;
			service.OnResponseHeadersCaptured += OnResponseHeadersCaptured;
			service.ClientRequestId = ULS.CorrelationGet().ToString();
			service.ReturnClientRequestId = true;
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.VerboseEx))
			{
				service.TraceEnabled = true;
				service.TraceFlags = TraceFlags.All;
				service.TraceListener = new AutodiscoverTraceListener();
			}
		}

		private void OnResponseHeadersCaptured(WebHeaderCollection responseHeaders)
		{
			this.responseHeaders = responseHeaders;
		}

		internal void Autodiscover(IEnumerable<AutodiscoverSetting> request, string emailAddress, AutodiscoverResponse response, ExchangeSettings exchangeSettings)
		{
			//IL_0406: Unknown result type (might be due to invalid IL or missing references)
			//IL_0450: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			List<UserSettingName> list = new List<UserSettingName>();
			list.Add(UserSettingName.MailboxVersion);
			list.AddRange(request.Select((AutodiscoverSetting url) => UserSettingFromAutodiscoverUrl(url)));
			list.AddRange(request.Select((AutodiscoverSetting url) => AlternateUserSettingFromAutodiscoverUrl(url)));
			HashSet<UserSettingName> collection = new HashSet<UserSettingName>(list);
			list.Clear();
			list.AddRange(collection);
			try
			{
				string autodiscoverDomain = exchangeSettings.AutodiscoverDomain;
				if (!string.IsNullOrEmpty(autodiscoverDomain))
				{
					service.Domain = autodiscoverDomain;
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2123680u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Failed Due to Invalid Autodiscover Domain: " + ex.Message);
				response.Error = (AutodiscoverError)9;
			}
			try
			{
				ConfigureOAuthAppCredentials(service, exchangeSettings);
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(1978517u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Failed due to Invalid Email Address: " + Logs.ExceptionInfo((Exception)ex2));
				response.Error = (AutodiscoverError)3;
			}
			catch (ArgumentOutOfRangeException ex3)
			{
				ULS.SendTraceTag(1978518u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Failed To Create OAuth Credentials: {0}" + Logs.ExceptionInfo((Exception)ex3));
				response.Error = (AutodiscoverError)7;
				return;
			}
			catch (InvalidOperationException ex4)
			{
				ULS.SendTraceTag(2123681u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Failed To Create OAuth Credentials: {0}" + Logs.ExceptionInfo((Exception)ex4));
				response.Error = (AutodiscoverError)7;
				return;
			}
			catch (NotSupportedException ex5)
			{
				ULS.SendTraceTag(2123682u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Failed To Create OAuth Credentials: {0}" + Logs.ExceptionInfo((Exception)ex5));
				response.Error = (AutodiscoverError)7;
				return;
			}
			try
			{
				GetUserSettingsResponse userSettings = service.GetUserSettings(emailAddress, list.ToArray());
				if (userSettings.ErrorCode == AutodiscoverErrorCode.NoError)
				{
					ProcessAutodiscoverResponse(request, response, userSettings);
				}
				else
				{
					response.Error = GetErrorFor(userSettings.ErrorCode);
				}
			}
			catch (AuthenticationException ex6)
			{
				ULS.SendTraceTag(1978519u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Failed due to Authentication Exception: " + Logs.ExceptionInfo((Exception)ex6));
				response.Error = (AutodiscoverError)10;
			}
			catch (ServiceValidationException ex7)
			{
				ULS.SendTraceTag(1978520u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Failed due to Invalid Request: " + Logs.ExceptionInfo((Exception)ex7));
				response.Error = (AutodiscoverError)3;
			}
			catch (UriFormatException ex8)
			{
				ULS.SendTraceTag(1978521u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "Autodiscover returned invalid url: {0}", Logs.ExceptionInfo((Exception)ex8));
				response.Error = (AutodiscoverError)6;
			}
			catch (ServiceRequestException ex9)
			{
				response.Error = (AutodiscoverError)10;
				WebException ex10 = ex9.InnerException as WebException;
				if (ex9.InnerException != null && ex9.InnerException.InnerException != null)
				{
					ULS.SendTraceTag(1978522u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "OAuth Exception: " + ex9.InnerException.InnerException.Message);
					response.Error = (AutodiscoverError)8;
				}
				else if (ex10 != null && ex10.Response is HttpWebResponse && ((HttpWebResponse)ex10.Response).StatusCode == HttpStatusCode.Unauthorized)
				{
					response.Error = (AutodiscoverError)4;
				}
				ULS.SendTraceTag(1978523u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ServiceRequestException: " + Logs.ExceptionInfo((Exception)ex9));
			}
			catch (ServiceResponseException ex11)
			{
				ULS.SendTraceTag(2123683u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ServiceResponseException: " + ex11.Message);
				response.Error = (AutodiscoverError)10;
			}
			catch (AutodiscoverLocalException ex12)
			{
				ULS.SendTraceTag(1978524u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "AutodiscoverLocalException: " + ex12.Message);
				response.Error = (AutodiscoverError)10;
			}
			catch (AutodiscoverRemoteException ex13)
			{
				ULS.SendTraceTag(1978525u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "AutodiscoverRemoteException: " + ex13.Message);
				response.Error = (AutodiscoverError)10;
			}
			catch (AutodiscoverResponseException ex14)
			{
				ULS.SendTraceTag(1978526u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "AutodiscoverResponseException: " + ex14.Message);
				response.Error = (AutodiscoverError)10;
			}
			catch (Exception ex15)
			{
				ULS.SendExceptionTag(1978527u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex15);
				throw;
			}
			finally
			{
				ExchangeAdapter.LogCorrelationInfo(service);
				if ((int)response.Error != 0)
				{
					ULS.SendTraceTag(2208712u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Diagnostics EWS Client Version: {0}. Error code: {1}", FileVersionInfo.GetVersionInfo(Assembly.GetAssembly(service.GetType()).Location).FileVersion, response.Error);
					if (responseHeaders != null)
					{
						ULS.SendTraceTag(2208713u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Autodiscover Diagnostics Response Headers: {0}", responseHeaders);
						responseHeaders = null;
					}
				}
			}
		}

		private static void ConfigureOAuthAppCredentials(AutodiscoverService service, ExchangeSettings exchangeSettings)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				SPOAuth2BearerCredentials credentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, (string)null, exchangeSettings.Realm);
				service.Credentials = new OAuthCredentials((ICredentials)credentials);
			});
			service.HttpHeaders.Add(HttpRequestHeader.Authorization.ToString(), "Bearer");
			service.UserAgent = ExchangeAdapter.GetUserAgentString(exchangeSettings);
		}

		private static void ProcessAutodiscoverResponse(IEnumerable<AutodiscoverSetting> request, AutodiscoverResponse response, GetUserSettingsResponse getSettingsResponse)
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			string value = null;
			if (!getSettingsResponse.TryGetSettingValue<string>(UserSettingName.MailboxVersion, out value))
			{
				response.Error = (AutodiscoverError)2;
				return;
			}
			if (!Version.TryParse(value, out var result) || result.Major < 15)
			{
				response.Error = (AutodiscoverError)2;
				return;
			}
			Dictionary<AutodiscoverSetting, Uri> dictionary = new Dictionary<AutodiscoverSetting, Uri>();
			foreach (AutodiscoverSetting item in request)
			{
				object responseUrl = GetResponseUrl(getSettingsResponse, item);
				if (responseUrl == null)
				{
					response.Error = (AutodiscoverError)6;
					return;
				}
				Uri urlFromResponseData = GetUrlFromResponseData(responseUrl);
				if (urlFromResponseData == null)
				{
					response.Error = (AutodiscoverError)6;
					return;
				}
				dictionary[item] = urlFromResponseData;
			}
			response.Urls = dictionary;
		}

		private static Uri GetUrlFromResponseData(object responseData)
		{
			WebClientUrlCollection webClientUrlCollection = responseData as WebClientUrlCollection;
			string text = responseData as string;
			if (webClientUrlCollection != null && webClientUrlCollection.Urls.Any())
			{
				return new Uri(webClientUrlCollection.Urls.First().Url);
			}
			if (text != null)
			{
				return new Uri(text, UriKind.RelativeOrAbsolute);
			}
			return null;
		}

		private static object GetResponseUrl(GetUserSettingsResponse getSettingsResponse, AutodiscoverSetting adurl)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			object value = null;
			if (!getSettingsResponse.TryGetSettingValue<object>(UserSettingFromAutodiscoverUrl(adurl), out value) && !getSettingsResponse.TryGetSettingValue<object>(AlternateUserSettingFromAutodiscoverUrl(adurl), out value))
			{
				return null;
			}
			return value;
		}

		private static AutodiscoverError GetErrorFor(AutodiscoverErrorCode autodiscoverErrorCode)
		{
			return (AutodiscoverError)(autodiscoverErrorCode switch
			{
				AutodiscoverErrorCode.SettingIsNotAvailable => 6, 
				AutodiscoverErrorCode.InvalidUser => 3, 
				AutodiscoverErrorCode.ServerBusy => 5, 
				_ => 10, 
			});
		}

		private static UserSettingName UserSettingFromAutodiscoverUrl(AutodiscoverSetting setting)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected I4, but got Unknown
			return (int)setting switch
			{
				8 => UserSettingName.UserMSOnline, 
				6 => UserSettingName.ExternalPhotosUrl, 
				7 => UserSettingName.ExternalEcpPhotoUrl, 
				4 => UserSettingName.ExternalEcpUrl, 
				1 => UserSettingName.EcpTeamMailboxCreatingUrlFragment, 
				2 => UserSettingName.EcpTeamMailboxUrlFragment, 
				3 => UserSettingName.EcpTeamMailboxEditingUrlFragment, 
				5 => UserSettingName.ExternalEwsUrl, 
				_ => UserSettingName.ExternalWebClientUrls, 
			};
		}

		private static UserSettingName AlternateUserSettingFromAutodiscoverUrl(AutodiscoverSetting setting)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected I4, but got Unknown
			return (int)setting switch
			{
				8 => UserSettingName.UserMSOnline, 
				6 => UserSettingName.ExternalPhotosUrl, 
				7 => UserSettingName.ExternalEcpPhotoUrl, 
				4 => UserSettingName.InternalEcpUrl, 
				1 => UserSettingName.EcpTeamMailboxCreatingUrlFragment, 
				2 => UserSettingName.EcpTeamMailboxUrlFragment, 
				3 => UserSettingName.EcpTeamMailboxEditingUrlFragment, 
				5 => UserSettingName.InternalEwsUrl, 
				_ => UserSettingName.InternalWebClientUrls, 
			};
		}
	}

	private const int RequiredExchangeVersion = 15;

	private const string EwsAssemblyName = "Microsoft.Exchange.WebServices";

	private AutodiscoverClient client;

	public AutodiscoverHelper()
	{
		try
		{
			client = new AutodiscoverClient();
		}
		catch (FileLoadException ex)
		{
			if (ex.FileName.StartsWith("Microsoft.Exchange.WebServices", StringComparison.Ordinal))
			{
				client = null;
				return;
			}
			throw;
		}
		catch (FileNotFoundException ex2)
		{
			if (ex2.FileName.StartsWith("Microsoft.Exchange.WebServices", StringComparison.Ordinal))
			{
				client = null;
				return;
			}
			throw;
		}
	}

	public AutodiscoverResponse Autodiscover(IEnumerable<AutodiscoverSetting> request, string emailAddress, ExchangeSettings exchangeSettings)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AutodiscoverResponse val = new AutodiscoverResponse();
		if (client == null)
		{
			val.Error = (AutodiscoverError)1;
		}
		else
		{
			client.Autodiscover(request, emailAddress, val, exchangeSettings);
		}
		return val;
	}
}
