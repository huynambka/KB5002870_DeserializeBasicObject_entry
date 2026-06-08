using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Hosting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FE1 RID: 4065
	internal class SPVirtualDirectory : VirtualDirectory
	{
		// Token: 0x0600A52D RID: 42285 RVA: 0x00433538 File Offset: 0x00431738
		public SPVirtualDirectory(string virtualPath)
			: base(virtualPath)
		{
			this._virtualPath = SPResourcePath.FromDecodedUrl(virtualPath);
		}

		// Token: 0x0600A52E RID: 42286 RVA: 0x00433550 File Offset: 0x00431750
		internal static bool DirectoryExists(string virtualPath)
		{
			bool flag = false;
			HttpContext httpContext = HttpContext.Current;
			SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(httpContext, true);
			if (requestData != null)
			{
				flag = requestData.DirectoryExists(httpContext, virtualPath);
			}
			return flag;
		}

		// Token: 0x0600A52F RID: 42287 RVA: 0x0043357C File Offset: 0x0043177C
		internal static SPVirtualDirectory GetDirectory(string virtualPath)
		{
			HttpContext httpContext = HttpContext.Current;
			SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(httpContext, true);
			if (requestData == null)
			{
				string @string = SPResource.GetString("DirectoryNotFoundExceptionMessage", new object[] { virtualPath });
				throw new DirectoryNotFoundException(@string);
			}
			return requestData.GetDirectory(httpContext, virtualPath);
		}

		// Token: 0x1700322C RID: 12844
		// (get) Token: 0x0600A530 RID: 42288 RVA: 0x004335C0 File Offset: 0x004317C0
		public override IEnumerable Directories
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				object[] array = null;
				this.EnsureSPFolder(true);
				VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
				if (virtualPathProvider != null)
				{
					array = new object[this._folder.SubFolders.Count];
					int num = 0;
					using (IEnumerator enumerator = this._folder.SubFolders.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPFolder spfolder = (SPFolder)obj;
							array[num] = virtualPathProvider.GetDirectory(spfolder.ServerRelativeUrl);
							num++;
						}
						return array;
					}
				}
				array = new object[0];
				return array;
			}
		}

		// Token: 0x1700322D RID: 12845
		// (get) Token: 0x0600A531 RID: 42289 RVA: 0x00433664 File Offset: 0x00431864
		public override IEnumerable Files
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				object[] array = null;
				this.EnsureSPFolder(true);
				VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
				if (virtualPathProvider != null)
				{
					array = new object[this._folder.Files.Count];
					int num = 0;
					using (IEnumerator enumerator = this._folder.Files.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPFile spfile = (SPFile)obj;
							array[num] = virtualPathProvider.GetFile(spfile.ServerRelativeUrl);
							num++;
						}
						return array;
					}
				}
				array = new object[0];
				return array;
			}
		}

		// Token: 0x1700322E RID: 12846
		// (get) Token: 0x0600A532 RID: 42290 RVA: 0x00433708 File Offset: 0x00431908
		public override IEnumerable Children
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				object[] array = null;
				this.EnsureSPFolder(true);
				VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
				if (virtualPathProvider != null)
				{
					array = new object[this._folder.SubFolders.Count + this._folder.Files.Count];
					int num = 0;
					foreach (object obj in this._folder.SubFolders)
					{
						SPFolder spfolder = (SPFolder)obj;
						array[num] = virtualPathProvider.GetDirectory(spfolder.ServerRelativeUrl);
						num++;
					}
					using (IEnumerator enumerator2 = this._folder.Files.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							SPFile spfile = (SPFile)obj2;
							array[num] = virtualPathProvider.GetFile(spfile.ServerRelativeUrl);
							num++;
						}
						return array;
					}
				}
				array = new object[0];
				return array;
			}
		}

		// Token: 0x0600A533 RID: 42291 RVA: 0x00433824 File Offset: 0x00431A24
		internal void EnsureSPFolder(bool throwIfDontExist)
		{
			if (!this._initialized)
			{
				this._initialized = true;
				this._exists = false;
				if (!this._virtualPath.DecodedUrl.EndsWith("/app_localresources", StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						SecurityContext securityContext = null;
						HttpContext httpContext = HttpContext.Current;
						SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(httpContext, true);
						if (requestData == null)
						{
							string @string = SPResource.GetString("DirectoryNotFoundExceptionMessage", new object[] { this._virtualPath });
							throw new DirectoryNotFoundException(@string);
						}
						try
						{
							securityContext = SecurityContext.Impersonate(requestData.UserToken);
							SPWeb spweb = new SPWeb(requestData.GetSiteForRequestFile(), this._virtualPath, false);
							this._folder = spweb.GetFolder(this._virtualPath);
							if (this._folder != null)
							{
								this._exists = this._folder.Exists;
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
				}
			}
			if (!this._exists && throwIfDontExist)
			{
				string string2 = SPResource.GetString("DirectoryNotFoundExceptionMessage", new object[] { this._virtualPath });
				throw new DirectoryNotFoundException(string2);
			}
		}

		// Token: 0x1700322F RID: 12847
		// (get) Token: 0x0600A534 RID: 42292 RVA: 0x0043394C File Offset: 0x00431B4C
		internal bool Exists
		{
			get
			{
				this.EnsureSPFolder(false);
				return this._exists;
			}
		}

		// Token: 0x04005F43 RID: 24387
		private SPFolder _folder;

		// Token: 0x04005F44 RID: 24388
		private SPResourcePath _virtualPath;

		// Token: 0x04005F45 RID: 24389
		private bool _exists;

		// Token: 0x04005F46 RID: 24390
		private bool _initialized;
	}
}
