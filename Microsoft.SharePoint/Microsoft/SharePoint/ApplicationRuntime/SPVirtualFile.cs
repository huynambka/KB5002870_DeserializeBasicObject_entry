using System;
using System.Collections;
using System.IO;
using System.Web;
using System.Web.Compilation;
using System.Web.Hosting;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FDE RID: 4062
	internal abstract class SPVirtualFile : VirtualFile
	{
		// Token: 0x0600A4F3 RID: 42227 RVA: 0x00432991 File Offset: 0x00430B91
		internal SPVirtualFile(string virtualPath)
			: base(virtualPath)
		{
		}

		// Token: 0x0600A4F4 RID: 42228 RVA: 0x0043299C File Offset: 0x00430B9C
		private static SPRequestModuleData GetRequestData(HttpContext context, string virtualPath, bool allowCreate, bool throwOnNoRequestData)
		{
			SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(context, allowCreate);
			if (requestData == null && throwOnNoRequestData)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { virtualPath });
				throw new FileNotFoundException(@string);
			}
			return requestData;
		}

		// Token: 0x0600A4F5 RID: 42229 RVA: 0x004329D8 File Offset: 0x00430BD8
		internal static string GetVirtualPathProviderCacheKey(string virtualPath)
		{
			HttpContext httpContext = HttpContext.Current;
			SPRequestModuleData requestData = SPVirtualFile.GetRequestData(httpContext, virtualPath, true, true);
			if (requestData == null)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { virtualPath });
				throw new FileNotFoundException(@string);
			}
			SPVirtualFile webPartPageData = requestData.GetWebPartPageData(httpContext, virtualPath, true);
			return webPartPageData.GetVirtualPathProviderCacheKey(httpContext, requestData);
		}

		// Token: 0x0600A4F6 RID: 42230 RVA: 0x00432A2C File Offset: 0x00430C2C
		internal static string GetVirtualPathProviderFileHash(string virtualPath)
		{
			HttpContext httpContext = HttpContext.Current;
			SPRequestModuleData requestData = SPVirtualFile.GetRequestData(httpContext, virtualPath, true, true);
			SPVirtualFile webPartPageData = requestData.GetWebPartPageData(httpContext, virtualPath, true);
			return webPartPageData.GetVirtualPathProviderFileHash(httpContext, requestData);
		}

		// Token: 0x0600A4F7 RID: 42231 RVA: 0x00432A5C File Offset: 0x00430C5C
		internal static bool FileExists(string virtualPath)
		{
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			SPRequestModuleData requestData = SPVirtualFile.GetRequestData(httpContext, virtualPath, true, false);
			if (requestData != null)
			{
				flag = requestData.FileExists(httpContext, virtualPath);
			}
			return flag;
		}

		// Token: 0x0600A4F8 RID: 42232 RVA: 0x00432A88 File Offset: 0x00430C88
		internal static SPVirtualFile GetFile(string virtualPath)
		{
			return SPVirtualFile.GetFile(virtualPath, true);
		}

		// Token: 0x0600A4F9 RID: 42233 RVA: 0x00432A94 File Offset: 0x00430C94
		internal static SPVirtualFile GetFile(string virtualPath, bool fetchContent)
		{
			HttpContext httpContext = HttpContext.Current;
			SPRequestModuleData requestData = SPVirtualFile.GetRequestData(httpContext, virtualPath, true, true);
			SPVirtualFile webPartPageData = requestData.GetWebPartPageData(httpContext, virtualPath, true);
			if (fetchContent && webPartPageData != null)
			{
				webPartPageData.EnsureContentFetched(httpContext, requestData);
			}
			return webPartPageData;
		}

		// Token: 0x0600A4FA RID: 42234 RVA: 0x00432ACC File Offset: 0x00430CCC
		internal static PageParserSettings GetEffectivePageParserSettings(string virtualPath, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
		{
			HttpContext httpContext = HttpContext.Current;
			SPRequestModuleData requestData = SPVirtualFile.GetRequestData(httpContext, virtualPath, true, true);
			SPVirtualFile webPartPageData = requestData.GetWebPartPageData(httpContext, virtualPath, true);
			return webPartPageData.GetEffectivePageParserSettings(httpContext, requestData, out safeControls, out cacheKeyParam, out isAppWeb);
		}

		// Token: 0x1700321B RID: 12827
		// (get) Token: 0x0600A4FB RID: 42235 RVA: 0x00432B00 File Offset: 0x00430D00
		internal virtual bool IsSafeForBuildProvider
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700321C RID: 12828
		// (get) Token: 0x0600A4FC RID: 42236 RVA: 0x00432B03 File Offset: 0x00430D03
		internal virtual bool ContainsUnsafeServerSideIncludes
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600A4FD RID: 42237
		internal abstract string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData basicRequestData);

		// Token: 0x0600A4FE RID: 42238
		internal abstract string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData);

		// Token: 0x0600A4FF RID: 42239
		internal abstract PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb);

		// Token: 0x0600A500 RID: 42240
		internal abstract string GetFileCacheKey(HttpContext context, SPRequestModuleData basicRequestData);

		// Token: 0x0600A501 RID: 42241
		internal abstract string GetFileHash(HttpContext context, SPRequestModuleData basicRequestData);

		// Token: 0x0600A502 RID: 42242
		internal abstract ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData basicRequestData);

		// Token: 0x0600A503 RID: 42243
		internal abstract ICollection GetChildDependencies(HttpContext context, SPRequestModuleData basicRequestData);

		// Token: 0x0600A504 RID: 42244
		internal abstract void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData);

		// Token: 0x1700321D RID: 12829
		// (get) Token: 0x0600A505 RID: 42245
		internal abstract bool IsLocalFile { get; }

		// Token: 0x1700321E RID: 12830
		// (get) Token: 0x0600A506 RID: 42246 RVA: 0x00432B06 File Offset: 0x00430D06
		internal string VirtualPathLookupKey
		{
			get
			{
				if (this._virtualPathLookupKey == null)
				{
					this._virtualPathLookupKey = base.VirtualPath.ToUpperInvariant();
				}
				return this._virtualPathLookupKey;
			}
		}

		// Token: 0x0600A507 RID: 42247 RVA: 0x00432B28 File Offset: 0x00430D28
		protected void CalculateFileDependencies(HttpContext context, SPRequestModuleData basicRequestData, out ICollection directDependencies, out ICollection childDependencies)
		{
			SortedList sortedList;
			SortedList sortedList2;
			SortedList sortedList3;
			if (this.IsLocalFile)
			{
				sortedList = new SortedList(Comparer.DefaultInvariant, 10);
				sortedList2 = new SortedList(1);
				sortedList3 = sortedList;
			}
			else
			{
				sortedList = new SortedList(Comparer.DefaultInvariant, 5);
				sortedList2 = new SortedList(Comparer.DefaultInvariant, 10);
				sortedList3 = sortedList2;
			}
			if (this.CalculatingDependencies)
			{
				this.CalculatingDependencies = false;
				throw new WebPartPageUserException(SPResource.GetString("CircularFileDependencyExceptionMessage", new object[0]));
			}
			try
			{
				this.CalculatingDependencies = true;
				if (this.IsLocalFile)
				{
					sortedList[this.VirtualPathLookupKey] = base.VirtualPath;
				}
				ICollection collection = null;
				try
				{
					collection = BuildManager.GetVirtualPathDependencies(base.VirtualPath);
				}
				catch (Exception ex)
				{
					if (ex is UnauthorizedAccessException || ex is IOException)
					{
						ULS.SendTraceTag(1714777459U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "An Exception occured getting build dependencies for {0}. Exception: {1}", new object[]
						{
							base.VirtualPath,
							ex.ToString()
						});
						string @string = SPResource.GetString("FileNotFound", new object[0]);
						throw new FileNotFoundException(@string);
					}
					throw;
				}
				if (collection != null)
				{
					string[] array = new string[collection.Count];
					collection.CopyTo(array, 0);
					foreach (string text in array)
					{
						SPVirtualFile webPartPageData = basicRequestData.GetWebPartPageData(context, text, true);
						sortedList[webPartPageData.VirtualPathLookupKey] = text;
						ICollection collection2 = webPartPageData.GetDirectDependencies(context, basicRequestData);
						foreach (object obj in collection2)
						{
							string text2 = (string)obj;
							SPVirtualFile webPartPageData2 = basicRequestData.GetWebPartPageData(context, text2, true);
							sortedList3[webPartPageData2.VirtualPathLookupKey] = text2;
						}
						collection2 = webPartPageData.GetChildDependencies(context, basicRequestData);
						foreach (object obj2 in collection2)
						{
							string text3 = (string)obj2;
							SPVirtualFile webPartPageData3 = basicRequestData.GetWebPartPageData(context, text3, true);
							sortedList3[webPartPageData3.VirtualPathLookupKey] = text3;
						}
					}
				}
			}
			finally
			{
				this.CalculatingDependencies = false;
			}
			foreach (object obj3 in sortedList.Keys)
			{
				string text4 = (string)obj3;
				if (sortedList2.Contains(text4))
				{
					sortedList2.Remove(text4);
				}
			}
			directDependencies = sortedList.Values;
			childDependencies = sortedList2.Values;
		}

		// Token: 0x1700321F RID: 12831
		// (get) Token: 0x0600A508 RID: 42248 RVA: 0x00432E2C File Offset: 0x0043102C
		// (set) Token: 0x0600A509 RID: 42249 RVA: 0x00432E34 File Offset: 0x00431034
		private bool CalculatingDependencies
		{
			get
			{
				return this._calculatingDependencies;
			}
			set
			{
				this._calculatingDependencies = value;
			}
		}

		// Token: 0x04005F33 RID: 24371
		private bool _calculatingDependencies;

		// Token: 0x04005F34 RID: 24372
		private string _virtualPathLookupKey;
	}
}
