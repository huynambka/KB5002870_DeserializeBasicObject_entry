using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt;

public class DiagnosticRequestBatchOption : RequestBatchOptionBase<DiagnosticRequestBatchOption.InputType, DiagnosticRequestBatchOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestBatchOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

		public bool EnableLogging { get; set; }

		public ImmutableHashSet<ComponentId> LoggingTags { get; set; }

		public Log.Level LoggingLevel { get; set; }

		public bool GetBuildNumber { get; set; }

		public bool GetTelemetryInfo { get; set; }

		public bool CachePerformanceTrace { get; set; }

		public PerformanceTraceType PerformanceTraceType { get; set; }

		public ulong PerformanceTraceEventThresholdMsec { get; set; }

		public ForcedRequestBatchFailures ForcedRequestBatchFailures { get; set; }

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<DiagnosticRequestBatchOption>().Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			byte b = 0;
			checked
			{
				b = (byte)(b | (CachePerformanceTrace ? 8 : 0));
				b = (byte)(b | (EnableLogging ? 1 : 0));
				b = (byte)(b | (GetTelemetryInfo ? 4 : 0));
				b = (byte)(b | (GetBuildNumber ? 2 : 0));
				ulong num = 0uL;
				if (LoggingTags != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)LoggingTags.Count);
					Enumerator<ComponentId> enumerator = LoggingTags.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ComponentId current = enumerator.Current;
							num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)current));
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)LoggingLevel));
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)PerformanceTraceType));
				num += UInt64BinarySerializer.GetBinarySerializedSize(PerformanceTraceEventThresholdMsec);
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)ForcedRequestBatchFailures));
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				if (LoggingTags != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)LoggingTags.Count);
					Enumerator<ComponentId> enumerator2 = LoggingTags.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							ComponentId current2 = enumerator2.Current;
							UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, unchecked((ulong)current2));
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
				}
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)LoggingLevel);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)PerformanceTraceType);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, PerformanceTraceEventThresholdMsec);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)ForcedRequestBatchFailures);
			binarySerializationWriter.BinaryWriter.Write(b);
			writer.Finish();
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Builder<ComponentId> val = ImmutableHashSet.CreateBuilder<ComponentId>();
					for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
					{
						ulong num3 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						ComponentId componentId = (ComponentId)checked((uint)num3);
						val.Add(componentId);
					}
					LoggingTags = val.ToImmutable();
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num4 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						LoggingLevel = (Log.Level)checked((uint)num4);
						if (binaryItemGroupReader.MoreItems)
						{
							ulong num5 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							PerformanceTraceType = (PerformanceTraceType)checked((uint)num5);
							if (binaryItemGroupReader.MoreItems)
							{
								PerformanceTraceEventThresholdMsec = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									ulong num6 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									ForcedRequestBatchFailures = (ForcedRequestBatchFailures)checked((uint)num6);
									if (binaryItemGroupReader.MoreItems)
									{
										byte b = binaryItemGroupReader.BinaryReader.ReadByte();
										EnableLogging = (b & 1) > 0;
										GetBuildNumber = (b & 2) > 0;
										GetTelemetryInfo = (b & 4) > 0;
										CachePerformanceTrace = (b & 8) > 0;
									}
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			EnableLogging = source.EnableLogging;
			LoggingTags = source.LoggingTags;
			LoggingLevel = source.LoggingLevel;
			GetBuildNumber = source.GetBuildNumber;
			GetTelemetryInfo = source.GetTelemetryInfo;
			CachePerformanceTrace = source.CachePerformanceTrace;
			PerformanceTraceType = source.PerformanceTraceType;
			PerformanceTraceEventThresholdMsec = source.PerformanceTraceEventThresholdMsec;
			ForcedRequestBatchFailures = source.ForcedRequestBatchFailures;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestBatchOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

		public Atom Log { get; set; }

		public BuildNumber BuildNumber { get; set; }

		public RequestBatchTelemetry TelemetryInfo { get; set; }

		public Atom CachedPerformanceTraceKey { get; set; }

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<DiagnosticRequestBatchOption>().Output = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			ulong num = 0uL;
			checked
			{
				num += Atom.GetBinarySerializedSize(Log);
				num += Atom.GetBinarySerializedSize(CachedPerformanceTraceKey);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Log);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CachedPerformanceTraceKey);
				_ = BuildNumber;
				BuildNumber.Serialize(writer, 2);
				if (TelemetryInfo != null)
				{
					TelemetryInfo.Serialize(writer, 3);
				}
				writer.Finish();
			}
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					Log = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						CachedPerformanceTraceKey = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					BuildNumber = BuildNumber.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					TelemetryInfo = RequestBatchTelemetry.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Log = ((source.Log != null) ? ((Atom)source.Log.Clone()) : null);
			BuildNumber = source.BuildNumber;
			TelemetryInfo = ((source.TelemetryInfo != null) ? ((RequestBatchTelemetry)source.TelemetryInfo.Clone()) : null);
			CachedPerformanceTraceKey = ((source.CachedPerformanceTraceKey != null) ? ((Atom)source.CachedPerformanceTraceKey.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestBatchOptionKind Kind => RequestBatchOptionKind.DiagnosticRequestBatchOption;

	public DiagnosticRequestBatchOption()
	{
	}

	protected DiagnosticRequestBatchOption(DiagnosticRequestBatchOption source)
		: base((RequestBatchOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new DiagnosticRequestBatchOption(this);
	}
}
