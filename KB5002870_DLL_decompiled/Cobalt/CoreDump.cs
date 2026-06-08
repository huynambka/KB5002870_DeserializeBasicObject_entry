using System;
using Cobalt.Base.IO;
using Cobalt.ProgressReporting;

namespace Cobalt;

public abstract class CoreDump : Dump
{
	public virtual Atom Serialize()
	{
		throw new NotSupportedException();
	}

	public static bool IsSerializedDump(Atom dumpData)
	{
		if (!HostBlobStoreDump.IsHostBlobStoreSerialization(dumpData))
		{
			return DataElementsDump.IsDataElementDumpSerialization(dumpData);
		}
		return true;
	}

	public static CoreDump Load(Atom dumpData, Progress progress = null)
	{
		if (HostBlobStoreDump.IsHostBlobStoreSerialization(dumpData))
		{
			return new HostBlobStoreDump(dumpData);
		}
		if (DataElementsDump.IsDataElementDumpSerialization(dumpData))
		{
			return new DataElementsDump(dumpData);
		}
		throw new ErrorExceptionTag(35497030u, ErrorValue.InvalidSerialization);
	}

	public static CoreDump DownloadFromEndpoint(CobaltEndpoint endpoint, Progress progress = null, UserAgent userAgent = null, ulong bufferSize = 0uL, VersionToken versionToken = null, FilePartitionId? filePartitionId = null, bool includeMultiSessionState = false)
	{
		try
		{
			return HostBlobStoreDump.Download(endpoint, progress, userAgent, bufferSize, versionToken, filePartitionId, includeMultiSessionState);
		}
		catch (ErrorException ex)
		{
			if (ex.Error.ErrorValue != ErrorValue.RequestNotSupported)
			{
				throw;
			}
		}
		return DataElementsDump.Download(endpoint, progress, userAgent, bufferSize, versionToken);
	}
}
