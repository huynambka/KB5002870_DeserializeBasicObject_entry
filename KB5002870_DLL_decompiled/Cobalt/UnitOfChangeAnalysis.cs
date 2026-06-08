using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.ProgressReporting;
using Cobalt.Serialization;

namespace Cobalt;

public static class UnitOfChangeAnalysis
{
	[Flags]
	public enum AnalysisTypes : uint
	{
		Default = 0u,
		Zip = 1u,
		Rdc = 2u,
		Simple = 4u
	}

	public class Config : ICobaltSerializable
	{
		public AnalysisTypes UseAnalysisTypes { get; set; }

		public ulong SimpleChunkSize { get; set; }

		public bool GenerateHashSignaturesForSimpleChunking { get; set; }

		public ulong MaxRdcSize { get; set; }

		public ulong MaxChunkSizeToCheckSum { get; set; }

		public ulong MaxZipAnalysisGraphNodes { get; set; }

		public Config()
		{
			UseAnalysisTypes = AnalysisTypes.Zip | AnalysisTypes.Rdc | AnalysisTypes.Simple;
			SimpleChunkSize = 3145728uL;
			MaxRdcSize = 104857600uL;
			MaxChunkSizeToCheckSum = 8388608uL;
			MaxZipAnalysisGraphNodes = 8192uL;
		}

		public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
		{
			writer.WriteBeginElement(idOfRootElement);
			if (!(writer is IBinarySerializationWriter binarySerializationWriter))
			{
				throw new NotSupportedException();
			}
			byte b = 0;
			checked
			{
				b = (byte)(b | (GenerateHashSignaturesForSimpleChunking ? 1 : 0));
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)UseAnalysisTypes));
				num += UInt64BinarySerializer.GetBinarySerializedSize(SimpleChunkSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MaxRdcSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MaxChunkSizeToCheckSum);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MaxZipAnalysisGraphNodes);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)UseAnalysisTypes);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, SimpleChunkSize);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, MaxRdcSize);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, MaxChunkSizeToCheckSum);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, MaxZipAnalysisGraphNodes);
			binarySerializationWriter.BinaryWriter.Write(b);
			writer.WriteEndElement();
		}

		public static Config Deserialize(SerializationReader reader)
		{
			return new Config(reader);
		}

		private Config(SerializationReader reader)
		{
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					UseAnalysisTypes = (AnalysisTypes)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						SimpleChunkSize = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							MaxRdcSize = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								MaxChunkSizeToCheckSum = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									MaxZipAnalysisGraphNodes = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										byte b = binaryItemGroupReader.BinaryReader.ReadByte();
										GenerateHashSignaturesForSimpleChunking = (b & 1) > 0;
									}
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}
	}

	public static IList<UnitOfChange> Analyze(Bytes input, int pass, Config config, Progress progress = null)
	{
		if (pass < 1)
		{
			throw new ArgumentOutOfRangeException("pass");
		}
		checked
		{
			using (ComponentTracer.Create(ComponentId.UnitOfChangeAnalysis, Log.Level.Verbose, "Analyze", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\UnitOfChange.cs", 617))
			{
				using (progress = Progress.Ensure(progress, "Analyzing"))
				{
					if (config == null)
					{
						config = new Config();
					}
					if (pass == 1)
					{
						if (config.UseAnalysisTypes == AnalysisTypes.Default || config.UseAnalysisTypes.HasFlag(AnalysisTypes.Zip))
						{
							using (new LogScope(ComponentId.GenericFda, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "UOCA: Zip Analyzer"))
							{
								IList<UnitOfChange> list = null;
								list = ((!Flight.IsActive(3718)) ? ZipUnitOfChangeAnalyzer.ZipAnalyzeDepricated(input, config) : ZipUnitOfChangeAnalyzer.ZipAnalyze(input, config));
								if (list != null)
								{
									return list;
								}
							}
						}
						if ((config.UseAnalysisTypes == AnalysisTypes.Default || config.UseAnalysisTypes.HasFlag(AnalysisTypes.Rdc)) && (ulong)input.Length < config.MaxRdcSize)
						{
							using (new LogScope(ComponentId.GenericFda, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "UOCA: FilterMax Analyzer"))
							{
								IList<UnitOfChange> list2 = RdcUnitOfChangeAnalyzer.RdcAnalyze(input, progress);
								if (list2 != null)
								{
									return list2;
								}
							}
						}
					}
					List<UnitOfChange> list3 = new List<UnitOfChange>();
					ulong num = 0uL;
					while (num < (ulong)input.Length)
					{
						Range location = Range.CreateFromMinMax(num, Math.Min(num + config.SimpleChunkSize, (ulong)input.Length));
						byte[] signature;
						if (config.GenerateHashSignaturesForSimpleChunking)
						{
							SignatureGenerator signatureGenerator = new SignatureGenerator();
							CobaltRandomAccessBinaryReader cobaltRandomAccessBinaryReader = new CobaltRandomAccessBinaryReader(input, (long)location.Min);
							cobaltRandomAccessBinaryReader.ReadBytesInBlocks((long)location.Length, delegate(byte[] block, int len)
							{
								signatureGenerator.Add(block, 0, len);
							});
							signature = signatureGenerator.GetSignature();
						}
						else
						{
							signature = Utils.CryptoRandom(8);
						}
						list3.Add(new UnitOfChange
						{
							Location = location,
							Signature = signature
						});
						num = location.Max;
					}
					return list3;
				}
			}
		}
	}
}
