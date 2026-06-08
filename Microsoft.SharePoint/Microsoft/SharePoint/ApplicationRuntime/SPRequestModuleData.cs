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

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FDD RID: 4061
	internal class SPRequestModuleData
	{
		// Token: 0x0600A4D9 RID: 42201 RVA: 0x00431C86 File Offset: 0x0042FE86
		internal SPRequestModuleData(IntPtr userToken, Uri siteUrl)
		{
			this._userToken = userToken;
			this._siteUrl = siteUrl;
		}

		// Token: 0x0600A4DA RID: 42202 RVA: 0x00431CA8 File Offset: 0x0042FEA8
		internal static SPRequestModuleData GetRequestData(HttpContext context, bool allowCreate)
		{
			SPRequestModuleData sprequestModuleData = null;
			if (context != null)
			{
				sprequestModuleData = (SPRequestModuleData)context.Items[typeof(SPRequestModuleData)];
			}
			ULS.SendTraceTag(20985739U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: context.Items cached SPRequestModuleData is : {0}", new object[] { (sprequestModuleData == null) ? "null" : "not null" });
			if (allowCreate && sprequestModuleData == null)
			{
				ULS.SendTraceTag(20985740U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: did not find requestData from context.Items");
				if (context != null && context.Request != null)
				{
					IntPtr token = context.Request.LogonUserIdentity.Token;
					ULS.SendTraceTag(20985741U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: before SPGlobal.GetVTIRequestUrl");
					Uri vtirequestUrl = SPGlobal.GetVTIRequestUrl(context.Request, null);
					ULS.SendTraceTag(20985742U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: before constructing SPRequestModuleData, site url: {0}.", new object[] { (vtirequestUrl == null) ? "" : vtirequestUrl.ToString() });
					sprequestModuleData = new SPRequestModuleData(token, vtirequestUrl);
					ULS.SendTraceTag(20985743U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, " SPRequestModuleDate.GetRequestDate: newly constructed request data is : {0}", new object[] { (sprequestModuleData == null) ? "null" : "not null" });
					context.Items[typeof(SPRequestModuleData)] = sprequestModuleData;
				}
				else
				{
					sprequestModuleData = null;
				}
			}
			return sprequestModuleData;
		}

		// Token: 0x0600A4DB RID: 42203 RVA: 0x00431DFC File Offset: 0x0042FFFC
		internal void GetFileForRequest(HttpContext context, SPWeb web, SPResourcePath virtualPath, bool doServerRedirect, out SPResourcePath redirectPath, out string redirectUrlParams, bool allowCompleteRequest = false)
		{
			redirectPath = null;
			redirectUrlParams = null;
			SPSite site = web.Site;
			Uri uri = new Uri(this.SiteUrl, SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(virtualPath), false));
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
			SPWebPartCollectionInitialState spwebPartCollectionInitialState;
			SPResourcePath spresourcePath;
			object obj2;
			bool flag3;
			Guid guid3;
			bool flag4;
			string text = this.FetchWebPartPageInformationForInit(context, web, true, uri, false, out flag, out flag2, out guid, out num, out text2, out spfileLevel, out text3, out text4, out text5, out text6, out guid2, out obj, out spwebPartCollectionInitialState, out spresourcePath, out redirectPath, out redirectUrlParams, out obj2, out flag3, out guid3, out this._bytes, out flag4, allowCompleteRequest);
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
				string text7 = redirectPath.DecodedUrl + redirectUrlParams;
				this.doRedirect(context, text7, false);
			}
			else if (!SPKillSwitch.IsActivated(SPRequestModuleData.unghostedPageRedirectKillSwitchId, "11/07/2016", "unghosted page redirection") && context.Request != null && !string.IsNullOrEmpty(context.Request.ServerVariables["ServerRedirectUrl"]) && !flag2)
			{
				ULS.SendTraceTag(20718860U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "This is customized page after redirection, needs to fall back to http 302 redirection.");
				string text8;
				if (!SPKillSwitch.IsActivated(SPRequestModule.EncodeServerRedirectUrl, "4/13/2017", "use encoded ServerRedirectUrl to set page context info"))
				{
					text8 = HttpUtility.UrlDecode(context.Request.ServerVariables["ServerRedirectUrl"]);
				}
				else
				{
					text8 = context.Request.ServerVariables["ServerRedirectUrl"];
				}
				this.doRedirect(context, text8, true);
			}
			if (obj2 != null)
			{
				string text9 = null;
				if (flag3)
				{
					text9 = guid3.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
				web.MeetingInformation.SetMultipleMeetingDoclibRootFolders((object[,])obj2, text9);
			}
			site.ServerRelativeUrlInternal = spresourcePath;
			site.SiteId = guid2;
			if (text != null)
			{
				this._requestedFile = new SPDatabaseFile(SPResourcePath.GetDecodedUrlOrDefault(virtualPath), flag, false, flag2, guid, num, text2, spfileLevel, text3, text4, text5, text6, guid2, web.SafeControls, SafeModeSettings.GetPageParserSettings(SPResourcePath.GetDecodedUrlOrDefault(virtualPath), this.getPhysicalPath(text, flag2)), text, obj, spwebPartCollectionInitialState, flag4);
				this.AddFileToRequestCache(this._requestedFile);
				Utility.SetThreadCulture(web);
				Utility.SetWebPageType(web, text);
				if (!SPKillSwitch.IsActivated(SPRequestModuleData.pageTypeSetKillSwitchId, "03/07/2018", "Set Web IsGhosted"))
				{
					Utility.SetIsGhosted(web, flag2);
				}
				if (!SPKillSwitch.IsActivated(SPRequestModuleData.setGhostedPageKillSwitchId, "03/22/2017", "Set IsGhostedPage flag"))
				{
					SPUtility.SetThreadContextValue<bool>("IsGhostedPage", flag2);
				}
				SPControl.SetCookieParameters(context, web);
			}
		}

		// Token: 0x0600A4DC RID: 42204 RVA: 0x0043206C File Offset: 0x0043026C
		private string getPhysicalPath(string pageContent, bool fGhostedPage)
		{
			string text = string.Empty;
			if (fGhostedPage && pageContent != null)
			{
				text = pageContent;
			}
			return text;
		}

		// Token: 0x0600A4DD RID: 42205 RVA: 0x00432088 File Offset: 0x00430288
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
					return;
				}
				SPUtility.Redirect(redirectUrl, SPRedirectFlags.Static, context);
			}
		}

		// Token: 0x17003216 RID: 12822
		// (get) Token: 0x0600A4DE RID: 42206 RVA: 0x004320E8 File Offset: 0x004302E8
		// (set) Token: 0x0600A4DF RID: 42207 RVA: 0x004320F0 File Offset: 0x004302F0
		internal Uri SiteUrl
		{
			get
			{
				return this._siteUrl;
			}
			set
			{
				this._siteUrl = value;
			}
		}

		// Token: 0x0600A4E0 RID: 42208 RVA: 0x004320F9 File Offset: 0x004302F9
		internal SPSite GetSiteForRequestFile()
		{
			return SPControl.GetContextSite(HttpContext.Current);
		}

		// Token: 0x0600A4E1 RID: 42209 RVA: 0x00432105 File Offset: 0x00430305
		internal SPWeb GetWebForRequestFile()
		{
			return SPControl.GetContextWeb(HttpContext.Current);
		}

		// Token: 0x17003217 RID: 12823
		// (get) Token: 0x0600A4E2 RID: 42210 RVA: 0x00432111 File Offset: 0x00430311
		internal long Bytes
		{
			get
			{
				return this._bytes;
			}
		}

		// Token: 0x17003218 RID: 12824
		// (get) Token: 0x0600A4E3 RID: 42211 RVA: 0x00432119 File Offset: 0x00430319
		internal SPDatabaseFile RequestedFile
		{
			get
			{
				return this._requestedFile;
			}
		}

		// Token: 0x17003219 RID: 12825
		// (get) Token: 0x0600A4E4 RID: 42212 RVA: 0x00432121 File Offset: 0x00430321
		internal IntPtr UserToken
		{
			get
			{
				return this._userToken;
			}
		}

		// Token: 0x1700321A RID: 12826
		// (get) Token: 0x0600A4E5 RID: 42213 RVA: 0x00432129 File Offset: 0x00430329
		// (set) Token: 0x0600A4E6 RID: 42214 RVA: 0x00432131 File Offset: 0x00430331
		internal bool DynamicWebPartsLoaded
		{
			get
			{
				return this._dynamicWebPartsLoaded;
			}
			set
			{
				this._dynamicWebPartsLoaded = value;
			}
		}

		// Token: 0x0600A4E7 RID: 42215 RVA: 0x0043213C File Offset: 0x0043033C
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
			string text = path;
			if (this._dictDirs == null)
			{
				this._dictDirs = new HybridDictionary(false);
			}
			SPVirtualDirectory spvirtualDirectory = (SPVirtualDirectory)this._dictDirs[text];
			if (spvirtualDirectory == null)
			{
				spvirtualDirectory = new SPVirtualDirectory(path);
				this._dictDirs[text] = spvirtualDirectory;
			}
			return spvirtualDirectory;
		}

		// Token: 0x0600A4E8 RID: 42216 RVA: 0x004321B8 File Offset: 0x004303B8
		internal bool DirectoryExists(HttpContext context, string path)
		{
			SPVirtualDirectory directory = this.GetDirectory(context, path);
			return directory != null && directory.Exists;
		}

		// Token: 0x0600A4E9 RID: 42217 RVA: 0x004321DC File Offset: 0x004303DC
		internal bool FileExists(HttpContext context, string path)
		{
			return this.GetWebPartPageData(context, path, false) != null;
		}

		// Token: 0x0600A4EA RID: 42218 RVA: 0x004321FC File Offset: 0x004303FC
		internal SPVirtualFile GetWebPartPageData(HttpContext context, string path, bool throwIfFileNotFound)
		{
			SPVirtualFile spvirtualFile = null;
			if (SPRequestModuleData.IsValidVirtualPath(path))
			{
				spvirtualFile = this.GetFileFromRequestCache(path);
				if (spvirtualFile == null)
				{
					if (SPRequestModule.IsExcludedPath(path, false))
					{
						SPLocalFile splocalFile = new SPLocalFile(path, HostingEnvironment.MapPath(path));
						if (splocalFile.Exists)
						{
							this.AddFileToRequestCache(splocalFile);
							spvirtualFile = splocalFile;
						}
					}
					else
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
						string text = this.FetchWebPartPageInformation(context, path, true, out flag, out flag2, out guid, out num, out text2, out spfileLevel, out text3, out text4, out text5, out text6, out guid2, out obj, out flag3);
						SPWeb webForRequestFile = this.GetWebForRequestFile();
						SafeControls safeControls = null;
						if (webForRequestFile != null)
						{
							safeControls = webForRequestFile.SafeControls;
							try
							{
								if (text == null && path == SPRequestModuleData.specialVirtualPathForParseControl.Substring(1))
								{
									ULS.SendTraceTag(592544781U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "re-fetch page with new path {0}.", new object[] { path });
									path = SPUrlUtility.CombineUrl(webForRequestFile.ServerRelativeUrl, webForRequestFile.WelcomePageForSPD);
									text = this.FetchWebPartPageInformation(context, path, true, out flag, out flag2, out guid, out num, out text2, out spfileLevel, out text3, out text4, out text5, out text6, out guid2, out obj, out flag3);
									if (text == null)
									{
										ULS.SendTraceTag(592510987U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "re-fetch page with new path {0} failed.", new object[] { path });
									}
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(592544780U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Error while fetch page {0} with exception: {1}", new object[] { path, ex });
							}
						}
						if (text == null || safeControls == null)
						{
							spvirtualFile = new SPRequestModuleData.SPFileNotFoundVirtualFile(path);
						}
						else
						{
							spvirtualFile = new SPDatabaseFile(path, flag, false, flag2, guid, num, text2, spfileLevel, text3, text4, text5, text6, guid2, safeControls, SafeModeSettings.GetPageParserSettings(path, this.getPhysicalPath(text, flag2)), text, obj, null, flag3);
						}
						this.AddFileToRequestCache(spvirtualFile);
					}
				}
				else if (spvirtualFile is SPDatabaseFile)
				{
					SPDatabaseFile spdatabaseFile = spvirtualFile as SPDatabaseFile;
					if (spdatabaseFile.AccessDenied)
					{
						UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
						SPGlobal.HandleUnauthorizedAccessException(ex2, false);
						throw ex2;
					}
				}
				if (spvirtualFile is SPRequestModuleData.SPFileNotFoundVirtualFile)
				{
					spvirtualFile = null;
				}
			}
			if (spvirtualFile == null && throwIfFileNotFound)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { path });
				throw new FileNotFoundException(@string);
			}
			return spvirtualFile;
		}

		// Token: 0x0600A4EB RID: 42219 RVA: 0x00432420 File Offset: 0x00430620
		internal string FetchWebPartPageInformation(HttpContext context, string path, bool impersonate, out bool isAppWeb, out bool fGhostedPage, out Guid docId, out uint docVersion, out string timeLastModified, out SPFileLevel level, out string masterpageUrl, out string customMasterPageUrl, out string webUrl, out string siteUrl, out Guid siteId, out object buildDependencySetData, out bool isSafeForBuildProvider)
		{
			SPWebPartCollectionInitialState spwebPartCollectionInitialState;
			SPResourcePath spresourcePath;
			SPResourcePath spresourcePath2;
			string text;
			object obj;
			bool flag;
			Guid guid;
			long num;
			return this.FetchWebPartPageInformationForInit(context, null, false, path, impersonate, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out level, out masterpageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out spwebPartCollectionInitialState, out spresourcePath, out spresourcePath2, out text, out obj, out flag, out guid, out num, out isSafeForBuildProvider, false);
		}

		// Token: 0x0600A4EC RID: 42220 RVA: 0x00432467 File Offset: 0x00430667
		internal static bool IsValidVirtualPath(string path)
		{
			return path != null && path.Length >= 1 && path[0] == '/' && path.IndexOf('?') < 0;
		}

		// Token: 0x0600A4ED RID: 42221 RVA: 0x00432490 File Offset: 0x00430690
		private void AddFileToRequestCache(SPVirtualFile file)
		{
			if (this._dictFiles == null)
			{
				this._dictFiles = new HybridDictionary(false);
			}
			string virtualPathLookupKey = file.VirtualPathLookupKey;
			if (!this._dictFiles.Contains(virtualPathLookupKey))
			{
				this._dictFiles[file.VirtualPathLookupKey] = file;
			}
		}

		// Token: 0x0600A4EE RID: 42222 RVA: 0x004324D8 File Offset: 0x004306D8
		private SPVirtualFile GetFileFromRequestCache(string virtualPath)
		{
			if (this._dictFiles == null)
			{
				this._dictFiles = new HybridDictionary(false);
			}
			return this._dictFiles[virtualPath.ToUpperInvariant()] as SPVirtualFile;
		}

		// Token: 0x0600A4EF RID: 42223 RVA: 0x00432504 File Offset: 0x00430704
		[PoundPercentUnsafe("Use Uri based FetchWebPartPageInformationForInit", "5e2c0787-71d8-4f8b-be56-c27ea0411111")]
		private string FetchWebPartPageInformationForInit(HttpContext context, SPWeb spweb, bool mainFileRequest, string path, bool impersonate, out bool isAppWeb, out bool fGhostedPage, out Guid docId, out uint docVersion, out string timeLastModified, out SPFileLevel spLevel, out string masterPageUrl, out string customMasterPageUrl, out string webUrl, out string siteUrl, out Guid siteId, out object buildDependencySetData, out SPWebPartCollectionInitialState initialState, out SPResourcePath siteRoot, out SPResourcePath redirectPath, out string redirectParams, out object oMultipleMeetingDoclibRootFolders, out bool objectIsList, out Guid listId, out long bytes, out bool isSafeForBuildProvider, bool allowCompleteRequest = false)
		{
			Uri uri = new Uri(this.SiteUrl, SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(SPResourcePath.FromDecodedUrl(path)), false));
			return this.FetchWebPartPageInformationForInit(context, spweb, mainFileRequest, uri, impersonate, out isAppWeb, out fGhostedPage, out docId, out docVersion, out timeLastModified, out spLevel, out masterPageUrl, out customMasterPageUrl, out webUrl, out siteUrl, out siteId, out buildDependencySetData, out initialState, out siteRoot, out redirectPath, out redirectParams, out oMultipleMeetingDoclibRootFolders, out objectIsList, out listId, out bytes, out isSafeForBuildProvider, allowCompleteRequest);
		}

		// Token: 0x0600A4F0 RID: 42224 RVA: 0x00432568 File Offset: 0x00430768
		private string FetchWebPartPageInformationForInit(HttpContext context, SPWeb spweb, bool mainFileRequest, Uri pathUrl, bool impersonate, out bool isAppWeb, out bool fGhostedPage, out Guid docId, out uint docVersion, out string timeLastModified, out SPFileLevel spLevel, out string masterPageUrl, out string customMasterPageUrl, out string webUrl, out string siteUrl, out Guid siteId, out object buildDependencySetData, out SPWebPartCollectionInitialState initialState, out SPResourcePath siteRoot, out SPResourcePath redirectPath, out string redirectParams, out object oMultipleMeetingDoclibRootFolders, out bool objectIsList, out Guid listId, out long bytes, out bool isSafeForBuildProvider, bool allowCompleteRequest = false)
		{
			bool flag = false;
			string text = null;
			fGhostedPage = false;
			isAppWeb = false;
			docId = Guid.Empty;
			docVersion = 0U;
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
				SPWeb spweb2 = null;
				if (spweb == null && !mainFileRequest)
				{
					spweb2 = this.GetWebForRequestFile();
					if (spweb2 != null)
					{
						spweb = new SPWeb(spweb2.Site, pathUrl.ToString(), false);
						flag = true;
					}
				}
				PageView pageView = SPWeb.PageViewFromUri(this.SiteUrl, HttpContext.Current);
				SecurityContext securityContext = null;
				if (spweb != null)
				{
					byte b;
					uint num;
					object obj;
					try
					{
						try
						{
							if (impersonate)
							{
								securityContext = SecurityContext.Impersonate(this.UserToken);
							}
							text = spweb.GetWebPartPageContent(pathUrl, 0, pageView, context, true, false, mainFileRequest, true, out fGhostedPage, out siteRoot, out siteId, out bytes, out docId, out docVersion, out timeLastModified, out b, out buildDependencySetData, out num, out obj, out initialState, out oMultipleMeetingDoclibRootFolders, out redirectPath, out redirectParams, out objectIsList, out listId, out isSafeForBuildProvider, allowCompleteRequest);
							if (context.Items.Contains("CompleteRequestWasCalled"))
							{
								return null;
							}
						}
						finally
						{
							if (securityContext != null)
							{
								securityContext.Dispose();
							}
						}
					}
					catch
					{
						throw;
					}
					if (text != null)
					{
						if (!mainFileRequest && spweb2.IsAppWeb && !spweb.ID.Equals(spweb2.ID))
						{
							string @string = SPResource.GetString("FileDependencyNotAllowedForAppWeb", new object[]
							{
								pathUrl,
								spweb2.Site.DefaultPageUrl
							});
							throw new WebPartPageUserException(@string);
						}
						webUrl = spweb.ServerRelativeUrl;
						isAppWeb = spweb.IsAppWeb;
						siteUrl = spweb.Site.ServerRelativeUrl;
						masterPageUrl = spweb.MasterUrl;
						customMasterPageUrl = spweb.CustomMasterUrl;
						spLevel = (SPFileLevel)b;
						int compatibilityLevel = spweb.Site.CompatibilityLevel;
						this.LoadFilesFromDependendencyInformation(num, siteId, siteUrl, compatibilityLevel, spweb.SafeControls, (object[,])obj);
					}
				}
			}
			finally
			{
				if (flag && spweb != null)
				{
					spweb.Close();
				}
			}
			return text;
		}

		// Token: 0x0600A4F1 RID: 42225 RVA: 0x004327D8 File Offset: 0x004309D8
		internal void LoadFilesFromDependendencyInformation(uint dependencyCount, Guid siteId, string siteUrl, int compatibilityLevel, SafeControls safeControls, object[,] buildDependencies)
		{
			if (buildDependencies == null || dependencyCount < 1U)
			{
				return;
			}
			int num = 0;
			while ((long)num < (long)((ulong)dependencyCount))
			{
				string text = buildDependencies[0, num] as string;
				if (this.GetFileFromRequestCache(text) == null)
				{
					bool flag = false;
					bool flag2 = (bool)buildDependencies[1, num];
					string text2 = (string)buildDependencies[2, num];
					string text3 = (string)buildDependencies[3, num];
					string text4 = (string.IsNullOrEmpty(text3) ? null : SPUtility.GetVersionedGenericSetupPath(Path.Combine("Template", text3), compatibilityLevel));
					string text5 = (string)buildDependencies[5, num];
					string text6 = (string)buildDependencies[6, num];
					string text7 = (string)buildDependencies[7, num];
					uint num2 = (uint)buildDependencies[8, num];
					byte[] array = (byte[])buildDependencies[9, num];
					object obj = buildDependencies[10, num];
					byte[] array2 = (byte[])buildDependencies[11, num];
					if (array2.Length > 0)
					{
						Guid guid = new Guid(array2);
						if (!Guid.Empty.Equals(guid))
						{
							flag = true;
						}
					}
					Guid guid2 = new Guid(array);
					bool flag3;
					string text8;
					if (text4 != null)
					{
						flag3 = true;
						text8 = text4;
					}
					else
					{
						text8 = null;
						flag3 = false;
					}
					SPDatabaseFile spdatabaseFile = new SPDatabaseFile(text, flag, flag2, flag3, guid2, num2, text5, SPFileLevel.Published, text6, text7, text2, siteUrl, siteId, safeControls, SafeModeSettings.GetPageParserSettings(text, this.getPhysicalPath(text8, flag3)), text8, obj, null, true);
					this.AddFileToRequestCache(spdatabaseFile);
				}
				num++;
			}
		}

		// Token: 0x04005F28 RID: 24360
		private Uri _siteUrl;

		// Token: 0x04005F29 RID: 24361
		private IntPtr _userToken = IntPtr.Zero;

		// Token: 0x04005F2A RID: 24362
		private SPDatabaseFile _requestedFile;

		// Token: 0x04005F2B RID: 24363
		private long _bytes;

		// Token: 0x04005F2C RID: 24364
		private HybridDictionary _dictFiles;

		// Token: 0x04005F2D RID: 24365
		private HybridDictionary _dictDirs;

		// Token: 0x04005F2E RID: 24366
		private bool _dynamicWebPartsLoaded;

		// Token: 0x04005F2F RID: 24367
		private static readonly Guid unghostedPageRedirectKillSwitchId = new Guid("24751554-53BF-4CA1-A8B7-5A96B43CEB7C");

		// Token: 0x04005F30 RID: 24368
		private static readonly Guid pageTypeSetKillSwitchId = new Guid("24751554-53BF-4CA1-A8B7-5A96B43CEB7C");

		// Token: 0x04005F31 RID: 24369
		private static readonly Guid setGhostedPageKillSwitchId = new Guid("AC452453-0C2A-44C7-B323-AC1996790344");

		// Token: 0x04005F32 RID: 24370
		internal static readonly string specialVirtualPathForParseControl = "~/A8DE4D93-011D-4C53-A9D3-692D2B241816.aspx";

		// Token: 0x02000FDF RID: 4063
		private class SPFileNotFoundVirtualFile : SPVirtualFile
		{
			// Token: 0x0600A50A RID: 42250 RVA: 0x00432E3D File Offset: 0x0043103D
			internal SPFileNotFoundVirtualFile(string virtualPath)
				: base(virtualPath)
			{
			}

			// Token: 0x0600A50B RID: 42251 RVA: 0x00432E48 File Offset: 0x00431048
			internal override string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData basicRequestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x0600A50C RID: 42252 RVA: 0x00432E78 File Offset: 0x00431078
			internal override string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x0600A50D RID: 42253 RVA: 0x00432EA8 File Offset: 0x004310A8
			internal override PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x0600A50E RID: 42254 RVA: 0x00432ED8 File Offset: 0x004310D8
			internal override string GetFileCacheKey(HttpContext context, SPRequestModuleData basicRequestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x0600A50F RID: 42255 RVA: 0x00432F08 File Offset: 0x00431108
			internal override string GetFileHash(HttpContext context, SPRequestModuleData basicRequestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x0600A510 RID: 42256 RVA: 0x00432F38 File Offset: 0x00431138
			internal override ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData basicRequestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x0600A511 RID: 42257 RVA: 0x00432F68 File Offset: 0x00431168
			internal override ICollection GetChildDependencies(HttpContext context, SPRequestModuleData basicRequestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x0600A512 RID: 42258 RVA: 0x00432F98 File Offset: 0x00431198
			internal override void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}

			// Token: 0x17003220 RID: 12832
			// (get) Token: 0x0600A513 RID: 42259 RVA: 0x00432FC8 File Offset: 0x004311C8
			internal override bool IsLocalFile
			{
				get
				{
					string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
					throw new FileNotFoundException(@string);
				}
			}

			// Token: 0x0600A514 RID: 42260 RVA: 0x00432FF8 File Offset: 0x004311F8
			public override Stream Open()
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
				throw new FileNotFoundException(@string);
			}
		}
	}
}
