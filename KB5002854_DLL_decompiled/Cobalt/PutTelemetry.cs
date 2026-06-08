using System;
using System.Threading;
using Cobalt.AllMetrics;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.PutTelemetry;

namespace Cobalt;

public class PutTelemetry : IDiagnosticDumpable
{
	private readonly ulong _mrtId;

	private readonly ulong _mrtSequenceNumber;

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(PutTelemetryElement),
			1
		},
		{
			typeof(StsMrtElement),
			2
		}
	};

	public FormattedString DiagnosticDumpName => "Put Telemetry";

	private PutTelemetry(ulong mrtId, ulong mrtSequenceNumber)
	{
		_mrtId = mrtId;
		_mrtSequenceNumber = mrtSequenceNumber;
	}

	public static PutTelemetry CreateFromRequest(PutChangesRequest putChangesRequest)
	{
		if (putChangesRequest == null)
		{
			throw new ArgumentOutOfRangeException("putChangesRequest");
		}
		if (putChangesRequest.Input.PutChangesType == PutChangesRequest.Type.Single)
		{
			return null;
		}
		Knowledge clientKnowledge = putChangesRequest.Input.ClientKnowledge;
		if (clientKnowledge == null)
		{
			return CreateNew();
		}
		OpaqueKnowledge containedKnowledge = clientKnowledge.GetContainedKnowledge<OpaqueKnowledge>();
		Atom data = containedKnowledge.GetData(StaticGuids.TelemetryKnowledgeExtendedGuid);
		if (data == null)
		{
			return CreateNew();
		}
		return CreateFromAtom(data);
	}

	private static PutTelemetry CreateNew()
	{
		Random random = new Random((int)DateTime.Now.Ticks);
		ulong mrtId = checked((ulong)random.Next(1, int.MaxValue) + (ulong)Thread.CurrentThread.ManagedThreadId);
		return new PutTelemetry(mrtId, 1uL);
	}

	private static PutTelemetry CreateFromAtom(Atom data)
	{
		try
		{
			using (new PushIdNamespace(IdNamespace))
			{
				PutTelemetryElement putTelemetryElement = PutTelemetryElement.Read(data, 0uL);
				foreach (SerializationElement child in putTelemetryElement.Children)
				{
					if (child is StsMrtElement stsMrtElement)
					{
						return new PutTelemetry(stsMrtElement.MrtId, stsMrtElement.MrtSequenceNumber);
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (HostServices.Current.IsInternalHostException(ex))
			{
				throw;
			}
			Log.WriteTag(7914581u, ComponentId.CellStorage, Log.Level.Error, "Exception deserializing telemetry knowledge", ex.ToString());
		}
		return CreateNew();
	}

	private static PutTelemetry CreateForNextRequest(PutChangesRequest putChangesRequest, PutTelemetry lastTelemetry)
	{
		if (putChangesRequest.Input.PutChangesType == PutChangesRequest.Type.Partial)
		{
			return new PutTelemetry(lastTelemetry._mrtId, checked(lastTelemetry._mrtSequenceNumber + 1));
		}
		return null;
	}

	public void ApplyOnMetrics(CellRequestConciseLoggingMetrics metrics)
	{
		metrics.MrtId = _mrtId;
		metrics.MrtSequenceNumber = _mrtSequenceNumber;
	}

	public void InjectNextTelemetryIntoResultantKnowledge(PutChangesRequest request)
	{
		PutTelemetry putTelemetry = CreateForNextRequest(request, this);
		Knowledge.Builder builder = new Knowledge.Builder();
		OpaqueKnowledge.Builder builder2 = new OpaqueKnowledge.Builder();
		if (putTelemetry == null)
		{
			builder2.SetData(StaticGuids.TelemetryKnowledgeExtendedGuid, null);
		}
		else
		{
			builder2.SetData(StaticGuids.TelemetryKnowledgeExtendedGuid, putTelemetry.Serialize());
		}
		builder.AddContainedKnowledge(builder2.FinishBuild());
		request.Output.ResultantKnowledge = Knowledge.Merge(request.Output.ResultantKnowledge, builder.FinishBuild());
	}

	private Atom Serialize()
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
		using (new PushIdNamespace(IdNamespace))
		{
			PutTelemetryElement element = new PutTelemetryElement();
			binarySerializationWriter.WriteStart(element);
			if (_mrtId != 0)
			{
				binarySerializationWriter.Write(new StsMrtElement
				{
					MrtId = _mrtId,
					MrtSequenceNumber = _mrtSequenceNumber
				});
			}
			binarySerializationWriter.WriteEnd(element);
			binarySerializationWriter.Flush();
		}
		return atomBuilder.FinishBuild();
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("MrtId", _mrtId);
		diagnosticDumpTable.AddRow("MrtSequenceNumber", _mrtSequenceNumber);
		return diagnosticDumpTable;
	}
}
