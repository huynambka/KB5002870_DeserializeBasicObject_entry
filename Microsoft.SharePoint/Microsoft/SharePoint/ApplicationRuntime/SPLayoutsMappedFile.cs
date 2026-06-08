using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web.Caching;
using System.Web.Hosting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FEB RID: 4075
	internal class SPLayoutsMappedFile : VirtualFile
	{
		// Token: 0x0600A594 RID: 42388 RVA: 0x0043586C File Offset: 0x00433A6C
		internal SPLayoutsMappedFile(string virtualPath, VirtualFile mappedVirtualFile)
			: base(virtualPath)
		{
			this.m_mappedVirtualFile = mappedVirtualFile;
		}

		// Token: 0x0600A595 RID: 42389 RVA: 0x0043587C File Offset: 0x00433A7C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override Stream Open()
		{
			return this.m_mappedVirtualFile.Open();
		}

		// Token: 0x0600A596 RID: 42390 RVA: 0x0043588C File Offset: 0x00433A8C
		internal static SPLayoutsMappedFile GetFile(string virtualPath, VirtualPathProvider prevProvider)
		{
			SPLayoutsMappedFile splayoutsMappedFile = null;
			string text = SPLayoutsMappedFile.MapLayoutsVirtualPath(virtualPath);
			if (!string.IsNullOrEmpty(text))
			{
				VirtualFile file = prevProvider.GetFile(text);
				splayoutsMappedFile = new SPLayoutsMappedFile(virtualPath, file);
			}
			return splayoutsMappedFile;
		}

		// Token: 0x0600A597 RID: 42391 RVA: 0x004358BC File Offset: 0x00433ABC
		internal static bool FileExists(string virtualPath, VirtualPathProvider prevProvider)
		{
			string text = SPLayoutsMappedFile.MapLayoutsVirtualPath(virtualPath);
			bool flag;
			if (!string.IsNullOrEmpty(text))
			{
				flag = prevProvider.FileExists(text);
				if (!flag)
				{
					string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { text });
					throw new FileNotFoundException(@string);
				}
			}
			else
			{
				flag = prevProvider.FileExists(virtualPath);
			}
			return flag;
		}

		// Token: 0x0600A598 RID: 42392 RVA: 0x0043590C File Offset: 0x00433B0C
		internal static string GetLayoutsMappedFileCacheKey(string virtualPath)
		{
			string text = null;
			string text2 = SPLayoutsMappedFile.MapLayoutsVirtualPath(virtualPath);
			string.IsNullOrEmpty(text2);
			return text;
		}

		// Token: 0x0600A599 RID: 42393 RVA: 0x0043592C File Offset: 0x00433B2C
		private static List<string> GetMappedDependencies(string mappedVirtualPath, string virtualPath, VirtualPathProvider prevProvider, IEnumerable pathDependencies)
		{
			List<string> list = new List<string>();
			bool flag = true;
			foreach (object obj in pathDependencies)
			{
				string text = (string)obj;
				if (string.Compare(text, virtualPath, StringComparison.OrdinalIgnoreCase) != 0)
				{
					list.Add(text);
					if (string.Compare(text, mappedVirtualPath, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				list.Add(mappedVirtualPath);
			}
			return list;
		}

		// Token: 0x0600A59A RID: 42394 RVA: 0x004359AC File Offset: 0x00433BAC
		internal static string GetLayoutsMappedFileHash(string virtualPath, VirtualPathProvider prevProvider, IEnumerable pathDependencies)
		{
			string text = null;
			string text2 = SPLayoutsMappedFile.MapLayoutsVirtualPath(virtualPath);
			if (!string.IsNullOrEmpty(text2))
			{
				List<string> mappedDependencies = SPLayoutsMappedFile.GetMappedDependencies(text2, virtualPath, prevProvider, pathDependencies);
				text = prevProvider.GetFileHash(text2, mappedDependencies);
			}
			return text;
		}

		// Token: 0x0600A59B RID: 42395 RVA: 0x004359E0 File Offset: 0x00433BE0
		internal static CacheDependency GetCacheDependency(VirtualPathProvider prevProvider, string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			CacheDependency cacheDependency = null;
			string text = SPLayoutsMappedFile.MapLayoutsVirtualPath(virtualPath);
			if (!string.IsNullOrEmpty(text))
			{
				List<string> mappedDependencies = SPLayoutsMappedFile.GetMappedDependencies(text, virtualPath, prevProvider, virtualPathDependencies);
				cacheDependency = prevProvider.GetCacheDependency(text, mappedDependencies, utcStart);
			}
			return cacheDependency;
		}

		// Token: 0x0600A59C RID: 42396 RVA: 0x00435A14 File Offset: 0x00433C14
		private static string MapLayoutsVirtualPath(string virtualPath)
		{
			string text = null;
			if (virtualPath != null)
			{
				SPWebApplication context = SPWebApplication.Context;
				if (context == null)
				{
					return null;
				}
				text = context.GetMappedPage(virtualPath);
			}
			return text;
		}

		// Token: 0x04005F93 RID: 24467
		private VirtualFile m_mappedVirtualFile;
	}
}
