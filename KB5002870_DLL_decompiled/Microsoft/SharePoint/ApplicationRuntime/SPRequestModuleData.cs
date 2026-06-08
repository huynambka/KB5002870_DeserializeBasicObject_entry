using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Hosting;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPRequestModuleData
{
	private class SPFileNotFoundVirtualFile : SPVirtualFile
	{
		internal override bool IsLocalFile
		{
			get
			{
				string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
				throw new FileNotFoundException(message);
			}
		}

		internal SPFileNotFoundVirtualFile(string virtualPath)
			: base(virtualPath)
		{
		}

		internal override string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData basicRequestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		internal override string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		internal override PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		internal override string GetFileCacheKey(HttpContext context, SPRequestModuleData basicRequestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		internal override string GetFileHash(HttpContext context, SPRequestModuleData basicRequestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		internal override ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData basicRequestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		internal override ICollection GetChildDependencies(HttpContext context, SPRequestModuleData basicRequestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		internal override void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}

		public override Stream Open()
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
			throw new FileNotFoundException(message);
		}
	}

	private Uri _siteUrl;

	private IntPtr _userToken = IntPtr.Zero;

	private SPDatabaseFile _requestedFile;

	private long _bytes;

	private HybridDictionary _dictFiles;

	private HybridDictionary _dictDirs;

	private bool _dynamicWebPartsLoaded;

	private static readonly Guid unghostedPageRedirectKillSwitchId = new Guid("24751554-53BF-4CA1-A8B7-5A96B43CEB7C");

	private static readonly Guid pageTypeSetKillSwitchId = new Guid("24751554-53BF-4CA1-A8B7-5A96B43CEB7C");

	private static readonly Guid setGhostedPageKillSwitchId = new Guid("AC452453-0C2A-44C7-B323-AC1996790344");

	internal static readonly string specialVirtualPathForParseControl = "~/A8DE4D93-011D-4C53-A9D3-692D2B241816.aspx";

	internal Uri SiteUrl
	{
		get
		{
			return _siteUrl;
		}
		set
		{
			_siteUrl = value;
		}
	}

	internal long Bytes => _bytes;

	internal SPDatabaseFile RequestedFile => _requestedFile;

	internal IntPtr UserToken => _userToken;

	internal bool DynamicWebPartsLoaded
	{
		get
		{
			return _dynamicWebPartsLoaded;
		}
		set
		{
			_dynamicWebPartsLoaded = value;
		}
	}

	internal SPRequestModuleData(IntPtr userToken, Uri siteUrl)
	{
		_userToken = userToken;
		_siteUrl = siteUrl;
	}

	internal static SPRequestModuleData GetRequestData(HttpContext context, bool allowCreate)
	{
		SPRequestModuleData sPRequestModuleData = null;
		if (context != null)
		{
			sPRequestModuleData = (SPRequestModuleData)context.Items[typeof(SPRequestModuleData)];
		}
		ULS.SendTraceTag(20985739u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: context.Items cached SPRequestModuleData is : {0}", (sPRequestModuleData == null) ? "null" : "not null");
		if (allowCreate && sPRequestModuleData == null)
		{
			ULS.SendTraceTag(20985740u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: did not find requestData from context.Items");
			if (context != null && context.Request != null)
			{
				IntPtr token = context.Request.LogonUserIdentity.Token;
				ULS.SendTraceTag(20985741u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: before SPGlobal.GetVTIRequestUrl");
				Uri vTIRequestUrl = SPGlobal.GetVTIRequestUrl(context.Request, null);
				ULS.SendTraceTag(20985742u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: before constructing SPRequestModuleData, site url: {0}.", (vTIRequestUrl == null) ? "" : vTIRequestUrl.ToString());
				sPRequestModuleData = new SPRequestModuleData(token, vTIRequestUrl);
				ULS.SendTraceTag(20985743u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: newly constructed request data is : {0}", (sPRequestModuleData == null) ? "null" : "not null");
				context.Items[typeof(SPRequestModuleData)] = sPRequestModuleData;
			}
			else
			{
				sPRequestModuleData = null;
			}
		}
		return sPRequestModuleData;
	}

	internal void GetFileForRequest(HttpContext context, SPWeb web, SPResourcePath virtualPath, bool doServerRedirect, out SPResourcePath redirectPath, out string redirectUrlParams, bool allowCompleteRequest = false)
	{
		redirectPath = null;
		redirectUrlParams = null;
		SPSite site = web.Site;
		Uri pathUrl = new Uri(SiteUrl, SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(virtualPath), allowHashParameter: false));
		bool isAppWeb;
		bool fGhostedPage;
		Guid docId;
		uint docVersion;
		string timeLastModified;
		SPFileLevel spLevel;
		string masterPageUrl;
		string customMasterPageUrl;
		string webUrl;
		string siteUrl;
		Guid siteId;
		object buildDependencySetData;
		SPWebPartCollectionInitialState initialState;
		SPResourcePath siteRoot;
		object oMultipleMeetingDoclibRootFolders;
		bool objectIsList;
		Guid listId;
		bool isSafeForBuildProvider;
		string text = FetchWebPartPageInformationForInit(context, web, mainFileRequest: true, pathUrl, impersonate: false, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out spLevel, out masterPageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out initialState, out siteRoot, out redirectPath, out redirectUrlParams, out oMultipleMeetingDoclibRootFolders, out objectIsList, out listId, out _bytes, out isSafeForBuildProvider, allowCompleteRequest);
		if (context.Items.Contains("CompleteRequestWasCalled"))
		{
			return;
		}
		if (!SPResourcePath.IsNullOrEmpty(redirectPath))
		{
			if (doServerRedirect && SPRequestModule.ShouldDoServerRedirect(context, redirectPath.DecodedUrl, redirectUrlParams))
			{
				return;
			}
			string redirectUrl = redirectPath.DecodedUrl + redirectUrlParams;
			doRedirect(context, redirectUrl);
		}
		else if (!SPKillSwitch.IsActivated(unghostedPageRedirectKillSwitchId, "11/07/2016", "unghosted page redirection") && context.Request != null && !string.IsNullOrEmpty(context.Request.ServerVariables["ServerRedirectUrl"]) && !fGhostedPage)
		{
			ULS.SendTraceTag(20718860u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "This is customized page after redirection, needs to fall back to http 302 redirection.");
			string redirectUrl2 = (SPKillSwitch.IsActivated(SPRequestModule.EncodeServerRedirectUrl, "4/13/2017", "use encoded ServerRedirectUrl to set page context info") ? context.Request.ServerVariables["ServerRedirectUrl"] : HttpUtility.UrlDecode(context.Request.ServerVariables["ServerRedirectUrl"]));
			doRedirect(context, redirectUrl2, redirectUrlRewritten: true);
		}
		if (oMultipleMeetingDoclibRootFolders != null)
		{
			string strPageOwningListId = null;
			if (objectIsList)
			{
				strPageOwningListId = listId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
			web.MeetingInformation.SetMultipleMeetingDoclibRootFolders((object[,])oMultipleMeetingDoclibRootFolders, strPageOwningListId);
		}
		site.ServerRelativeUrlInternal = siteRoot;
		site.SiteId = siteId;
		if (text != null)
		{
			_requestedFile = new SPDatabaseFile(SPResourcePath.GetDecodedUrlOrDefault(virtualPath), isAppWeb, accessDenied: false, fGhostedPage, docId, docVersion, timeLastModified, spLevel, masterPageUrl, customMasterPageUrl, webUrl, siteUrl, siteId, web.SafeControls, SafeModeSettings.GetPageParserSettings(SPResourcePath.GetDecodedUrlOrDefault(virtualPath), getPhysicalPath(text, fGhostedPage)), text, buildDependencySetData, initialState, isSafeForBuildProvider);
			AddFileToRequestCache(_requestedFile);
			Utility.SetThreadCulture(web);
			Utility.SetWebPageType(web, text);
			if (!SPKillSwitch.IsActivated(pageTypeSetKillSwitchId, "03/07/2018", "Set Web IsGhosted"))
			{
				Utility.SetIsGhosted(web, fGhostedPage);
			}
			if (!SPKillSwitch.IsActivated(setGhostedPageKillSwitchId, "03/22/2017", "Set IsGhostedPage flag"))
			{
				SPUtility.SetThreadContextValue("IsGhostedPage", fGhostedPage);
			}
			SPControl.SetCookieParameters(context, web);
		}
	}

	private string getPhysicalPath(string pageContent, bool fGhostedPage)
	{
		string result = string.Empty;
		if (fGhostedPage && pageContent != null)
		{
			result = pageContent;
		}
		return result;
	}

	private void doRedirect(HttpContext context, string redirectUrl, bool redirectUrlRewritten = false)
	{
		if (context != null && context.Request != null && !string.IsNullOrEmpty(redirectUrl))
		{
			string text = null;
			if (context != null)
			{
				text = context.Request.Url.Query;
			}
			if (!string.IsNullOrEmpty(text) && !redirectUrlRewritten)
			{
				SPUtility.Redirect(redirectUrl, SPRedirectFlags.Static, context, HttpUtility.UrlDecode(text.Substring(1)));
			}
			else
			{
				SPUtility.Redirect(redirectUrl, SPRedirectFlags.Static, context);
			}
		}
	}

	internal SPSite GetSiteForRequestFile()
	{
		return SPControl.GetContextSite(HttpContext.Current);
	}

	internal SPWeb GetWebForRequestFile()
	{
		return SPControl.GetContextWeb(HttpContext.Current);
	}

	internal SPVirtualDirectory GetDirectory(HttpContext context, string path)
	{
		if (path.Length > 1)
		{
			char c = path[path.Length - 1];
			if (c == '/')
			{
				path = path.Substring(0, path.Length - 1);
			}
		}
		string key = path;
		if (_dictDirs == null)
		{
			_dictDirs = new HybridDictionary(caseInsensitive: false);
		}
		SPVirtualDirectory sPVirtualDirectory = (SPVirtualDirectory)_dictDirs[key];
		if (sPVirtualDirectory == null)
		{
			sPVirtualDirectory = new SPVirtualDirectory(path);
			_dictDirs[key] = sPVirtualDirectory;
		}
		return sPVirtualDirectory;
	}

	internal bool DirectoryExists(HttpContext context, string path)
	{
		return GetDirectory(context, path)?.Exists ?? false;
	}

	internal bool FileExists(HttpContext context, string path)
	{
		VirtualFile webPartPageData = GetWebPartPageData(context, path, throwIfFileNotFound: false);
		if (webPartPageData != null)
		{
			return true;
		}
		return false;
	}

	internal SPVirtualFile GetWebPartPageData(HttpContext context, string path, bool throwIfFileNotFound)
	{
		SPVirtualFile sPVirtualFile = null;
		if (IsValidVirtualPath(path))
		{
			sPVirtualFile = GetFileFromRequestCache(path);
			if (sPVirtualFile == null)
			{
				if (SPRequestModule.IsExcludedPath(path))
				{
					SPLocalFile sPLocalFile = new SPLocalFile(path, HostingEnvironment.MapPath(path));
					if (sPLocalFile.Exists)
					{
						AddFileToRequestCache(sPLocalFile);
						sPVirtualFile = sPLocalFile;
					}
				}
				else
				{
					bool isAppWeb;
					bool fGhostedPage;
					Guid docId;
					uint docVersion;
					string timeLastModified;
					SPFileLevel level;
					string masterpageUrl;
					string customMasterPageUrl;
					string webUrl;
					string siteUrl;
					Guid siteId;
					object buildDependencySetData;
					bool isSafeForBuildProvider;
					string text = FetchWebPartPageInformation(context, path, impersonate: true, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out level, out masterpageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out isSafeForBuildProvider);
					SPWeb webForRequestFile = GetWebForRequestFile();
					SafeControls safeControls = null;
					if (webForRequestFile != null)
					{
						safeControls = webForRequestFile.SafeControls;
						try
						{
							if (text == null && path == specialVirtualPathForParseControl.Substring(1))
							{
								ULS.SendTraceTag(592544781u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "re-fetch page with new path {0}.", path);
								path = SPUrlUtility.CombineUrl(webForRequestFile.ServerRelativeUrl, webForRequestFile.WelcomePageForSPD);
								text = FetchWebPartPageInformation(context, path, impersonate: true, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out level, out masterpageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out isSafeForBuildProvider);
								if (text == null)
								{
									ULS.SendTraceTag(592510987u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "re-fetch page with new path {0} failed.", path);
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(592544780u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Error while fetch page {0} with exception: {1}", path, ex);
						}
					}
					sPVirtualFile = ((text != null && safeControls != null) ? ((SPVirtualFile)new SPDatabaseFile(path, isAppWeb, accessDenied: false, fGhostedPage, docId, docVersion, timeLastModified, level, masterpageUrl, customMasterPageUrl, webUrl, siteUrl, siteId, safeControls, SafeModeSettings.GetPageParserSettings(path, getPhysicalPath(text, fGhostedPage)), text, buildDependencySetData, null, isSafeForBuildProvider)) : ((SPVirtualFile)new SPFileNotFoundVirtualFile(path)));
					AddFileToRequestCache(sPVirtualFile);
				}
			}
			else if (sPVirtualFile is SPDatabaseFile)
			{
				SPDatabaseFile sPDatabaseFile = sPVirtualFile as SPDatabaseFile;
				if (sPDatabaseFile.AccessDenied)
				{
					UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
					SPGlobal.HandleUnauthorizedAccessException(ex2);
					throw ex2;
				}
			}
			if (sPVirtualFile is SPFileNotFoundVirtualFile)
			{
				sPVirtualFile = null;
			}
		}
		if (sPVirtualFile == null && throwIfFileNotFound)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", path);
			throw new FileNotFoundException(message);
		}
		return sPVirtualFile;
	}

	internal string FetchWebPartPageInformation(HttpContext context, string path, bool impersonate, out bool isAppWeb, out bool fGhostedPage, out Guid docId, out uint docVersion, out string timeLastModified, out SPFileLevel level, out string masterpageUrl, out string customMasterPageUrl, out string webUrl, out string siteUrl, out Guid siteId, out object buildDependencySetData, out bool isSafeForBuildProvider)
	{
		SPWebPartCollectionInitialState initialState;
		SPResourcePath siteRoot;
		SPResourcePath redirectPath;
		string redirectParams;
		object oMultipleMeetingDoclibRootFolders;
		bool objectIsList;
		Guid listId;
		long bytes;
		return FetchWebPartPageInformationForInit(context, null, mainFileRequest: false, path, impersonate, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out level, out masterpageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out initialState, out siteRoot, out redirectPath, out redirectParams, out oMultipleMeetingDoclibRootFolders, out objectIsList, out listId, out bytes, out isSafeForBuildProvider);
	}

	internal static bool IsValidVirtualPath(string path)
	{
		if (path == null || path.Length < 1)
		{
			return false;
		}
		if (path[0] != '/' || path.IndexOf('?') >= 0)
		{
			return false;
		}
		return true;
	}

	private void AddFileToRequestCache(SPVirtualFile file)
	{
		if (_dictFiles == null)
		{
			_dictFiles = new HybridDictionary(caseInsensitive: false);
		}
		string virtualPathLookupKey = file.VirtualPathLookupKey;
		if (!_dictFiles.Contains(virtualPathLookupKey))
		{
			_dictFiles[file.VirtualPathLookupKey] = file;
		}
	}

	private SPVirtualFile GetFileFromRequestCache(string virtualPath)
	{
		if (_dictFiles == null)
		{
			_dictFiles = new HybridDictionary(caseInsensitive: false);
		}
		return _dictFiles[virtualPath.ToUpperInvariant()] as SPVirtualFile;
	}

	[PoundPercentUnsafe("Use Uri based FetchWebPartPageInformationForInit", "5e2c0787-71d8-4f8b-be56-c27ea0411111")]
	private string FetchWebPartPageInformationForInit(HttpContext context, SPWeb spweb, bool mainFileRequest, string path, bool impersonate, out bool isAppWeb, out bool fGhostedPage, out Guid docId, out uint docVersion, out string timeLastModified, out SPFileLevel spLevel, out string masterPageUrl, out string customMasterPageUrl, out string webUrl, out string siteUrl, out Guid siteId, out object buildDependencySetData, out SPWebPartCollectionInitialState initialState, out SPResourcePath siteRoot, out SPResourcePath redirectPath, out string redirectParams, out object oMultipleMeetingDoclibRootFolders, out bool objectIsList, out Guid listId, out long bytes, out bool isSafeForBuildProvider, bool allowCompleteRequest = false)
	{
		Uri pathUrl = new Uri(SiteUrl, SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(SPResourcePath.FromDecodedUrl(path)), allowHashParameter: false));
		return FetchWebPartPageInformationForInit(context, spweb, mainFileRequest, pathUrl, impersonate, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out spLevel, out masterPageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out initialState, out siteRoot, out redirectPath, out redirectParams, out oMultipleMeetingDoclibRootFolders, out objectIsList, out listId, out bytes, out isSafeForBuildProvider, allowCompleteRequest);
	}

	private string FetchWebPartPageInformationForInit(HttpContext context, SPWeb spweb, bool mainFileRequest, Uri pathUrl, bool impersonate, out bool isAppWeb, out bool fGhostedPage, out Guid docId, out uint docVersion, out string timeLastModified, out SPFileLevel spLevel, out string masterPageUrl, out string customMasterPageUrl, out string webUrl, out string siteUrl, out Guid siteId, out object buildDependencySetData, out SPWebPartCollectionInitialState initialState, out SPResourcePath siteRoot, out SPResourcePath redirectPath, out string redirectParams, out object oMultipleMeetingDoclibRootFolders, out bool objectIsList, out Guid listId, out long bytes, out bool isSafeForBuildProvider, bool allowCompleteRequest = false)
	{
		bool flag = false;
		string text = null;
		fGhostedPage = false;
		isAppWeb = false;
		docId = Guid.Empty;
		docVersion = 0u;
		timeLastModified = string.Empty;
		spLevel = SPFileLevel.Published;
		masterPageUrl = string.Empty;
		customMasterPageUrl = string.Empty;
		webUrl = string.Empty;
		siteUrl = string.Empty;
		buildDependencySetData = null;
		isSafeForBuildProvider = true;
		initialState = null;
		siteRoot = null;
		siteId = Guid.Empty;
		redirectPath = null;
		redirectParams = null;
		oMultipleMeetingDoclibRootFolders = null;
		objectIsList = false;
		listId = Guid.Empty;
		bytes = 0L;
		try
		{
			SPWeb sPWeb = null;
			if (spweb == null && !mainFileRequest)
			{
				sPWeb = GetWebForRequestFile();
				if (sPWeb != null)
				{
					spweb = new SPWeb(sPWeb.Site, pathUrl.ToString(), bExactWebUrl: false);
					flag = true;
				}
			}
			PageView requestedView = SPWeb.PageViewFromUri(SiteUrl, HttpContext.Current);
			SecurityContext securityContext = null;
			if (spweb != null)
			{
				byte level;
				uint dependencyCount;
				object buildDependencies;
				try
				{
					try
					{
						if (impersonate)
						{
							securityContext = SecurityContext.Impersonate(UserToken);
						}
						text = spweb.GetWebPartPageContent(pathUrl, 0, requestedView, context, forRender: true, includeHidden: false, mainFileRequest, fetchDependencyInformation: true, out fGhostedPage, out siteRoot, out siteId, out bytes, out docId, out docVersion, out timeLastModified, out level, out buildDependencySetData, out dependencyCount, out buildDependencies, out initialState, out oMultipleMeetingDoclibRootFolders, out redirectPath, out redirectParams, out objectIsList, out listId, out isSafeForBuildProvider, allowCompleteRequest);
						if (context.Items.Contains("CompleteRequestWasCalled"))
						{
							return null;
						}
					}
					finally
					{
						securityContext?.Dispose();
					}
				}
				catch
				{
					throw;
				}
				if (text != null)
				{
					if (!mainFileRequest && sPWeb.IsAppWeb && !spweb.ID.Equals(sPWeb.ID))
					{
						string s = SPResource.GetString("FileDependencyNotAllowedForAppWeb", pathUrl, sPWeb.Site.DefaultPageUrl);
						throw new WebPartPageUserException(s);
					}
					webUrl = spweb.ServerRelativeUrl;
					isAppWeb = spweb.IsAppWeb;
					siteUrl = spweb.Site.ServerRelativeUrl;
					masterPageUrl = spweb.MasterUrl;
					customMasterPageUrl = spweb.CustomMasterUrl;
					spLevel = (SPFileLevel)level;
					int compatibilityLevel = spweb.Site.CompatibilityLevel;
					LoadFilesFromDependendencyInformation(dependencyCount, siteId, siteUrl, compatibilityLevel, spweb.SafeControls, (object[,])buildDependencies);
				}
			}
		}
		finally
		{
			if (flag)
			{
				spweb?.Close();
			}
		}
		return text;
	}

	internal void LoadFilesFromDependendencyInformation(uint dependencyCount, Guid siteId, string siteUrl, int compatibilityLevel, SafeControls safeControls, object[,] buildDependencies)
	{
		if (buildDependencies == null || dependencyCount < 1)
		{
			return;
		}
		for (int i = 0; i < dependencyCount; i++)
		{
			string virtualPath = buildDependencies[0, i] as string;
			if (GetFileFromRequestCache(virtualPath) != null)
			{
				continue;
			}
			bool isAppWeb = false;
			bool accessDenied = (bool)buildDependencies[1, i];
			string webUrl = (string)buildDependencies[2, i];
			string text = (string)buildDependencies[3, i];
			string text2 = (string.IsNullOrEmpty(text) ? null : SPUtility.GetVersionedGenericSetupPath(Path.Combine("Template", text), compatibilityLevel));
			string timeLastModified = (string)buildDependencies[5, i];
			string masterPageUrl = (string)buildDependencies[6, i];
			string customMasterPageUrl = (string)buildDependencies[7, i];
			uint docVersion = (uint)buildDependencies[8, i];
			byte[] b = (byte[])buildDependencies[9, i];
			object buildDependencySetData = buildDependencies[10, i];
			byte[] array = (byte[])buildDependencies[11, i];
			if (array.Length > 0)
			{
				Guid g = new Guid(array);
				if (!Guid.Empty.Equals(g))
				{
					isAppWeb = true;
				}
			}
			Guid docId = new Guid(b);
			bool fGhostedPage;
			string pageContent;
			if (text2 != null)
			{
				fGhostedPage = true;
				pageContent = text2;
			}
			else
			{
				pageContent = null;
				fGhostedPage = false;
			}
			SPDatabaseFile file = new SPDatabaseFile(virtualPath, isAppWeb, accessDenied, fGhostedPage, docId, docVersion, timeLastModified, SPFileLevel.Published, masterPageUrl, customMasterPageUrl, webUrl, siteUrl, siteId, safeControls, SafeModeSettings.GetPageParserSettings(virtualPath, getPhysicalPath(pageContent, fGhostedPage)), pageContent, buildDependencySetData, null, isSafeForBuildProvider: true);
			AddFileToRequestCache(file);
		}
	}
}
