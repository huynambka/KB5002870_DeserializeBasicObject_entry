using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FF4 RID: 4084
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPHttpApplication : HttpApplication
	{
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x0600A5D3 RID: 42451 RVA: 0x004370D4 File Offset: 0x004352D4
		// (remove) Token: 0x0600A5D4 RID: 42452 RVA: 0x0043710C File Offset: 0x0043530C
		public event EventHandler SharePointEndRequest;

		// Token: 0x0600A5D5 RID: 42453 RVA: 0x00437144 File Offset: 0x00435344
		internal void FireEndEvents(object oSender, EventArgs ea)
		{
			try
			{
				if (this.SharePointEndRequest != null)
				{
					this.SharePointEndRequest(oSender, ea);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600A5D6 RID: 42454 RVA: 0x0043717C File Offset: 0x0043537C
		public void RegisterGetVaryByCustomStringHandler(IVaryByCustomHandler handler)
		{
			if (handler != null)
			{
				this.m_handlersLock.AcquireWriterLock(-1);
				try
				{
					this.m_lstVaryByCustomHandlers.Add(handler);
				}
				finally
				{
					this.m_handlersLock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x0600A5D7 RID: 42455 RVA: 0x004371C4 File Offset: 0x004353C4
		public void DeregisterGetVaryByCustomStringHandler(IVaryByCustomHandler handler)
		{
			if (handler != null)
			{
				this.m_handlersLock.AcquireWriterLock(-1);
				try
				{
					this.m_lstVaryByCustomHandlers.Remove(handler);
				}
				finally
				{
					this.m_handlersLock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x0600A5D8 RID: 42456 RVA: 0x0043720C File Offset: 0x0043540C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public sealed override string GetVaryByCustomString(HttpContext context, string custom)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.m_handlersLock.AcquireReaderLock(-1);
			try
			{
				foreach (IVaryByCustomHandler varyByCustomHandler in this.m_lstVaryByCustomHandlers)
				{
					stringBuilder.Append(varyByCustomHandler.GetVaryByCustomString(this, context, custom));
				}
			}
			finally
			{
				this.m_handlersLock.ReleaseReaderLock();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04005FB3 RID: 24499
		private List<IVaryByCustomHandler> m_lstVaryByCustomHandlers = new List<IVaryByCustomHandler>();

		// Token: 0x04005FB4 RID: 24500
		private ReaderWriterLock m_handlersLock = new ReaderWriterLock();
	}
}
