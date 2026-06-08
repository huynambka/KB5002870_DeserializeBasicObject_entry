using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Compilation;
using System.Web.RegularExpressions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal sealed class SPDatabaseFile : SPVirtualFile
{
	private class SPDatabaseBuildDependencySet
	{
		private enum DependencyRecordType : byte
		{
			EndRecord,
			DependencyRecord
		}

		private class BuildDependencySetWriter
		{
			private BinaryWriter _binaryWriter;

			private MemoryStream _stream;

			private bool _haveBuildDependencySetRecord;

			internal BuildDependencySetWriter()
			{
				_stream = new MemoryStream();
				_binaryWriter = new BinaryWriter(_stream, Encoding.UTF8);
				_binaryWriter.Write((byte)1);
				_binaryWriter.Write((byte)0);
			}

			internal byte[] GetBuildDependencySetBytes()
			{
				byte[] array = null;
				if (_haveBuildDependencySetRecord)
				{
					_binaryWriter.Flush();
					_stream.Seek(0L, SeekOrigin.Begin);
					array = new byte[_stream.Length];
					_stream.Read(array, 0, array.Length);
				}
				else
				{
					array = new byte[0];
				}
				return array;
			}

			internal void WriteDependencyRecord(string dependency, bool directDependency)
			{
				_haveBuildDependencySetRecord = true;
				_binaryWriter.Write((byte)1);
				_binaryWriter.Write((byte)(directDependency ? 1u : 0u));
				_binaryWriter.Write(dependency);
			}

			internal void WriteEndRecord()
			{
				_binaryWriter.Write((byte)0);
			}
		}

		private const byte BuildDependencySetMajorVersion = 1;

		private const byte BuildDependencySetMinorVersion = 0;

		private byte[] _buildDependencySet;

		private ICollection _childDependencies;

		private ICollection _directDependencies;

		private bool _dependencyArraysInitialized;

		internal ICollection DirectDependencies
		{
			get
			{
				InitializeDependencyArrays();
				return _directDependencies;
			}
		}

		internal ICollection ChildDependencies
		{
			get
			{
				InitializeDependencyArrays();
				return _childDependencies;
			}
		}

		internal SPDatabaseBuildDependencySet(object buildDependencySet)
		{
			_buildDependencySet = buildDependencySet as byte[];
		}

		internal bool UpdateBuildDependencySet(HttpContext context, SPRequestModuleData requestData, SPDatabaseFile spvFile, ICollection directDependencies, ICollection childDependencies)
		{
			bool flag = false;
			if (SPFileLevel.Published == spvFile.Level)
			{
				SPSite siteForRequestFile = requestData.GetSiteForRequestFile();
				if (siteForRequestFile != null && !siteForRequestFile.ReadOnly)
				{
					SqlSession sqlSession = siteForRequestFile.SqlSession;
					using SPSqlCommand sPSqlCommand = new SPSqlCommand();
					BuildDependencySetWriter buildDependencySetWriter = new BuildDependencySetWriter();
					sPSqlCommand.AppendQuery("BEGIN TRAN ");
					sPSqlCommand.AppendExecCommand("dbo.proc_DeleteDocBuildDependencySet", spvFile.SiteId.ToString(), spvFile.DirName, spvFile.LeafName, (byte)spvFile.Level);
					bool flag2 = true;
					bool matchingDependencyList = false;
					bool matchingDependencyList2 = false;
					flag2 = AddDependenciesToSqlCommand(context, requestData, spvFile, sPSqlCommand, buildDependencySetWriter, directDependency: true, directDependencies, _directDependencies, ref matchingDependencyList);
					if (flag2)
					{
						flag2 = AddDependenciesToSqlCommand(context, requestData, spvFile, sPSqlCommand, buildDependencySetWriter, directDependency: false, childDependencies, _childDependencies, ref matchingDependencyList2);
					}
					if (flag2)
					{
						if (!matchingDependencyList || !matchingDependencyList2)
						{
							buildDependencySetWriter.WriteEndRecord();
							byte[] buildDependencySetBytes = buildDependencySetWriter.GetBuildDependencySetBytes();
							sPSqlCommand.AppendExecCommand("dbo.proc_UpdateDocBuildDependencySet", spvFile.SiteId, spvFile.DirName, spvFile.LeafName, (byte)spvFile.Level, buildDependencySetBytes);
							sPSqlCommand.AppendQuery("COMMIT");
							try
							{
								sqlSession.ExecuteNonQuery(sPSqlCommand);
							}
							catch (Exception ex)
							{
								string @string = SPResource.GetString("FailedToPersistDependencyInformation", spvFile.VirtualPath, ex.Message);
								ULSEvent.eventULS6617.Send(@string);
							}
						}
						else
						{
							flag = true;
						}
					}
				}
			}
			_childDependencies = childDependencies;
			_directDependencies = directDependencies;
			_dependencyArraysInitialized = true;
			return !flag;
		}

		private bool AddDependenciesToSqlCommand(HttpContext context, SPRequestModuleData requestData, SPDatabaseFile spvFile, SPSqlCommand spsSqlCommand, BuildDependencySetWriter buildDependencySetWriter, bool directDependency, ICollection newDependencies, ICollection oldDependencies, ref bool matchingDependencyList)
		{
			bool result = true;
			matchingDependencyList = true;
			IEnumerator enumerator = null;
			int num = newDependencies?.Count ?? 0;
			if (oldDependencies == null || num != oldDependencies.Count)
			{
				matchingDependencyList = false;
			}
			else
			{
				enumerator = oldDependencies.GetEnumerator();
			}
			if (newDependencies.Count > 0)
			{
				IEnumerator enumerator2 = newDependencies.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string text = enumerator2.Current as string;
					if (matchingDependencyList && (!enumerator.MoveNext() || text != enumerator.Current as string))
					{
						matchingDependencyList = false;
					}
					buildDependencySetWriter.WriteDependencyRecord(text, directDependency);
					SPVirtualFile webPartPageData = requestData.GetWebPartPageData(context, text, throwIfFileNotFound: true);
					if (!(webPartPageData is SPDatabaseFile))
					{
						continue;
					}
					SPDatabaseFile sPDatabaseFile = webPartPageData as SPDatabaseFile;
					if (sPDatabaseFile.SiteId == spvFile.SiteId)
					{
						if (SPFileLevel.Published != sPDatabaseFile.Level)
						{
							result = false;
							break;
						}
						spsSqlCommand.AppendExecCommand("dbo.proc_AddBuildDependency", spvFile.SiteId, spvFile.DirName, spvFile.LeafName, sPDatabaseFile.DirName, sPDatabaseFile.LeafName, directDependency);
					}
				}
			}
			return result;
		}

		private void InitializeDependencyArrays()
		{
			ArrayList arrayList = null;
			ArrayList arrayList2 = null;
			if (_dependencyArraysInitialized)
			{
				return;
			}
			if (_buildDependencySet != null)
			{
				if (_buildDependencySet.Length == 0)
				{
					arrayList = new ArrayList(0);
					arrayList2 = new ArrayList(0);
				}
				else if (_buildDependencySet.Length >= 3 && _buildDependencySet[0] == 1 && _buildDependencySet[1] == 0)
				{
					arrayList = new ArrayList(5);
					arrayList2 = new ArrayList(5);
					MemoryStream input = new MemoryStream(_buildDependencySet);
					BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
					bool flag = false;
					try
					{
						binaryReader.ReadBytes(2);
						DependencyRecordType dependencyRecordType;
						while ((dependencyRecordType = (DependencyRecordType)binaryReader.ReadByte()) != DependencyRecordType.EndRecord && !flag)
						{
							DependencyRecordType dependencyRecordType2 = dependencyRecordType;
							if (dependencyRecordType2 == DependencyRecordType.DependencyRecord)
							{
								byte b = binaryReader.ReadByte();
								string value = binaryReader.ReadString();
								switch (b)
								{
								case 1:
									arrayList2.Add(value);
									break;
								case 0:
									arrayList.Add(value);
									break;
								default:
									flag = true;
									break;
								}
							}
							else
							{
								flag = true;
							}
						}
					}
					catch
					{
						flag = true;
					}
					if (flag)
					{
						arrayList = null;
						arrayList2 = null;
					}
				}
			}
			_childDependencies = arrayList;
			_directDependencies = arrayList2;
			_dependencyArraysInitialized = true;
		}
	}

	private SPWebPartCollectionInitialState _initialState;

	private SPDatabaseBuildDependencySet _spDatabaseBuildDependencySet;

	private bool _fetchedInformationSet;

	private Guid _docId;

	private uint _docVersion;

	private string _timeLastModified;

	private bool _ghostedPage;

	private TemplateInfo _templateInfo;

	private string _pageContent;

	private bool _isAppWeb;

	private bool _accessDenied = true;

	private SPFileLevel _level;

	private string _levelString;

	private string _masterPageUrl;

	private string _customMasterPageUrl;

	private string _webUrl;

	private string _siteUrl;

	private Guid _siteId;

	private string _dirName;

	private string _leafName;

	private ICollection _childDependencies;

	private ICollection _directDependencies;

	private bool _dependenciesValidated;

	private bool _inEnsureDependencies;

	private Exception _ensureDependenciesException;

	private bool _recomputeDependencies;

	private bool _useCachedBuildDependencySet = true;

	private SafeControls _safeControls;

	private PageParserSettings _pageParserSettings;

	private string _cacheKey;

	private string _buildDependencyHash;

	private string _viewStateHash;

	private string _getFileHash;

	private string _getFileCacheKeyHash;

	private bool _isSafeForBuildProvider = true;

	private static readonly Regex commentRegex = new CommentRegex();

	private static readonly Regex directiveRegex = new DirectiveRegex();

	private static readonly Regex includeRegex = new IncludeRegex();

	private static readonly Regex textRegex = new TextRegex();

	internal override bool ContainsUnsafeServerSideIncludes
	{
		get
		{
			if (!IsLocalFile && !string.IsNullOrEmpty(_pageContent))
			{
				return ContainsServerSideIncludes(_pageContent);
			}
			return false;
		}
	}

	internal override bool IsLocalFile => false;

	internal string DirName => _dirName;

	internal string LeafName => _leafName;

	internal Guid SiteId => _siteId;

	internal bool AccessDenied => _accessDenied;

	internal SPFileLevel Level => _level;

	internal Guid DocId => _docId;

	private string LevelString
	{
		get
		{
			if (_levelString == null)
			{
				_levelString = SPUtility.ToString(Level);
			}
			return _levelString;
		}
	}

	internal TemplateInfo TemplateInfo => _templateInfo;

	internal string WebUrl => _webUrl;

	internal string SiteUrl => _siteUrl;

	internal string MasterPageUrl => _masterPageUrl;

	internal string CustomMasterPageUrl => _customMasterPageUrl;

	internal SafeControls SafeControls => _safeControls;

	internal PageParserSettings PageParserSettings => _pageParserSettings;

	internal SPWebPartCollectionInitialState SPWebPartCollectionInitialState => _initialState;

	internal bool IsGhosted => _ghostedPage;

	internal uint Version => _docVersion;

	internal override bool IsSafeForBuildProvider
	{
		get
		{
			if (_isSafeForBuildProvider)
			{
				return base.IsSafeForBuildProvider;
			}
			return false;
		}
	}

	internal SPDatabaseFile(string virtualPath, bool isAppWeb, bool accessDenied, bool fGhostedPage, Guid docId, uint docVersion, string timeLastModified, SPFileLevel level, string masterPageUrl, string customMasterPageUrl, string webUrl, string siteUrl, Guid siteId, SafeControls safeControls, PageParserSettings pageParserSettings, string pageContent, object buildDependencySetData, SPWebPartCollectionInitialState initialState, bool isSafeForBuildProvider)
		: base(virtualPath)
	{
		int num = virtualPath.LastIndexOf('/');
		if (num < 0)
		{
			_dirName = string.Empty;
			_leafName = virtualPath;
		}
		else
		{
			if (num > 0)
			{
				_dirName = virtualPath.Substring(1, num - 1);
			}
			else
			{
				_dirName = string.Empty;
			}
			_leafName = virtualPath.Substring(num + 1);
		}
		_safeControls = safeControls;
		_pageParserSettings = pageParserSettings;
		_accessDenied = accessDenied;
		_spDatabaseBuildDependencySet = new SPDatabaseBuildDependencySet(buildDependencySetData);
		_initialState = initialState;
		if (pageContent != null || fGhostedPage)
		{
			SetFetchedInformation(isAppWeb, fGhostedPage, pageContent, docId, docVersion, timeLastModified, level, masterPageUrl, customMasterPageUrl, webUrl, siteUrl, siteId, isSafeForBuildProvider);
			return;
		}
		_isAppWeb = isAppWeb;
		_docId = docId;
		_docVersion = docVersion;
		_timeLastModified = timeLastModified;
		_level = level;
		_masterPageUrl = masterPageUrl;
		_customMasterPageUrl = customMasterPageUrl;
		_webUrl = webUrl;
		_siteId = siteId;
		_siteUrl = siteUrl;
		_isSafeForBuildProvider = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override Stream Open()
	{
		if (TemplateInfo != null)
		{
			return TemplateInfo.Open();
		}
		byte[] bytes = Encoding.UTF8.GetBytes(_pageContent);
		return new MemoryStream(bytes, writable: false);
	}

	internal override string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData requestData)
	{
		EnsureCacheKeyAndViewStateHash(context, requestData);
		return _cacheKey;
	}

	internal void EnsureCacheKeyAndViewStateHash(HttpContext context, SPRequestModuleData requestData)
	{
		if (_cacheKey != null)
		{
			return;
		}
		EnsureDependencies(context, requestData);
		if (_cacheKey != null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder.Append(GetFileCacheKey(context, requestData));
		stringBuilder2.Append(Version);
		foreach (string directDependency in GetDirectDependencies(context, requestData))
		{
			SPVirtualFile webPartPageData = requestData.GetWebPartPageData(context, directDependency, throwIfFileNotFound: true);
			stringBuilder.Append(webPartPageData.GetFileCacheKey(context, requestData));
			if (webPartPageData is SPDatabaseFile)
			{
				stringBuilder2.Append(((SPDatabaseFile)webPartPageData).Version);
			}
		}
		foreach (string childDependency in GetChildDependencies(context, requestData))
		{
			SPVirtualFile webPartPageData2 = requestData.GetWebPartPageData(context, childDependency, throwIfFileNotFound: true);
			stringBuilder.Append(webPartPageData2.GetFileCacheKey(context, requestData));
			if (webPartPageData2 is SPDatabaseFile)
			{
				stringBuilder2.Append(((SPDatabaseFile)webPartPageData2).Version);
			}
		}
		stringBuilder.Append("parse");
		if (IsGhosted)
		{
			if (PageParserSettings != null)
			{
				stringBuilder.Append(PageParserSettings.SettingsHash);
			}
			else
			{
				stringBuilder.Append(PageParserSettings.GhostedPageSafeSettings.SettingsHash);
			}
		}
		ULS.SendTraceTag(2195981u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "EnsureCacheKeyAndViewStateHash virtualPathLookupKey: {0}, fulltext: {1}", base.VirtualPathLookupKey, stringBuilder.ToString());
		string value = stringBuilder.ToString().GetHashCode().ToString(NumberFormatInfo.InvariantInfo);
		string value2 = ((TemplateInfo == null) ? (SPUtility.ContextCompatibilityLevel + "_" + _docId.ToString()) : TemplateInfo.VirtualPathProviderCacheKeyPrefix);
		stringBuilder.Length = 0;
		stringBuilder.Append(value2);
		stringBuilder.Append("_");
		stringBuilder.Append(value);
		_cacheKey = stringBuilder.ToString();
		stringBuilder2.Append(value);
		_viewStateHash = stringBuilder2.ToString();
	}

	internal override string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData)
	{
		if (_buildDependencyHash == null)
		{
			EnsureDependencies(context, requestData);
			if (_buildDependencyHash == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(GetFileHash(context, requestData));
				foreach (string directDependency in GetDirectDependencies(context, requestData))
				{
					SPVirtualFile webPartPageData = requestData.GetWebPartPageData(context, directDependency, throwIfFileNotFound: true);
					stringBuilder.Append(webPartPageData.GetFileHash(context, requestData));
				}
				foreach (string childDependency in GetChildDependencies(context, requestData))
				{
					SPVirtualFile webPartPageData2 = requestData.GetWebPartPageData(context, childDependency, throwIfFileNotFound: true);
					stringBuilder.Append(webPartPageData2.GetFileHash(context, requestData));
				}
				stringBuilder.Append(SafeModeSettings.SafeModeDefaults.Hash);
				_buildDependencyHash = stringBuilder.ToString().GetHashCode().ToString(NumberFormatInfo.InvariantInfo);
			}
		}
		return _buildDependencyHash;
	}

	internal override PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
	{
		PageParserSettings pageParserSettings = PageParserSettings;
		isAppWeb = _isAppWeb;
		safeControls = null;
		cacheKeyParam = null;
		if (pageParserSettings == null)
		{
			if (IsGhosted)
			{
				bool flag = false;
				flag = GetTreatAsUnghosted(context, basicRequestData, GetDirectDependencies(context, basicRequestData));
				if (!flag)
				{
					flag = GetTreatAsUnghosted(context, basicRequestData, GetChildDependencies(context, basicRequestData));
				}
				pageParserSettings = (flag ? PageParserSettings.DefaultSettings : ((!_isAppWeb) ? PageParserSettings.GhostedPageSafeSettings : PageParserSettings.GhostedAppWebPageDefaultSettings));
			}
			else
			{
				pageParserSettings = PageParserSettings.DefaultSettings;
			}
		}
		if (!pageParserSettings.AllowUnsafeControls || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls)
		{
			safeControls = SafeControls;
		}
		cacheKeyParam = GetVirtualPathProviderCacheKey(context, basicRequestData);
		return pageParserSettings;
	}

	private static bool ContainsServerSideIncludes(string text)
	{
		int num = 0;
		while (true)
		{
			Match match;
			if ((match = textRegex.Match(text, num)).Success)
			{
				num = match.Index + match.Length;
			}
			if (num == text.Length)
			{
				break;
			}
			if ((match = directiveRegex.Match(text, num)).Success)
			{
				num = match.Index + match.Length;
			}
			else
			{
				if ((match = includeRegex.Match(text, num)).Success)
				{
					return true;
				}
				if ((match = commentRegex.Match(text, num)).Success)
				{
					num = match.Index + match.Length;
				}
				else
				{
					int num2 = text.IndexOf("<%@", num, StringComparison.Ordinal);
					if (num2 == -1 || num2 == num)
					{
						return false;
					}
					num = num2;
				}
			}
			if (num == text.Length)
			{
				return false;
			}
		}
		return false;
	}

	internal string GetViewStateHash(HttpContext context, SPRequestModuleData requestData)
	{
		EnsureCacheKeyAndViewStateHash(context, requestData);
		return _viewStateHash;
	}

	private bool GetTreatAsUnghosted(HttpContext context, SPRequestModuleData requestData, ICollection dependencyVirtualPaths)
	{
		bool result = false;
		foreach (string dependencyVirtualPath in dependencyVirtualPaths)
		{
			if (requestData.GetWebPartPageData(context, dependencyVirtualPath, throwIfFileNotFound: true) is SPDatabaseFile { IsGhosted: false } sPDatabaseFile && (sPDatabaseFile.PageParserSettings == null || sPDatabaseFile.PageParserSettings.CompilationMode != CompilationMode.Always))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal override string GetFileCacheKey(HttpContext context, SPRequestModuleData requestData)
	{
		if (_getFileCacheKeyHash == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (TemplateInfo != null)
			{
				stringBuilder.Append(TemplateInfo.CacheKey);
			}
			else
			{
				stringBuilder.Append(_docId);
				stringBuilder.Append(_siteId);
				stringBuilder.Append(LevelString);
			}
			stringBuilder.Append(_isAppWeb ? "|1" : "|0");
			string masterPageOverride = SPUtility.GetMasterPageOverride(context);
			if (!string.IsNullOrEmpty(masterPageOverride))
			{
				stringBuilder.Append(masterPageOverride.GetHashCode().ToString(CultureInfo.InvariantCulture));
			}
			_getFileCacheKeyHash = stringBuilder.ToString();
		}
		return _getFileCacheKeyHash;
	}

	internal override string GetFileHash(HttpContext context, SPRequestModuleData requestData)
	{
		if (_getFileHash == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (TemplateInfo != null)
			{
				stringBuilder.Append(TemplateInfo.Hash);
			}
			else
			{
				stringBuilder.Append(_docVersion);
			}
			if (PageParserSettings != null)
			{
				stringBuilder.Append("p");
				stringBuilder.Append(PageParserSettings.SettingsHash);
			}
			bool flag = false;
			if ((PageParserSettings != null && !PageParserSettings.AllowUnsafeControls) || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls)
			{
				flag = true;
			}
			else if (!IsGhosted || _isAppWeb)
			{
				flag = true;
			}
			if (flag)
			{
				stringBuilder.Append("s");
				string safeControlsHash = SafeControls.SafeControlsHash;
				stringBuilder.Append(safeControlsHash);
			}
			_getFileHash = stringBuilder.ToString();
		}
		return _getFileHash;
	}

	internal override ICollection GetChildDependencies(HttpContext context, SPRequestModuleData requestData)
	{
		EnsureDependencies(context, requestData);
		return _childDependencies;
	}

	internal override ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData requestData)
	{
		EnsureDependencies(context, requestData);
		return _directDependencies;
	}

	internal override void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData)
	{
		if (!_fetchedInformationSet)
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
			string text = requestData.FetchWebPartPageInformation(context, base.VirtualPath, impersonate: true, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out level, out masterpageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out isSafeForBuildProvider);
			if (text == null)
			{
				string message = SPResource.GetString("FileNotFoundExceptionMessage", base.VirtualPath);
				throw new FileNotFoundException(message);
			}
			SetFetchedInformation(isAppWeb, fGhostedPage, text, docId, docVersion, timeLastModified, level, masterpageUrl, customMasterPageUrl, webUrl, siteUrl, siteId, isSafeForBuildProvider);
		}
	}

	private void EnsureDependencies(HttpContext context, SPRequestModuleData requestData)
	{
		if (_ensureDependenciesException != null)
		{
			throw _ensureDependenciesException;
		}
		if (_dependenciesValidated || _inEnsureDependencies)
		{
			return;
		}
		try
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					_inEnsureDependencies = true;
					if (_useCachedBuildDependencySet && _spDatabaseBuildDependencySet != null && _spDatabaseBuildDependencySet.DirectDependencies != null && _spDatabaseBuildDependencySet.ChildDependencies != null && context != null)
					{
						_directDependencies = _spDatabaseBuildDependencySet.DirectDependencies;
						_childDependencies = _spDatabaseBuildDependencySet.ChildDependencies;
						_recomputeDependencies = false;
						try
						{
							BuildDependencySet cachedBuildDependencySet = BuildManager.GetCachedBuildDependencySet(context, base.VirtualPath);
							if (cachedBuildDependencySet != null)
							{
								string hashCode = cachedBuildDependencySet.HashCode;
								if (hashCode != GetVirtualPathProviderFileHash(context, requestData))
								{
									_recomputeDependencies = true;
								}
							}
							else
							{
								_recomputeDependencies = true;
							}
						}
						catch
						{
							_recomputeDependencies = true;
						}
					}
					else
					{
						_recomputeDependencies = true;
					}
				}
				finally
				{
					_inEnsureDependencies = false;
				}
			}
			if (!_recomputeDependencies)
			{
				return;
			}
			string buildDependencyHash = _buildDependencyHash;
			string cacheKey = _cacheKey;
			_buildDependencyHash = null;
			_cacheKey = null;
			CalculateFileDependencies(context, requestData, out _directDependencies, out _childDependencies);
			if (_spDatabaseBuildDependencySet == null)
			{
				_spDatabaseBuildDependencySet = new SPDatabaseBuildDependencySet(null);
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
			{
				if (_spDatabaseBuildDependencySet.UpdateBuildDependencySet(context, requestData, this, _directDependencies, _childDependencies))
				{
					_buildDependencyHash = null;
					_cacheKey = null;
				}
				else
				{
					_buildDependencyHash = buildDependencyHash;
					_cacheKey = cacheKey;
				}
			}
		}
		catch (Exception ensureDependenciesException)
		{
			_ensureDependenciesException = ensureDependenciesException;
			throw;
		}
		finally
		{
			_dependenciesValidated = true;
		}
	}

	private void SetFetchedInformation(bool isAppWeb, bool fGhostedPage, string pageContent, Guid docId, uint docVersion, string timeLastModified, SPFileLevel level, string masterPageUrl, string customMasterPageUrl, string webUrl, string siteUrl, Guid siteId, bool isSafeForBuildProvider)
	{
		TemplateInfo templateInfo = null;
		if (pageContent != null && fGhostedPage)
		{
			templateInfo = new GhostedFileTemplateInfo(pageContent);
			pageContent = null;
		}
		_pageContent = pageContent;
		_templateInfo = templateInfo;
		_isAppWeb = isAppWeb;
		_ghostedPage = fGhostedPage;
		_docId = docId;
		_docVersion = docVersion;
		_timeLastModified = timeLastModified;
		_level = level;
		_masterPageUrl = masterPageUrl;
		_customMasterPageUrl = customMasterPageUrl;
		_webUrl = webUrl;
		_siteUrl = siteUrl;
		_siteId = siteId;
		_isSafeForBuildProvider = isSafeForBuildProvider;
		_fetchedInformationSet = true;
	}
}
