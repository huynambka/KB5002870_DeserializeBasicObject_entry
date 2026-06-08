using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticDataStore : SPAutoSerializingObject
{
	internal const int CompressThreshold = 512;

	public abstract bool IsReady { get; }

	public abstract void Add(IList<SPMonitoredScopeData> scopes);

	public abstract void Add(IList<SPDiagnosticsData> dataList);

	public abstract IList<SPMonitoredScopeData> Get(Guid correlationId);

	public abstract IList<SPMonitoredScopeData> Get(string user, DateTime start);

	public abstract SPMonitoredScopeData Get(Guid correlationId, long scopeId);

	public abstract IList<SPDiagnosticsData> GetData(Guid correlationId);

	public abstract IList<SPDiagnosticsData> GetData(Guid correlationId, string name);

	public abstract object GetAggregatedData(Guid correlationId, string name);

	public abstract IList<SPDiagnosticsData> GetData(Guid correlationId, long scopeId, string name);

	internal static byte[] CompressStringToBinary(string str)
	{
		byte[] result = new byte[0];
		if (string.IsNullOrEmpty(str))
		{
			return result;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, leaveOpen: false))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(str);
			gZipStream.Write(bytes, 0, bytes.Length);
		}
		return memoryStream.ToArray();
	}

	internal static string DecompressBinaryToString(byte[] buffer)
	{
		string result = string.Empty;
		if (buffer == null || buffer.Length == 0)
		{
			return result;
		}
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				byte[] array = new byte[4096];
				using (GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress, leaveOpen: false))
				{
					int count;
					while ((count = gZipStream.Read(array, 0, array.Length)) > 0)
					{
						stringBuilder.Append(Encoding.UTF8.GetString(array, 0, count));
					}
				}
				result = stringBuilder.ToString();
			}
			catch (DecoderFallbackException ex)
			{
				ULS.SendTraceTag(296001u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failed to decode the uncompressed string. error is {0}", ex.Message);
			}
		}
		return result;
	}
}
