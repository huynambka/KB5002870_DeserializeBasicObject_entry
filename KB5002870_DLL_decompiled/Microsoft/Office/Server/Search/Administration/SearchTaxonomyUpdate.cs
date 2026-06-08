using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[KnownType(typeof(List<SearchTaxonomyUpdate>))]
public class SearchTaxonomyUpdate
{
	[DataMember]
	public Guid PartitionId { get; set; }

	[DataMember]
	public Guid TermSetId { get; set; }

	public string RawPayload { get; set; }

	[DataMember]
	public byte[] ZipedPayload { get; set; }

	public SearchTaxonomyUpdate(Guid partitionId, Guid termSetId, string rawPayload)
	{
		PartitionId = partitionId;
		TermSetId = termSetId;
		RawPayload = rawPayload;
		ZipedPayload = PackPayload(rawPayload);
	}

	public SearchTaxonomyUpdate(Guid partitionId, Guid termSetId, byte[] zipedPayload)
	{
		PartitionId = partitionId;
		TermSetId = termSetId;
		ZipedPayload = zipedPayload;
		RawPayload = UnpackPayload(zipedPayload);
	}

	internal static byte[] PackPayload(string payload)
	{
		if (payload != null)
		{
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
				{
					DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(string));
					dataContractSerializer.WriteObject(gZipStream, payload);
					gZipStream.Flush();
				}
				return memoryStream.GetBuffer();
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(23377353u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Monitorable, "Unable to serialize ZipedPayload: {0}", Logs.ExceptionInfo(ex3));
			}
		}
		return null;
	}

	internal static string UnpackPayload(byte[] payload)
	{
		if (payload != null)
		{
			try
			{
				MemoryStream stream = new MemoryStream(payload);
				using GZipStream stream2 = new GZipStream(stream, CompressionMode.Decompress);
				DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(string));
				return (string)dataContractSerializer.ReadObject(stream2);
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(23377354u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Monitorable, "Unable to deserialize ZipedPayload: {0}", Logs.ExceptionInfo(ex2));
			}
		}
		return null;
	}
}
