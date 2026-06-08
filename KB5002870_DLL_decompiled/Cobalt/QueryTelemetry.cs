using System;
using System.Threading;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.QueryTelemetry;

namespace Cobalt;

public class QueryTelemetry : IDiagnosticDumpable
{
	private bool _dirty;

	private DateTime _windowStartTime;

	private ulong _requestCountForLifeOfKnowledgeAtWindowStart;

	private ulong _mrtId;

	private long _bouncerAuthTime;

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(QueryTelemetryElement),
			1
		},
		{
			typeof(QueryIoTrackingElementOld),
			2
		},
		{
			typeof(StsMrtElement),
			3
		},
		{
			typeof(StsBouncerElement),
			4
		},
		{
			typeof(QueryIoTrackingElement),
			5
		}
	};

	public ulong RequestCountForLifeOfKnowledge { get; set; }

	public DateTime WindowStartTime
	{
		get
		{
			return _windowStartTime;
		}
		set
		{
			_windowStartTime = value;
			_dirty = true;
		}
	}

	public ulong RequestCountForLifeOfKnowledgeAtWindowStart
	{
		get
		{
			return _requestCountForLifeOfKnowledgeAtWindowStart;
		}
		set
		{
			_requestCountForLifeOfKnowledgeAtWindowStart = value;
			_dirty = true;
		}
	}

	public ulong RequestCountInCurrentWindow { get; set; }

	public ulong MrtId
	{
		get
		{
			return _mrtId;
		}
		set
		{
			_mrtId = value;
			_dirty = true;
		}
	}

	public long BouncerAuthTime
	{
		get
		{
			return _bouncerAuthTime;
		}
		set
		{
			_bouncerAuthTime = value;
			_dirty = true;
		}
	}

	public FormattedString DiagnosticDumpName => "Query Telemetry";

	public QueryTelemetry(Knowledge knowledge)
	{
		_dirty = false;
		RequestCountInCurrentWindow = 0uL;
		if (knowledge != null)
		{
			OpaqueKnowledge containedKnowledge = knowledge.GetContainedKnowledge<OpaqueKnowledge>();
			Atom data = containedKnowledge.GetData(StaticGuids.TelemetryKnowledgeExtendedGuid);
			if (data != null)
			{
				Deserialize(data);
			}
			WaterlineKnowledge containedKnowledge2 = knowledge.GetContainedKnowledge<WaterlineKnowledge>();
			RequestCountForLifeOfKnowledge = containedKnowledge2.GetWaterline(StaticGuids.TelemetryKnowledgeExtendedGuid);
			if (RequestCountForLifeOfKnowledgeAtWindowStart < RequestCountForLifeOfKnowledge)
			{
				RequestCountInCurrentWindow = checked(RequestCountForLifeOfKnowledge - RequestCountForLifeOfKnowledgeAtWindowStart);
			}
		}
	}

	public void UpdateTelemetry(ulong testOption)
	{
		if (WindowStartTime == DateTime.MinValue)
		{
			WindowStartTime = DateTime.UtcNow;
		}
		checked
		{
			long num = (long)(DateTime.UtcNow - WindowStartTime).Duration().TotalSeconds;
			if (num > TelemetryWindowDurationInSeconds(testOption) && MrtId == 0)
			{
				StartNewTelemetryWindow();
			}
			RequestCountForLifeOfKnowledge++;
			RequestCountInCurrentWindow++;
		}
	}

	public void InjectIntoOutputLearnedKnowledge(QueryChangesRequest request)
	{
		Knowledge.Builder builder = new Knowledge.Builder();
		if (_dirty)
		{
			OpaqueKnowledge.Builder builder2 = new OpaqueKnowledge.Builder();
			builder2.SetData(StaticGuids.TelemetryKnowledgeExtendedGuid, Serialize());
			builder.AddContainedKnowledge(builder2.FinishBuild());
		}
		WaterlineKnowledge.Builder builder3 = new WaterlineKnowledge.Builder();
		builder3.SetWaterline(StaticGuids.TelemetryKnowledgeExtendedGuid, RequestCountForLifeOfKnowledge);
		builder.AddContainedKnowledge(builder3.FinishBuild());
		request.Output.LearnedKnowledge = Knowledge.Merge(request.Output.LearnedKnowledge, builder.FinishBuild());
	}

	public long TelemetryWindowDurationInSeconds(ulong testOption)
	{
		if ((testOption & 1) != 0)
		{
			return 20L;
		}
		return 600L;
	}

	private void StartNewTelemetryWindow()
	{
		WindowStartTime = DateTime.UtcNow;
		RequestCountInCurrentWindow = 0uL;
		RequestCountForLifeOfKnowledgeAtWindowStart = RequestCountForLifeOfKnowledge;
		MrtId = 0uL;
		BouncerAuthTime = 0L;
	}

	public void StartMrtTracking()
	{
		StartNewTelemetryWindow();
		Random random = new Random();
		MrtId = checked((ulong)random.Next(1, int.MaxValue) + (ulong)Thread.CurrentThread.ManagedThreadId);
	}

	public void EndMrtTracking()
	{
		StartNewTelemetryWindow();
	}

	public long TightLoopRequestToRequestTimeThreshold(ulong testOption)
	{
		if ((testOption & 1) != 0)
		{
			return 9L;
		}
		return 2L;
	}

	public bool IsTightLoopingClient(ulong testOption)
	{
		long num = checked((long)(DateTime.UtcNow - WindowStartTime).Duration().TotalSeconds);
		if (WindowStartTime.Ticks != 0 && RequestCountInCurrentWindow != 0 && num > TelemetryWindowDurationInSeconds(testOption))
		{
			long num2 = TelemetryWindowDurationInSeconds(testOption) / checked((long)RequestCountInCurrentWindow);
			if (num2 < TightLoopRequestToRequestTimeThreshold(testOption))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateBouncerAuthTime()
	{
		BouncerAuthTime = DateTime.UtcNow.Ticks;
	}

	public long GetTimeSignatureOfRequest()
	{
		return checked(WindowStartTime.Ticks + (long)RequestCountInCurrentWindow);
	}

	public override string ToString()
	{
		return string.Format("TelemetryKnowledge: (WST:{0} RCFLOKAWS:{1} RCICW:{2} MrtId:{3} BAT:{4})", WindowStartTime.ToLocalTime(), RequestCountForLifeOfKnowledgeAtWindowStart, RequestCountInCurrentWindow, MrtId, (BouncerAuthTime == 0) ? "0" : new DateTime(BouncerAuthTime).ToLocalTime().ToString());
	}

	public Atom Serialize()
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
		checked
		{
			using (new PushIdNamespace(IdNamespace))
			{
				QueryTelemetryElement element = new QueryTelemetryElement();
				binarySerializationWriter.WriteStart(element);
				binarySerializationWriter.Write(new QueryIoTrackingElement
				{
					WindowStartTime = (ulong)WindowStartTime.Ticks,
					RequestCountForLifeOfKnowledgeAtWindowStart = RequestCountForLifeOfKnowledgeAtWindowStart
				});
				if (MrtId != 0)
				{
					binarySerializationWriter.Write(new StsMrtElement
					{
						MrtId = MrtId
					});
					if (BouncerAuthTime != 0)
					{
						binarySerializationWriter.Write(new StsBouncerElement
						{
							BouncerAuthTime = (ulong)BouncerAuthTime
						});
					}
				}
				binarySerializationWriter.WriteEnd(element);
				binarySerializationWriter.Flush();
			}
			return atomBuilder.FinishBuild();
		}
	}

	public void Deserialize(Atom data)
	{
		_windowStartTime = new DateTime(0L, DateTimeKind.Utc);
		_requestCountForLifeOfKnowledgeAtWindowStart = 0uL;
		_mrtId = 0uL;
		_bouncerAuthTime = 0L;
		checked
		{
			try
			{
				using (new PushIdNamespace(IdNamespace))
				{
					QueryTelemetryElement queryTelemetryElement = QueryTelemetryElement.Read(data, 0uL);
					foreach (SerializationElement child in queryTelemetryElement.Children)
					{
						if (child is QueryIoTrackingElement queryIoTrackingElement)
						{
							if ((long)queryIoTrackingElement.WindowStartTime >= DateTime.MinValue.Ticks && (long)queryIoTrackingElement.WindowStartTime <= DateTime.MaxValue.Ticks)
							{
								_windowStartTime = new DateTime((long)queryIoTrackingElement.WindowStartTime, DateTimeKind.Utc);
							}
							_requestCountForLifeOfKnowledgeAtWindowStart = queryIoTrackingElement.RequestCountForLifeOfKnowledgeAtWindowStart;
						}
						if (child is StsMrtElement stsMrtElement)
						{
							_mrtId = stsMrtElement.MrtId;
						}
						if (child is StsBouncerElement stsBouncerElement && (long)stsBouncerElement.BouncerAuthTime >= DateTime.MinValue.Ticks && (long)stsBouncerElement.BouncerAuthTime <= DateTime.MaxValue.Ticks)
						{
							_bouncerAuthTime = (long)stsBouncerElement.BouncerAuthTime;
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
				Log.WriteTag(7438793u, ComponentId.CellStorage, Log.Level.Error, "Exception deserializing telemetry knowledge", ex.ToString());
			}
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("RequestCountForLifeOfKnowledge", RequestCountForLifeOfKnowledge);
		diagnosticDumpTable.AddRow("WindowStartTime", WindowStartTime);
		diagnosticDumpTable.AddRow("RequestCountForLifeOfKnowledgeAtWindowStart", RequestCountForLifeOfKnowledgeAtWindowStart);
		diagnosticDumpTable.AddRow("RequestCountInCurrentWindow", RequestCountInCurrentWindow);
		diagnosticDumpTable.AddRow("MrtId", MrtId);
		diagnosticDumpTable.AddRow("BouncerAuthTime", BouncerAuthTime);
		return diagnosticDumpTable;
	}
}
