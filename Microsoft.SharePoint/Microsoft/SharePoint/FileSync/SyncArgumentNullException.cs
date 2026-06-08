using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B5 RID: 13237
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncArgumentNullException : SyncException
	{
		// Token: 0x17009FF4 RID: 40948
		// (get) Token: 0x0601EFC7 RID: 126919 RVA: 0x00AACC27 File Offset: 0x00AAAE27
		// (set) Token: 0x0601EFC8 RID: 126920 RVA: 0x00AACC2F File Offset: 0x00AAAE2F
		internal string ParamName { get; private set; }

		// Token: 0x0601EFC9 RID: 126921 RVA: 0x00AACC38 File Offset: 0x00AAAE38
		protected SyncArgumentNullException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFCA RID: 126922 RVA: 0x00AACC42 File Offset: 0x00AAAE42
		public SyncArgumentNullException(string message, Exception innerException)
			: base(3001, message, innerException)
		{
		}

		// Token: 0x0601EFCB RID: 126923 RVA: 0x00AACC51 File Offset: 0x00AAAE51
		internal SyncArgumentNullException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFCC RID: 126924 RVA: 0x00AACC5C File Offset: 0x00AAAE5C
		public SyncArgumentNullException()
			: base(3001)
		{
		}

		// Token: 0x0601EFCD RID: 126925 RVA: 0x00AACC69 File Offset: 0x00AAAE69
		public SyncArgumentNullException(string paramName)
			: base(3001)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFCE RID: 126926 RVA: 0x00AACC7D File Offset: 0x00AAAE7D
		internal SyncArgumentNullException(int errorCode, string paramName)
			: base(errorCode)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFCF RID: 126927 RVA: 0x00AACC8D File Offset: 0x00AAAE8D
		public SyncArgumentNullException(string paramName, string message)
			: base(3001, message)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFD0 RID: 126928 RVA: 0x00AACCA2 File Offset: 0x00AAAEA2
		internal SyncArgumentNullException(int errorCode, string paramName, string message)
			: base(errorCode, message)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFD1 RID: 126929 RVA: 0x00AACCB3 File Offset: 0x00AAAEB3
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.ParamName))
			{
				return "Parameter \"" + this.ParamName + "\" is null. " + base.ToString();
			}
			return base.ToString();
		}
	}
}
