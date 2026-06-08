using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000AE RID: 174
	internal class CompressionInfoLog : SPSimpleUsageEvent
	{
		// Token: 0x0600051B RID: 1307 RVA: 0x00082743 File Offset: 0x00080943
		public CompressionInfoLog(string pServerName, string pDatabaseName, string pFileExtension, long pTotalUncompressedSize, long pTotalCompressedSize, string pCompressionType, int pCompressionLevel)
		{
			this.ServerName = pServerName;
			this.DatabaseName = pDatabaseName;
			this.FileExtension = pFileExtension;
			this.TotalUncompressedSize = pTotalUncompressedSize;
			this.TotalCompressedSize = pTotalCompressedSize;
			this.CompressionType = pCompressionType;
			this.CompressionLevel = pCompressionLevel;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00082780 File Offset: 0x00080980
		internal CompressionInfoLog()
		{
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00082788 File Offset: 0x00080988
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ServerName", this.ServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "FileExtension", this.FileExtension },
					{ "TotalUncompressedSize", this.TotalUncompressedSize },
					{ "TotalCompressedSize", this.TotalCompressedSize },
					{ "CompressionType", this.CompressionType },
					{ "CompressionLevel", this.CompressionLevel }
				};
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00082822 File Offset: 0x00080A22
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("CompressionInfoLog", this.PropertyDictionary);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00082834 File Offset: 0x00080A34
		public static void WriteLog(string pServerName, string pDatabaseName, string pFileExtension, long pTotalUncompressedSize, long pTotalCompressedSize, string pCompressionType, int pCompressionLevel)
		{
			SPSimpleUsageEventLog.WriteLog("CompressionInfoLog", new Dictionary<string, object>
			{
				{ "ServerName", pServerName },
				{ "DatabaseName", pDatabaseName },
				{ "FileExtension", pFileExtension },
				{ "TotalUncompressedSize", pTotalUncompressedSize },
				{ "TotalCompressedSize", pTotalCompressedSize },
				{ "CompressionType", pCompressionType },
				{ "CompressionLevel", pCompressionLevel }
			});
		}

		// Token: 0x040004F8 RID: 1272
		internal string ServerName;

		// Token: 0x040004F9 RID: 1273
		internal string DatabaseName;

		// Token: 0x040004FA RID: 1274
		internal string FileExtension;

		// Token: 0x040004FB RID: 1275
		internal long TotalUncompressedSize;

		// Token: 0x040004FC RID: 1276
		internal long TotalCompressedSize;

		// Token: 0x040004FD RID: 1277
		internal string CompressionType;

		// Token: 0x040004FE RID: 1278
		internal int CompressionLevel;
	}
}
