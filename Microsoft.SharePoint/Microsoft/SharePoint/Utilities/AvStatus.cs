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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010C9 RID: 4297
	internal class AvStatus
	{
		// Token: 0x0600AD16 RID: 44310 RVA: 0x00458E7C File Offset: 0x0045707C
		public AvStatus(int currentSignature, byte[] currentStatus)
			: this(currentSignature, currentStatus, null, null)
		{
		}

		// Token: 0x0600AD17 RID: 44311 RVA: 0x00458E88 File Offset: 0x00457088
		public AvStatus(int currentSignature, byte[] currentStatus, SPFile spFile)
			: this(currentSignature, currentStatus, spFile, null)
		{
		}

		// Token: 0x0600AD18 RID: 44312 RVA: 0x00458E94 File Offset: 0x00457094
		public AvStatus(int currentSignature, byte[] currentStatus, SPWeb web)
			: this(currentSignature, currentStatus, null, web)
		{
		}

		// Token: 0x0600AD19 RID: 44313 RVA: 0x00458EA0 File Offset: 0x004570A0
		public AvStatus(int currentSignature, byte[] currentStatus, SPFile spFile, SPWeb web)
		{
			this._currentSignature = currentSignature;
			this._dataElementAvSignature = new Dictionary<DataElementId, int>();
			this._avStatus = AvStatus.Deserialize(currentStatus, out this._overallStatus, out this._overallMessage, out this._infectionInfo, this._dataElementAvSignature);
			if (!this._avStatus.ContainsKey(this._currentSignature))
			{
				this._avStatus[this._currentSignature] = new Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>();
			}
			this._spFile = spFile;
			this._web = web;
		}

		// Token: 0x17003458 RID: 13400
		// (get) Token: 0x0600AD1A RID: 44314 RVA: 0x00458F21 File Offset: 0x00457121
		public int CurrentSignature
		{
			get
			{
				return this._currentSignature;
			}
		}

		// Token: 0x17003459 RID: 13401
		// (get) Token: 0x0600AD1B RID: 44315 RVA: 0x00458F29 File Offset: 0x00457129
		public SPVirusCheckStatus OverallStatus
		{
			get
			{
				return this._overallStatus;
			}
		}

		// Token: 0x1700345A RID: 13402
		// (get) Token: 0x0600AD1C RID: 44316 RVA: 0x00458F31 File Offset: 0x00457131
		public string OverallMessage
		{
			get
			{
				return this._overallMessage;
			}
		}

		// Token: 0x1700345B RID: 13403
		// (get) Token: 0x0600AD1D RID: 44317 RVA: 0x00458F39 File Offset: 0x00457139
		// (set) Token: 0x0600AD1E RID: 44318 RVA: 0x00458F41 File Offset: 0x00457141
		public bool HaveUpdate { get; private set; }

		// Token: 0x1700345C RID: 13404
		// (get) Token: 0x0600AD1F RID: 44319 RVA: 0x00458F4A File Offset: 0x0045714A
		// (set) Token: 0x0600AD20 RID: 44320 RVA: 0x00458F52 File Offset: 0x00457152
		public bool HaveNonODBUpdate { get; private set; }

		// Token: 0x0600AD21 RID: 44321 RVA: 0x00458F5C File Offset: 0x0045715C
		public void Scan(DataElementId id, Bytes data, bool forUpload)
		{
			if (this._web == null)
			{
				throw new InvalidOperationException("Must supply a Web to use Scan().");
			}
			Log.Write(ComponentId.SharePointAvScanning, Log.Level.VerboseEx, "Scanning {0}, Length {1}", new object[] { id, data.Length });
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			SPAntivirusSettings.Scan(this._spFile, new LockBytesFromBytes(data), forUpload, out spvirusCheckStatus, out text);
			this.HaveUpdate = true;
			if (id == StsCellRequestProcessor.NonOdbContentId)
			{
				this.HaveNonODBUpdate = true;
			}
			this.Add(id, spvirusCheckStatus, text, forUpload);
		}

		// Token: 0x0600AD22 RID: 44322 RVA: 0x00458FE8 File Offset: 0x004571E8
		private void Add(DataElementId id, SPVirusCheckStatus status, string message, bool upload)
		{
			this._avStatus[this._currentSignature][id] = new Tuple<SPVirusCheckStatus, string>(status, message);
			this._dataElementAvSignature[id] = this._currentSignature;
			if (status == SPVirusCheckStatus.Clean)
			{
				return;
			}
			Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Found infected content: {0} {1}", new object[] { status, message });
			this._overallStatus = status;
			this._overallMessage = message;
			this._infectionInfo = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
				ULS.CorrelationGet()
			});
			if (this._spFile != null)
			{
				this.UpdateFileVirusInfo(upload);
			}
			this.Throw();
		}

		// Token: 0x0600AD23 RID: 44323 RVA: 0x004590B4 File Offset: 0x004572B4
		public void UpdateFileVirusInfo(bool upload)
		{
			if (this._spFile == null)
			{
				throw new InvalidOperationException("AvStatus wasn't initialized with SPFile.");
			}
			try
			{
				if (this.HaveUpdate)
				{
					byte[] array = this.PruneAndSerialize();
					this._spFile.UpdateVirusInfoCore(this._overallStatus, this._overallMessage, this._currentSignature, this._spFile.DocVersion, array);
					this.HaveUpdate = false;
				}
				if (upload && this.HaveNonODBUpdate)
				{
					this._spFile.Properties[AvStatus.TimeOfLastOneNoteNonODBAVScanOnUpload] = DateTime.UtcNow;
					this._spFile.Update();
				}
			}
			catch (Exception ex)
			{
				Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Failed to update the file's virus information. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600AD24 RID: 44324 RVA: 0x00459180 File Offset: 0x00457380
		public bool SignatureIsNotCurrent(DataElementId id)
		{
			return !this._dataElementAvSignature.ContainsKey(id) || this._dataElementAvSignature[id] != this._currentSignature;
		}

		// Token: 0x0600AD25 RID: 44325 RVA: 0x004591A9 File Offset: 0x004573A9
		public void ThrowIfInfected(DataElementId id)
		{
			if (this._avStatus[this._currentSignature].ContainsKey(id) && this._avStatus[this._currentSignature][id].Item1 != SPVirusCheckStatus.Clean)
			{
				this.Throw();
			}
		}

		// Token: 0x0600AD26 RID: 44326 RVA: 0x004591E8 File Offset: 0x004573E8
		private void Throw()
		{
			throw new SPException(this._overallMessage, SPAntivirusSettings.HResultFromStatus(this._overallStatus));
		}

		// Token: 0x0600AD27 RID: 44327 RVA: 0x00459228 File Offset: 0x00457428
		public byte[] PruneAndSerialize()
		{
			this._overallStatus = SPVirusCheckStatus.Clean;
			this._overallMessage = "";
			Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>> value = this._avStatus.FirstOrDefault<KeyValuePair<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>>>((KeyValuePair<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> x) => x.Key == this._currentSignature).Value;
			if (value != null)
			{
				Tuple<SPVirusCheckStatus, string> value2 = value.FirstOrDefault<KeyValuePair<DataElementId, Tuple<SPVirusCheckStatus, string>>>((KeyValuePair<DataElementId, Tuple<SPVirusCheckStatus, string>> x) => x.Value.Item1 != SPVirusCheckStatus.Clean).Value;
				if (value2 != null)
				{
					this._overallStatus = value2.Item1;
					this._overallMessage = value2.Item2;
				}
			}
			byte[] array2;
			using (new PushIdNamespace(AvStatus.IdNamespace))
			{
				AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
				if (this._overallStatus != SPVirusCheckStatus.Clean)
				{
					Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Writing a found infection in VirusInfoEx. {0} {1}", new object[] { this._overallStatus, this._overallMessage });
				}
				AvStatus.AvStatusElement avStatusElement = new AvStatus.AvStatusElement
				{
					OverallStatus = (ulong)this._overallStatus,
					OverallMessage = this._overallMessage,
					InfectionInfo = this._infectionInfo
				};
				binarySerializationWriter.WriteStart(avStatusElement, 0);
				foreach (KeyValuePair<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> keyValuePair in this._avStatus)
				{
					if (keyValuePair.Key == this._currentSignature)
					{
						AvStatus.AvStatusForSignatureElement avStatusForSignatureElement = new AvStatus.AvStatusForSignatureElement
						{
							Signature = (ulong)((long)keyValuePair.Key)
						};
						binarySerializationWriter.WriteStart(avStatusForSignatureElement, 0);
						foreach (KeyValuePair<DataElementId, Tuple<SPVirusCheckStatus, string>> keyValuePair2 in keyValuePair.Value)
						{
							binarySerializationWriter.Write(new AvStatus.AvStatusForPieceElement
							{
								Id = keyValuePair2.Key,
								Status = (ulong)keyValuePair2.Value.Item1,
								Message = keyValuePair2.Value.Item2
							}, 0);
						}
						binarySerializationWriter.WriteEnd(avStatusForSignatureElement);
					}
				}
				binarySerializationWriter.WriteEnd(avStatusElement);
				binarySerializationWriter.Flush();
				Atom atom = atomBuilder.FinishBuild(null);
				byte[] array = new byte[atom.Length];
				int num = atom.ReadIfPossible(0L, array, 0, (int)atom.Length);
				if ((long)num != atom.Length)
				{
					throw new InvalidOperationException("Failed to serialize anti-virus status information.");
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x0600AD28 RID: 44328 RVA: 0x004594EC File Offset: 0x004576EC
		public static Dictionary<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> Deserialize(byte[] virusInfo, out SPVirusCheckStatus overallStatus, out string overallMessage, out string infectionInfo)
		{
			return AvStatus.Deserialize(virusInfo, out overallStatus, out overallMessage, out infectionInfo, null);
		}

		// Token: 0x0600AD29 RID: 44329 RVA: 0x004594F8 File Offset: 0x004576F8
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
			using (new PushIdNamespace(AvStatus.IdNamespace))
			{
				AvStatus.AvStatusElement avStatusElement = AvStatus.AvStatusElement.Read(atom, 0UL);
				overallStatus = (SPVirusCheckStatus)avStatusElement.OverallStatus;
				overallMessage = avStatusElement.OverallMessage;
				infectionInfo = avStatusElement.InfectionInfo;
				if (overallStatus != SPVirusCheckStatus.Clean)
				{
					Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "VirusInfoEx indicated we found infection: {0} {1}", new object[] { overallStatus, overallMessage });
				}
				foreach (SerializationElement serializationElement in avStatusElement.Children)
				{
					int num = (int)((AvStatus.AvStatusForSignatureElement)serializationElement).Signature;
					foreach (AvStatus.AvStatusForPieceElement avStatusForPieceElement in serializationElement.Children.Cast<AvStatus.AvStatusForPieceElement>())
					{
						if (dataElementSignatures != null)
						{
							dataElementSignatures[avStatusForPieceElement.Id] = num;
						}
						Tuple<SPVirusCheckStatus, string> tuple = new Tuple<SPVirusCheckStatus, string>((SPVirusCheckStatus)avStatusForPieceElement.Status, avStatusForPieceElement.Message);
						if (dictionary.ContainsKey(num))
						{
							dictionary[num][avStatusForPieceElement.Id] = tuple;
						}
						else
						{
							dictionary[num] = new Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>> { { avStatusForPieceElement.Id, tuple } };
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0400637D RID: 25469
		private static readonly IdNamespace IdNamespace = new IdNamespace
		{
			{
				typeof(AvStatus.AvStatusElement),
				1
			},
			{
				typeof(AvStatus.AvStatusForSignatureElement),
				2
			},
			{
				typeof(AvStatus.AvStatusForPieceElement),
				3
			}
		};

		// Token: 0x0400637E RID: 25470
		internal static readonly string TimeOfLastOneNoteNonODBAVScanOnUpload = "vti_TimeOfLastOneNoteNonODBAVScanOnUpload";

		// Token: 0x0400637F RID: 25471
		private readonly int _currentSignature;

		// Token: 0x04006380 RID: 25472
		private SPVirusCheckStatus _overallStatus;

		// Token: 0x04006381 RID: 25473
		private string _overallMessage;

		// Token: 0x04006382 RID: 25474
		private string _infectionInfo;

		// Token: 0x04006383 RID: 25475
		private Dictionary<int, Dictionary<DataElementId, Tuple<SPVirusCheckStatus, string>>> _avStatus;

		// Token: 0x04006384 RID: 25476
		private Dictionary<DataElementId, int> _dataElementAvSignature;

		// Token: 0x04006385 RID: 25477
		private readonly SPFile _spFile;

		// Token: 0x04006386 RID: 25478
		private readonly SPWeb _web;

		// Token: 0x020010CA RID: 4298
		private class AvStatusElement : SerializationElementManual
		{
			// Token: 0x0600AD2D RID: 44333 RVA: 0x00459720 File Offset: 0x00457920
			public static AvStatus.AvStatusElement Read(Atom atom, ulong offset = 0UL)
			{
				if (atom == null)
				{
					throw new ArgumentNullException();
				}
				CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom, offset, 4096);
				AvStatus.AvStatusElement avStatusElement = new AvStatus.AvStatusElement();
				avStatusElement.ReadFromReader(new BinarySerializationReader(cobaltBinaryReader));
				return avStatusElement;
			}

			// Token: 0x1700345D RID: 13405
			// (get) Token: 0x0600AD2E RID: 44334 RVA: 0x0045975B File Offset: 0x0045795B
			// (set) Token: 0x0600AD2F RID: 44335 RVA: 0x00459763 File Offset: 0x00457963
			public ulong OverallStatus { get; set; }

			// Token: 0x1700345E RID: 13406
			// (get) Token: 0x0600AD30 RID: 44336 RVA: 0x0045976C File Offset: 0x0045796C
			// (set) Token: 0x0600AD31 RID: 44337 RVA: 0x00459774 File Offset: 0x00457974
			public string OverallMessage { get; set; }

			// Token: 0x1700345F RID: 13407
			// (get) Token: 0x0600AD32 RID: 44338 RVA: 0x0045977D File Offset: 0x0045797D
			// (set) Token: 0x0600AD33 RID: 44339 RVA: 0x00459785 File Offset: 0x00457985
			public string InfectionInfo { get; set; }

			// Token: 0x0600AD34 RID: 44340 RVA: 0x00459790 File Offset: 0x00457990
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
				binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.OverallStatus);
				StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.OverallMessage);
				StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.InfectionInfo);
			}

			// Token: 0x0600AD35 RID: 44341 RVA: 0x004597E0 File Offset: 0x004579E0
			private ulong SizeItemGroup()
			{
				ulong num = 0UL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.OverallStatus);
				num += StringBinarySerializer.GetBinarySerializedSize(this.OverallMessage);
				return num + StringBinarySerializer.GetBinarySerializedSize(this.InfectionInfo);
			}

			// Token: 0x0600AD36 RID: 44342 RVA: 0x0045981C File Offset: 0x00457A1C
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
				if (groupId != 0)
				{
					return;
				}
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.OverallStatus = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.OverallMessage = StringBinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.InfectionInfo = StringBinarySerializer.ReadFromBinary(reader);
			}
		}

		// Token: 0x020010CB RID: 4299
		private class AvStatusForSignatureElement : SerializationElementManual
		{
			// Token: 0x17003460 RID: 13408
			// (get) Token: 0x0600AD38 RID: 44344 RVA: 0x0045987A File Offset: 0x00457A7A
			// (set) Token: 0x0600AD39 RID: 44345 RVA: 0x00459882 File Offset: 0x00457A82
			public ulong Signature { get; set; }

			// Token: 0x0600AD3A RID: 44346 RVA: 0x0045988B File Offset: 0x00457A8B
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
				binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.Signature);
			}

			// Token: 0x0600AD3B RID: 44347 RVA: 0x004598AC File Offset: 0x00457AAC
			private ulong SizeItemGroup()
			{
				ulong num = 0UL;
				return num + UInt64BinarySerializer.GetBinarySerializedSize(this.Signature);
			}

			// Token: 0x0600AD3C RID: 44348 RVA: 0x004598CC File Offset: 0x00457ACC
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
				if (groupId != 0)
				{
					return;
				}
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.Signature = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}

		// Token: 0x020010CC RID: 4300
		private class AvStatusForPieceElement : SerializationElementManual
		{
			// Token: 0x17003461 RID: 13409
			// (get) Token: 0x0600AD3E RID: 44350 RVA: 0x004598FE File Offset: 0x00457AFE
			// (set) Token: 0x0600AD3F RID: 44351 RVA: 0x00459906 File Offset: 0x00457B06
			public DataElementId Id { get; set; }

			// Token: 0x17003462 RID: 13410
			// (get) Token: 0x0600AD40 RID: 44352 RVA: 0x0045990F File Offset: 0x00457B0F
			// (set) Token: 0x0600AD41 RID: 44353 RVA: 0x00459917 File Offset: 0x00457B17
			public ulong Status { get; set; }

			// Token: 0x17003463 RID: 13411
			// (get) Token: 0x0600AD42 RID: 44354 RVA: 0x00459920 File Offset: 0x00457B20
			// (set) Token: 0x0600AD43 RID: 44355 RVA: 0x00459928 File Offset: 0x00457B28
			public string Message { get; set; }

			// Token: 0x0600AD44 RID: 44356 RVA: 0x00459934 File Offset: 0x00457B34
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
				binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
				DataElementId.WriteToBinary(binaryWriter.BinaryWriter, this.Id);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.Status);
				StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.Message);
			}

			// Token: 0x0600AD45 RID: 44357 RVA: 0x00459984 File Offset: 0x00457B84
			private ulong SizeItemGroup()
			{
				ulong num = 0UL;
				num += DataElementId.GetBinarySerializedSize(this.Id);
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.Status);
				return num + StringBinarySerializer.GetBinarySerializedSize(this.Message);
			}

			// Token: 0x0600AD46 RID: 44358 RVA: 0x004599C0 File Offset: 0x00457BC0
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
				if (groupId != 0)
				{
					return;
				}
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.Id = DataElementId.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.Status = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.Message = StringBinarySerializer.ReadFromBinary(reader);
			}
		}
	}
}
