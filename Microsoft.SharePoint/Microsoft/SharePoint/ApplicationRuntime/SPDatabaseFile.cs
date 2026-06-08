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

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FE5 RID: 4069
	internal sealed class SPDatabaseFile : SPVirtualFile
	{
		// Token: 0x0600A559 RID: 42329 RVA: 0x00434400 File Offset: 0x00432600
		internal SPDatabaseFile(string virtualPath, bool isAppWeb, bool accessDenied, bool fGhostedPage, Guid docId, uint docVersion, string timeLastModified, SPFileLevel level, string masterPageUrl, string customMasterPageUrl, string webUrl, string siteUrl, Guid siteId, SafeControls safeControls, PageParserSettings pageParserSettings, string pageContent, object buildDependencySetData, SPWebPartCollectionInitialState initialState, bool isSafeForBuildProvider)
			: base(virtualPath)
		{
			int num = virtualPath.LastIndexOf('/');
			if (num < 0)
			{
				this._dirName = string.Empty;
				this._leafName = virtualPath;
			}
			else
			{
				if (num > 0)
				{
					this._dirName = virtualPath.Substring(1, num - 1);
				}
				else
				{
					this._dirName = string.Empty;
				}
				this._leafName = virtualPath.Substring(num + 1);
			}
			this._safeControls = safeControls;
			this._pageParserSettings = pageParserSettings;
			this._accessDenied = accessDenied;
			this._spDatabaseBuildDependencySet = new SPDatabaseFile.SPDatabaseBuildDependencySet(buildDependencySetData);
			this._initialState = initialState;
			if (pageContent != null || fGhostedPage)
			{
				this.SetFetchedInformation(isAppWeb, fGhostedPage, pageContent, docId, docVersion, timeLastModified, level, masterPageUrl, customMasterPageUrl, webUrl, siteUrl, siteId, isSafeForBuildProvider);
				return;
			}
			this._isAppWeb = isAppWeb;
			this._docId = docId;
			this._docVersion = docVersion;
			this._timeLastModified = timeLastModified;
			this._level = level;
			this._masterPageUrl = masterPageUrl;
			this._customMasterPageUrl = customMasterPageUrl;
			this._webUrl = webUrl;
			this._siteId = siteId;
			this._siteUrl = siteUrl;
			this._isSafeForBuildProvider = true;
		}

		// Token: 0x0600A55A RID: 42330 RVA: 0x00434524 File Offset: 0x00432724
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override Stream Open()
		{
			if (this.TemplateInfo != null)
			{
				return this.TemplateInfo.Open();
			}
			byte[] bytes = Encoding.UTF8.GetBytes(this._pageContent);
			return new MemoryStream(bytes, false);
		}

		// Token: 0x0600A55B RID: 42331 RVA: 0x0043455D File Offset: 0x0043275D
		internal override string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData requestData)
		{
			this.EnsureCacheKeyAndViewStateHash(context, requestData);
			return this._cacheKey;
		}

		// Token: 0x0600A55C RID: 42332 RVA: 0x00434570 File Offset: 0x00432770
		internal void EnsureCacheKeyAndViewStateHash(HttpContext context, SPRequestModuleData requestData)
		{
			if (this._cacheKey == null)
			{
				this.EnsureDependencies(context, requestData);
				if (this._cacheKey == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder.Append(this.GetFileCacheKey(context, requestData));
					stringBuilder2.Append(this.Version);
					foreach (object obj in this.GetDirectDependencies(context, requestData))
					{
						string text = (string)obj;
						SPVirtualFile webPartPageData = requestData.GetWebPartPageData(context, text, true);
						stringBuilder.Append(webPartPageData.GetFileCacheKey(context, requestData));
						if (webPartPageData is SPDatabaseFile)
						{
							stringBuilder2.Append(((SPDatabaseFile)webPartPageData).Version);
						}
					}
					foreach (object obj2 in this.GetChildDependencies(context, requestData))
					{
						string text2 = (string)obj2;
						SPVirtualFile webPartPageData2 = requestData.GetWebPartPageData(context, text2, true);
						stringBuilder.Append(webPartPageData2.GetFileCacheKey(context, requestData));
						if (webPartPageData2 is SPDatabaseFile)
						{
							stringBuilder2.Append(((SPDatabaseFile)webPartPageData2).Version);
						}
					}
					stringBuilder.Append("parse");
					if (this.IsGhosted)
					{
						if (this.PageParserSettings != null)
						{
							stringBuilder.Append(this.PageParserSettings.SettingsHash);
						}
						else
						{
							stringBuilder.Append(PageParserSettings.GhostedPageSafeSettings.SettingsHash);
						}
					}
					ULS.SendTraceTag(2195981U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "EnsureCacheKeyAndViewStateHash virtualPathLookupKey: {0}, fulltext: {1}", new object[]
					{
						base.VirtualPathLookupKey,
						stringBuilder.ToString()
					});
					string text3 = stringBuilder.ToString().GetHashCode().ToString(NumberFormatInfo.InvariantInfo);
					string text4;
					if (this.TemplateInfo != null)
					{
						text4 = this.TemplateInfo.VirtualPathProviderCacheKeyPrefix;
					}
					else
					{
						text4 = SPUtility.ContextCompatibilityLevel + "_" + this._docId.ToString();
					}
					stringBuilder.Length = 0;
					stringBuilder.Append(text4);
					stringBuilder.Append("_");
					stringBuilder.Append(text3);
					this._cacheKey = stringBuilder.ToString();
					stringBuilder2.Append(text3);
					this._viewStateHash = stringBuilder2.ToString();
				}
			}
		}

		// Token: 0x0600A55D RID: 42333 RVA: 0x004347E0 File Offset: 0x004329E0
		internal override string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData)
		{
			if (this._buildDependencyHash == null)
			{
				this.EnsureDependencies(context, requestData);
				if (this._buildDependencyHash == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(this.GetFileHash(context, requestData));
					foreach (object obj in this.GetDirectDependencies(context, requestData))
					{
						string text = (string)obj;
						SPVirtualFile webPartPageData = requestData.GetWebPartPageData(context, text, true);
						stringBuilder.Append(webPartPageData.GetFileHash(context, requestData));
					}
					foreach (object obj2 in this.GetChildDependencies(context, requestData))
					{
						string text2 = (string)obj2;
						SPVirtualFile webPartPageData2 = requestData.GetWebPartPageData(context, text2, true);
						stringBuilder.Append(webPartPageData2.GetFileHash(context, requestData));
					}
					stringBuilder.Append(SafeModeSettings.SafeModeDefaults.Hash);
					this._buildDependencyHash = stringBuilder.ToString().GetHashCode().ToString(NumberFormatInfo.InvariantInfo);
				}
			}
			return this._buildDependencyHash;
		}

		// Token: 0x0600A55E RID: 42334 RVA: 0x00434924 File Offset: 0x00432B24
		internal override PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
		{
			PageParserSettings pageParserSettings = this.PageParserSettings;
			isAppWeb = this._isAppWeb;
			safeControls = null;
			cacheKeyParam = null;
			if (pageParserSettings == null)
			{
				if (this.IsGhosted)
				{
					bool flag = this.GetTreatAsUnghosted(context, basicRequestData, this.GetDirectDependencies(context, basicRequestData));
					if (!flag)
					{
						flag = this.GetTreatAsUnghosted(context, basicRequestData, this.GetChildDependencies(context, basicRequestData));
					}
					if (flag)
					{
						pageParserSettings = PageParserSettings.DefaultSettings;
					}
					else if (this._isAppWeb)
					{
						pageParserSettings = PageParserSettings.GhostedAppWebPageDefaultSettings;
					}
					else
					{
						pageParserSettings = PageParserSettings.GhostedPageSafeSettings;
					}
				}
				else
				{
					pageParserSettings = PageParserSettings.DefaultSettings;
				}
			}
			if (!pageParserSettings.AllowUnsafeControls || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls)
			{
				safeControls = this.SafeControls;
			}
			cacheKeyParam = this.GetVirtualPathProviderCacheKey(context, basicRequestData);
			return pageParserSettings;
		}

		// Token: 0x1700323C RID: 12860
		// (get) Token: 0x0600A55F RID: 42335 RVA: 0x004349C6 File Offset: 0x00432BC6
		internal override bool ContainsUnsafeServerSideIncludes
		{
			get
			{
				return !this.IsLocalFile && !string.IsNullOrEmpty(this._pageContent) && SPDatabaseFile.ContainsServerSideIncludes(this._pageContent);
			}
		}

		// Token: 0x0600A560 RID: 42336 RVA: 0x004349EC File Offset: 0x00432BEC
		private static bool ContainsServerSideIncludes(string text)
		{
			int num = 0;
			for (;;)
			{
				Match match;
				if ((match = SPDatabaseFile.textRegex.Match(text, num)).Success)
				{
					num = match.Index + match.Length;
				}
				if (num == text.Length)
				{
					return false;
				}
				if ((match = SPDatabaseFile.directiveRegex.Match(text, num)).Success)
				{
					num = match.Index + match.Length;
				}
				else
				{
					if (SPDatabaseFile.includeRegex.Match(text, num).Success)
					{
						break;
					}
					if ((match = SPDatabaseFile.commentRegex.Match(text, num)).Success)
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
			return true;
		}

		// Token: 0x0600A561 RID: 42337 RVA: 0x00434AB4 File Offset: 0x00432CB4
		internal string GetViewStateHash(HttpContext context, SPRequestModuleData requestData)
		{
			this.EnsureCacheKeyAndViewStateHash(context, requestData);
			return this._viewStateHash;
		}

		// Token: 0x0600A562 RID: 42338 RVA: 0x00434AC4 File Offset: 0x00432CC4
		private bool GetTreatAsUnghosted(HttpContext context, SPRequestModuleData requestData, ICollection dependencyVirtualPaths)
		{
			bool flag = false;
			foreach (object obj in dependencyVirtualPaths)
			{
				string text = (string)obj;
				SPDatabaseFile spdatabaseFile = requestData.GetWebPartPageData(context, text, true) as SPDatabaseFile;
				if (spdatabaseFile != null && !spdatabaseFile.IsGhosted && (spdatabaseFile.PageParserSettings == null || spdatabaseFile.PageParserSettings.CompilationMode != CompilationMode.Always))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600A563 RID: 42339 RVA: 0x00434B4C File Offset: 0x00432D4C
		internal override string GetFileCacheKey(HttpContext context, SPRequestModuleData requestData)
		{
			if (this._getFileCacheKeyHash == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this.TemplateInfo != null)
				{
					stringBuilder.Append(this.TemplateInfo.CacheKey);
				}
				else
				{
					stringBuilder.Append(this._docId);
					stringBuilder.Append(this._siteId);
					stringBuilder.Append(this.LevelString);
				}
				stringBuilder.Append(this._isAppWeb ? "|1" : "|0");
				string masterPageOverride = SPUtility.GetMasterPageOverride(context);
				if (!string.IsNullOrEmpty(masterPageOverride))
				{
					stringBuilder.Append(masterPageOverride.GetHashCode().ToString(CultureInfo.InvariantCulture));
				}
				this._getFileCacheKeyHash = stringBuilder.ToString();
			}
			return this._getFileCacheKeyHash;
		}

		// Token: 0x0600A564 RID: 42340 RVA: 0x00434C10 File Offset: 0x00432E10
		internal override string GetFileHash(HttpContext context, SPRequestModuleData requestData)
		{
			if (this._getFileHash == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this.TemplateInfo != null)
				{
					stringBuilder.Append(this.TemplateInfo.Hash);
				}
				else
				{
					stringBuilder.Append(this._docVersion);
				}
				if (this.PageParserSettings != null)
				{
					stringBuilder.Append("p");
					stringBuilder.Append(this.PageParserSettings.SettingsHash);
				}
				bool flag = false;
				if ((this.PageParserSettings != null && !this.PageParserSettings.AllowUnsafeControls) || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls)
				{
					flag = true;
				}
				else if (!this.IsGhosted || this._isAppWeb)
				{
					flag = true;
				}
				if (flag)
				{
					stringBuilder.Append("s");
					string safeControlsHash = this.SafeControls.SafeControlsHash;
					stringBuilder.Append(safeControlsHash);
				}
				this._getFileHash = stringBuilder.ToString();
			}
			return this._getFileHash;
		}

		// Token: 0x0600A565 RID: 42341 RVA: 0x00434CE6 File Offset: 0x00432EE6
		internal override ICollection GetChildDependencies(HttpContext context, SPRequestModuleData requestData)
		{
			this.EnsureDependencies(context, requestData);
			return this._childDependencies;
		}

		// Token: 0x0600A566 RID: 42342 RVA: 0x00434CF6 File Offset: 0x00432EF6
		internal override ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData requestData)
		{
			this.EnsureDependencies(context, requestData);
			return this._directDependencies;
		}

		// Token: 0x0600A567 RID: 42343 RVA: 0x00434D08 File Offset: 0x00432F08
		internal override void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData)
		{
			if (!this._fetchedInformationSet)
			{
				bool flag;
				bool flag2;
				Guid guid;
				uint num;
				string text2;
				SPFileLevel spfileLevel;
				string text3;
				string text4;
				string text5;
				string text6;
				Guid guid2;
				object obj;
				bool flag3;
				string text = requestData.FetchWebPartPageInformation(context, base.VirtualPath, true, out flag, out flag2, out guid, out num, out text2, out spfileLevel, out text3, out text4, out text5, out text6, out guid2, out obj, out flag3);
				if (text == null)
				{
					string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
					throw new FileNotFoundException(@string);
				}
				this.SetFetchedInformation(flag, flag2, text, guid, num, text2, spfileLevel, text3, text4, text5, text6, guid2, flag3);
			}
		}

		// Token: 0x1700323D RID: 12861
		// (get) Token: 0x0600A568 RID: 42344 RVA: 0x00434D8D File Offset: 0x00432F8D
		internal override bool IsLocalFile
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700323E RID: 12862
		// (get) Token: 0x0600A569 RID: 42345 RVA: 0x00434D90 File Offset: 0x00432F90
		internal string DirName
		{
			get
			{
				return this._dirName;
			}
		}

		// Token: 0x1700323F RID: 12863
		// (get) Token: 0x0600A56A RID: 42346 RVA: 0x00434D98 File Offset: 0x00432F98
		internal string LeafName
		{
			get
			{
				return this._leafName;
			}
		}

		// Token: 0x17003240 RID: 12864
		// (get) Token: 0x0600A56B RID: 42347 RVA: 0x00434DA0 File Offset: 0x00432FA0
		internal Guid SiteId
		{
			get
			{
				return this._siteId;
			}
		}

		// Token: 0x17003241 RID: 12865
		// (get) Token: 0x0600A56C RID: 42348 RVA: 0x00434DA8 File Offset: 0x00432FA8
		internal bool AccessDenied
		{
			get
			{
				return this._accessDenied;
			}
		}

		// Token: 0x17003242 RID: 12866
		// (get) Token: 0x0600A56D RID: 42349 RVA: 0x00434DB0 File Offset: 0x00432FB0
		internal SPFileLevel Level
		{
			get
			{
				return this._level;
			}
		}

		// Token: 0x17003243 RID: 12867
		// (get) Token: 0x0600A56E RID: 42350 RVA: 0x00434DB8 File Offset: 0x00432FB8
		internal Guid DocId
		{
			get
			{
				return this._docId;
			}
		}

		// Token: 0x17003244 RID: 12868
		// (get) Token: 0x0600A56F RID: 42351 RVA: 0x00434DC0 File Offset: 0x00432FC0
		private string LevelString
		{
			get
			{
				if (this._levelString == null)
				{
					this._levelString = SPUtility.ToString(this.Level);
				}
				return this._levelString;
			}
		}

		// Token: 0x17003245 RID: 12869
		// (get) Token: 0x0600A570 RID: 42352 RVA: 0x00434DE1 File Offset: 0x00432FE1
		internal TemplateInfo TemplateInfo
		{
			get
			{
				return this._templateInfo;
			}
		}

		// Token: 0x17003246 RID: 12870
		// (get) Token: 0x0600A571 RID: 42353 RVA: 0x00434DE9 File Offset: 0x00432FE9
		internal string WebUrl
		{
			get
			{
				return this._webUrl;
			}
		}

		// Token: 0x17003247 RID: 12871
		// (get) Token: 0x0600A572 RID: 42354 RVA: 0x00434DF1 File Offset: 0x00432FF1
		internal string SiteUrl
		{
			get
			{
				return this._siteUrl;
			}
		}

		// Token: 0x17003248 RID: 12872
		// (get) Token: 0x0600A573 RID: 42355 RVA: 0x00434DF9 File Offset: 0x00432FF9
		internal string MasterPageUrl
		{
			get
			{
				return this._masterPageUrl;
			}
		}

		// Token: 0x17003249 RID: 12873
		// (get) Token: 0x0600A574 RID: 42356 RVA: 0x00434E01 File Offset: 0x00433001
		internal string CustomMasterPageUrl
		{
			get
			{
				return this._customMasterPageUrl;
			}
		}

		// Token: 0x1700324A RID: 12874
		// (get) Token: 0x0600A575 RID: 42357 RVA: 0x00434E09 File Offset: 0x00433009
		internal SafeControls SafeControls
		{
			get
			{
				return this._safeControls;
			}
		}

		// Token: 0x1700324B RID: 12875
		// (get) Token: 0x0600A576 RID: 42358 RVA: 0x00434E11 File Offset: 0x00433011
		internal PageParserSettings PageParserSettings
		{
			get
			{
				return this._pageParserSettings;
			}
		}

		// Token: 0x1700324C RID: 12876
		// (get) Token: 0x0600A577 RID: 42359 RVA: 0x00434E19 File Offset: 0x00433019
		internal SPWebPartCollectionInitialState SPWebPartCollectionInitialState
		{
			get
			{
				return this._initialState;
			}
		}

		// Token: 0x1700324D RID: 12877
		// (get) Token: 0x0600A578 RID: 42360 RVA: 0x00434E21 File Offset: 0x00433021
		internal bool IsGhosted
		{
			get
			{
				return this._ghostedPage;
			}
		}

		// Token: 0x1700324E RID: 12878
		// (get) Token: 0x0600A579 RID: 42361 RVA: 0x00434E29 File Offset: 0x00433029
		internal uint Version
		{
			get
			{
				return this._docVersion;
			}
		}

		// Token: 0x1700324F RID: 12879
		// (get) Token: 0x0600A57A RID: 42362 RVA: 0x00434E31 File Offset: 0x00433031
		internal override bool IsSafeForBuildProvider
		{
			get
			{
				return this._isSafeForBuildProvider && base.IsSafeForBuildProvider;
			}
		}

		// Token: 0x0600A57B RID: 42363 RVA: 0x00434E44 File Offset: 0x00433044
		private void EnsureDependencies(HttpContext context, SPRequestModuleData requestData)
		{
			if (this._ensureDependenciesException != null)
			{
				throw this._ensureDependenciesException;
			}
			if (this._dependenciesValidated || this._inEnsureDependencies)
			{
				return;
			}
			try
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						this._inEnsureDependencies = true;
						if (this._useCachedBuildDependencySet && this._spDatabaseBuildDependencySet != null && this._spDatabaseBuildDependencySet.DirectDependencies != null && this._spDatabaseBuildDependencySet.ChildDependencies != null && context != null)
						{
							this._directDependencies = this._spDatabaseBuildDependencySet.DirectDependencies;
							this._childDependencies = this._spDatabaseBuildDependencySet.ChildDependencies;
							this._recomputeDependencies = false;
							try
							{
								BuildDependencySet cachedBuildDependencySet = BuildManager.GetCachedBuildDependencySet(context, base.VirtualPath);
								if (cachedBuildDependencySet != null)
								{
									string hashCode = cachedBuildDependencySet.HashCode;
									if (hashCode != this.GetVirtualPathProviderFileHash(context, requestData))
									{
										this._recomputeDependencies = true;
									}
								}
								else
								{
									this._recomputeDependencies = true;
								}
								goto IL_00D4;
							}
							catch
							{
								this._recomputeDependencies = true;
								goto IL_00D4;
							}
						}
						this._recomputeDependencies = true;
						IL_00D4:;
					}
					finally
					{
						this._inEnsureDependencies = false;
					}
				}
				if (this._recomputeDependencies)
				{
					string buildDependencyHash = this._buildDependencyHash;
					string cacheKey = this._cacheKey;
					this._buildDependencyHash = null;
					this._cacheKey = null;
					base.CalculateFileDependencies(context, requestData, out this._directDependencies, out this._childDependencies);
					if (this._spDatabaseBuildDependencySet == null)
					{
						this._spDatabaseBuildDependencySet = new SPDatabaseFile.SPDatabaseBuildDependencySet(null);
					}
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
					{
						if (this._spDatabaseBuildDependencySet.UpdateBuildDependencySet(context, requestData, this, this._directDependencies, this._childDependencies))
						{
							this._buildDependencyHash = null;
							this._cacheKey = null;
						}
						else
						{
							this._buildDependencyHash = buildDependencyHash;
							this._cacheKey = cacheKey;
						}
					}
				}
			}
			catch (Exception ex)
			{
				this._ensureDependenciesException = ex;
				throw;
			}
			finally
			{
				this._dependenciesValidated = true;
			}
		}

		// Token: 0x0600A57C RID: 42364 RVA: 0x00435090 File Offset: 0x00433290
		private void SetFetchedInformation(bool isAppWeb, bool fGhostedPage, string pageContent, Guid docId, uint docVersion, string timeLastModified, SPFileLevel level, string masterPageUrl, string customMasterPageUrl, string webUrl, string siteUrl, Guid siteId, bool isSafeForBuildProvider)
		{
			TemplateInfo templateInfo = null;
			if (pageContent != null && fGhostedPage)
			{
				templateInfo = new GhostedFileTemplateInfo(pageContent);
				pageContent = null;
			}
			this._pageContent = pageContent;
			this._templateInfo = templateInfo;
			this._isAppWeb = isAppWeb;
			this._ghostedPage = fGhostedPage;
			this._docId = docId;
			this._docVersion = docVersion;
			this._timeLastModified = timeLastModified;
			this._level = level;
			this._masterPageUrl = masterPageUrl;
			this._customMasterPageUrl = customMasterPageUrl;
			this._webUrl = webUrl;
			this._siteUrl = siteUrl;
			this._siteId = siteId;
			this._isSafeForBuildProvider = isSafeForBuildProvider;
			this._fetchedInformationSet = true;
		}

		// Token: 0x04005F5C RID: 24412
		private SPWebPartCollectionInitialState _initialState;

		// Token: 0x04005F5D RID: 24413
		private SPDatabaseFile.SPDatabaseBuildDependencySet _spDatabaseBuildDependencySet;

		// Token: 0x04005F5E RID: 24414
		private bool _fetchedInformationSet;

		// Token: 0x04005F5F RID: 24415
		private Guid _docId;

		// Token: 0x04005F60 RID: 24416
		private uint _docVersion;

		// Token: 0x04005F61 RID: 24417
		private string _timeLastModified;

		// Token: 0x04005F62 RID: 24418
		private bool _ghostedPage;

		// Token: 0x04005F63 RID: 24419
		private TemplateInfo _templateInfo;

		// Token: 0x04005F64 RID: 24420
		private string _pageContent;

		// Token: 0x04005F65 RID: 24421
		private bool _isAppWeb;

		// Token: 0x04005F66 RID: 24422
		private bool _accessDenied = true;

		// Token: 0x04005F67 RID: 24423
		private SPFileLevel _level;

		// Token: 0x04005F68 RID: 24424
		private string _levelString;

		// Token: 0x04005F69 RID: 24425
		private string _masterPageUrl;

		// Token: 0x04005F6A RID: 24426
		private string _customMasterPageUrl;

		// Token: 0x04005F6B RID: 24427
		private string _webUrl;

		// Token: 0x04005F6C RID: 24428
		private string _siteUrl;

		// Token: 0x04005F6D RID: 24429
		private Guid _siteId;

		// Token: 0x04005F6E RID: 24430
		private string _dirName;

		// Token: 0x04005F6F RID: 24431
		private string _leafName;

		// Token: 0x04005F70 RID: 24432
		private ICollection _childDependencies;

		// Token: 0x04005F71 RID: 24433
		private ICollection _directDependencies;

		// Token: 0x04005F72 RID: 24434
		private bool _dependenciesValidated;

		// Token: 0x04005F73 RID: 24435
		private bool _inEnsureDependencies;

		// Token: 0x04005F74 RID: 24436
		private Exception _ensureDependenciesException;

		// Token: 0x04005F75 RID: 24437
		private bool _recomputeDependencies;

		// Token: 0x04005F76 RID: 24438
		private bool _useCachedBuildDependencySet = true;

		// Token: 0x04005F77 RID: 24439
		private SafeControls _safeControls;

		// Token: 0x04005F78 RID: 24440
		private PageParserSettings _pageParserSettings;

		// Token: 0x04005F79 RID: 24441
		private string _cacheKey;

		// Token: 0x04005F7A RID: 24442
		private string _buildDependencyHash;

		// Token: 0x04005F7B RID: 24443
		private string _viewStateHash;

		// Token: 0x04005F7C RID: 24444
		private string _getFileHash;

		// Token: 0x04005F7D RID: 24445
		private string _getFileCacheKeyHash;

		// Token: 0x04005F7E RID: 24446
		private bool _isSafeForBuildProvider = true;

		// Token: 0x04005F7F RID: 24447
		private static readonly Regex commentRegex = new CommentRegex();

		// Token: 0x04005F80 RID: 24448
		private static readonly Regex directiveRegex = new DirectiveRegex();

		// Token: 0x04005F81 RID: 24449
		private static readonly Regex includeRegex = new IncludeRegex();

		// Token: 0x04005F82 RID: 24450
		private static readonly Regex textRegex = new TextRegex();

		// Token: 0x02000FE6 RID: 4070
		private class SPDatabaseBuildDependencySet
		{
			// Token: 0x0600A57E RID: 42366 RVA: 0x0043514C File Offset: 0x0043334C
			internal SPDatabaseBuildDependencySet(object buildDependencySet)
			{
				this._buildDependencySet = buildDependencySet as byte[];
			}

			// Token: 0x17003250 RID: 12880
			// (get) Token: 0x0600A57F RID: 42367 RVA: 0x00435160 File Offset: 0x00433360
			internal ICollection DirectDependencies
			{
				get
				{
					this.InitializeDependencyArrays();
					return this._directDependencies;
				}
			}

			// Token: 0x17003251 RID: 12881
			// (get) Token: 0x0600A580 RID: 42368 RVA: 0x0043516E File Offset: 0x0043336E
			internal ICollection ChildDependencies
			{
				get
				{
					this.InitializeDependencyArrays();
					return this._childDependencies;
				}
			}

			// Token: 0x0600A581 RID: 42369 RVA: 0x0043517C File Offset: 0x0043337C
			internal bool UpdateBuildDependencySet(HttpContext context, SPRequestModuleData requestData, SPDatabaseFile spvFile, ICollection directDependencies, ICollection childDependencies)
			{
				bool flag = false;
				if (SPFileLevel.Published == spvFile.Level)
				{
					SPSite siteForRequestFile = requestData.GetSiteForRequestFile();
					if (siteForRequestFile != null && !siteForRequestFile.ReadOnly)
					{
						SqlSession sqlSession = siteForRequestFile.SqlSession;
						using (SPSqlCommand spsqlCommand = new SPSqlCommand())
						{
							SPDatabaseFile.SPDatabaseBuildDependencySet.BuildDependencySetWriter buildDependencySetWriter = new SPDatabaseFile.SPDatabaseBuildDependencySet.BuildDependencySetWriter();
							spsqlCommand.AppendQuery("BEGIN TRAN ");
							spsqlCommand.AppendExecCommand("dbo.proc_DeleteDocBuildDependencySet", new object[]
							{
								spvFile.SiteId.ToString(),
								spvFile.DirName,
								spvFile.LeafName,
								(byte)spvFile.Level
							});
							bool flag2 = false;
							bool flag3 = false;
							bool flag4 = this.AddDependenciesToSqlCommand(context, requestData, spvFile, spsqlCommand, buildDependencySetWriter, true, directDependencies, this._directDependencies, ref flag2);
							if (flag4)
							{
								flag4 = this.AddDependenciesToSqlCommand(context, requestData, spvFile, spsqlCommand, buildDependencySetWriter, false, childDependencies, this._childDependencies, ref flag3);
							}
							if (flag4)
							{
								if (!flag2 || !flag3)
								{
									buildDependencySetWriter.WriteEndRecord();
									byte[] buildDependencySetBytes = buildDependencySetWriter.GetBuildDependencySetBytes();
									spsqlCommand.AppendExecCommand("dbo.proc_UpdateDocBuildDependencySet", new object[]
									{
										spvFile.SiteId,
										spvFile.DirName,
										spvFile.LeafName,
										(byte)spvFile.Level,
										buildDependencySetBytes
									});
									spsqlCommand.AppendQuery("COMMIT");
									try
									{
										sqlSession.ExecuteNonQuery(spsqlCommand);
										goto IL_019B;
									}
									catch (Exception ex)
									{
										string @string = SPResource.GetString("FailedToPersistDependencyInformation", new object[] { spvFile.VirtualPath, ex.Message });
										ULSEvent.eventULS6617.Send(@string);
										goto IL_019B;
									}
								}
								flag = true;
							}
							IL_019B:;
						}
					}
				}
				this._childDependencies = childDependencies;
				this._directDependencies = directDependencies;
				this._dependencyArraysInitialized = true;
				return !flag;
			}

			// Token: 0x0600A582 RID: 42370 RVA: 0x00435380 File Offset: 0x00433580
			private bool AddDependenciesToSqlCommand(HttpContext context, SPRequestModuleData requestData, SPDatabaseFile spvFile, SPSqlCommand spsSqlCommand, SPDatabaseFile.SPDatabaseBuildDependencySet.BuildDependencySetWriter buildDependencySetWriter, bool directDependency, ICollection newDependencies, ICollection oldDependencies, ref bool matchingDependencyList)
			{
				bool flag = true;
				matchingDependencyList = true;
				IEnumerator enumerator = null;
				int num = ((newDependencies == null) ? 0 : newDependencies.Count);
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
					foreach (object obj in newDependencies)
					{
						string text = obj as string;
						if (matchingDependencyList && (!enumerator.MoveNext() || text != enumerator.Current as string))
						{
							matchingDependencyList = false;
						}
						buildDependencySetWriter.WriteDependencyRecord(text, directDependency);
						SPVirtualFile webPartPageData = requestData.GetWebPartPageData(context, text, true);
						if (webPartPageData is SPDatabaseFile)
						{
							SPDatabaseFile spdatabaseFile = webPartPageData as SPDatabaseFile;
							if (spdatabaseFile.SiteId == spvFile.SiteId)
							{
								if (SPFileLevel.Published != spdatabaseFile.Level)
								{
									flag = false;
									break;
								}
								spsSqlCommand.AppendExecCommand("dbo.proc_AddBuildDependency", new object[] { spvFile.SiteId, spvFile.DirName, spvFile.LeafName, spdatabaseFile.DirName, spdatabaseFile.LeafName, directDependency });
							}
						}
					}
				}
				return flag;
			}

			// Token: 0x0600A583 RID: 42371 RVA: 0x004354C0 File Offset: 0x004336C0
			private void InitializeDependencyArrays()
			{
				ArrayList arrayList = null;
				ArrayList arrayList2 = null;
				if (!this._dependencyArraysInitialized)
				{
					if (this._buildDependencySet != null)
					{
						if (this._buildDependencySet.Length == 0)
						{
							arrayList = new ArrayList(0);
							arrayList2 = new ArrayList(0);
						}
						else if (this._buildDependencySet.Length >= 3 && this._buildDependencySet[0] == 1 && this._buildDependencySet[1] == 0)
						{
							arrayList = new ArrayList(5);
							arrayList2 = new ArrayList(5);
							MemoryStream memoryStream = new MemoryStream(this._buildDependencySet);
							BinaryReader binaryReader = new BinaryReader(memoryStream, Encoding.UTF8);
							bool flag = false;
							try
							{
								binaryReader.ReadBytes(2);
								SPDatabaseFile.SPDatabaseBuildDependencySet.DependencyRecordType dependencyRecordType;
								while ((dependencyRecordType = (SPDatabaseFile.SPDatabaseBuildDependencySet.DependencyRecordType)binaryReader.ReadByte()) != SPDatabaseFile.SPDatabaseBuildDependencySet.DependencyRecordType.EndRecord && !flag)
								{
									SPDatabaseFile.SPDatabaseBuildDependencySet.DependencyRecordType dependencyRecordType2 = dependencyRecordType;
									if (dependencyRecordType2 == SPDatabaseFile.SPDatabaseBuildDependencySet.DependencyRecordType.DependencyRecord)
									{
										byte b = binaryReader.ReadByte();
										string text = binaryReader.ReadString();
										switch (b)
										{
										case 0:
											arrayList.Add(text);
											break;
										case 1:
											arrayList2.Add(text);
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
					this._childDependencies = arrayList;
					this._directDependencies = arrayList2;
					this._dependencyArraysInitialized = true;
				}
			}

			// Token: 0x04005F83 RID: 24451
			private const byte BuildDependencySetMajorVersion = 1;

			// Token: 0x04005F84 RID: 24452
			private const byte BuildDependencySetMinorVersion = 0;

			// Token: 0x04005F85 RID: 24453
			private byte[] _buildDependencySet;

			// Token: 0x04005F86 RID: 24454
			private ICollection _childDependencies;

			// Token: 0x04005F87 RID: 24455
			private ICollection _directDependencies;

			// Token: 0x04005F88 RID: 24456
			private bool _dependencyArraysInitialized;

			// Token: 0x02000FE7 RID: 4071
			private enum DependencyRecordType : byte
			{
				// Token: 0x04005F8A RID: 24458
				EndRecord,
				// Token: 0x04005F8B RID: 24459
				DependencyRecord
			}

			// Token: 0x02000FE8 RID: 4072
			private class BuildDependencySetWriter
			{
				// Token: 0x0600A584 RID: 42372 RVA: 0x004355F0 File Offset: 0x004337F0
				internal BuildDependencySetWriter()
				{
					this._stream = new MemoryStream();
					this._binaryWriter = new BinaryWriter(this._stream, Encoding.UTF8);
					this._binaryWriter.Write(1);
					this._binaryWriter.Write(0);
				}

				// Token: 0x0600A585 RID: 42373 RVA: 0x0043563C File Offset: 0x0043383C
				internal byte[] GetBuildDependencySetBytes()
				{
					byte[] array;
					if (this._haveBuildDependencySetRecord)
					{
						this._binaryWriter.Flush();
						this._stream.Seek(0L, SeekOrigin.Begin);
						array = new byte[this._stream.Length];
						this._stream.Read(array, 0, array.Length);
					}
					else
					{
						array = new byte[0];
					}
					return array;
				}

				// Token: 0x0600A586 RID: 42374 RVA: 0x0043569A File Offset: 0x0043389A
				internal void WriteDependencyRecord(string dependency, bool directDependency)
				{
					this._haveBuildDependencySetRecord = true;
					this._binaryWriter.Write(1);
					this._binaryWriter.Write(directDependency ? 1 : 0);
					this._binaryWriter.Write(dependency);
				}

				// Token: 0x0600A587 RID: 42375 RVA: 0x004356CE File Offset: 0x004338CE
				internal void WriteEndRecord()
				{
					this._binaryWriter.Write(0);
				}

				// Token: 0x04005F8C RID: 24460
				private BinaryWriter _binaryWriter;

				// Token: 0x04005F8D RID: 24461
				private MemoryStream _stream;

				// Token: 0x04005F8E RID: 24462
				private bool _haveBuildDependencySetRecord;
			}
		}
	}
}
