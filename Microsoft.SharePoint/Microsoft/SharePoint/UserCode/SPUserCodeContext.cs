using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F49 RID: 8009
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPUserCodeContext
	{
		// Token: 0x17005F91 RID: 24465
		// (get) Token: 0x06013D06 RID: 81158 RVA: 0x007AEEAE File Offset: 0x007AD0AE
		public static SPUserCodeContext Current
		{
			get
			{
				return SPUserCodeContext.Context;
			}
		}

		// Token: 0x06013D07 RID: 81159 RVA: 0x007AEEB5 File Offset: 0x007AD0B5
		internal static void ResetSingleton()
		{
			SPUserCodeContext.Context = new SPUserCodeContext();
		}

		// Token: 0x17005F92 RID: 24466
		// (get) Token: 0x06013D08 RID: 81160 RVA: 0x007AEEC1 File Offset: 0x007AD0C1
		// (set) Token: 0x06013D09 RID: 81161 RVA: 0x007AEECC File Offset: 0x007AD0CC
		public SPUserCodeContextRole Role
		{
			get
			{
				return this.role;
			}
			set
			{
				if (value == SPUserCodeContextRole.Client)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717908593U, ULSCat.msoulscat_WSS_UserCode, new ArgumentException(SPResource.GetString("WrongValue", new object[] { "Role", "SPUserCodeContextRole.Client" })), null, new object[0]);
				}
				if (this.role != SPUserCodeContextRole.Client)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717908594U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("PropertyCanBeSetOnlyOnceException", new object[] { "Role" })), null, new object[0]);
				}
				SPUserCodeTracing.SendTraceTag(1680896625U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "The SPUserCodeContext.Role property was set to the following value: {0}", new object[] { value });
				this.role = value;
			}
		}

		// Token: 0x17005F93 RID: 24467
		// (get) Token: 0x06013D0A RID: 81162 RVA: 0x007AEF86 File Offset: 0x007AD186
		// (set) Token: 0x06013D0B RID: 81163 RVA: 0x007AEF8E File Offset: 0x007AD18E
		internal byte[] ProxyOperationToken
		{
			get
			{
				return this.proxyOperationToken;
			}
			set
			{
				this.proxyOperationToken = value;
			}
		}

		// Token: 0x17005F94 RID: 24468
		// (get) Token: 0x06013D0C RID: 81164 RVA: 0x007AEF97 File Offset: 0x007AD197
		// (set) Token: 0x06013D0D RID: 81165 RVA: 0x007AEF9F File Offset: 0x007AD19F
		internal byte[] Salt
		{
			get
			{
				return this.salt;
			}
			set
			{
				this.salt = value;
			}
		}

		// Token: 0x17005F95 RID: 24469
		// (get) Token: 0x06013D0E RID: 81166 RVA: 0x007AEFA8 File Offset: 0x007AD1A8
		// (set) Token: 0x06013D0F RID: 81167 RVA: 0x007AEFB0 File Offset: 0x007AD1B0
		internal bool AlwaysRecycleAppDomains
		{
			get
			{
				return this.alwaysRecycleAppDomains;
			}
			set
			{
				this.alwaysRecycleAppDomains = value;
			}
		}

		// Token: 0x06013D10 RID: 81168 RVA: 0x007AEFB9 File Offset: 0x007AD1B9
		private SPUserCodeContext()
		{
		}

		// Token: 0x0400CF60 RID: 53088
		internal const string CALL_CONTEXT_USERCODETOKEN_KEY = "SPUSERCODETOKEN_KEY";

		// Token: 0x0400CF61 RID: 53089
		internal const string CALL_CONTEXT_REQUESTMETHOD_KEY = "REQUESTMETHOD_KEY";

		// Token: 0x0400CF62 RID: 53090
		internal const string CALL_CONTEXT_FORMDIGEST_KEY = "FORMDIGEST_KEY";

		// Token: 0x0400CF63 RID: 53091
		internal const string CALL_CONTEXT_REQUESTFLAGS_KEY = "REQUESTFLAGS_KEY";

		// Token: 0x0400CF64 RID: 53092
		internal const string CALL_CONTEXT_ID_KEY = "USERCODE_CALL_CONTEXT_ID_KEY";

		// Token: 0x0400CF65 RID: 53093
		private static SPUserCodeContext Context = new SPUserCodeContext();

		// Token: 0x0400CF66 RID: 53094
		private SPUserCodeContextRole role;

		// Token: 0x0400CF67 RID: 53095
		private byte[] proxyOperationToken;

		// Token: 0x0400CF68 RID: 53096
		private byte[] salt;

		// Token: 0x0400CF69 RID: 53097
		private bool alwaysRecycleAppDomains;
	}
}
