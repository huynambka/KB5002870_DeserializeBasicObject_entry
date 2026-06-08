using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000646 RID: 1606
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteCollectionPropertyCache
	{
		// Token: 0x06003FB6 RID: 16310 RVA: 0x0020166D File Offset: 0x001FF86D
		internal SPSiteCollectionPropertyCache()
		{
		}

		// Token: 0x170011AE RID: 4526
		public object this[object key]
		{
			get
			{
				return this.m_Cache[key];
			}
			set
			{
				ULS.SendTraceTag(1701474614U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Storing a(n) {0} object in the site property cache.  Value: {1}", new object[]
				{
					value.GetType().FullName,
					value.ToString()
				});
				this.m_Cache[key] = value;
			}
		}

		// Token: 0x04002799 RID: 10137
		internal const string CompatibilityLevelKey = "compatibilityLevel";

		// Token: 0x0400279A RID: 10138
		private SPVolatileCache<object, object> m_Cache = new SPVolatileCache<object, object>();
	}
}
