using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C6 RID: 8390
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHttpFileExtensionThrottleClassifier : SPRequestThrottleClassifier
	{
		// Token: 0x17006294 RID: 25236
		// (get) Token: 0x0601497C RID: 84348 RVA: 0x007F6D05 File Offset: 0x007F4F05
		public override SPRequestThrottleLevel ThrottleLevel
		{
			get
			{
				return this.m_Level;
			}
		}

		// Token: 0x0601497D RID: 84349 RVA: 0x007F6D0D File Offset: 0x007F4F0D
		public override bool Match(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.Match(new SPHttpRequest(request));
		}

		// Token: 0x0601497E RID: 84350 RVA: 0x007F6D2C File Offset: 0x007F4F2C
		internal bool Match(ISPHttpRequest request)
		{
			bool flag = false;
			if (request.FilePath != null)
			{
				flag = request.FilePath.EndsWith(this.m_Extension, StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}

		// Token: 0x17006295 RID: 25237
		// (get) Token: 0x0601497F RID: 84351 RVA: 0x007F6D57 File Offset: 0x007F4F57
		public string Extension
		{
			get
			{
				return this.m_Extension;
			}
		}

		// Token: 0x06014980 RID: 84352 RVA: 0x007F6D5F File Offset: 0x007F4F5F
		public SPHttpFileExtensionThrottleClassifier()
		{
		}

		// Token: 0x06014981 RID: 84353 RVA: 0x007F6D7C File Offset: 0x007F4F7C
		public SPHttpFileExtensionThrottleClassifier(string extension, SPRequestThrottleLevel level)
		{
			if (extension == null || !extension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("SPFileExtensionThrottleClassifierConstructErrorMessage", new object[0]));
			}
			this.m_Extension = extension;
			this.m_Level = level;
		}

		// Token: 0x06014982 RID: 84354 RVA: 0x007F6DD8 File Offset: 0x007F4FD8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			SPHttpFileExtensionThrottleClassifier sphttpFileExtensionThrottleClassifier = obj as SPHttpFileExtensionThrottleClassifier;
			return sphttpFileExtensionThrottleClassifier != null && this.Extension == sphttpFileExtensionThrottleClassifier.Extension && this.ThrottleLevel == sphttpFileExtensionThrottleClassifier.ThrottleLevel;
		}

		// Token: 0x06014983 RID: 84355 RVA: 0x007F6E14 File Offset: 0x007F5014
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x06014984 RID: 84356 RVA: 0x007F6E24 File Offset: 0x007F5024
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SPHttpFileExtensionThrottleClassifier\t");
			stringBuilder.Append("File Extension:");
			stringBuilder.Append(this.Extension);
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0400D706 RID: 55046
		[Persisted]
		private string m_Extension = string.Empty;

		// Token: 0x0400D707 RID: 55047
		[Persisted]
		private SPRequestThrottleLevel m_Level = SPRequestThrottleLevel.FirstStage;
	}
}
