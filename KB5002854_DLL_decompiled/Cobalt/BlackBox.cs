using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBox : ICobaltSerializable, IDiagnosticDumpable
{
	public class Builder : BlackBoxWriter
	{
		private readonly Stopwatch _stopwatch;

		private List<BlackBoxRecord> _records;

		private BlackBoxVerbosity _verbosity;

		private ulong _maxLengthInBytes;

		public override BlackBoxVerbosity Verbosity
		{
			get
			{
				if (_verbosity != BlackBoxVerbosity.Nil)
				{
					return _verbosity;
				}
				if (HostServices.Current.BlackBoxVerbosityOverride.HasValue)
				{
					return HostServices.Current.BlackBoxVerbosityOverride.Value;
				}
				return BlackBoxVerbosity.Normal;
			}
		}

		public ulong TransactionNumber { get; private set; }

		public Builder(BlackBox previous = null)
		{
			_stopwatch = new Stopwatch();
			_stopwatch.Start();
			_records = ((previous != null) ? previous.Records.ToList() : new List<BlackBoxRecord>());
			_verbosity = previous?.Verbosity ?? BlackBoxVerbosity.Nil;
			_maxLengthInBytes = ((previous != null && previous.MaxLengthInBytes != 0) ? previous.MaxLengthInBytes : 4096);
			TransactionNumber = ((previous != null) ? checked(previous.TotalTransactions + 1) : 1);
			RequestExecutionContext current = PushRequestExecutionContext.Current;
			BlackBoxTransactionStartRecord item = new BlackBoxTransactionStartRecord
			{
				CorrelationId = ((current != null && current.CorrelationId.HasValue) ? current.CorrelationId.Value : ArrayGuid.Empty),
				TransactionNumber = TransactionNumber,
				Time = DateTime.UtcNow
			};
			if (_verbosity != BlackBoxVerbosity.None)
			{
				_records.Add(item);
			}
		}

		public override void AddRecord(BlackBoxRecord record)
		{
			if (record == null)
			{
				throw new ArgumentNullException();
			}
			if (record is BlackBoxTransactionStartRecord || record is BlackBoxTransactionEndRecord)
			{
				throw new ArgumentException("Start/End records should not be explicitly added");
			}
			if (Verbosity != BlackBoxVerbosity.None)
			{
				_records.Add(record);
			}
		}

		public override void SetVerbosity(BlackBoxVerbosity verbosity)
		{
			_verbosity = verbosity;
		}

		public override void SetBlackBoxLength(ulong lengthInBytes)
		{
			_maxLengthInBytes = lengthInBytes;
		}

		public BlackBox Finish()
		{
			if (_records == null)
			{
				throw new InvalidOperationException("Already finished");
			}
			BlackBoxTransactionEndRecord blackBoxTransactionEndRecord = new BlackBoxTransactionEndRecord();
			checked
			{
				blackBoxTransactionEndRecord.Duration = (ulong)_stopwatch.ElapsedMilliseconds;
				BlackBoxTransactionEndRecord item = blackBoxTransactionEndRecord;
				if (_verbosity != BlackBoxVerbosity.None)
				{
					_records.Add(item);
				}
				List<BlackBoxRecord> records = _records;
				_records = null;
				ulong num = _maxLengthInBytes;
				List<BlackBoxRecord> list = new List<BlackBoxRecord>();
				records.Reverse();
				foreach (BlackBoxRecord item2 in records)
				{
					ulong serializedSize = CobaltSerializable.GetSerializedSize(item2);
					if (serializedSize <= num)
					{
						num -= serializedSize;
						list.Add(item2);
						continue;
					}
					break;
				}
				list.Reverse();
				return new BlackBox(list, _verbosity, _maxLengthInBytes, TransactionNumber);
			}
		}
	}

	public class BlackBoxRootElement : SerializationElementAuto
	{
		public BlackBoxVerbosity Verbosity { get; set; }

		public ulong MaxLengthInBytes { get; set; }

		public ulong TotalTransactions { get; set; }

		public List<BlackBoxRecord> _records { get; set; }

		public static BlackBoxRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxRootElement blackBoxRootElement = new BlackBoxRootElement();
			blackBoxRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxRootElement;
		}

		public static BlackBoxRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxRootElement blackBoxRootElement = new BlackBoxRootElement();
			blackBoxRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxRootElement;
		}

		public static BlackBoxRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxRootElement blackBoxRootElement = new BlackBoxRootElement();
			blackBoxRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxRootElement;
		}

		public static BlackBoxRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxRootElement blackBoxRootElement = new BlackBoxRootElement();
			blackBoxRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxRootElement;
		}

		public static BlackBoxRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxRootElement blackBoxRootElement = new BlackBoxRootElement();
			blackBoxRootElement.ReadFromReader(reader);
			return blackBoxRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			Verbosity = (BlackBoxVerbosity)UInt32BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				MaxLengthInBytes = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					TotalTransactions = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)Verbosity);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MaxLengthInBytes);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalTransactions);
			if (_records == null)
			{
				return;
			}
			foreach (BlackBoxRecord record in _records)
			{
				record.Serialize(writer, 1);
			}
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)Verbosity));
					num += UInt64BinarySerializer.GetBinarySerializedSize(MaxLengthInBytes);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(TotalTransactions);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 1)
				{
					if (_records == null)
					{
						_records = new List<BlackBoxRecord>();
					}
					BlackBoxRecord blackBoxRecord = BlackBoxRecord.Deserialize(serializationReader);
					if (blackBoxRecord != null)
					{
						_records.Add(blackBoxRecord);
					}
				}
			}
		}

		public override Type GetElementType(int childElementId, bool throwIfNotFound)
		{
			if (childElementId == 1)
			{
				return typeof(DelayLoadedSerializationElement);
			}
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}

		public override int GetElementId(Type childElementType, bool throwIfNotFound)
		{
			if (childElementType == typeof(DelayLoadedSerializationElement))
			{
				return 1;
			}
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return -1;
		}
	}

	public const ulong DefaultMaxLength = 4096uL;

	public static BlackBox Empty = new BlackBox();

	private List<BlackBoxRecord> _records;

	public IList<BlackBoxRecord> Records => _records.AsReadOnly();

	public BlackBoxVerbosity Verbosity { get; private set; }

	public ulong MaxLengthInBytes { get; private set; }

	public ulong TotalTransactions { get; private set; }

	public FormattedString DiagnosticDumpName => "Black Box";

	public string GenerateTextDump()
	{
		MultiLineStringDiagnosticDumpWriter multiLineStringDiagnosticDumpWriter = new MultiLineStringDiagnosticDumpWriter();
		multiLineStringDiagnosticDumpWriter.WriteObject("BlackBox", this);
		return multiLineStringDiagnosticDumpWriter.ToString();
	}

	private BlackBox()
	{
		_records = new List<BlackBoxRecord>(0);
		Verbosity = BlackBoxVerbosity.Nil;
		MaxLengthInBytes = 4096uL;
	}

	private BlackBox(List<BlackBoxRecord> records, BlackBoxVerbosity verbosity, ulong maxLengthInBytes, ulong totalTransactions)
	{
		if (records == null)
		{
			throw new ArgumentNullException();
		}
		_records = records;
		Verbosity = verbosity;
		MaxLengthInBytes = ((maxLengthInBytes != 0) ? maxLengthInBytes : 4096);
		TotalTransactions = totalTransactions;
	}

	private void AfterDeserializeConstructor()
	{
		_records = _records ?? new List<BlackBoxRecord>(0);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Transaction Count", TotalTransactions);
		diagnosticDumpTable.AddRow("Verbosity", Verbosity);
		diagnosticDumpTable.AddRow("Current Length", new ByteSize(CobaltSerializable.GetSerializedSize(this)));
		diagnosticDumpTable.AddRow("Max Length", new ByteSize(MaxLengthInBytes));
		diagnosticDumpTable.AddRow("# Records", _records.Count);
		diagnosticDumpTable.AddRow("Transactions", BlackBoxTransaction.GetTransactions(_records));
		return diagnosticDumpTable;
	}

	public static BlackBox Deserialize(SerializationReader reader)
	{
		BlackBoxRootElement element = BlackBoxRootElement.Deserialize(reader);
		return new BlackBox(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxRootElement
		{
			Verbosity = Verbosity,
			MaxLengthInBytes = MaxLengthInBytes,
			TotalTransactions = TotalTransactions,
			_records = _records
		}, idOfRootElement);
	}

	protected BlackBox(BlackBoxRootElement element)
	{
		Verbosity = element.Verbosity;
		MaxLengthInBytes = element.MaxLengthInBytes;
		TotalTransactions = element.TotalTransactions;
		_records = element._records;
		AfterDeserializeConstructor();
	}
}
