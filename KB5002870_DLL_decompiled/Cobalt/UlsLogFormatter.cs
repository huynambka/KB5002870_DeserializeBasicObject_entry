using System;
using System.Globalization;
using System.Text;

namespace Cobalt;

public class UlsLogFormatter
{
	internal const string UnknownOperation = "UNKNOWN";

	public static string GetMessage(ConciseLogEntry entry)
	{
		if (entry == null)
		{
			return ConciseLogEntry.GetErrorString(new ArgumentNullException("entry"));
		}
		if (entry.Error != null)
		{
			return ConciseLogEntry.GetErrorString(entry.Error);
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			bool flag = string.Equals(entry.RequestType, "QueryChanges", StringComparison.OrdinalIgnoreCase);
			bool flag2 = !flag && string.Equals(entry.RequestType, "PutChanges", StringComparison.OrdinalIgnoreCase);
			string format = ((entry.InflectionPointRefactor.HasValue && entry.InflectionPointRefactor.Value) ? "[cbRFIP={0}]" : "[cbRFCO={0}]");
			stringBuilder.Append("CobaltConcise ");
			AppendFields(stringBuilder, "[Url: {0}]", entry.Url);
			AppendFields(stringBuilder, "[User: {0}]", entry.Username);
			AppendNonNullField(stringBuilder, "[User-agent: {0}]", GetUserAgentString(entry));
			AppendFields(stringBuilder, "[StreamSizes: Request={0} bytes, Response={1} bytes]", entry.RequestSize, entry.ResponseSize);
			AppendNonNullZeroField(stringBuilder, "[TotalRequestTime: {0}msec]", entry.TotalRequestTime);
			AppendFields(stringBuilder, "[PartitionID: {0}]", entry.PartitionId);
			AppendFields(stringBuilder, "[Request: {0}{1} **{2} Pri={3} Result={4}]", entry.RequestType, entry.RoundtripType, GetOperationString(entry.OperationType), entry.RequestPriority, entry.RequestResult);
			AppendNonNullField(stringBuilder, "[cbOld={0}]", entry.OldFileSize);
			AppendNonNullField(stringBuilder, "[cbNew={0}]", entry.NewFileSize);
			AppendNonNullField(stringBuilder, "[cLR:{0}]", entry.LogicalSqlReads);
			AppendNonNullField(stringBuilder, "[RI:{0}]", entry.RepeatInterval);
			AppendNonNullField(stringBuilder, "[MD:{0}]", entry.ClientScenario);
			AppendNonNullField(stringBuilder, "[MrtId:{0}]", entry.MrtId);
			AppendNonNullField(stringBuilder, format, entry.RefactoredDataDownloaded);
			if (flag)
			{
				AppendNonNullZeroField(stringBuilder, "[queryTime:{0}msec]", entry.ProcessorTime);
			}
			if (flag2)
			{
				AppendNonNullZeroField(stringBuilder, "[putTime:{0}msec]", entry.ProcessorTime);
				AppendNonNullField(stringBuilder, "[OptimizedMrt:{0}]", entry.MultiSessionSupported);
			}
			AppendNonNullField(stringBuilder, "[cBCQ={0}]", entry.QueriedBlobs);
			AppendNonNullField(stringBuilder, "[cbCQ={0}]", entry.QueriedBlobBytes);
			AppendNonNullField(stringBuilder, "[cBRB={0}]", entry.ReadBlobs);
			AppendNonNullField(stringBuilder, "[cbRB={0}]", entry.ReadBlobBytes);
			AppendNonNullField(stringBuilder, "[cbREB={0}]", entry.EffectiveReadBlobBytes);
			AppendNonNullZeroField(stringBuilder, "[readBTime:{0}msec]", entry.BlobReadTime);
			AppendNonNullField(stringBuilder, "[cBHBW={0}]", entry.WrittenBlobs);
			AppendNonNullField(stringBuilder, "[cbHBW={0}]", entry.WrittenBlobBytes);
			AppendNonNullField(stringBuilder, "[cbHBEW={0}]", entry.EffectiveWrittenBlobBytes);
			AppendNonNullField(stringBuilder, "[cBHBDel={0}]", entry.DeletedBlobs);
			AppendNonNullZeroField(stringBuilder, "[writeBTime:{0}msec]", entry.BlobWriteTime);
			if (entry.UpgradeSucceeded.HasValue && entry.UpgradeSucceeded.Value)
			{
				AppendFields(stringBuilder, "[UPG={0} {1}msec]", entry.UpgradeSucceeded, entry.UpgradeTime);
			}
			AppendNonNullField(stringBuilder, "[cbCORW={0}]", entry.ChainDataRewritten);
			AppendNonNullField(stringBuilder, "[cbCOOpt={0}]", entry.ChainDataOptimized);
			AppendNonNullZeroField(stringBuilder, "[anzTime:{0}msec]", entry.AnalyzeInflectionPointTime);
			AppendNonNullField(stringBuilder, "[cbIPRW={0}]", entry.InflectionDataRewritten);
			AppendNonNullField(stringBuilder, "[cbIPOpt={0}]", entry.InflectionDataOptimized);
			AppendNonNullZeroField(stringBuilder, "[infTime:{0}msec]", entry.InflectionPointTime);
			AppendNonNullField(stringBuilder, "[cDEGNI={0}]", entry.DataElementNodeIterations);
			AppendNonNullField(stringBuilder, "[cDERET={0}]", entry.DataElementsReturned);
			AppendNonNullField(stringBuilder, "[cDEHORET={0}]", entry.DataElementHashesOnly);
			AppendNonNullField(stringBuilder, "[Filter={0}]", entry.QueryChangesFilter);
			if ((entry.FileHashTime.HasValue && entry.FileHashTime.Value > 0) || (entry.FileHashesComputed.HasValue && entry.FileHashesComputed.Value > 0))
			{
				AppendFields(stringBuilder, "[FileHashing: cBRB={0}, cbRB={1}, cHashed={2}, time={3}msec]", entry.FileHashingBlobs, entry.FileHashingBlobBytes, entry.FileHashesComputed, entry.FileHashTime);
			}
			AppendNonNullField(stringBuilder, "[{0}]", entry.LoggingTag);
			return stringBuilder.ToString();
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			return ConciseLogEntry.GetErrorString(e);
		}
	}

