using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B6 RID: 13238
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncArgumentOutOfRangeException : SyncException
	{
		// Token: 0x17009FF5 RID: 40949
		// (get) Token: 0x0601EFD2 RID: 126930 RVA: 0x00AACCE4 File Offset: 0x00AAAEE4
		// (set) Token: 0x0601EFD3 RID: 126931 RVA: 0x00AACCEC File Offset: 0x00AAAEEC
		internal string ParamName { get; private set; }

		// Token: 0x0601EFD4 RID: 126932 RVA: 0x00AACCF5 File Offset: 0x00AAAEF5
		protected SyncArgumentOutOfRangeException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFD5 RID: 126933 RVA: 0x00AACCFF File Offset: 0x00AAAEFF
		public SyncArgumentOutOfRangeException(string message, Exception innerException)
			: base(3002, message, innerException)
		{
		}

		// Token: 0x0601EFD6 RID: 126934 RVA: 0x00AACD0E File Offset: 0x00AAAF0E
		internal SyncArgumentOutOfRangeException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFD7 RID: 126935 RVA: 0x00AACD19 File Offset: 0x00AAAF19
		public SyncArgumentOutOfRangeException()
			: base(3002)
		{
		}

		// Token: 0x0601EFD8 RID: 126936 RVA: 0x00AACD26 File Offset: 0x00AAAF26
		public SyncArgumentOutOfRangeException(string paramName)
			: base(3002)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFD9 RID: 126937 RVA: 0x00AACD3A File Offset: 0x00AAAF3A
		internal SyncArgumentOutOfRangeException(int errorCode, string paramName)
			: base(errorCode)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFDA RID: 126938 RVA: 0x00AACD4A File Offset: 0x00AAAF4A
		public SyncArgumentOutOfRangeException(string paramName, string message)
			: base(3002, message)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFDB RID: 126939 RVA: 0x00AACD5F File Offset: 0x00AAAF5F
		internal SyncArgumentOutOfRangeException(int errorCode, string paramName, string message)
			: base(errorCode, message)
		{
			this.ParamName = paramName;
		}

		// Token: 0x0601EFDC RID: 126940 RVA: 0x00AACD70 File Offset: 0x00AAAF70
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.ParamName))
			{
				return "Parameter \"" + this.ParamName + "\" is out of Range. " + base.ToString();
			}
			return base.ToString();
		}
	}
}
