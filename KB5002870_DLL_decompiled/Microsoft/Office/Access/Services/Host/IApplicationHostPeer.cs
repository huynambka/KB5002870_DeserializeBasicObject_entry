using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.Host;

internal interface IApplicationHostPeer
{
	IResources Resources { get; }

	bool CatchAccessDeniedException { get; set; }

	bool Valid { get; }

	ISecureStoreManager GetSecureStoreManager(LoginType loginType);

	ISecureStoreManager GetSecureStoreManager(LoginType loginType, SPServiceContext context);

	BlobStorage GetBlobStorage(BlobStorageType storageType, NetworkCredential credential, IBlobStorage secondaryStorage);

	DatabaseStorageHost GetDatabaseStorageHost(DatabaseStorageType storageType, Guid siteId, Guid webId);

	RequestContext GetRequestContext();

	void ValidateApplicationEntryPoint();

	string BuildDatePickerQueryString();

	string GetAppName();

	string GetUserCulture();

	string MakeFullUrl(string strUrl);

	string GetBrowserCacheSafeLayoutsUrl(string filename);

	int GetCanaryTimeout();

	string ThemedImageClusterUrl(string imageFilename, string themeKey);

	bool ValidateCanary();

	void SetAppPrincipalIdentifier(string appPrincipalIdentifier);

	void HandleAccessDenied(Exception ex);

	bool Redirect(string url);

	bool RedirectToPage(string pagePath);

	string GetLocalizedString(string source, string resource, uint lcid);

	void TransferToErrorPage(string message, string linkText, string linkUrl);

	int LocalToJulianDay(int year, int month, int day);

	void RegisterScriptMenu(Page page, HttpContext context);

	void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer);

	void RegisterScript(Page page, string name, bool localizable, bool defer);

	IMonitoredScopePeer CreateMonitoredScopePeer(string trace, uint? executionThreshold);

	string GetApplicationPoolAccountName();

	bool IsHosted();

	Uri GetRequestUrl();

	string GetWebUrl();

	int GetMaxDatabasesPerLogicalServer();

	bool CheckUserHasAccessServicesLicense();

	bool IsAccessServicesEnabled(string siteUrl);

	bool IsAccessServicesEnabled(Guid siteId);

	bool IsAccessServicesNewAppEnabled(string siteUrl);

	bool IsAccessServicesNewAppEnabled(Guid siteId);

	string GetMarketPlaceServiceUrl();

	void SendEmail(Guid siteId, string fromName, string to, string cc, string bcc, string subject, string body);

	void RegisterAlchemyAppToAAD(List<Uri> redirectUrls);

	void RegisterAlchemyAppToAAD(List<Uri> redirectUrls, Dictionary<Guid, List<Guid>> permissionList);

	void DeregisterAlchemyAppFromAAD();

	void SetAppRequireResourceAccessScope(Dictionary<Guid, List<Guid>> permissionList);

	string DisplayNameOfPrincipal(string input);
}
