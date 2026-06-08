using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FED RID: 4077
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SharePointHandler : IHttpHandler
	{
		// Token: 0x0600A5A8 RID: 42408 RVA: 0x004360AC File Offset: 0x004342AC
		[Obsolete("This method has been deprecated.")]
		internal SharePointHandler(IHttpHandler pageHandler)
		{
			this._pageHandler = pageHandler;
		}

		// Token: 0x0600A5A9 RID: 42409 RVA: 0x004360BB File Offset: 0x004342BB
		[Obsolete("This method has been deprecated.")]
		public SharePointHandler()
		{
		}

		// Token: 0x0600A5AA RID: 42410 RVA: 0x004360C4 File Offset: 0x004342C4
		[Obsolete("This method has been deprecated.")]
		private IHttpHandler GetPageHandler(HttpContext context)
		{
			if (this._pageHandler == null && context != null && context.Request != null)
			{
				PageHandlerFactoryWrapper pageHandlerFactoryWrapper = new PageHandlerFactoryWrapper();
				HttpRequest request = context.Request;
				string path = request.Path;
				string httpMethod = request.HttpMethod;
				string physicalPath = request.PhysicalPath;
				this._pageHandler = pageHandlerFactoryWrapper.GetHandler(context, httpMethod, path, physicalPath);
			}
			return this._pageHandler;
		}

		// Token: 0x0600A5AB RID: 42411 RVA: 0x0043611E File Offset: 0x0043431E
		[Obsolete("This method has been deprecated.")]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void ProcessRequest(HttpContext context)
		{
			this.SPProcessRequest(context);
		}

		// Token: 0x0600A5AC RID: 42412 RVA: 0x00436128 File Offset: 0x00434328
		[Obsolete("This method has been deprecated.")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public void SPProcessRequest(HttpContext context)
		{
			IHttpHandler pageHandler = this.GetPageHandler(context);
			if (pageHandler != null)
			{
				pageHandler.ProcessRequest(context);
			}
		}

		// Token: 0x1700325A RID: 12890
		// (get) Token: 0x0600A5AD RID: 42413 RVA: 0x00436147 File Offset: 0x00434347
		[Obsolete("This method has been deprecated.")]
		public bool IsReusable
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x0600A5AE RID: 42414 RVA: 0x0043614C File Offset: 0x0043434C
		public static IEnumerable GetSafeControls(SPWeb spWeb)
		{
			IEnumerable enumerable = null;
			if (spWeb.SafeControls.GuidToSafeControlTable != null)
			{
				List<Type> list = new List<Type>();
				foreach (GuidMapToTypeEntry guidMapToTypeEntry in spWeb.SafeControls.GuidToSafeControlTable.Values)
				{
					list.Add(guidMapToTypeEntry.Type);
				}
				enumerable = list;
			}
			return enumerable;
		}

		// Token: 0x0600A5AF RID: 42415 RVA: 0x004361C8 File Offset: 0x004343C8
		public static bool IsSafeControl(string assemblyName, string typeName, SPWeb spWeb)
		{
			Assembly assembly;
			if (Utility.IsLayoutsRequest())
			{
				assembly = SPAssemblyLoader.LoadForObjectModel(spWeb.Site, assemblyName);
			}
			else
			{
				assembly = SPAssemblyLoader.Load(assemblyName);
			}
			Type type = assembly.GetType(typeName);
			string text;
			return spWeb.SafeControls.IsSafeControl(spWeb.IsAppWeb, type, out text);
		}

		// Token: 0x0600A5B0 RID: 42416 RVA: 0x0043620E File Offset: 0x0043440E
		[Obsolete("This method has been deprecated.")]
		public static void DisposeResources(HttpContext context)
		{
		}

		// Token: 0x04005F9A RID: 24474
		private IHttpHandler _pageHandler;
	}
}
