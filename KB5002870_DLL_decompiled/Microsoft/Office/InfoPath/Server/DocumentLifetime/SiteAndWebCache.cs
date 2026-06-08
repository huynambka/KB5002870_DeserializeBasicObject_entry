using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class SiteAndWebCache
{
	internal class FileRecord
	{
		private SPFile _file;

		private SPFileVersion _fileVersion;

		private bool _bUseVersion;

		private string _cachedETag;

		internal SPFile File => _file;

		internal string CachedETag
		{
			get
			{
				return _cachedETag;
			}
			set
			{
				_cachedETag = value;
			}
		}

		internal SPFileVersion FileVersion => _fileVersion;

		internal bool IsVersionedFile => _bUseVersion;

		internal FileRecord(SPFile file)
		{
			_file = file;
		}

		internal FileRecord(SPFileVersion fileVersion)
		{
			_fileVersion = fileVersion;
			_bUseVersion = true;
		}
	}

	internal enum PermissionsType
	{
		ServerRendering,
		GetStream
	}

	internal enum UrlSyntaxType
	{
		RelativeToSiteCollection,
		PrefixSyntax
	}

	internal enum FileAccessStatus
	{
		Unknown,
		Browser,
		NotPresent,
		NoAccess
	}

	private const string SiteCollectionUrlPrefixSlash = "~sitecollection/";

	private const string SiteCollectionUrlPrefixBackSlash = "~sitecollection\\";

	private const int SiteCollectionUrlPrefixLength = 16;

	private const string WebUrlPrefixSlash = "~site/";

	private const string WebUrlPrefixBackSlash = "~site\\";

	private const int WebUrlPrefixLength = 6;

	internal const string ListUrlPrefixSlash = "~list/";

	internal const string FormFolderName = "FORMS";

	private SPSite _requestSite;

	private SPWeb _requestWeb;

	private bool _dontReleaseRequestSite;

	private bool _dontReleaseRequestWeb;

	private Dictionary<string, SPSite> _openedSites;

	private Dictionary<string, SPWeb> _openedWebs;

	private Dictionary<string, FileRecord> _openedFiles;

	private UserInfoCache _userInfoCache;

	private bool? _supportFeaturePresent;

	private string _layoutsRoot;

	private string _serverStaticResourcePage;

	private string _cultureInfoTemplate;

	private string _cultureInvariantDataTemplate;

	private int? _compatibilityLevel;

	internal static string SiteCollectionUrlPrefix => "~sitecollection/";

	internal bool? SupportFeaturePresent
	{
		get
		{
			return _supportFeaturePresent;
		}
		set
		{
			_supportFeaturePresent = value;
		}
	}

	private SiteAndWebCache()
	{
		_openedSites = new Dictionary<string, SPSite>(StringComparer.OrdinalIgnoreCase);
		_openedWebs = new Dictionary<string, SPWeb>(StringComparer.OrdinalIgnoreCase);
		_openedFiles = new Dictionary<string, FileRecord>(StringComparer.OrdinalIgnoreCase);
	}

	internal static SiteAndWebCache Fetch()
	{
		SiteAndWebCache siteAndWebCache = GlobalStorage.GetItem<SiteAndWebCache>(GlobalItems.SiteAndWebCache);
		if (siteAndWebCache == null)
		{
			siteAndWebCache = new SiteAndWebCache();
			GlobalStorage.SetItem(GlobalItems.SiteAndWebCache, siteAndWebCache);
		}
		return siteAndWebCache;
	}

	internal void InitializeFromPTCContext(string originalRequestSiteLocation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		try
		{
			_requestSite = new SPSite(originalRequestSiteLocation);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1831891563u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Unexpected, "FormServer Partial Trust- Unexpected exception {0} when creating SPSite {1}", ex.ToString(), originalRequestSiteLocation);
			throw;
		}
		_requestWeb = _requestSite.OpenWeb();
	}

	internal static void Clear()
	{
		SiteAndWebCache item = GlobalStorage.GetItem<SiteAndWebCache>(GlobalItems.SiteAndWebCache);
		if (item == null)
		{
			return;
		}
		GlobalStorage.Remove(GlobalItems.SiteAndWebCache);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831891564u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Disposing all cached sites.");
		}
		foreach (SPWeb value in item._openedWebs.Values)
		{
			if (value != null && (!item._dontReleaseRequestWeb || value != item._requestWeb))
			{
				value.Close();
			}
		}
		if ((PartialTrustExecutorHelper.IsPartialTrustAppDomain || PartialTrustExecutorHelper.IsProxyAppDomain) && item._requestWeb != null)
		{
			item._requestWeb.Close();
		}
		item._requestWeb = null;
		item._dontReleaseRequestWeb = false;
		foreach (SPSite value2 in item._openedSites.Values)
		{
			if (value2 != null && (!item._dontReleaseRequestSite || value2 != item._requestSite))
			{
				value2.Close();
			}
		}
		if ((PartialTrustExecutorHelper.IsPartialTrustAppDomain || PartialTrustExecutorHelper.IsProxyAppDomain) && item._requestSite != null)
		{
			item._requestSite.Close();
		}
		item._requestSite = null;
		item._dontReleaseRequestSite = false;
		item._layoutsRoot = null;
		item._serverStaticResourcePage = null;
		item._cultureInfoTemplate = null;
		item._cultureInvariantDataTemplate = null;
		item._compatibilityLevel = null;
		item._openedWebs.Clear();
		item._openedSites.Clear();
	}

	internal string EnsureLayoutsRoot()
	{
		if (string.IsNullOrEmpty(_layoutsRoot))
		{
			SPSite val = EnsureRequestSite();
			_layoutsRoot = "/" + SPUtility.GetLayoutsFolder(val);
		}
		return _layoutsRoot;
	}

	internal string EnsureServerStaticResourcePage()
	{
		if (string.IsNullOrEmpty(_serverStaticResourcePage))
		{
			string text = EnsureLayoutsRoot();
			_serverStaticResourcePage = text + "/FormResource.aspx";
		}
		return _serverStaticResourcePage;
	}

	internal string EnsureCultureInfoTemplate()
	{
		if (string.IsNullOrEmpty(_cultureInfoTemplate))
		{
			string text = EnsureServerStaticResourcePage();
			_cultureInfoTemplate = text + "?culture={0}&version={1}";
		}
		return _cultureInfoTemplate;
	}

	internal string EnsureCultureInvariantDataTemplate()
	{
		if (string.IsNullOrEmpty(_cultureInvariantDataTemplate))
		{
			string text = EnsureServerStaticResourcePage();
			_cultureInvariantDataTemplate = text + "?culture=0&browser={0}&version={1}";
		}
		return _cultureInvariantDataTemplate;
	}

	internal int EnsureCompatibilityLevel()
	{
		if (!_compatibilityLevel.HasValue)
		{
			SPSite val = EnsureRequestSite();
			_compatibilityLevel = val.CompatibilityLevel;
		}
		return _compatibilityLevel.Value;
	}

	internal SPSite EnsureRequestSite()
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain || PartialTrustExecutorHelper.IsProxyAppDomain)
		{
			return _requestSite;
		}
		return EnsureRequestSite(InfoPathResourceManager.Ids.ErrorRequestSiteMissingDefault);
	}

	internal SPSite EnsureRequestSite(InfoPathResourceManager.Ids errorMessageId)
	{
		if (HttpContext.Current == null && !PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			throw new InvalidOperationException();
		}
		if (_requestSite == null && !GetSharePointCachedObjects())
		{
			string text = SPWeb.OriginalBaseUrl(HttpContext.Current.Request);
			_requestSite = EnsureSite(text);
			if (_requestSite == null)
			{
				throw new InfoPathFatalException(errorMessageId, text);
			}
		}
		return _requestSite;
	}

	internal void GetUserInformation(SPWeb web, SPFieldUserValue user, out string displayName, out string loginName, out bool isDomainGroup)
	{
		if (_userInfoCache == null)
		{
			_userInfoCache = new UserInfoCache();
		}
		_userInfoCache.GetUserInformation(web, user, out displayName, out loginName, out isDomainGroup);
	}

	private bool GetSharePointCachedObjects()
	{
		if (_requestSite == null && _requestWeb == null)
		{
			IHttpHandler currentHandler = HttpContext.Current.CurrentHandler;
			IRequiresCultureInfo val = (IRequiresCultureInfo)((currentHandler is IRequiresCultureInfo) ? currentHandler : null);
			if (val == null || val.RequiresCultureInfo)
			{
				_requestSite = SPControl.GetContextSite(HttpContext.Current);
				_requestWeb = SPControl.GetContextWeb(HttpContext.Current);
				if (_requestWeb != null && _requestSite != null)
				{
					if (!_openedSites.ContainsKey(_requestSite.Url))
					{
						_openedSites.Add(_requestSite.Url, _requestSite);
						_dontReleaseRequestSite = true;
					}
					if (!_openedWebs.ContainsKey(_requestWeb.Url))
					{
						_openedWebs.Add(_requestWeb.Url, _requestWeb);
						_dontReleaseRequestWeb = true;
					}
					return true;
				}
				ULS.SendTraceTag(1831891571u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Cannot get Site or Web from context:Site found={0}, Web found ={1}", _requestSite != null, _requestWeb != null);
				_requestWeb = null;
				_requestSite = null;
			}
		}
		return false;
	}

	internal SPWeb EnsureRequestWeb()
	{
		if (_requestWeb == null && !PartialTrustExecutorHelper.IsPartialTrustAppDomain && !PartialTrustExecutorHelper.IsProxyAppDomain)
		{
			GetRequestWebFromSite();
		}
		return _requestWeb;
	}

	private void GetRequestWebFromSite()
	{
		SPSite val = EnsureRequestSite();
		if (_requestWeb == null)
		{
			string key = SPWeb.OriginalBaseUrl(HttpContext.Current.Request);
			_requestWeb = val.OpenWeb();
			_openedWebs.Add(key, _requestWeb);
		}
	}

	private SPSite EnsureSite(string absoluteLocation)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPSite value = null;
		if (string.IsNullOrEmpty(absoluteLocation))
		{
			return null;
		}
		if (!_openedSites.TryGetValue(absoluteLocation, out value))
		{
			try
			{
				value = new SPSite(absoluteLocation);
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			catch (UriFormatException)
			{
			}
			catch (OutOfMemoryException ex4)
			{
				try
				{
					Monitoring.LogExceptionTag(1831891573u, MonitoringEvent.IpfsExceptionAsWarning, ex4);
					ULS.ShipAssertTag(1831891574u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected out of memory during postback: {0}. StackTrace: {1}", ex4.Message, ex4.StackTrace);
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCLRESCALATIONCOUNT);
				}
				catch
				{
				}
				Environment.FailFast(DocumentReliability.OutOfMemoryEscalationErrorMessage);
			}
			_openedSites.Add(absoluteLocation, value);
		}
		return value;
	}

	internal SPWeb EnsureWeb(string absoluteLocation)
	{
		SPWeb value = null;
		if (string.IsNullOrEmpty(absoluteLocation))
		{
			return null;
		}
		if (!_openedWebs.TryGetValue(absoluteLocation, out value))
		{
			SPSite val = EnsureSite(absoluteLocation);
			if (val != null)
			{
				try
				{
					value = val.OpenWeb();
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			if (value != null)
			{
				_openedWebs.Add(absoluteLocation, value);
			}
		}
		return value;
	}

	internal SPWeb EnsureWeb(SPSite site, Guid webID)
	{
		foreach (SPWeb value in _openedWebs.Values)
		{
			if (value.ID == webID)
			{
				return value;
			}
		}
		SPWeb val = site.OpenWeb(webID);
		_openedWebs.Add(val.Url, val);
		return val;
	}

	internal static SPFile GetSPFileFromFileRecord(FileRecord fileRecord)
	{
		SPFile result = null;
		if (fileRecord != null)
		{
			result = ((!fileRecord.IsVersionedFile) ? fileRecord.File : fileRecord.FileVersion.File);
		}
		return result;
	}

	private static SPFile GetFileFromHistory(string absoluteLocation, SPWeb web, out SPFileVersion versionedFile)
	{
		SPFile val = null;
		versionedFile = null;
		int num = absoluteLocation.IndexOf("_vti_history", StringComparison.OrdinalIgnoreCase);
		string text = absoluteLocation.Substring(num + "_vti_history".Length);
		int num2 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			if (text[i] == '/')
			{
				num2++;
				if (num2 == 2)
				{
					break;
				}
			}
			else
			{
				stringBuilder.Append(text[i]);
			}
		}
		string text2 = absoluteLocation.Substring(0, num) + absoluteLocation.Substring(num + "_vti_history".Length + num2 + stringBuilder.ToString().Length);
		object fileOrFolderObject = web.GetFileOrFolderObject(text2);
		val = (SPFile)((fileOrFolderObject is SPFile) ? fileOrFolderObject : null);
		if (val != null)
		{
			SPFileVersionCollection versions = val.Versions;
			if (versions != null && int.TryParse(stringBuilder.ToString(), out var result))
			{
				versionedFile = versions.GetVersionFromID(result);
				return null;
			}
		}
		ULS.SendTraceTag(1831891761u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Unable to get the file for history URL:{0}. Reporting NotPresent condition.", absoluteLocation);
		versionedFile = null;
		return null;
	}

	private static bool UseGetFromHistory(string absoluteLocation)
	{
		if (!string.IsNullOrEmpty(absoluteLocation))
		{
			return absoluteLocation.Contains("_vti_history");
		}
		return false;
	}

	internal FileRecord EnsureFileAndCheckAcl(string absoluteLocation, string originalLocation, InfoPathResourceManager.Ids cantAccessMessage, InfoPathResourceManager.Ids cantFindMessage, out InfoPathException error)
	{
		error = null;
		FileAccessStatus fileAccessStatus;
		FileRecord result = EnsureFileAndCheckAcl(absoluteLocation, out fileAccessStatus);
		switch (fileAccessStatus)
		{
		case FileAccessStatus.Browser:
			error = null;
			break;
		case FileAccessStatus.NotPresent:
			error = new InfoPathLocalizedException(cantFindMessage, originalLocation);
			break;
		case FileAccessStatus.NoAccess:
			error = new InfoPathLocalizedException(cantAccessMessage, originalLocation);
			break;
		default:
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		return result;
	}

	internal FileRecord EnsureFileAndCheckAcl(string absoluteLocation, out FileAccessStatus fileAccessStatus)
	{
		FileRecord value = null;
		fileAccessStatus = FileAccessStatus.Unknown;
		if (_openedFiles.TryGetValue(absoluteLocation, out value))
		{
			fileAccessStatus = FileAccessStatus.Browser;
		}
		else
		{
			try
			{
				if (!string.IsNullOrEmpty(absoluteLocation) && absoluteLocation.Contains("?"))
				{
					absoluteLocation = absoluteLocation.Substring(0, absoluteLocation.IndexOf("?", StringComparison.Ordinal));
				}
				fileAccessStatus = TryGetFileFastWithPermissionCheck(absoluteLocation, out value);
				if (fileAccessStatus == FileAccessStatus.Unknown)
				{
					fileAccessStatus = GetFileWithPermissionCheck(absoluteLocation, out value);
				}
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1831891764u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "User attempted to open a file they didn't have access to");
				fileAccessStatus = FileAccessStatus.NoAccess;
			}
			catch (Exception ex2)
			{
				if (UserMessages.IsFatalException(ex2))
				{
					throw;
				}
				ULS.SendTraceTag(1831891765u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Unexpected exception while getting file at: {0}. Exception of type:{1}. Message:{2}", absoluteLocation, ex2.GetType().Name, ex2.Message);
				fileAccessStatus = FileAccessStatus.NotPresent;
			}
			if (fileAccessStatus == FileAccessStatus.Browser)
			{
				_openedFiles.Add(absoluteLocation, value);
			}
			else
			{
				_openedFiles.Add(absoluteLocation, null);
				value = null;
			}
		}
		return value;
	}

	private FileAccessStatus GetFileWithPermissionCheck(string absoluteLocation, out FileRecord fileRecord)
	{
		FileAccessStatus result = FileAccessStatus.NotPresent;
		SPWeb val = EnsureWeb(absoluteLocation);
		fileRecord = null;
		if (val != null)
		{
			if (UseGetFromHistory(absoluteLocation))
			{
				SPFileVersion versionedFile = null;
				SPFile fileFromHistory = GetFileFromHistory(absoluteLocation, val, out versionedFile);
				if (versionedFile != null)
				{
					fileRecord = new FileRecord(versionedFile);
				}
				else if (fileFromHistory != null)
				{
					fileRecord = new FileRecord(fileFromHistory);
				}
				else
				{
					result = FileAccessStatus.NotPresent;
				}
			}
			else
			{
				SPFile file = val.GetFile(absoluteLocation);
				fileRecord = new FileRecord(file);
			}
			if (fileRecord != null)
			{
				if (!DoesUserHavePermissionEx(fileRecord, PermissionsType.ServerRendering))
				{
					result = FileAccessStatus.NoAccess;
					fileRecord = null;
				}
				else
				{
					result = FileAccessStatus.Browser;
				}
			}
		}
		return result;
	}

	private FileAccessStatus TryGetFileFastWithPermissionCheck(string absoluteLocation, out FileRecord fileRecord)
	{
		fileRecord = null;
		FileAccessStatus result = FileAccessStatus.Unknown;
		if (!UseGetFromHistory(absoluteLocation))
		{
			SPWeb val = EnsureRequestWeb();
			if (val != null && absoluteLocation.StartsWith(UrlUtils.EnsureTrailingSlash(val.Url), StringComparison.OrdinalIgnoreCase))
			{
				SPFile file = val.GetFile(absoluteLocation);
				fileRecord = new FileRecord(file);
				try
				{
					result = (DoesUserHavePermissionEx(fileRecord, PermissionsType.ServerRendering) ? FileAccessStatus.Browser : FileAccessStatus.NoAccess);
				}
				catch (FileNotFoundException)
				{
					result = FileAccessStatus.Unknown;
					fileRecord = null;
				}
				catch (UnauthorizedAccessException)
				{
					result = FileAccessStatus.Unknown;
					fileRecord = null;
				}
			}
		}
		return result;
	}

	internal static bool IsUrlSiteCollectionRelative(string url)
	{
		if (url != null)
		{
			if (!url.StartsWith("~sitecollection/", StringComparison.Ordinal))
			{
				return url.StartsWith("~sitecollection\\", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	internal static bool IsUrlWebRelative(string url)
	{
		if (url != null)
		{
			if (!url.StartsWith("~site/", StringComparison.Ordinal))
			{
				return url.StartsWith("~site\\", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	internal static bool IsUrlTildeRelative(string url)
	{
		if (!IsUrlSiteCollectionRelative(url))
		{
			return IsUrlWebRelative(url);
		}
		return true;
	}

	internal static bool IsUrlServerRelative(string url)
	{
		if (url != null)
		{
			if (!url.StartsWith("/", StringComparison.Ordinal))
			{
				return url.StartsWith("\\", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	internal static bool TryCreateAbsoluteUrl(SPSite site, string absoluteOrRelativeLocation, UrlSyntaxType urlSyntaxType, out string absoluteLocation)
	{
		absoluteLocation = null;
		if (!Uri.TryCreate(absoluteOrRelativeLocation, UriKind.RelativeOrAbsolute, out var result))
		{
			return false;
		}
		if (result.IsAbsoluteUri)
		{
			result = UrlUtils.GetAlternateUri(result);
			absoluteLocation = result.AbsoluteUri;
			return true;
		}
		if (site == null)
		{
			return false;
		}
		Uri uri = new Uri(UrlUtils.EnsureTrailingSlash(site.Url), UriKind.Absolute);
		if (urlSyntaxType == UrlSyntaxType.RelativeToSiteCollection)
		{
			Uri result2 = null;
			bool flag = Uri.TryCreate(uri, absoluteOrRelativeLocation, out result2);
			if (flag)
			{
				absoluteLocation = result2.AbsoluteUri;
			}
			return flag;
		}
		return TryCreateAbsoluteLocationForRelativeUrl(uri, absoluteOrRelativeLocation, out absoluteLocation);
	}

	private static bool TryCreateAbsoluteLocationForRelativeUrl(Uri siteUri, string relativeLocation, out string absoluteLocation)
	{
		absoluteLocation = null;
		Uri result = null;
		bool flag = false;
		if (IsUrlServerRelative(relativeLocation))
		{
			flag = Uri.TryCreate(siteUri, relativeLocation, out result);
		}
		else if (IsUrlSiteCollectionRelative(relativeLocation))
		{
			flag = Uri.TryCreate(siteUri, relativeLocation.Substring(16), out result);
		}
		else
		{
			if (!IsUrlWebRelative(relativeLocation))
			{
				ULS.SendTraceTag(1831891809u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Failing to map invalid relative URL {0} to an absolute site URL", relativeLocation);
				InfoPathLocalizedException ex = new InfoPathLocalizedException(InfoPathResourceManager.Ids.UrlMustBeAbsoluteOrSiteRelative, relativeLocation);
				ex.BypassWatson = true;
				throw ex;
			}
			Uri baseUri = new Uri(UrlUtils.EnsureTrailingSlash(Fetch().EnsureRequestWeb().Url), UriKind.Absolute);
			flag = Uri.TryCreate(baseUri, relativeLocation.Substring(6), out result);
		}
		if (flag)
		{
			absoluteLocation = result.AbsoluteUri;
			ULS.SendTraceTag(1831891810u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Relative URL {0} successfully converted to {1}", relativeLocation, absoluteLocation);
			return true;
		}
		ULS.SendTraceTag(1831891811u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Failed to convert relative URL {0}", relativeLocation);
		return false;
	}

	internal static bool VerifyCrossSiteCollection(SPSite contextSite, SPSite currentSite)
	{
		return contextSite.ID == currentSite.ID;
	}

	internal static bool VerifyCrossSiteCollection(SPSite contextSite, string absoluteUrl)
	{
		SPSite val = Fetch().EnsureSite(absoluteUrl);
		if (val == null)
		{
			return false;
		}
		return VerifyCrossSiteCollection(contextSite, val);
	}

	internal static bool VerifyCrossSiteCollection(SPSite contextSite, Uri absoluteUri)
	{
		return VerifyCrossSiteCollection(contextSite, absoluteUri.AbsoluteUri);
	}

	internal static bool ValidateDomainCompatibility(SPSite contextSite, SPSite currentSite)
	{
		return SPSite.ValidateDomainCompatibility(contextSite, currentSite);
	}

	internal static bool ValidateDomainCompatibility(Uri contextAbsolteUrl, Uri currentAbsoluteUrl)
	{
		SPSite val = null;
		SPSite val2 = null;
		SiteAndWebCache siteAndWebCache = Fetch();
		val = siteAndWebCache.EnsureSite(contextAbsolteUrl.AbsoluteUri);
		if (val != null)
		{
			val2 = siteAndWebCache.EnsureSite(currentAbsoluteUrl.AbsoluteUri);
			if (val2 != null)
			{
				return ValidateDomainCompatibility(val, val2);
			}
		}
		return false;
	}

	internal static bool ValidateDomainCompatibility(SPSite contextSite, Uri currentAbsoluteUrl)
	{
		SPSite val = null;
		if (contextSite != null)
		{
			SiteAndWebCache siteAndWebCache = Fetch();
			val = siteAndWebCache.EnsureSite(currentAbsoluteUrl.AbsoluteUri);
			if (val != null)
			{
				return ValidateDomainCompatibility(contextSite, val);
			}
		}
		return false;
	}

	internal bool IsUserLicensedForIPFS()
	{
		SPSite val = EnsureRequestSite();
		bool result = true;
		if (val != null && val.CompatibilityLevel != 14)
		{
			result = val.WebApplication.IsUserLicensedForEntity("IPFS");
		}
		return result;
	}

	internal static bool DoesUserHavePermissionEx(SPFile file, PermissionsType permissionType)
	{
		return DoesUserHavePermissionEx(new FileRecord(file), permissionType);
	}

	private static bool DoesUserHavePermissionEx(FileRecord fileRecord, PermissionsType permissionType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		DataBaseMonitoredScope dataBaseMonitoredScope = new DataBaseMonitoredScope("SiteAndWebCache.DoesUserHavePermission", 3000u, (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1));
		try
		{
			SPFile sPFileFromFileRecord = GetSPFileFromFileRecord(fileRecord);
			if (sPFileFromFileRecord != null)
			{
				string cachedETag = default(string);
				bool flag = sPFileFromFileRecord.CanOpenFile(permissionType == PermissionsType.GetStream, ref cachedETag);
				if (flag)
				{
					fileRecord.CachedETag = cachedETag;
				}
				return flag;
			}
			return true;
		}
		finally
		{
			((IDisposable)dataBaseMonitoredScope)?.Dispose();
		}
	}

	internal static void CheckFileProperties(SPFile file)
	{
		_ = file.Properties;
	}

	internal static string ConvertFromListRelativeUrl(SPList list, string location)
	{
		string result = location;
		if (location.StartsWith("~list/", StringComparison.OrdinalIgnoreCase))
		{
			if (list == null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			string serverRelativeUrl = list.RootFolder.ServerRelativeUrl;
			result = SPUrlUtility.CombineUrl(serverRelativeUrl, location.Substring("~list/".Length));
		}
		return result;
	}

	internal static string ConvertToListRelativeUrl(SPList list, string serverRelativeUrl)
	{
		if (list == null || string.IsNullOrEmpty(serverRelativeUrl))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		string serverRelativeUrl2 = list.RootFolder.ServerRelativeUrl;
		string result = serverRelativeUrl;
		if (serverRelativeUrl.StartsWith(serverRelativeUrl2, StringComparison.OrdinalIgnoreCase))
		{
			if (serverRelativeUrl2.EndsWith("/", StringComparison.Ordinal))
			{
				result = "~list/" + serverRelativeUrl.Substring(serverRelativeUrl2.Length);
			}
			else if (serverRelativeUrl.Length > serverRelativeUrl2.Length && serverRelativeUrl[serverRelativeUrl2.Length] == '/')
			{
				result = "~list/" + serverRelativeUrl.Substring(serverRelativeUrl2.Length + 1);
			}
		}
		return result;
	}

	internal string GetCachedETag(SPFile originalFile)
	{
		FileRecord value = null;
		if (!_openedFiles.TryGetValue(originalFile.Url, out value))
		{
			foreach (KeyValuePair<string, FileRecord> openedFile in _openedFiles)
			{
				SPFile sPFileFromFileRecord = GetSPFileFromFileRecord(openedFile.Value);
				if (sPFileFromFileRecord.ServerRelativeUrl.Equals(originalFile.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
				{
					value = openedFile.Value;
					break;
				}
			}
		}
		if (value != null && value.CachedETag != null)
		{
			return value.CachedETag;
		}
		return string.Empty;
	}

	internal bool IsSupportFeatureFlagDirty()
	{
		return !_supportFeaturePresent.HasValue;
	}

	internal void DirtySupportFeatureFlag()
	{
		_supportFeaturePresent = null;
	}
}
