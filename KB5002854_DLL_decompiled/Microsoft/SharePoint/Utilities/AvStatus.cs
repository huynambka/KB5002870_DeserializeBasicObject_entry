using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.Utilities;

internal class AvStatus
{
	private class AvStatusElement : SerializationElementManual
	{
		public ulong OverallStatus { get; set; }

		public string OverallMessage { get; set; }

		public string InfectionInfo { get; set; }

		public static AvStatusElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			AvStatusElement avStatusElement = new AvStatusElement();
			avStatusElement.ReadFromReader(new BinarySerializationReader(reader));
			return avStatusElement;
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup());
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, OverallStatus);
			StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, OverallMessage);
			StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, InfectionInfo);
		}

		private ulong SizeItemGroup()
		{
			ulong num = 0uL;
			num += UInt64BinarySerializer.GetBinarySerializedSize(OverallStatus);
			num += StringBinarySerializer.GetBinarySerializedSize(OverallMessage);
			return num + StringBinarySerializer.GetBinarySerializedSize(InfectionInfo);
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
		{
			if (groupId != 0 || reader.LogicalPosition >= positionEndOfAttributeGroup)
			{
				return;
			}
			OverallStatus = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfAttributeGroup)
			{
				OverallMessage = StringBinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfAttributeGroup)
				{
					InfectionInfo = StringBinarySerializer.ReadFromBinary(reader);
				}
			}
		}
	}

	private class AvStatusForSignatureElement : SerializationElementManual
	{
		public ulong Signature { get; set; }

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup());
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Signature);
		}

		private ulong SizeItemGroup()
		{
			ulong num = 0uL;
			return num + UInt64BinarySerializer.GetBinarySerializedSize(Signature);
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
		{
			if (groupId == 0 && reader.LogicalPosition < positionEndOfAttributeGroup)
			{
				Signature = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	private class AvStatusForPieceElement : SerializationElementManual
	{
		public DataElementId Id { get; set; }

		public ulong Status { get; set; }

		public string Message { get; set; }

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup());
			DataElementId.WriteToBinary(binaryWriter.BinaryWriter, Id);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Status);
			StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Message);
		}

		private ulong SizeItemGroup()
		{
			ulong num = 0uL;
			num += DataElementId.GetBinarySerializedSize(Id);
			num += UInt64BinarySerializer.GetBinarySerializedSize(Status);
			return num + StringBinarySerializer.GetBinarySerializedSize(Message);
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
		{
			if (groupId != 0 || reader.LogicalPosition >= positionEndOfAttributeGroup)
			{
				return;
			}
			Id = DataElementId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfAttributeGroup)
			{
				Status = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfAttributeGroup)
				{
					Message = StringBinarySerializer.ReadFromBinary(reader);
				}
			}
		}
	}

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(AvStatusElement),
			1
		},
		{
			typeof(AvStatusForSignatureElement),
			2
		},
		{
			typeof(AvStatusForPieceElement),
			3
		}
	};

	internal static readonly string TimeOfLastOneNoteNonODBAVScanOnUpload = "vti_TimeOfLastOneNoteNonODBAVScanOnUpload";

	private readonly int _currentSignature;

	private SPVirusCheckStatus _overallStatus;

	private string _overallMessage;

	private string _infectionInfo;

	private Dictionary<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> _avStatus;

	private Dictionary<DataElementId, int> _dataElementAvSignature;

	private readonly SPFile _spFile;

	private readonly SPWeb _web;

	public int CurrentSignature => _currentSignature;

	public SPVirusCheckStatus OverallStatus => _overallStatus;

	public string OverallMessage => _overallMessage;

	public bool HaveUpdate { get; private set; }

	public bool HaveNonODBUpdate { get; private set; }

	public AvStatus(int currentSignature, byte[] currentStatus)
		: this(currentSignature, currentStatus, null, null)
	{
	}

	public AvStatus(int currentSignature, byte[] currentStatus, SPFile spFile)
		: this(currentSignature, currentStatus, spFile, null)
	{
	}

	public AvStatus(int currentSignature, byte[] currentStatus, SPWeb web)
		: this(currentSignature, currentStatus, null, web)
	{
	}

	public AvStatus(int currentSignature, byte[] currentStatus, SPFile spFile, SPWeb web)
	{
		_currentSignature = currentSignature;
		_dataElementAvSignature = new Dictionary<DataElementId, int>();
		_avStatus = Deserialize(currentStatus, out _overallStatus, out _overallMessage, out _infectionInfo, _dataElementAvSignature);
		if (!_avStatus.ContainsKey(_currentSignature))
		{
			_avStatus[_currentSignature] = new Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>();
		}
		_spFile = spFile;
		_web = web;
	}

	public void Scan(DataElementId id, Bytes data, bool forUpload)
	{
		if (_web == null)
		{
			throw new InvalidOperationException("Must supply a Web to use Scan().");
		}
		Log.Write(ComponentId.SharePointAvScanning, Log.Level.VerboseEx, "Scanning {0}, Length {1}", id, data.Length);
		SPAntivirusSettings.Scan(_spFile, new LockBytesFromBytes(data), forUpload, out var status, out var message);
		HaveUpdate = true;
		if (id == StsCellRequestProcessor.NonOdbContentId)
		{
			HaveNonODBUpdate = true;
		}
		Add(id, status, message, forUpload);
	}

	private void Add(DataElementId id, SPVirusCheckStatus status, string message, bool upload)
	{
		_avStatus[_currentSignature][id] = new Tuple<SPVirusCheckStatus, string>(status, message);
		_dataElementAvSignature[id] = _currentSignature;
		if (status != SPVirusCheckStatus.Clean)
		{
			Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Found infected content: {0} {1}", status, message);
			_overallStatus = status;
			_overallMessage = message;
			_infectionInfo = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
				ULS.CorrelationGet()
			});
			if (_spFile != null)
			{
				UpdateFileVirusInfo(upload);
			}
			Throw();
		}
	}

	public void UpdateFileVirusInfo(bool upload)
	{
		if (_spFile == null)
		{
			throw new InvalidOperationException("AvStatus wasn't initialized with SPFile.");
		}
		try
		{
			if (HaveUpdate)
			{
				byte[] virusInfoEx = PruneAndSerialize();
				_spFile.UpdateVirusInfoCore(_overallStatus, _overallMessage, _currentSignature, _spFile.DocVersion, virusInfoEx);
				HaveUpdate = false;
			}
			if (upload && HaveNonODBUpdate)
			{
				_spFile.Properties[TimeOfLastOneNoteNonODBAVScanOnUpload] = DateTime.UtcNow;
				_spFile.Update();
			}
		}
		catch (Exception ex)
		{
			Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Failed to update the file's virus information. {0}", ex.ToString());
		}
	}

	public bool SignatureIsNotCurrent(DataElementId id)
	{
		if (_dataElementAvSignature.ContainsKey(id))
		{
			return _dataElementAvSignature[id] != _currentSignature;
		}
		return true;
	}

	public void ThrowIfInfected(DataElementId id)
	{
		if (_avStatus[_currentSignature].ContainsKey(id) && _avStatus[_currentSignature][id].Item1 != SPVirusCheckStatus.Clean)
		{
			Throw();
		}
	}

	private void Throw()
	{
		throw new SPException(_overallMessage, SPAntivirusSettings.HResultFromStatus(_overallStatus));
	}

	public byte[] PruneAndSerialize()
	{
		_overallStatus = SPVirusCheckStatus.Clean;
		_overallMessage = "";
		Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>> value = _avStatus.FirstOrDefault((KeyValuePair<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> x) => x.Key == _currentSignature).Value;
		if (value != null)
		{
			Tuple<SPVirusCheckStatus, string> value2 = value.FirstOrDefault((KeyValuePair<DataElementId, Tuple<SPVirusCheckStatus, string>> x) => x.Value.Item1 != SPVirusCheckStatus.Clean).Value;
			if (value2 != null)
			{
				_overallStatus = value2.Item1;
				_overallMessage = value2.Item2;
			}
		}
		using (new PushIdNamespace(IdNamespace))
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
			if (_overallStatus != SPVirusCheckStatus.Clean)
			{
				Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Writing a found infection in VirusInfoEx. {0} {1}", _overallStatus, _overallMessage);
			}
			AvStatusElement avStatusElement = new AvStatusElement();
			avStatusElement.OverallStatus = (ulong)_overallStatus;
			avStatusElement.OverallMessage = _overallMessage;
			avStatusElement.InfectionInfo = _infectionInfo;
			AvStatusElement element = avStatusElement;
			binarySerializationWriter.WriteStart(element);
			foreach (KeyValuePair<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> item in _avStatus)
			{
				if (item.Key != _currentSignature)
				{
					continue;
				}
				AvStatusForSignatureElement avStatusForSignatureElement = new AvStatusForSignatureElement();
				avStatusForSignatureElement.Signature = (ulong)item.Key;
				AvStatusForSignatureElement element2 = avStatusForSignatureElement;
				binarySerializationWriter.WriteStart(element2);
				foreach (KeyValuePair<DataElementId, Tuple<SPVirusCheckStatus, string>> item2 in item.Value)
				{
					binarySerializationWriter.Write(new AvStatusForPieceElement
					{
						Id = item2.Key,
						Status = (ulong)item2.Value.Item1,
						Message = item2.Value.Item2
					});
				}
				binarySerializationWriter.WriteEnd(element2);
			}
			binarySerializationWriter.WriteEnd(element);
			binarySerializationWriter.Flush();
			Atom atom = atomBuilder.FinishBuild();
			byte[] array = new byte[atom.Length];
			int num = atom.ReadIfPossible(0L, array, 0, (int)atom.Length);
			if (num != atom.Length)
			{
				throw new InvalidOperationException("Failed to serialize anti-virus status information.");
			}
			return array;
		}
	}

	public static Dictionary<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> Deserialize(byte[] virusInfo, out SPVirusCheckStatus overallStatus, out string overallMessage, out string infectionInfo)
	{
		return Deserialize(virusInfo, out overallStatus, out overallMessage, out infectionInfo, null);
	}

	public static Dictionary<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> Deserialize(byte[] virusInfo, out SPVirusCheckStatus overallStatus, out string overallMessage, out string infectionInfo, Dictionary<DataElementId, int> dataElementSignatures)
	{
		overallStatus = SPVirusCheckStatus.Clean;
		overallMessage = "";
		infectionInfo = "";
		Dictionary<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> dictionary = new Dictionary<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>>();
		if (virusInfo == null || virusInfo.Length == 0)
		{
			return dictionary;
		}
		Atom atom = Atom.CreateFromArray(virusInfo);
		using (new PushIdNamespace(IdNamespace))
		{
			AvStatusElement avStatusElement = AvStatusElement.Read(atom, 0uL);
			overallStatus = (SPVirusCheckStatus)avStatusElement.OverallStatus;
			overallMessage = avStatusElement.OverallMessage;
			infectionInfo = avStatusElement.InfectionInfo;
			if (overallStatus != SPVirusCheckStatus.Clean)
			{
				Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "VirusInfoEx indicated we found infection: {0} {1}", overallStatus, overallMessage);
			}
			foreach (SerializationElement child in avStatusElement.Children)
			{
				int num = (int)((AvStatusForSignatureElement)child).Signature;
				foreach (AvStatusForPieceElement item in child.Children.Cast<AvStatusForPieceElement>())
				{
					if (dataElementSignatures != null)
					{
						dataElementSignatures[item.Id] = num;
					}
					Tuple<SPVirusCheckStatus, string> value = new Tuple<SPVirusCheckStatus, string>((SPVirusCheckStatus)item.Status, item.Message);
					if (dictionary.ContainsKey(num))
					{
						dictionary[num][item.Id] = value;
						continue;
					}
					dictionary[num] = new Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>> { { item.Id, value } };
				}
			}
			return dictionary;
		}
	}
}
