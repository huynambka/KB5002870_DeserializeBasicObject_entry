using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "openWithSet", RequiredRight = ResourceRight.None, ServerTypeId = "E8413198-DA24-499B-911E-4256CE2D3FE6", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class OpenWithSet
{
	internal static readonly Guid WebEmbedFactoringKillswitch = Guid.Parse("4F2DEA17-D1C5-4348-81DD-526CAE2D828F");

	internal static readonly Guid PreviewEmbedFactoringKillswitch = Guid.Parse("9A555E1A-B4EB-4B54-B6DB-74FAB27B14B3");

	internal static readonly Guid WebFromItemKillswitch = Guid.Parse("53D53EC6-55DD-47CC-8AE9-91A37477C9A5");

	internal static readonly Guid OneUpPreauthFixKillswitch = Guid.Parse("2CCE1B96-9461-4338-8145-1495D25B685E");

	private FileSystemItem m_item;

	[ClientCallableProperty(Name = "web", RequiredRight = ResourceRight.None, SetProperty = false)]
	public OpenWithApp Web => null;

	[ClientCallableProperty(Name = "webEmbed", RequiredRight = ResourceRight.None, SetProperty = false)]
	public OpenWithApp WebEmbed
	{
		get
		{
			if (!SPWOPIHost.IsPreAuthWopiFeatureEnabled || !SPWOPIHost.IsPreAuthWopiEmbedPageFeatureEnabled)
			{
				ULS.SendTraceTag(16819678u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "WopiEmbed endpoint hit when it is not enabled. {0}, {1}", new object[2]
				{
					SPWOPIHost.IsPreAuthWopiFeatureEnabled,
					SPWOPIHost.IsPreAuthWopiEmbedPageFeatureEnabled
				});
				return null;
			}
			if (!FeatureHelper.Instance.IsKilled(WebEmbedFactoringKillswitch, "11/2/2017", "WebEmbedFactoringKillswitch"))
			{
				try
				{
					string wopiEmbedUrl = GetWopiEmbedUrl(m_item, (SPWOPIAction)0);
					OpenWithApp openWithApp = new OpenWithApp();
					openWithApp.App = null;
					openWithApp.ViewUrl = wopiEmbedUrl;
					openWithApp.ViewPostParameters = null;
					openWithApp.EditUrl = null;
					openWithApp.EditPostParameters = null;
					return openWithApp;
				}
				catch (NotSupportedException)
				{
					return null;
				}
			}
			if (m_item.IsFolder)
			{
				ULS.SendTraceTag(16819679u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "WopiEmbed endpoint hit for folder. null returned.");
				return null;
			}
			string text = null;
			SPFile file = m_item.Item.File;
			try
			{
				long num = 0L;
				string preAuthTokenForWopi = SPWOPIHost.GetPreAuthTokenForWopi(file, ref num);
				text = SPWOPIHost.GetFrameUrl(file.Web.Url, file.UniqueId, (SPWOPIAction)0, preAuthTokenForWopi, (string)null, (string)null);
				ULS.SendTraceTag(16819680u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Got token and embed url for file: {0} url length: {1}  tokenLength: {2}", new object[3]
				{
					file.UniqueId.ToString("D"),
					text.Length,
					preAuthTokenForWopi.Length
				});
				if (text.Length > 1900 && text.Length <= 2048)
				{
					ULS.SendTraceTag(18110286u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Embed url is between 1900 and 2048 characters. webUrl: {0} file: {1} url length: {2}  tokenLength: {3}", new object[4]
					{
						file.Web.Url,
						file.UniqueId.ToString("D"),
						text.Length,
						preAuthTokenForWopi.Length
					});
				}
				else if (text.Length > 2048)
				{
					ULS.SendTraceTag(18110287u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Embed url exceeds 2048 characters. webUrl: {0} file: {1} url length: {2}  tokenLength: {3}", new object[4]
					{
						file.Web.Url,
						file.UniqueId.ToString("D"),
						text.Length,
						preAuthTokenForWopi.Length
					});
				}
			}
			catch (NotSupportedException ex2)
			{
				ULS.SendTraceTag(16819681u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to get embed url for file {0}. Filetype may not be supported: {1}", new object[2]
				{
					file.UniqueId.ToString("D"),
					ex2.ToString()
				});
				return null;
			}
			OpenWithApp openWithApp2 = new OpenWithApp();
			openWithApp2.App = null;
			openWithApp2.ViewUrl = text;
			openWithApp2.ViewPostParameters = null;
			openWithApp2.EditUrl = null;
			openWithApp2.EditPostParameters = null;
			return openWithApp2;
		}
	}

	[ClientCallableProperty(Name = "wopi", RequiredRight = ResourceRight.None, SetProperty = false)]
	public OpenWithApp Wopi
	{
		get
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			if (!SPWOPIHost.IsPreAuthWopiFeatureEnabled)
			{
				ULS.SendTraceTag(16819682u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Wopi endpoint hit when underlying feature is not enabled. {0}", new object[1] { SPWOPIHost.IsPreAuthWopiFeatureEnabled });
				return null;
			}
			HttpContext httpRequestContext = SPContext.Current.HttpRequestContext;
			if (!CanCallerAccessWopiToken())
			{
				ULS.SendTraceTag(16808024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The caller is not allowed to access wopi token");
				return null;
			}
			string text = default(string);
			string text3 = default(string);
			long num = default(long);
			try
			{
				SPWOPIAction val = (SPWOPIAction)10;
				object file = m_item.Item.File;
				SPWeb web;
				if (!FeatureHelper.Instance.IsKilled(WebFromItemKillswitch, "12/01/2017", "Get the web from current item instead of current context"))
				{
					web = m_item.Item.Web;
					ULS.SendTraceTag(26005637u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "openWith/Wopi webId:{0}; webLanguage:{1}; webLocaleId:{2}", new object[3]
					{
						web.ID,
						web.Language,
						web.RegionalSettings.LocaleId
					});
				}
				else
				{
					web = SPContext.Current.Web;
				}
				string text2 = default(string);
				string text4 = default(string);
				string text5 = default(string);
				string[] array = default(string[]);
				SPWOPIHost.GetWOPITargetInternalExForGraph(httpRequestContext, web, ref file, ref val, web.RegionalSettings, (string)null, ref text, ref text2, ref text3, ref num, ref text4, ref text5, ref array, (string)null);
			}
			catch (NotSupportedException ex)
			{
				ULS.SendTraceTag(16808025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, ex.ToString());
				return null;
			}
			ULS.SendTraceTag(16808026u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "wopiTarget: {0}; accessToken: {1}; accessTokenTtl: {2}", new object[3] { text, text3, num });
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text3))
			{
				ULS.SendTraceTag(16808027u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Cannot get wopiTarget or access token.");
				return null;
			}
			OpenWithApp openWithApp = new OpenWithApp();
			openWithApp.App = null;
			openWithApp.ViewUrl = null;
			openWithApp.ViewPostParameters = null;
			openWithApp.EditUrl = GetEditUrl(text);
			openWithApp.EditPostParameters = GetEditPostParameters(text, text3, num);
			return openWithApp;
		}
	}

	[ClientCallableProperty(Name = "previewEmbed", RequiredRight = ResourceRight.None, SetProperty = false)]
	public OpenWithApp PreviewEmbed
	{
		get
		{
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2OpenWithPreviewEmbed))
			{
				if (!FeatureHelper.Instance.IsKilled(PreviewEmbedFactoringKillswitch, "11/3/2017", "PreviewEmbedFactoringKillswitch"))
				{
					OpenWithApp openWithApp = new OpenWithApp();
					openWithApp.ViewUrl = Get1UpEmbedUrl(m_item, null, 1.0);
					return openWithApp;
				}
				SPWeb web = m_item.Drive.Web;
				DateTime dateTime = DateTime.UtcNow + TimeSpan.FromHours(1.0);
				UriBuilder uriBuilder = new UriBuilder(web.Url);
				uriBuilder.Path = uriBuilder.Path.TrimEnd('/') + "/_api/";
				string hashedProofToken = ProofTokenUtility.GetHashedProofToken(web, uriBuilder.Uri, dateTime, false, false, false);
				string viewUrl = $"https://www.onedrive.com/embed?webUrl={HttpUtility.UrlEncode(web.Url)}&id={HttpUtility.UrlEncode(m_item.ServerRelativeUrl)}&authToken={hashedProofToken}";
				OpenWithApp openWithApp2 = new OpenWithApp();
				openWithApp2.ViewUrl = viewUrl;
				return openWithApp2;
			}
			return null;
		}
	}

	public OpenWithSet(FileSystemItem item)
	{
		m_item = item;
	}

	internal static string GetWopiEmbedUrl(FileSystemItem item, SPWOPIAction action)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (item.IsFolder)
		{
			ULS.SendTraceTag(25289938u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "WopiEmbed endpoint hit for folder, not supported.");
			throw new NotSupportedException("Wopi is not supported for folders");
		}
		string text = null;
		SPFile file = item.Item.File;
		try
		{
			long num = 0L;
			string preAuthTokenForWopi = SPWOPIHost.GetPreAuthTokenForWopi(file, ref num);
			text = SPWOPIHost.GetFrameUrl(file.Web.Url, file.UniqueId, action, preAuthTokenForWopi, (string)null, (string)null);
			ULS.SendTraceTag(25289939u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Got token and embed url for file: {0} url length: {1}  tokenLength: {2}", new object[3]
			{
				file.UniqueId.ToString("D"),
				text.Length,
				preAuthTokenForWopi.Length
			});
			if (text.Length > 1900 && text.Length <= 2048)
			{
				ULS.SendTraceTag(25289940u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Embed url is between 1900 and 2048 characters. webUrl: {0} file: {1} url length: {2}  tokenLength: {3}", new object[4]
				{
					file.Web.Url,
					file.UniqueId.ToString("D"),
					text.Length,
					preAuthTokenForWopi.Length
				});
			}
			else if (text.Length > 2048)
			{
				ULS.SendTraceTag(25289941u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Embed url exceeds 2048 characters. webUrl: {0} file: {1} url length: {2}  tokenLength: {3}", new object[4]
				{
					file.Web.Url,
					file.UniqueId.ToString("D"),
					text.Length,
					preAuthTokenForWopi.Length
				});
			}
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(25289942u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to get embed url for file {0}. Filetype may not be supported: {1}", new object[2]
			{
				file.UniqueId.ToString("D"),
				ex.ToString()
			});
			throw new NotSupportedException("Failed to get WOPI embed url for file. Filetype may not be supported.", ex);
		}
		return text;
	}

	internal static string Get1UpEmbedUrl(FileSystemItem item, string page, double zoom)
	{
		SPWeb web = item.Drive.Web;
		DateTime dateTime = DateTime.UtcNow + TimeSpan.FromHours(1.0);
		UriBuilder uriBuilder = (FeatureHelper.Instance.IsKilled(OneUpPreauthFixKillswitch, "3/28/2018", "OneUpPreauthFixKillswitch") ? new UriBuilder(web.Url) : new UriBuilder(web.Path.ToUri()));
		uriBuilder.Path = uriBuilder.Path.TrimEnd('/') + "/_api/";
		string hashedProofToken = ProofTokenUtility.GetHashedProofToken(web, uriBuilder.Uri, dateTime, false, false, false);
		return $"https://www.onedrive.com/embed?webUrl={HttpUtility.UrlEncode(web.Url)}&id={HttpUtility.UrlEncode(item.ServerRelativeUrl)}{MakeEmbedObjectQueryString(page, zoom)}&authToken={hashedProofToken}";
	}

	internal static string MakeEmbedObjectQueryString(string page, double zoom)
	{
		List<string> list = new List<string>();
		if (page != null)
		{
			list.Add($"\"p\":{page}");
		}
		if (zoom != 1.0)
		{
			list.Add($"\"z\":{zoom}");
		}
		if (list.Count > 0)
		{
			string str = "{" + string.Join(",", list) + "}";
			string arg = HttpUtility.UrlEncode(str);
			return $"&embed={arg}";
		}
		return string.Empty;
	}

	private bool CanCallerAccessWopiToken()
	{
		if (SPAppRequestContext.Current == null)
		{
			ULS.SendTraceTag(16808028u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not app request.");
			return false;
		}
		string text = SPAppRequestContext.Current.ClientId;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StoreAssertingIdentity) && SPWOPIHost.IsPreAuthWopiFeatureEnabled)
		{
			SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
			if (withoutCreating == null)
			{
				ULS.SendTraceTag(17881025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Unable to find SPSharedRequestContext on thread and therefore unable to verify that this call to get the wopi token is allowed. Therefore default to not allowed.");
				return false;
			}
			text = withoutCreating.AssertingAppId;
			ULS.SendTraceTag(17881026u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Got asserting appId from SPSharedRequestContext. assertingAppId: {0}", new object[1] { (text == null) ? "null" : text });
			if (text == null)
			{
				ULS.SendTraceTag(17881027u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "appId is null so app is not allowed to access wopi endpoint, checking if app is allowed to get wopi tokens for dev AGS deployments.");
				Guid guid = new Guid("61bb28a4-32f4-4a69-af00-f984d7b6136d");
				if (SPKillSwitch.IsActivated(guid, "10/10/2016", "AssertingAppIdKillSwitch"))
				{
					return IsKnownAppIdForDevboxAgsDeployment(SPAppRequestContext.Current.ClientId);
				}
				ULS.SendTraceTag(20316259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Asserting appId is null on shared context, so use appId from App Request Context.");
				text = SPAppRequestContext.Current.ClientId;
			}
		}
		if (!IsAppIdTrusted(text))
		{
			ULS.SendTraceTag(16808029u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The app {0} is not allowed to call this API.", new object[1] { text });
			return false;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StoreAssertingIdentity) && SPWOPIHost.IsPreAuthWopiFeatureEnabled)
		{
			ULS.SendTraceTag(17881028u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Asserting appId from SPSharedRequestContext is authorized to get wopi token:  assertingAppId: {0}", new object[1] { (text == null) ? "null" : text });
		}
		return true;
	}

	private bool IsAppIdTrusted(string appId)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StoreAssertingIdentity))
		{
			string[] appsTrustedForAccessWopi = FileServiceConstants.AppsTrustedForAccessWopi;
			foreach (string strA in appsTrustedForAccessWopi)
			{
				if (string.Compare(strA, appId, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
		}
		else if (FileServiceConstants.AppsTrustedForAccessWopi.Contains(appId))
		{
			return true;
		}
		return IsKnownAppIdForDevboxAgsDeployment(appId);
	}

	private static bool IsKnownAppIdForDevboxAgsDeployment(string appId)
	{
		foreach (SPFileServiceKnownAppId fileWopiKnownAppId in SPWebService.ContentService.FileWopiKnownAppIds)
		{
			if (string.Compare(fileWopiKnownAppId.AppId, appId, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private string GetEditUrl(string wopiTarget)
	{
		int num = wopiTarget.IndexOf('?');
		if (num < 0)
		{
			return wopiTarget;
		}
		return wopiTarget.Substring(0, num);
	}

	private string GetEditPostParameters(string wopiTarget, string accessToken, long accessTokenTtl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = wopiTarget.IndexOf('?');
		if (num != -1 && wopiTarget.Length > num + 1)
		{
			stringBuilder.Append(wopiTarget.Substring(num + 1, wopiTarget.Length - num - 1));
		}
		stringBuilder.Append("&wopiAccessToken=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(accessToken));
		stringBuilder.Append("&wopiAccessTokenTtl=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(accessTokenTtl.ToString(CultureInfo.InvariantCulture)));
		return stringBuilder.ToString();
	}
}
