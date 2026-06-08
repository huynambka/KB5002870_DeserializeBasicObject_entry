using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.DatabaseProvider
{
	// Token: 0x02001D67 RID: 7527
	[Serializable]
	public class DatabaseProviderException : Exception
	{
		// Token: 0x060129C2 RID: 76226 RVA: 0x00722F4A File Offset: 0x0072114A
		public DatabaseProviderException(DatabaseProviderError error)
		{
			this.Error = error;
		}

		// Token: 0x060129C3 RID: 76227 RVA: 0x00722F59 File Offset: 0x00721159
		public DatabaseProviderException()
		{
		}

		// Token: 0x060129C4 RID: 76228 RVA: 0x00722F61 File Offset: 0x00721161
		public DatabaseProviderException(string message, DatabaseProviderError error, string originalStackTrace)
			: base(message)
		{
			this.Error = error;
			this.OriginalStackTrace = originalStackTrace;
		}

		// Token: 0x060129C5 RID: 76229 RVA: 0x00722F78 File Offset: 0x00721178
		public DatabaseProviderException(string message)
			: base(message)
		{
		}

		// Token: 0x060129C6 RID: 76230 RVA: 0x00722F81 File Offset: 0x00721181
		public DatabaseProviderException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060129C7 RID: 76231 RVA: 0x00722F8C File Offset: 0x0072118C
		protected DatabaseProviderException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info != null)
			{
				this.Error = (DatabaseProviderError)info.GetValue("Error", typeof(DatabaseProviderError));
				this.OriginalStackTrace = (string)info.GetValue("OriginalStackTrace", typeof(string));
			}
		}

		// Token: 0x17005A43 RID: 23107
		// (get) Token: 0x060129C8 RID: 76232 RVA: 0x00722FE4 File Offset: 0x007211E4
		// (set) Token: 0x060129C9 RID: 76233 RVA: 0x00722FEC File Offset: 0x007211EC
		public DatabaseProviderError Error { get; set; }

		// Token: 0x17005A44 RID: 23108
		// (get) Token: 0x060129CA RID: 76234 RVA: 0x00722FF5 File Offset: 0x007211F5
		// (set) Token: 0x060129CB RID: 76235 RVA: 0x00722FFD File Offset: 0x007211FD
		public string OriginalStackTrace { get; set; }

		// Token: 0x060129CC RID: 76236 RVA: 0x00723006 File Offset: 0x00721206
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			if (info != null)
			{
				info.AddValue("Error", this.Error);
				info.AddValue("OriginalStackTrace", this.OriginalStackTrace);
			}
		}
	}
}
