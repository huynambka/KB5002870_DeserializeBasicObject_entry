using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FE4 RID: 4068
	internal class SPLocalFile : SPVirtualFile
	{
		// Token: 0x0600A54C RID: 42316 RVA: 0x004341F8 File Offset: 0x004323F8
		internal SPLocalFile(string virtualPath, string physicalPath)
			: base(virtualPath)
		{
			this._spLocalFileInfo = SPLocalFileInfo.GetSPLocalFileInfo(physicalPath, false);
		}

		// Token: 0x1700323A RID: 12858
		// (get) Token: 0x0600A54D RID: 42317 RVA: 0x0043420E File Offset: 0x0043240E
		internal bool Exists
		{
			get
			{
				return this._spLocalFileInfo.Exists;
			}
		}

		// Token: 0x0600A54E RID: 42318 RVA: 0x0043421B File Offset: 0x0043241B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override Stream Open()
		{
			return this._spLocalFileInfo.OpenRead();
		}

		// Token: 0x0600A54F RID: 42319 RVA: 0x00434228 File Offset: 0x00432428
		internal override string GetVirtualPathProviderCacheKey(HttpContext context, SPRequestModuleData requestData)
		{
			string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
			throw new FileNotFoundException(@string);
		}

		// Token: 0x0600A550 RID: 42320 RVA: 0x00434258 File Offset: 0x00432458
		internal override string GetVirtualPathProviderFileHash(HttpContext context, SPRequestModuleData requestData)
		{
			string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
			throw new FileNotFoundException(@string);
		}

		// Token: 0x0600A551 RID: 42321 RVA: 0x00434288 File Offset: 0x00432488
		internal override PageParserSettings GetEffectivePageParserSettings(HttpContext context, SPRequestModuleData basicRequestData, out SafeControls safeControls, out string cacheKeyParam, out bool isAppWeb)
		{
			string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.VirtualPath });
			throw new FileNotFoundException(@string);
		}

		// Token: 0x0600A552 RID: 42322 RVA: 0x004342B7 File Offset: 0x004324B7
		internal override string GetFileCacheKey(HttpContext context, SPRequestModuleData requestData)
		{
			return this._spLocalFileInfo.CacheKey;
		}

		// Token: 0x0600A553 RID: 42323 RVA: 0x004342C4 File Offset: 0x004324C4
		internal override string GetFileHash(HttpContext context, SPRequestModuleData requestData)
		{
			return this._spLocalFileInfo.Hash;
		}

		// Token: 0x0600A554 RID: 42324 RVA: 0x004342D1 File Offset: 0x004324D1
		internal override ICollection GetChildDependencies(HttpContext context, SPRequestModuleData requestData)
		{
			this.EnsureDependencies(context, requestData);
			return this._childDependencies;
		}

		// Token: 0x0600A555 RID: 42325 RVA: 0x004342E1 File Offset: 0x004324E1
		internal override ICollection GetDirectDependencies(HttpContext context, SPRequestModuleData requestData)
		{
			this.EnsureDependencies(context, requestData);
			return this._directDependencies;
		}

		// Token: 0x0600A556 RID: 42326 RVA: 0x004342F1 File Offset: 0x004324F1
		internal override void EnsureContentFetched(HttpContext context, SPRequestModuleData requestData)
		{
		}

		// Token: 0x1700323B RID: 12859
		// (get) Token: 0x0600A557 RID: 42327 RVA: 0x004342F3 File Offset: 0x004324F3
		internal override bool IsLocalFile
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A558 RID: 42328 RVA: 0x004342F8 File Offset: 0x004324F8
		private void EnsureDependencies(HttpContext context, SPRequestModuleData requestData)
		{
			if (this._ensureDependenciesException != null)
			{
				throw this._ensureDependenciesException;
			}
			if (this._calculatedDependencies || this._inEnsureDependencies)
			{
				return;
			}
			try
			{
				BuildDependencySet buildDependencySet = null;
				ArrayList arrayList = new ArrayList(1);
				ArrayList arrayList2 = new ArrayList(5);
				try
				{
					this._inEnsureDependencies = true;
					this._childDependencies = arrayList;
					this._directDependencies = arrayList2;
					if (context != null)
					{
						buildDependencySet = BuildManager.GetCachedBuildDependencySet(context, base.VirtualPath);
					}
				}
				finally
				{
					this._inEnsureDependencies = false;
				}
				if (buildDependencySet != null)
				{
					IEnumerable virtualPaths = buildDependencySet.VirtualPaths;
					if (virtualPaths != null)
					{
						foreach (object obj in virtualPaths)
						{
							string text = obj as string;
							arrayList2.Add(text);
						}
					}
					this._childDependencies = arrayList;
					this._directDependencies = arrayList2;
				}
				else
				{
					base.CalculateFileDependencies(context, requestData, out this._directDependencies, out this._childDependencies);
				}
			}
			catch (Exception ex)
			{
				this._ensureDependenciesException = ex;
				throw;
			}
			finally
			{
				this._calculatedDependencies = true;
			}
		}

		// Token: 0x04005F56 RID: 24406
		private SPLocalFileInfo _spLocalFileInfo;

		// Token: 0x04005F57 RID: 24407
		private bool _calculatedDependencies;

		// Token: 0x04005F58 RID: 24408
		private bool _inEnsureDependencies;

		// Token: 0x04005F59 RID: 24409
		private Exception _ensureDependenciesException;

		// Token: 0x04005F5A RID: 24410
		private ICollection _directDependencies;

		// Token: 0x04005F5B RID: 24411
		private ICollection _childDependencies;
	}
}
