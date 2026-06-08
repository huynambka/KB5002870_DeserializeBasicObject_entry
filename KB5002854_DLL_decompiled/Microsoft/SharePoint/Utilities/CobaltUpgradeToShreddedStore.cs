using System;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.Utilities;

internal class CobaltUpgradeToShreddedStore
{
	private class UpgradeTelemetry
	{
		private class SerializedUpgradeTelemetryBlobElement : SerializationElementManual
		{
			public ulong LastUpgradeAttemptUtcTicks { get; set; }

			public ulong LastFailedAttemptUtcTicks { get; set; }

			public ulong CountOfFailedAttempts { get; set; }

			public Atom PreUpgradeKnowledge { get; set; }

			public Atom PostUpgradeKnowledge { get; set; }

			public ulong NonRetryableError { get; set; }

			public static SerializedUpgradeTelemetryBlobElement Read(Atom atom, ulong offset = 0uL)
			{
				if (atom == null)
				{
					throw new ArgumentNullException();
				}
				CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
				SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = new SerializedUpgradeTelemetryBlobElement();
				serializedUpgradeTelemetryBlobElement.ReadFromReader(new BinarySerializationReader(reader));
				return serializedUpgradeTelemetryBlobElement;
			}

			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
				binaryWriter.WriteBeginItemGroup(0, SizeItemGroup());
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastUpgradeAttemptUtcTicks);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastFailedAttemptUtcTicks);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfFailedAttempts);
				Atom.WriteToBinary(binaryWriter.BinaryWriter, PreUpgradeKnowledge);
				Atom.WriteToBinary(binaryWriter.BinaryWriter, PostUpgradeKnowledge);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NonRetryableError);
			}

			private ulong SizeItemGroup()
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(LastUpgradeAttemptUtcTicks);
				num += UInt64BinarySerializer.GetBinarySerializedSize(LastFailedAttemptUtcTicks);
				num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfFailedAttempts);
				num += Atom.GetBinarySerializedSize(PreUpgradeKnowledge);
				num += Atom.GetBinarySerializedSize(PostUpgradeKnowledge);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(NonRetryableError);
			}

			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
				if (groupId != 0 || reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				LastUpgradeAttemptUtcTicks = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				LastFailedAttemptUtcTicks = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				CountOfFailedAttempts = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				PreUpgradeKnowledge = Atom.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfAttributeGroup)
				{
					PostUpgradeKnowledge = Atom.ReadFromBinary(reader);
					if (reader.LogicalPosition < positionEndOfAttributeGroup)
					{
						NonRetryableError = UInt64BinarySerializer.ReadFromBinary(reader);
					}
				}
			}
		}

		private const ulong OneNoteUpgradeTelemetryBlobId = 1uL;

		public static readonly Knowledge VersionKnowledgePostFileSchemaUpgrade = InitializeKnowledgeWithExtendedGuid(SPStaticGuids.VersionIdPostFileSchemaUpgrade);

		public static readonly Knowledge VersionKnowledgePostBlobStoreUpgrade = InitializeKnowledgeWithExtendedGuid(SPStaticGuids.VersionIdPostBlobStoreUpgrade);

		private static readonly IdNamespace IdNamespace = new IdNamespace { 
		{
			typeof(SerializedUpgradeTelemetryBlobElement),
			1
		} };

		private bool _initialized;

		private SPFile _spFile;

		private DisposalEscrow _escrow;

		public ulong LastUpgradeAttemptUtcTicks { get; set; }

		public double UpgradeDurationInMilliseconds { get; set; }

		public ulong LastFailedAttemptUtcTicks { get; set; }

		public ulong CountOfFailedAttempts { get; set; }

		public ulong NonRetryableError { get; set; }

		public Knowledge PreUpgradeKnowledge { get; set; }

		public Knowledge PostUpgradeKnowledge { get; set; }

		public bool UpgradeSucceeded { get; set; }

		private static Knowledge InitializeKnowledgeWithExtendedGuid(ExtendedGuid eguid)
		{
			OpaqueKnowledge.Builder builder = new OpaqueKnowledge.Builder();
			builder.SetData(eguid, Atom.Empty);
			return new Knowledge(builder.FinishBuild());
		}

		public UpgradeTelemetry(SPFile file, DisposalEscrow escrow, bool isNew = false)
		{
			_spFile = file;
			_escrow = escrow;
			Load(isNew);
		}

		public UpgradeTelemetry(SPFile file, UpgradeTelemetry source, DisposalEscrow escrow)
		{
			if (source == null)
			{
				Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Error, "Can't clone from a null telemetry source.");
				throw new InvalidOperationException();
			}
			_spFile = file;
			_escrow = escrow;
			LastUpgradeAttemptUtcTicks = source.LastUpgradeAttemptUtcTicks;
			UpgradeDurationInMilliseconds = source.UpgradeDurationInMilliseconds;
			LastFailedAttemptUtcTicks = source.LastFailedAttemptUtcTicks;
			CountOfFailedAttempts = source.CountOfFailedAttempts;
			NonRetryableError = source.NonRetryableError;
			PreUpgradeKnowledge = source.PreUpgradeKnowledge;
			PostUpgradeKnowledge = source.PostUpgradeKnowledge;
			UpgradeSucceeded = source.UpgradeSucceeded;
			_initialized = true;
		}

		private void Load(bool isNew)
		{
			if (isNew)
			{
				_initialized = true;
				return;
			}
			try
			{
				HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery();
				blobQuery.HostBlobId = 1uL;
				HostBlobStore.BlobQuery blobQuery2 = blobQuery;
				GetHostBlobStore().ExecuteQuery(blobQuery2);
				if (blobQuery2.QueriedBlob == null)
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "No upgrade telemetry data found.");
					PreUpgradeKnowledge = null;
					PostUpgradeKnowledge = null;
				}
				else
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Found upgrade telemetry data.");
					using (new PushIdNamespace(IdNamespace))
					{
						SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = SerializedUpgradeTelemetryBlobElement.Read(blobQuery2.QueriedBlob.Data, 0uL);
						LastUpgradeAttemptUtcTicks = LastUpgradeAttemptUtcTicks;
						LastFailedAttemptUtcTicks = serializedUpgradeTelemetryBlobElement.LastFailedAttemptUtcTicks;
						CountOfFailedAttempts = serializedUpgradeTelemetryBlobElement.CountOfFailedAttempts;
						PreUpgradeKnowledge = DeserializeKnowledge(serializedUpgradeTelemetryBlobElement.PreUpgradeKnowledge);
						PostUpgradeKnowledge = DeserializeKnowledge(serializedUpgradeTelemetryBlobElement.PostUpgradeKnowledge);
						NonRetryableError = serializedUpgradeTelemetryBlobElement.NonRetryableError;
					}
				}
				_initialized = true;
			}
			catch (Exception ex)
			{
				Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Info, "Failed to load upgrade telemetry data with exception {0}.", ex.ToString());
				_initialized = false;
			}
		}

		public void Save()
		{
			if (!_initialized)
			{
				return;
			}
			try
			{
				using (new PushIdNamespace(IdNamespace))
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Saving upgrade telemetry data.");
					AtomBuilder atomBuilder = new AtomBuilder();
					BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
					SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = new SerializedUpgradeTelemetryBlobElement();
					serializedUpgradeTelemetryBlobElement.LastUpgradeAttemptUtcTicks = LastUpgradeAttemptUtcTicks;
					serializedUpgradeTelemetryBlobElement.LastFailedAttemptUtcTicks = LastFailedAttemptUtcTicks;
					serializedUpgradeTelemetryBlobElement.CountOfFailedAttempts = CountOfFailedAttempts;
					serializedUpgradeTelemetryBlobElement.PreUpgradeKnowledge = SerializeKnowledge(PreUpgradeKnowledge);
					serializedUpgradeTelemetryBlobElement.PostUpgradeKnowledge = SerializeKnowledge(PostUpgradeKnowledge);
					serializedUpgradeTelemetryBlobElement.NonRetryableError = NonRetryableError;
					SerializedUpgradeTelemetryBlobElement element = serializedUpgradeTelemetryBlobElement;
					binarySerializationWriter.WriteStart(element);
					binarySerializationWriter.WriteEnd(element);
					binarySerializationWriter.Flush();
					HostBlobStore.Update update = GetHostBlobStore().CreateUpdate();
					update.PutBlob(1uL, atomBuilder.FinishBuild(), BlobChangeFrequency.Infrequent);
					update.Commit();
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Successfully saved upgrade telemetry data.");
				}
			}
			catch (Exception ex)
			{
				Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Failed to save upgrade telemetry data. {0}", ex.ToString());
			}
			finally
			{
				_initialized = false;
			}
		}

		private HostBlobStore GetHostBlobStore()
		{
			using SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(PartitionDefinition.Telemetry.SqlId, _spFile.Web.Site.ContentDatabase.Id);
			return new SPFileStreamHostBlobStore(sPFileStreamManager.CreateStoreForDoc(_spFile), _escrow, new SPFileStreamHostBlobStore.Config
			{
				AllowInterleavedPuts = true
			});
		}

		private Atom SerializeKnowledge(Knowledge knowledge)
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			StreamObjectWriter streamObjectWriter = new StreamObjectWriter(atomBuilder);
			BinaryKnowledgeSerializer.Serialize(knowledge, streamObjectWriter);
			return atomBuilder.FinishBuild();
		}

		private Knowledge DeserializeKnowledge(Atom knowledgeAtom)
		{
			StreamObjectParser parser = new StreamObjectParser(knowledgeAtom, 16u);
			return BinaryKnowledgeSerializer.Deserialize(parser);
		}
	}

	private const uint onenoteUpgradeLockTimeoutInMinutes = 30u;

	internal static bool IsFileSchemaCurrent(SPFile spFile, out bool isVirtual)
	{
		return IsFileSchemaCurrent(spFile.Name, spFile.StreamSchema.GetCobaltFileSchema(), spFile.StreamSchema.GetCellSchemaIsGenericFda(), out isVirtual);
	}

	internal static bool IsFileSchemaCurrent(string name, CobaltFilePartition.Schema fileSchema, bool isGenericFda, out bool isVirtual)
	{
		isVirtual = false;
		switch (fileSchema)
		{
		case CobaltFilePartition.Schema.Unknown:
		case CobaltFilePartition.Schema.StreamBlobVirtual:
			isVirtual = true;
			return false;
		case CobaltFilePartition.Schema.ShreddedCobalt:
			if (CobaltUtils.IsOneNoteFileType(name))
			{
				if (!isGenericFda)
				{
					return true;
				}
				break;
			}
			return true;
		}
		return false;
	}

	internal static void Upgrade(SPFile spFile)
	{
		using DisposalEscrow disposalEscrow = new DisposalEscrow();
		SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(PartitionDefinition.Content.SqlId, spFile.Web.Site.ContentDatabase.Id);
		disposalEscrow.Add(sPFileStreamManager);
		SPOpenBinaryOptions openOptions = SPOpenBinaryOptions.None;
		spFile.OpenBinaryStream(openOptions, null, sPFileStreamManager, out var _, out var _);
		disposalEscrow.Add(new DisposableLockBytes(sPFileStreamManager.GetInputStream()));
		SPFileStreamHostBlobStore sPFileStreamHostBlobStore = new SPFileStreamHostBlobStore(sPFileStreamManager.GetStoreFromInputLockBytes(), disposalEscrow);
		SPCobaltFilePartitionPullCommitWrapper sPCobaltFilePartitionPullCommitWrapper = new SPCobaltFilePartitionPullCommitWrapper(deferredAccess: false, disposalEscrow);
		IntegrationUtils.ConfigureCobaltFilePartition(sPCobaltFilePartitionPullCommitWrapper, sPFileStreamHostBlobStore, sPFileStreamHostBlobStore, null, sPFileStreamHostBlobStore.SourceFileSchema, newFile: false, spFile.NewDocId, true, null, CobaltFilePartition.FileDataExclusion.NoExclusion, null, notPersistChangeToMainStore: false, computeDataHashes: true);
		sPCobaltFilePartitionPullCommitWrapper.ConvertToSchema(CobaltFilePartition.Schema.ShreddedCobalt);
		SaveUpgradedFile(sPCobaltFilePartitionPullCommitWrapper, spFile, disposalEscrow);
		spFile.Dirty();
	}

	private static void SaveUpgradedFile(SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition, SPFile file, DisposalEscrow disposalEscrow)
	{
		byte partition = file.FileFragmentManager.GetFileFragmentPartition(SPFileFragmentManager.s_Partition0.ToString("D")).privateToByte();
		SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(partition, initedFromNativeCode: false, HostBlobStoreSchema.RtmTagging, file.Web.Site.ContentDatabase.Id);
		disposalEscrow.Add(sPFileStreamManager);
		CobaltStream inputCobaltStream = new CobaltStream(cobaltFilePartition, sPFileStreamManager.UserAgent);
		sPFileStreamManager.SetInputCobaltStream(inputCobaltStream);
		try
		{
			file.UndirtyStream(sPFileStreamManager);
		}
		catch (Exception innerException)
		{
			throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, "Saving to new file schema failed."), innerException);
		}
		Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Deleting FFM.");
		file.SaveFFM(null, 0, 0, failIfExists: false, null, null);
	}
}