	private static string GetOperationString(ConciseLogEntry.FileOperationType operation)
	{
		return operation switch
		{
			ConciseLogEntry.FileOperationType.FullFileDownload => "FFD", 
			ConciseLogEntry.FileOperationType.FullFileUpload => "FFU", 
			ConciseLogEntry.FileOperationType.NoChanges => "NOCHANGES", 
			ConciseLogEntry.FileOperationType.PartialFileDownload => "PFD", 
			ConciseLogEntry.FileOperationType.PartialFileUpload => "PFU", 
			_ => "UNKNOWN", 
		};
	}

	private static void AppendNonNullField(StringBuilder builder, string format, object value)
	{
		if (value != null)
		{
			builder.AppendFormat(CultureInfo.InvariantCulture, format, new object[1] { value });
		}
	}

	private static void AppendNonNullZeroField(StringBuilder builder, string format, object value)
	{
		if ((!(value is int) || (int)value != 0) && (!(value is uint) || (uint)value != 0) && (!(value is long) || (long)value != 0) && (!(value is ulong) || (ulong)value != 0) && value != null)
		{
			builder.AppendFormat(CultureInfo.InvariantCulture, format, new object[1] { value });
		}
	}

	private static void AppendFields(StringBuilder builder, string format, object value1, object value2 = null, object value3 = null, object value4 = null, object value5 = null)
	{
		builder.AppendFormat(CultureInfo.InvariantCulture, format, value1, value2, value3, value4, value5);
	}

	private static string GetUserAgentString(ConciseLogEntry entry)
	{
		if (entry != null)
		{
			if (entry.ClientDescription != null)
			{
				if (entry.OfficeBuild != null)
				{
					return string.Format(CultureInfo.InvariantCulture, "GUID={0}, OfficeBuildNumber={1}", new object[2] { entry.ClientDescription, entry.OfficeBuild });
				}
				return string.Format(CultureInfo.InvariantCulture, "GUID={0},", new object[1] { entry.ClientDescription });
			}
			if (entry.OfficeBuild != null)
			{
				return string.Format(CultureInfo.InvariantCulture, "OfficeBuildNumber={0}", new object[1] { entry.OfficeBuild });
			}
		}
		return null;
	}
}
