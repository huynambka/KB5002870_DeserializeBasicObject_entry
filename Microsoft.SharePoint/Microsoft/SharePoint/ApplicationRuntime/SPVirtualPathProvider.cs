using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FEC RID: 4076
	internal class SPVirtualPathProvider : VirtualPathProvider
	{
		// Token: 0x0600A59D RID: 42397 RVA: 0x00435A40 File Offset: 0x00433C40
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public SPVirtualPathProvider()
		{
		}

		// Token: 0x0600A59E RID: 42398 RVA: 0x00435A48 File Offset: 0x00433C48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetFileHash(string virtualPath, IEnumerable virtualPathDependenciesUnusedByWSS)
		{
			string text = null;
			if (virtualPath == null)
			{
				return text;
			}
			if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath, false))
			{
				text = SPLayoutsMappedFile.GetLayoutsMappedFileHash(virtualPath, base.Previous, virtualPathDependenciesUnusedByWSS);
				if (text == null)
				{
					text = base.Previous.GetFileHash(virtualPath, virtualPathDependenciesUnusedByWSS);
				}
			}
			else
			{
				text = SPVirtualFile.GetVirtualPathProviderFileHash(virtualPath);
			}
			return text;
		}

		// Token: 0x0600A59F RID: 42399 RVA: 0x00435A94 File Offset: 0x00433C94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override CacheDependency GetCacheDependency(string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			CacheDependency cacheDependency;
			if (virtualPath != null && SPRequestModule.IsExcludedPath(virtualPath, false))
			{
				cacheDependency = SPLayoutsMappedFile.GetCacheDependency(base.Previous, virtualPath, virtualPathDependencies, utcStart);
				if (cacheDependency == null)
				{
					cacheDependency = base.Previous.GetCacheDependency(virtualPath, virtualPathDependencies, utcStart);
				}
			}
			else
			{
				cacheDependency = null;
			}
			return cacheDependency;
		}

		// Token: 0x0600A5A0 RID: 42400 RVA: 0x00435AD8 File Offset: 0x00433CD8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string CombineVirtualPaths(string basePath, string relativePath)
		{
			if (basePath != null && relativePath != null && !SPRequestModule.IsExcludedPath(basePath, false))
			{
				if (relativePath.Length > 1 && relativePath[0] == '~')
				{
					int num = relativePath.IndexOf('/');
					string text;
					bool flag;
					if (0 <= num)
					{
						text = relativePath.Substring(0, num);
						flag = true;
					}
					else
					{
						text = relativePath;
						flag = false;
					}
					text = text.ToUpperInvariant();
					if (text == "~SITE" || text == "~SITECOLLECTION" || text == "~MASTERURL")
					{
						SPDatabaseFile spdatabaseFile = SPVirtualFile.GetFile(basePath, false) as SPDatabaseFile;
						if (spdatabaseFile != null)
						{
							bool flag2 = false;
							string text2;
							if ((text2 = text) != null)
							{
								if (!(text2 == "~SITE"))
								{
									if (!(text2 == "~SITECOLLECTION"))
									{
										if (text2 == "~MASTERURL")
										{
											string text3;
											string text4;
											if (this.GetRealMasterPageUrl(relativePath, spdatabaseFile, out text3, out text4))
											{
												basePath = text3;
												relativePath = text4;
												flag2 = true;
											}
										}
									}
									else
									{
										basePath = spdatabaseFile.SiteUrl;
										if (flag)
										{
											relativePath = relativePath.Substring("~SITECOLLECTION".Length + 1);
										}
										else
										{
											relativePath = string.Empty;
										}
										flag2 = true;
									}
								}
								else
								{
									basePath = spdatabaseFile.WebUrl;
									if (flag)
									{
										relativePath = relativePath.Substring("~SITE".Length + 1);
									}
									else
									{
										relativePath = string.Empty;
									}
									flag2 = true;
								}
							}
							if (flag2 && !basePath.EndsWith("/"))
							{
								basePath += "/";
							}
						}
					}
				}
				else
				{
					string text5 = relativePath;
					relativePath = SPVirtualPathProvider.s_ControlTemplatesAscxRegex.Replace(text5, "/" + SPUtility.ContextControlTemplatesFolder + "/$2");
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose) && !string.Equals(text5, relativePath, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(2393418U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "relativePath: {0} mapped to {1}", new object[] { text5, relativePath });
					}
				}
			}
			return base.Previous.CombineVirtualPaths(basePath, relativePath);
		}

		// Token: 0x0600A5A1 RID: 42401 RVA: 0x00435CC0 File Offset: 0x00433EC0
		internal bool GetRealMasterPageUrl(string relativePath, SPDatabaseFile spvf, out string newBasePath, out string newRelativePath)
		{
			newBasePath = string.Empty;
			newRelativePath = string.Empty;
			if (!string.IsNullOrEmpty(relativePath) && spvf != null)
			{
				string text = relativePath.Substring("~MASTERURL".Length).ToUpperInvariant();
				string masterPageOverride = SPUtility.GetMasterPageOverride(HttpContext.Current);
				bool flag = !string.IsNullOrEmpty(masterPageOverride);
				if (flag && (SPContext.Current == null || SPContext.Current.Web == null || !SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.ApplyThemeAndBorder | SPBasePermissions.ApplyStyleSheets)))
				{
					flag = false;
				}
				if (text == "/DEFAULT.MASTER")
				{
					newBasePath = spvf.WebUrl;
					newRelativePath = (flag ? masterPageOverride : spvf.MasterPageUrl);
					if (string.IsNullOrEmpty(relativePath))
					{
						string @string = SPResource.GetString(CultureInfo.CurrentCulture, "NoDefaultMasterPageForSite", new object[0]);
						throw new WebPartPageUserException(@string);
					}
					return true;
				}
				else if (text == "/CUSTOM.MASTER")
				{
					newBasePath = spvf.WebUrl;
					newRelativePath = (flag ? masterPageOverride : spvf.CustomMasterPageUrl);
					if (string.IsNullOrEmpty(relativePath))
					{
						string string2 = SPResource.GetString(CultureInfo.CurrentCulture, "NoCustomMasterPageForSite", new object[0]);
						throw new WebPartPageUserException(string2);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600A5A2 RID: 42402 RVA: 0x00435DE0 File Offset: 0x00433FE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetCacheKey(string virtualPath)
		{
			string text;
			if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath, false))
			{
				text = SPLayoutsMappedFile.GetLayoutsMappedFileCacheKey(virtualPath);
				if (text == null)
				{
					text = base.Previous.GetCacheKey(virtualPath);
				}
			}
			else
			{
				text = SPVirtualFile.GetVirtualPathProviderCacheKey(virtualPath);
			}
			return text;
		}

		// Token: 0x0600A5A3 RID: 42403 RVA: 0x00435E1C File Offset: 0x0043401C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool FileExists(string virtualPath)
		{
			bool flag = false;
			try
			{
				if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath, false))
				{
					flag = SPLayoutsMappedFile.FileExists(virtualPath, base.Previous);
				}
				else
				{
					flag = SPVirtualFile.FileExists(virtualPath);
				}
			}
			catch (ArgumentException)
			{
				if (virtualPath != null && virtualPath.StartsWith("~/", StringComparison.Ordinal))
				{
					return base.Previous.FileExists(virtualPath);
				}
				throw;
			}
			return flag;
		}

		// Token: 0x0600A5A4 RID: 42404 RVA: 0x00435E88 File Offset: 0x00434088
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override VirtualFile GetFile(string virtualPath)
		{
			VirtualFile virtualFile;
			if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath, false))
			{
				virtualFile = SPLayoutsMappedFile.GetFile(virtualPath, base.Previous);
				if (virtualFile == null)
				{
					virtualFile = base.Previous.GetFile(virtualPath);
				}
			}
			else
			{
				SPVirtualFile file = SPVirtualFile.GetFile(virtualPath);
				if (file != null)
				{
					if (virtualPath.EndsWith(".resx", StringComparison.InvariantCultureIgnoreCase))
					{
						string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { virtualPath });
						throw new FileNotFoundException(@string);
					}
					if (!file.IsSafeForBuildProvider)
					{
						ULS.SendTraceTag(17429344U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Blocking file request for \"{0}\" from ASP.Net VirtualPathProvider", new object[] { virtualPath });
						string string2 = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { virtualPath });
						throw new FileNotFoundException(string2);
					}
					if (!SPFarm.CheckFlag(ServerDebugFlags.DisableServerSideIncludes) && file.ContainsUnsafeServerSideIncludes)
					{
						ULS.SendTraceTag(41998300U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Blocking file request for \"{0}\" from ASP.Net VirtualPathProvider due to unsafe server side includes", new object[] { virtualPath });
						string string3 = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { virtualPath });
						throw new FileNotFoundException(string3);
					}
				}
				virtualFile = file;
			}
			return virtualFile;
		}

		// Token: 0x0600A5A5 RID: 42405 RVA: 0x00435FB4 File Offset: 0x004341B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool DirectoryExists(string virtualPath)
		{
			bool flag;
			if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath, false))
			{
				flag = base.Previous.DirectoryExists(virtualPath);
			}
			else
			{
				flag = (virtualPath.Length == 1 && virtualPath[0] == '/') || SPVirtualDirectory.DirectoryExists(virtualPath);
			}
			return flag;
		}

		// Token: 0x0600A5A6 RID: 42406 RVA: 0x00436000 File Offset: 0x00434200
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override VirtualDirectory GetDirectory(string virtualPath)
		{
			VirtualDirectory virtualDirectory;
			if (virtualPath == null || SPRequestModule.IsExcludedPath(virtualPath, false))
			{
				virtualDirectory = base.Previous.GetDirectory(virtualPath);
			}
			else if (virtualPath.Length == 1 && virtualPath[0] == '/')
			{
				VirtualDirectory virtualDirectory2 = null;
				if (base.Previous.DirectoryExists(virtualPath))
				{
					virtualDirectory2 = base.Previous.GetDirectory(virtualPath);
				}
				SPVirtualDirectory directory = SPVirtualDirectory.GetDirectory(virtualPath);
				virtualDirectory = new SPRootVirtualDirectory(virtualPath, directory, virtualDirectory2);
			}
			else
			{
				virtualDirectory = SPVirtualDirectory.GetDirectory(virtualPath);
				if (virtualDirectory == null)
				{
					string @string = SPResource.GetString("DirectoryNotFoundExceptionMessage", new object[] { virtualPath });
					throw new DirectoryNotFoundException(@string);
				}
			}
			return virtualDirectory;
		}

		// Token: 0x04005F94 RID: 24468
		private const string siteToken = "~SITE";

		// Token: 0x04005F95 RID: 24469
		private const string siteCollectionToken = "~SITECOLLECTION";

		// Token: 0x04005F96 RID: 24470
		private const string masterUrlToken = "~MASTERURL";

		// Token: 0x04005F97 RID: 24471
		private const string defaultMasterPageType = "/DEFAULT.MASTER";

		// Token: 0x04005F98 RID: 24472
		private const string customMasterPageType = "/CUSTOM.MASTER";

		// Token: 0x04005F99 RID: 24473
		private static Regex s_ControlTemplatesAscxRegex = new Regex("^/_controltemplates/(\\d{2}/)?(.+\\.ascx$)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
