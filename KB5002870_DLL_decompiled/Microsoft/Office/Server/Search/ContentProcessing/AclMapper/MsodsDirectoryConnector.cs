using System;
using System.Diagnostics;
using System.IO;
using System.IdentityModel.Tokens;
using System.Net;
using System.Text;
using System.Threading;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class MsodsDirectoryConnector : AbstractMsodsDirectoryConnector
{
	private ICredentials _credentials;

	private ClientAssertionCertificate _clientAssertionCertificate;

	private AuthenticationContext _authenticationContext;

	private static JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();

	internal static SpoEnvironment GetDirectoryEnvironment()
	{
		return SpoEnvironment.Unset;
	}

	public MsodsDirectoryConnector(Guid tenantId, ClientAssertionCertificate clientAssertionCertificate)
		: this(tenantId, clientAssertionCertificate, null, null)
	{
	}

	public MsodsDirectoryConnector(Guid tenantId, ClientAssertionCertificate clientAssertionCertificate, string aadTenantId, string realm)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		CodeToRunElevated val = null;
		base._002Ector();
		if (AbstractMsodsDirectoryConnector.Environment == SpoEnvironment.Unset)
		{
			AbstractMsodsDirectoryConnector.Environment = GetDirectoryEnvironment();
		}
		base.SupportsOnPremisesSamAccountName = false;
		try
		{
			SPSiteSubscriptionIdentifier val2 = new SPSiteSubscriptionIdentifier(tenantId);
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val2);
			if (context == (SPServiceContext)null)
			{
				ULS.SendTraceTag(34616706u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "MSODS directory connector: Invalid tenant {0}, can't create service content", new object[1] { tenantId });
				throw new DirectoryUnavailableException($"MSODS directory connector: Invalid tenant {tenantId}, can't create service content");
			}
			base.aadTenantId = aadTenantId;
			if (aadTenantId == null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
				base.aadTenantId = GetGuidAsString(settings, "MS.SP.AuthRealm");
				if (string.IsNullOrEmpty(base.aadTenantId))
				{
					base.aadTenantId = tenantId.ToString();
				}
			}
			base.realm = realm;
			if (realm == null)
			{
				base.realm = base.aadTenantId;
			}
			_clientAssertionCertificate = clientAssertionCertificate;
			if (_clientAssertionCertificate != null)
			{
				string stsUrl = AbstractMsodsDirectoryConnector.GetStsUrl(base.aadTenantId);
				ULS.SendTraceTag(36512203u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "STS URL for AAD tenant {0} = {1}", new object[2] { base.aadTenantId, stsUrl });
				_authenticationContext = new AuthenticationContext(stsUrl);
				return;
			}
			_authenticationContext = null;
			SPServiceContextScope val3 = new SPServiceContextScope(context);
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						_credentials = (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, (string)null, base.realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			if (_credentials != null)
			{
				return;
			}
			string text = $"MSODS directory connector: Invalid tenant {tenantId}, can't create ESTS credential for realm {realm}";
			ULS.SendTraceTag(34616707u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, text);
			throw new DirectoryUnavailableException(text);
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex2)
		{
			string text2 = $"MSODS directory connector: For tenant {tenantId} and realm {realm}, exception while initializing directory connector: {Logs.ExceptionInfo(ex2)}";
			ULS.SendTraceTag(34616708u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, text2);
			throw new DirectoryUnavailableException(text2);
		}
	}

	private static string GetGuidAsString(SPSiteSubscriptionSettings settings, string propertyName)
	{
		try
		{
			string result = default(string);
			if (settings.TryGetAdminProperty(propertyName, ref result))
			{
				return result;
			}
		}
		catch (InvalidCastException)
		{
			Guid guid = default(Guid);
			if (settings.TryGetAdminProperty(propertyName, ref guid))
			{
				return guid.ToString();
			}
		}
		return null;
	}

	public override string ExecuteRequest(string url, IThrottlingManager throttlingManager)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		using (HttpWebResponse httpWebResponse = ExecuteRequestInternal(url, throttlingManager))
		{
			using Stream stream = httpWebResponse.GetResponseStream();
			Encoding uTF = Encoding.UTF8;
			if (stream == null)
			{
				ULS.SendTraceTag(34616709u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "MSODS request with no response stream: [url=<name>{0}</name>]", new object[1] { url });
				throw new DirectoryUnavailableException($"MSODS request with no response stream: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}");
			}
			try
			{
				using StreamReader streamReader = new StreamReader(stream, uTF, detectEncodingFromByteOrderMarks: true);
				string result = streamReader.ReadToEnd();
				ULS.SendTraceTag(34616710u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "MSODS response (string): [url=<name>{0}</name>], [elapsed={1}ms], [contentlength={2}]", new object[3] { url, stopwatch.ElapsedMilliseconds, httpWebResponse.ContentLength });
				return result;
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(34616711u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "MSODS request: [url=<name>{0}</name>], error while reading/parsing string response: {1}", new object[2]
				{
					url,
					Logs.ExceptionInfo(ex2)
				});
				throw new DirectoryUnavailableException($"MSODS request: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, error while reading/parsing string response: {Logs.ExceptionInfo(ex2)}");
			}
		}
		return null;
	}

	public override JToken ExecuteRequestAndParse(string url, IThrottlingManager throttlingManager)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		Stopwatch stopwatch = Stopwatch.StartNew();
		using (HttpWebResponse httpWebResponse = ExecuteRequestInternal(url, throttlingManager))
		{
			using Stream stream = httpWebResponse.GetResponseStream();
			Encoding uTF = Encoding.UTF8;
			if (stream == null)
			{
				ULS.SendTraceTag(34616712u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "MSODS request with no response stream: [url=<name>{0}</name>]", new object[1] { url });
				throw new DirectoryUnavailableException($"MSODS request with no response stream: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}");
			}
			try
			{
				using StreamReader streamReader = new StreamReader(stream, uTF, detectEncodingFromByteOrderMarks: true);
				JsonTextReader val = new JsonTextReader((TextReader)streamReader);
				try
				{
					JToken result = JToken.ReadFrom((JsonReader)(object)val);
					ULS.SendTraceTag(34616713u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "MSODS response (Json): [url=<name>{0}</name>], [elapsed={1}ms], [contentlength={2}]", new object[3] { url, stopwatch.ElapsedMilliseconds, httpWebResponse.ContentLength });
					return result;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(34616714u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "MSODS request: [url=<name>{0}</name>], error while reading/parsing JSON response: {1}", new object[2]
				{
					url,
					Logs.ExceptionInfo(ex2)
				});
				throw new DirectoryUnavailableException($"MSODS request: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, error while reading/parsing JSON response: {Logs.ExceptionInfo(ex2)}");
			}
		}
		return null;
	}

	private string TryBase64Decode(string base64)
	{
		if (base64 == null)
		{
			return null;
		}
		try
		{
			return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
		}
		catch (Exception)
		{
			return null;
		}
	}

	public HttpWebResponse ExecuteRequestInternal(string url, IThrottlingManager throttlingManager)
	{
		//IL_0052: Expected O, but got Unknown
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Method = "GET";
		httpWebRequest.UseDefaultCredentials = false;
		if (_credentials == null)
		{
			AuthenticationResult val = null;
			try
			{
				val = _authenticationContext.AcquireToken(AbstractMsodsDirectoryConnector.GetUrlBase(url), _clientAssertionCertificate);
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (AdalException ex3)
			{
				AdalException ex4 = ex3;
				ULS.SendTraceTag(36790792u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request failed to get token: [url=<name>{0}</name>], [Message=<name>{1}</name>], [ErrorCode={2}], [Exception={3}]", new object[4]
				{
					url,
					((Exception)(object)ex4).Message,
					ex4.ErrorCode,
					Logs.ExceptionInfo((Exception)(object)ex4)
				});
				throw new DirectoryUnavailableException($"MSODS request failed to get token: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, Message=<name>{((Exception)(object)ex4).Message}</name>, ErrorCode={ex4.ErrorCode}");
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(36790793u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request failed to get token: [url=<name>{0}</name>], [Message=<name>{1}</name>], [Exception={2}]", new object[3]
				{
					url,
					ex5.Message,
					Logs.ExceptionInfo(ex5)
				});
				throw new DirectoryUnavailableException($"MSODS request failed to get token: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, Message=<name>{ex5.Message}</name>");
			}
			if (val == null)
			{
				ULS.SendTraceTag(36790794u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request null authentication result: [url=<name>{0}</name>]", new object[1] { url });
				throw new DirectoryUnavailableException($"MSODS request null authentication result: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}");
			}
			if (val.AccessToken == null)
			{
				ULS.SendTraceTag(36790795u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request null authentication token: [url=<name>{0}</name>]", new object[1] { url });
				throw new DirectoryUnavailableException($"MSODS request null authentication token: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}");
			}
			JwtSecurityToken val2;
			try
			{
				SecurityToken securityToken = ((SecurityTokenHandler)(object)handler).ReadToken(val.AccessToken);
				val2 = (JwtSecurityToken)(object)((securityToken is JwtSecurityToken) ? securityToken : null);
				if (val2 == null)
				{
					ULS.SendTraceTag(36790796u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request unparseable/non-JWT authentication token: [url=<name>{0}</name>] [token=<name>{1}</name>]", new object[2] { url, val.AccessToken });
				}
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(36790797u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request exception parsing authentication token: [url=<name>{0}</name>] [error={1}] [token=<name>{2}</name>]", new object[3] { url, ex6.Message, val.AccessToken });
				throw new DirectoryUnavailableException($"MSODS request exception parsing authentication token: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, error={ex6.Message}");
			}
			ULS.SendTraceTag(36790798u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "MSODS request authentication token: [url=<name>{0}</name>] [token=<name>{1}</name>] ", new object[2]
			{
				url,
				((object)val2).ToString()
			});
			httpWebRequest.Headers["Authorization"] = "Bearer " + val.AccessToken;
		}
		else
		{
			httpWebRequest.Credentials = _credentials;
		}
		httpWebRequest.PreAuthenticate = true;
		httpWebRequest.Accept = "application/json";
		throttlingManager.CheckThrottle();
		HttpWebResponse httpWebResponse = null;
		try
		{
			ULS.SendTraceTag(34616715u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "MSODS request: [url=<name>{0}</name>]", new object[1] { url });
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			if (httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				if (httpWebResponse.StatusCode == (HttpStatusCode)429)
				{
					throttlingManager.RecordThrottle(httpWebResponse.Headers.Get("Retry-After"));
				}
				else if (httpWebResponse.StatusCode == HttpStatusCode.ServiceUnavailable || httpWebResponse.StatusCode == HttpStatusCode.GatewayTimeout)
				{
					throttlingManager.RecordUnavailable(httpWebResponse.Headers.Get("Retry-After"));
				}
				ULS.SendTraceTag(34616716u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "MSODS request failed: [url=<name>{0}</name>], [HttpStatusCode={1}], [Description={2}]", new object[3] { url, httpWebResponse.StatusCode, httpWebResponse.StatusDescription });
				throw new DirectoryUnavailableException($"MSODS request failed: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, HttpStatusCode={httpWebResponse.StatusCode}, Description={httpWebResponse.StatusDescription}");
			}
			throttlingManager.RecordSuccessful();
			return httpWebResponse;
		}
		catch (ThreadAbortException)
		{
		}
		catch (WebException ex8)
		{
			switch (ex8.Status)
			{
			case WebExceptionStatus.Timeout:
				ULS.SendTraceTag(34616717u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "MSODS request timed out: [url=<name>{0}</name>], [ConnectionTimeout={1}], [Exception={2}]", new object[3] { url, httpWebRequest.Timeout, ex8 });
				throw new DirectoryUnavailableException($"MSODS request timed out: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, ConnectionTimeout={httpWebRequest.Timeout}");
			case WebExceptionStatus.ProtocolError:
				ULS.SendTraceTag(36790799u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request protocol error, WebException: [url=<name>{0}</name>], [Message=<name>{1}</name>], [Exception={2}]", new object[3]
				{
					url,
					ex8.Message,
					Logs.ExceptionInfo((Exception)ex8)
				});
				throw new DirectoryUnavailableException($"MSODS request protocol error, WebException: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, Message=<name>{ex8.Message}</name>");
			default:
				ULS.SendTraceTag(34616718u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request failed, WebException: [url=<name>{0}</name>], [status={1}], [Exception={2}]", new object[3]
				{
					url,
					ex8.Status,
					Logs.ExceptionInfo((Exception)ex8)
				});
				throw new DirectoryUnavailableException($"MSODS request failed, WebException: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, Status={ex8.Status}");
			}
		}
		catch (Exception ex9)
		{
			ULS.SendTraceTag(34616719u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "MSODS request failed, Exception: [url=<name>{0}</name>], [Exception={1}]", new object[2]
			{
				url,
				Logs.ExceptionInfo(ex9)
			});
			throw new DirectoryUnavailableException($"MSODS request failed, Exception: URL={AbstractMsodsDirectoryConnector.GetUrlBase(url)}, AADTenant={aadTenantId}, Exception={Logs.ExceptionInfo(ex9)}");
		}
		return null;
	}
}
