using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Security.Principal;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;
using Cobalt.StreamObjects;

namespace Cobalt;

[ExcludeFromCodeCoverage]
public static class DebugTools
{
	public static bool IsHealthy(CobaltEndpoint endpoint)
	{
		DumpAnalysis dumpAnalysis = DumpAnalysis.Create(CoreDump.DownloadFromEndpoint(endpoint, null, null, 0uL));
		return dumpAnalysis.IsHealthy;
	}

	public static bool IsHealthy(HostBlobStore hostBlobStore)
	{
		DumpAnalysis dumpAnalysis = DumpAnalysis.Create(new HostBlobStoreDump(hostBlobStore));
		return dumpAnalysis.IsHealthy;
	}

	public static void Dump(DataElementCollection dataElementCollection)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		StreamObjectWriter streamObjectWriter = new StreamObjectWriter(atomBuilder);
		DataElementCollectionSerialization.Serialize(dataElementCollection, streamObjectWriter);
		streamObjectWriter.Flush();
		StreamFromBytes stream = new StreamFromBytes(atomBuilder.FinishBuild());
		SendThroughPipe("Microsoft.CobaltDebugger.VisualizerPipe", stream);
	}

	public static void Dump(CobaltEndpoint endpoint)
	{
		SendThroughPipe("Microsoft.CobaltDebugger.StoreVisualizerPipe", new StreamFromBytes(EndpointUtils.GetDump(endpoint, null, 0uL, includeMultiSessionState: true)));
	}

	public static void Dump(CobaltEndpoint endpoint, string filename)
	{
		EndpointUtils.GetDump(endpoint, null, 0uL, includeMultiSessionState: true).WriteToFile(filename);
	}

	public static void Dump(HostBlobStore hostBlobStore)
	{
		HostBlobStoreDump.Serialize(hostBlobStore, 0uL, ulong.MaxValue, includeMultiSessionUpdateHostBlobs: false, out var serializedData, out var _, out var _);
		SendThroughPipe("Microsoft.CobaltDebugger.StoreVisualizerPipe", new StreamFromBytes(serializedData));
	}

	public static void Dump(HostBlobStore hostBlobStore, bool includeMultiSession)
	{
		HostBlobStoreDump.Serialize(hostBlobStore, 0uL, ulong.MaxValue, includeMultiSession, out var serializedData, out var _, out var _);
		SendThroughPipe("Microsoft.CobaltDebugger.StoreVisualizerPipe", new StreamFromBytes(serializedData));
	}

	public static void Dump(HostBlobStore hostBlobStore, string filename)
	{
		HostBlobStoreDump.Serialize(hostBlobStore, 0uL, ulong.MaxValue, includeMultiSessionUpdateHostBlobs: false, out var serializedData, out var _, out var _);
		serializedData.WriteToFile(filename);
	}

	public static void Dump(IEnumerable<DataElement> dataElements)
	{
		StorageIndex[] array = dataElements.OfType<StorageIndex>().ToArray();
		if (array.Length != 1)
		{
			throw new ArgumentException("dataElements enumeration must contain a single storage index");
		}
		DataElementsDump dataElementsDump = new DataElementsDump(dataElements, array[0]);
		SendThroughPipe("Microsoft.CobaltDebugger.StoreVisualizerPipe", new StreamFromBytes(dataElementsDump.Serialize()));
	}

	public static void Dump(Graph graph)
	{
		SendThroughPipe("Microsoft.CobaltDebugger.GraphPipe", new StreamFromBytes(CobaltSerializable.Serialize(DiagnosticGraphDump.Get(graph))));
	}

	public static BlackBox GetBlackBox(CobaltEndpoint endpoint)
	{
		RequestBatch requestBatch = new RequestBatch();
		QueryDiagnosticInfoRequest queryDiagnosticInfoRequest = requestBatch.CreateRequest<QueryDiagnosticInfoRequest>();
		queryDiagnosticInfoRequest.Input = new QueryDiagnosticInfoRequest.InputType
		{
			DiagnosticInfoId = QueryDiagnosticInfoRequest.QueryBlackBloxId
		};
		endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return CobaltSerializable.Deserialize<BlackBox>(queryDiagnosticInfoRequest.Output.DiagnosticInfo);
	}

	public static bool SendThroughPipe(string pipeName, Stream stream)
	{
		try
		{
			using (NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.None, TokenImpersonationLevel.Identification))
			{
				namedPipeClientStream.Connect(500);
				stream?.OurCopyTo(namedPipeClientStream);
				namedPipeClientStream.Close();
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void DumpToFile(Stream stream, string filepath)
	{
		using FileStream fileStream = new FileStream(filepath, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
		stream.Position = 0L;
		stream.OurCopyTo(fileStream);
		fileStream.Flush();
	}
}
