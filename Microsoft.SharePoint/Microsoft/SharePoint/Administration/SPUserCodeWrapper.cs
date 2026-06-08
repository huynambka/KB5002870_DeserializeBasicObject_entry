using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F59 RID: 8025
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPUserCodeWrapper : MarshalByRefObject
	{
		// Token: 0x17005FBF RID: 24511
		// (get) Token: 0x06013D9A RID: 81306 RVA: 0x007B0FA1 File Offset: 0x007AF1A1
		// (set) Token: 0x06013D9B RID: 81307 RVA: 0x007B0FAC File Offset: 0x007AF1AC
		public SPUserCodeCachedAssemblyGroup UserCodeAssemblyGroup
		{
			get
			{
				return this.userCodeAssemblyGroup;
			}
			set
			{
				if (value == null)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717908602U, ULSCat.msoulscat_WSS_UserCode, new ArgumentNullException("value"), null, new object[0]);
				}
				if (this.userCodeAssemblyGroup != null)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717908784U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("PropertyCanBeSetOnlyOnceException", new object[] { "UserCodeAssemblyGroup" })), null, new object[0]);
				}
				this.userCodeAssemblyGroup = value;
			}
		}

		// Token: 0x06013D9C RID: 81308
		public abstract object Execute(SPUserCodeExecutionContext executionContext);

		// Token: 0x0400CFAA RID: 53162
		private SPUserCodeCachedAssemblyGroup userCodeAssemblyGroup;
	}
}
