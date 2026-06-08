using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001992 RID: 6546
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPDiagnosticDataStore : SPAutoSerializingObject
	{
		// Token: 0x17005237 RID: 21047
		// (get) Token: 0x060108C0 RID: 67776
		public abstract bool IsReady { get; }

		// Token: 0x060108C1 RID: 67777
		public abstract void Add(IList<SPMonitoredScopeData> scopes);

		// Token: 0x060108C2 RID: 67778
		public abstract void Add(IList<SPDiagnosticsData> dataList);

		// Token: 0x060108C3 RID: 67779
		public abstract IList<SPMonitoredScopeData> Get(Guid correlationId);

		// Token: 0x060108C4 RID: 67780
		public abstract IList<SPMonitoredScopeData> Get(string user, DateTime start);

		// Token: 0x060108C5 RID: 67781
		public abstract SPMonitoredScopeData Get(Guid correlationId, long scopeId);

		// Token: 0x060108C6 RID: 67782
		public abstract IList<SPDiagnosticsData> GetData(Guid correlationId);

		// Token: 0x060108C7 RID: 67783
		public abstract IList<SPDiagnosticsData> GetData(Guid correlationId, string name);

		// Token: 0x060108C8 RID: 67784
		public abstract object GetAggregatedData(Guid correlationId, string name);

		// Token: 0x060108C9 RID: 67785
		public abstract IList<SPDiagnosticsData> GetData(Guid correlationId, long scopeId, string name);

		// Token: 0x060108CA RID: 67786 RVA: 0x006594DC File Offset: 0x006576DC
		internal static byte[] CompressStringToBinary(string str)
		{
			byte[] array = new byte[0];
			if (string.IsNullOrEmpty(str))
			{
				return array;
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, false))
				{
					byte[] bytes = Encoding.UTF8.GetBytes(str);
					gzipStream.Write(bytes, 0, bytes.Length);
				}
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060108CB RID: 67787 RVA: 0x0065955C File Offset: 0x0065775C
		internal static string DecompressBinaryToString(byte[] buffer)
		{
			string text = string.Empty;
			if (buffer == null || buffer.Length == 0)
			{
				return text;
			}
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					byte[] array = new byte[4096];
					using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress, false))
					{
						int num;
						while ((num = gzipStream.Read(array, 0, array.Length)) > 0)
						{
							stringBuilder.Append(Encoding.UTF8.GetString(array, 0, num));
						}
					}
					text = stringBuilder.ToString();
				}
				catch (DecoderFallbackException ex)
				{
					ULS.SendTraceTag(296001U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failed to decode the uncompressed string. error is {0}", new object[] { ex.Message });
				}
			}
			return text;
		}

		// Token: 0x0400A923 RID: 43299
		internal const int CompressThreshold = 512;
	}
}
