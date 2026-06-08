using System;
using System.Runtime.Remoting.Messaging;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F4B RID: 8011
	[Serializable]
	internal class SPUserCodeCultureContext : ILogicalThreadAffinative
	{
		// Token: 0x17005F97 RID: 24471
		// (get) Token: 0x06013D15 RID: 81173 RVA: 0x007AEFF8 File Offset: 0x007AD1F8
		// (set) Token: 0x06013D16 RID: 81174 RVA: 0x007AF000 File Offset: 0x007AD200
		internal string CurrentCulture { get; set; }

		// Token: 0x17005F98 RID: 24472
		// (get) Token: 0x06013D17 RID: 81175 RVA: 0x007AF009 File Offset: 0x007AD209
		// (set) Token: 0x06013D18 RID: 81176 RVA: 0x007AF011 File Offset: 0x007AD211
		internal string CurrentUICulture { get; set; }

		// Token: 0x06013D19 RID: 81177 RVA: 0x007AF01A File Offset: 0x007AD21A
		internal SPUserCodeCultureContext(string currentCulture, string currentUICulture)
		{
			this.CurrentCulture = currentCulture;
			this.CurrentUICulture = currentUICulture;
		}

		// Token: 0x0400CF6C RID: 53100
		internal const string UserCodeCultureContextKey = "SP_USERCODE_CULTURE_CONTEXT_ID";
	}
}
