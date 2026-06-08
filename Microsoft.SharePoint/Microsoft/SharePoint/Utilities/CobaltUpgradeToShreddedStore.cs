using System;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BlobStorage;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010F0 RID: 4336
	internal class CobaltUpgradeToShreddedStore
	{
		// Token: 0x0600AE5F RID: 44639 RVA: 0x00460A58 File Offset: 0x0045EC58
		internal static bool IsFileSchemaCurrent(SPFile spFile, out bool isVirtual)
		{
			return CobaltUpgradeToShreddedStore.IsFileSchemaCurrent(spFile.Name, spFile.StreamSchema.GetCobaltFileSchema(), spFile.StreamSchema.GetCellSchemaIsGenericFda(), out isVirtual);
		}

		// Token: 0x0600AE60 RID: 44640 RVA: 0x00460A7C File Offset: 0x0045EC7C
		internal static bool IsFileSchemaCurrent(string name, CobaltFilePartition.Schema fileSchema, bool isGenericFda, out bool isVirtual)
		{
			isVirtual = false;
			if (fileSchema == CobaltFilePartition.Schema.Unknown || fileSchema == CobaltFilePartition.Schema.StreamBlobVirtual)
			{
				isVirtual = true;
				return false;
			}
			if (fileSchema == CobaltFilePartition.Schema.ShreddedCobalt)
			{
				if (!CobaltUtils.IsOneNoteFileType(name))
				{
					return true;
				}
				if (!isGenericFda)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600AE61 RID: 44641 RVA: 0x00460AA4 File Offset: 0x0045ECA4
		internal static void Upgrade(SPFile spFile)
		{
			using (DisposalEscrow disposalEscrow = new DisposalEscrow())
			{
				SPFileStreamManager spfileStreamManager = new SPFileStreamManager(PartitionDefinition.Content.SqlId, spFile.Web.Site.ContentDatabase.Id, null);
				disposalEscrow.Add(spfileStreamManager);
				SPOpenBinaryOptions spopenBinaryOptions = SPOpenBinaryOptions.None;
				string text;
				string text2;
				spFile.OpenBinaryStream(spopenBinaryOptions, null, spfileStreamManager, out text, out text2);
				disposalEscrow.Add(new DisposableLockBytes(spfileStreamManager.GetInputStream()));
				SPFileStreamHostBlobStore spfileStreamHostBlobStore = new SPFileStreamHostBlobStore(spfileStreamManager.GetStoreFromInputLockBytes(), disposalEscrow, null, null);
				SPCobaltFilePartitionPullCommitWrapper spcobaltFilePartitionPullCommitWrapper = new SPCobaltFilePartitionPullCommitWrapper(false, disposalEscrow);
				IntegrationUtils.ConfigureCobaltFilePartition(spcobaltFilePartitionPullCommitWrapper, spfileStreamHostBlobStore, spfileStreamHostBlobStore, null, spfileStreamHostBlobStore.SourceFileSchema, false, spFile.NewDocId, new bool?(true), null, CobaltFilePartition.FileDataExclusion.NoExclusion, null, false, true, null, null);
				spcobaltFilePartitionPullCommitWrapper.ConvertToSchema(CobaltFilePartition.Schema.ShreddedCobalt);
				CobaltUpgradeToShreddedStore.SaveUpgradedFile(spcobaltFilePartitionPullCommitWrapper, spFile, disposalEscrow);
				spFile.Dirty();
			}
		}

		// Token: 0x0600AE62 RID: 44642 RVA: 0x00460B8C File Offset: 0x0045ED8C
		private static void SaveUpgradedFile(SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition, SPFile file, DisposalEscrow disposalEscrow)
		{
			byte b = file.FileFragmentManager.GetFileFragmentPartition(SPFileFragmentManager.s_Partition0.ToString("D")).privateToByte();
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(b, false, new HostBlobStoreSchema?(HostBlobStoreSchema.RtmTagging), file.Web.Site.ContentDatabase.Id, null);
			disposalEscrow.Add(spfileStreamManager);
			CobaltStream cobaltStream = new CobaltStream(cobaltFilePartition, spfileStreamManager.UserAgent);
			spfileStreamManager.SetInputCobaltStream(cobaltStream);
			try
			{
				file.UndirtyStream(spfileStreamManager);
			}
			catch (Exception ex)
			{
				throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, "Saving to new file schema failed.", 0U), ex, 0U);
			}
			Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Deleting FFM.");
			file.SaveFFM(null, 0, 0, false, null, null);
		}

		// Token: 0x040063F0 RID: 25584
		private const uint onenoteUpgradeLockTimeoutInMinutes = 30U;

		// Token: 0x020010F1 RID: 4337
		private class UpgradeTelemetry
		{
			// Token: 0x0600AE64 RID: 44644 RVA: 0x00460C54 File Offset: 0x0045EE54
			private static Knowledge InitializeKnowledgeWithExtendedGuid(ExtendedGuid eguid)
			{
				OpaqueKnowledge.Builder builder = new OpaqueKnowledge.Builder();
				builder.SetData(eguid, Atom.Empty);
				return new Knowledge(new ContainedKnowledge[] { builder.FinishBuild() });
			}

			// Token: 0x0600AE65 RID: 44645 RVA: 0x00460C89 File Offset: 0x0045EE89
			public UpgradeTelemetry(SPFile file, DisposalEscrow escrow, bool isNew = false)
			{
				this._spFile = file;
				this._escrow = escrow;
				this.Load(isNew);
			}

			// Token: 0x0600AE66 RID: 44646 RVA: 0x00460CA8 File Offset: 0x0045EEA8
			public UpgradeTelemetry(SPFile file, CobaltUpgradeToShreddedStore.UpgradeTelemetry source, DisposalEscrow escrow)
			{
				if (source == null)
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Error, "Can't clone from a null telemetry source.");
					throw new InvalidOperationException();
				}
				this._spFile = file;
				this._escrow = escrow;
				this.LastUpgradeAttemptUtcTicks = source.LastUpgradeAttemptUtcTicks;
				this.UpgradeDurationInMilliseconds = source.UpgradeDurationInMilliseconds;
				this.LastFailedAttemptUtcTicks = source.LastFailedAttemptUtcTicks;
				this.CountOfFailedAttempts = source.CountOfFailedAttempts;
				this.NonRetryableError = source.NonRetryableError;
				this.PreUpgradeKnowledge = source.PreUpgradeKnowledge;
				this.PostUpgradeKnowledge = source.PostUpgradeKnowledge;
				this.UpgradeSucceeded = source.UpgradeSucceeded;
				this._initialized = true;
			}

			// Token: 0x0600AE67 RID: 44647 RVA: 0x00460D4C File Offset: 0x0045EF4C
			private void Load(bool isNew)
			{
				if (isNew)
				{
					this._initialized = true;
					return;
				}
				try
				{
					HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery
					{
						HostBlobId = 1UL
					};
					this.GetHostBlobStore().ExecuteQuery(new StoreQuery[] { blobQuery });
					if (blobQuery.QueriedBlob == null)
					{
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "No upgrade telemetry data found.");
						this.PreUpgradeKnowledge = null;
						this.PostUpgradeKnowledge = null;
					}
					else
					{
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Found upgrade telemetry data.");
						using (new PushIdNamespace(CobaltUpgradeToShreddedStore.UpgradeTelemetry.IdNamespace))
						{
							CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement.Read(blobQuery.QueriedBlob.Data, 0UL);
							this.LastUpgradeAttemptUtcTicks = this.LastUpgradeAttemptUtcTicks;
							this.LastFailedAttemptUtcTicks = serializedUpgradeTelemetryBlobElement.LastFailedAttemptUtcTicks;
							this.CountOfFailedAttempts = serializedUpgradeTelemetryBlobElement.CountOfFailedAttempts;
							this.PreUpgradeKnowledge = this.DeserializeKnowledge(serializedUpgradeTelemetryBlobElement.PreUpgradeKnowledge);
							this.PostUpgradeKnowledge = this.DeserializeKnowledge(serializedUpgradeTelemetryBlobElement.PostUpgradeKnowledge);
							this.NonRetryableError = serializedUpgradeTelemetryBlobElement.NonRetryableError;
						}
					}
					this._initialized = true;
				}
				catch (Exception ex)
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Info, "Failed to load upgrade telemetry data with exception {0}.", new object[] { ex.ToString() });
					this._initialized = false;
				}
			}

			// Token: 0x0600AE68 RID: 44648 RVA: 0x00460EA0 File Offset: 0x0045F0A0
			public void Save()
			{
				if (!this._initialized)
				{
					return;
				}
				try
				{
					using (new PushIdNamespace(CobaltUpgradeToShreddedStore.UpgradeTelemetry.IdNamespace))
					{
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Saving upgrade telemetry data.");
						AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
						BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
						CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = new CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement
						{
							LastUpgradeAttemptUtcTicks = this.LastUpgradeAttemptUtcTicks,
							LastFailedAttemptUtcTicks = this.LastFailedAttemptUtcTicks,
							CountOfFailedAttempts = this.CountOfFailedAttempts,
							PreUpgradeKnowledge = this.SerializeKnowledge(this.PreUpgradeKnowledge),
							PostUpgradeKnowledge = this.SerializeKnowledge(this.PostUpgradeKnowledge),
							NonRetryableError = this.NonRetryableError
						};
						binarySerializationWriter.WriteStart(serializedUpgradeTelemetryBlobElement, 0);
						binarySerializationWriter.WriteEnd(serializedUpgradeTelemetryBlobElement);
						binarySerializationWriter.Flush();
						HostBlobStore.Update update = this.GetHostBlobStore().CreateUpdate(null, null);
						update.PutBlob(1UL, atomBuilder.FinishBuild(null), BlobChangeFrequency.Infrequent, BlobTag.General);
						update.Commit();
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Successfully saved upgrade telemetry data.");
					}
				}
				catch (Exception ex)
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Failed to save upgrade telemetry data. {0}", new object[] { ex.ToString() });
				}
				finally
				{
					this._initialized = false;
				}
			}

			// Token: 0x0600AE69 RID: 44649 RVA: 0x00461028 File Offset: 0x0045F228
			private HostBlobStore GetHostBlobStore()
			{
				HostBlobStore hostBlobStore;
				using (SPFileStreamManager spfileStreamManager = new SPFileStreamManager(PartitionDefinition.Telemetry.SqlId, this._spFile.Web.Site.ContentDatabase.Id, null))
				{
					hostBlobStore = new SPFileStreamHostBlobStore(spfileStreamManager.CreateStoreForDoc(this._spFile, null), this._escrow, new SPFileStreamHostBlobStore.Config
					{
						AllowInterleavedPuts = true
					}, null);
				}
				return hostBlobStore;
			}

			// Token: 0x0600AE6A RID: 44650 RVA: 0x004610C0 File Offset: 0x0045F2C0
			private Atom SerializeKnowledge(Knowledge knowledge)
			{
				AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
				StreamObjectWriter streamObjectWriter = new StreamObjectWriter(atomBuilder);
				BinaryKnowledgeSerializer.Serialize(knowledge, streamObjectWriter);
				return atomBuilder.FinishBuild(null);
			}

			// Token: 0x0600AE6B RID: 44651 RVA: 0x004610F4 File Offset: 0x0045F2F4
			private Knowledge DeserializeKnowledge(Atom knowledgeAtom)
			{
				StreamObjectParser streamObjectParser = new StreamObjectParser(knowledgeAtom, 16U);
				return BinaryKnowledgeSerializer.Deserialize(streamObjectParser);
			}

			// Token: 0x170034B3 RID: 13491
			// (get) Token: 0x0600AE6C RID: 44652 RVA: 0x00461110 File Offset: 0x0045F310
			// (set) Token: 0x0600AE6D RID: 44653 RVA: 0x00461118 File Offset: 0x0045F318
			public ulong LastUpgradeAttemptUtcTicks { get; set; }

			// Token: 0x170034B4 RID: 13492
			// (get) Token: 0x0600AE6E RID: 44654 RVA: 0x00461121 File Offset: 0x0045F321
			// (set) Token: 0x0600AE6F RID: 44655 RVA: 0x00461129 File Offset: 0x0045F329
			public double UpgradeDurationInMilliseconds { get; set; }

			// Token: 0x170034B5 RID: 13493
			// (get) Token: 0x0600AE70 RID: 44656 RVA: 0x00461132 File Offset: 0x0045F332
			// (set) Token: 0x0600AE71 RID: 44657 RVA: 0x0046113A File Offset: 0x0045F33A
			public ulong LastFailedAttemptUtcTicks { get; set; }

			// Token: 0x170034B6 RID: 13494
			// (get) Token: 0x0600AE72 RID: 44658 RVA: 0x00461143 File Offset: 0x0045F343
			// (set) Token: 0x0600AE73 RID: 44659 RVA: 0x0046114B File Offset: 0x0045F34B
			public ulong CountOfFailedAttempts { get; set; }

			// Token: 0x170034B7 RID: 13495
			// (get) Token: 0x0600AE74 RID: 44660 RVA: 0x00461154 File Offset: 0x0045F354
			// (set) Token: 0x0600AE75 RID: 44661 RVA: 0x0046115C File Offset: 0x0045F35C
			public ulong NonRetryableError { get; set; }

			// Token: 0x170034B8 RID: 13496
			// (get) Token: 0x0600AE76 RID: 44662 RVA: 0x00461165 File Offset: 0x0045F365
			// (set) Token: 0x0600AE77 RID: 44663 RVA: 0x0046116D File Offset: 0x0045F36D
			public Knowledge PreUpgradeKnowledge { get; set; }

			// Token: 0x170034B9 RID: 13497
			// (get) Token: 0x0600AE78 RID: 44664 RVA: 0x00461176 File Offset: 0x0045F376
			// (set) Token: 0x0600AE79 RID: 44665 RVA: 0x0046117E File Offset: 0x0045F37E
			public Knowledge PostUpgradeKnowledge { get; set; }

			// Token: 0x170034BA RID: 13498
			// (get) Token: 0x0600AE7A RID: 44666 RVA: 0x00461187 File Offset: 0x0045F387
			// (set) Token: 0x0600AE7B RID: 44667 RVA: 0x0046118F File Offset: 0x0045F38F
			public bool UpgradeSucceeded { get; set; }

			// Token: 0x040063F1 RID: 25585
			private const ulong OneNoteUpgradeTelemetryBlobId = 1UL;

			// Token: 0x040063F2 RID: 25586
			public static readonly Knowledge VersionKnowledgePostFileSchemaUpgrade = CobaltUpgradeToShreddedStore.UpgradeTelemetry.InitializeKnowledgeWithExtendedGuid(SPStaticGuids.VersionIdPostFileSchemaUpgrade);

			// Token: 0x040063F3 RID: 25587
			public static readonly Knowledge VersionKnowledgePostBlobStoreUpgrade = CobaltUpgradeToShreddedStore.UpgradeTelemetry.InitializeKnowledgeWithExtendedGuid(SPStaticGuids.VersionIdPostBlobStoreUpgrade);

			// Token: 0x040063F4 RID: 25588
			private static readonly IdNamespace IdNamespace = new IdNamespace { 
			{
				typeof(CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement),
				1
			} };

			// Token: 0x040063F5 RID: 25589
			private bool _initialized;

			// Token: 0x040063F6 RID: 25590
			private SPFile _spFile;

			// Token: 0x040063F7 RID: 25591
			private DisposalEscrow _escrow;

			// Token: 0x020010F2 RID: 4338
			private class SerializedUpgradeTelemetryBlobElement : SerializationElementManual
			{
				// Token: 0x0600AE7D RID: 44669 RVA: 0x004611E0 File Offset: 0x0045F3E0
				public static CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement Read(Atom atom, ulong offset = 0UL)
				{
					if (atom == null)
					{
						throw new ArgumentNullException();
					}
					CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom, offset, 4096);
					CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = new CobaltUpgradeToShreddedStore.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement();
					serializedUpgradeTelemetryBlobElement.ReadFromReader(new BinarySerializationReader(cobaltBinaryReader));
					return serializedUpgradeTelemetryBlobElement;
				}

				// Token: 0x170034BB RID: 13499
				// (get) Token: 0x0600AE7E RID: 44670 RVA: 0x0046121B File Offset: 0x0045F41B
				// (set) Token: 0x0600AE7F RID: 44671 RVA: 0x00461223 File Offset: 0x0045F423
				public ulong LastUpgradeAttemptUtcTicks { get; set; }

				// Token: 0x170034BC RID: 13500
				// (get) Token: 0x0600AE80 RID: 44672 RVA: 0x0046122C File Offset: 0x0045F42C
				// (set) Token: 0x0600AE81 RID: 44673 RVA: 0x00461234 File Offset: 0x0045F434
				public ulong LastFailedAttemptUtcTicks { get; set; }

				// Token: 0x170034BD RID: 13501
				// (get) Token: 0x0600AE82 RID: 44674 RVA: 0x0046123D File Offset: 0x0045F43D
				// (set) Token: 0x0600AE83 RID: 44675 RVA: 0x00461245 File Offset: 0x0045F445
				public ulong CountOfFailedAttempts { get; set; }

				// Token: 0x170034BE RID: 13502
				// (get) Token: 0x0600AE84 RID: 44676 RVA: 0x0046124E File Offset: 0x0045F44E
				// (set) Token: 0x0600AE85 RID: 44677 RVA: 0x00461256 File Offset: 0x0045F456
				public Atom PreUpgradeKnowledge { get; set; }

				// Token: 0x170034BF RID: 13503
				// (get) Token: 0x0600AE86 RID: 44678 RVA: 0x0046125F File Offset: 0x0045F45F
				// (set) Token: 0x0600AE87 RID: 44679 RVA: 0x00461267 File Offset: 0x0045F467
				public Atom PostUpgradeKnowledge { get; set; }

				// Token: 0x170034C0 RID: 13504
				// (get) Token: 0x0600AE88 RID: 44680 RVA: 0x00461270 File Offset: 0x0045F470
				// (set) Token: 0x0600AE89 RID: 44681 RVA: 0x00461278 File Offset: 0x0045F478
				public ulong NonRetryableError { get; set; }

				// Token: 0x0600AE8A RID: 44682 RVA: 0x00461284 File Offset: 0x0045F484
				public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
				{
					binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.LastUpgradeAttemptUtcTicks);
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.LastFailedAttemptUtcTicks);
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.CountOfFailedAttempts);
					Atom.WriteToBinary(binaryWriter.BinaryWriter, this.PreUpgradeKnowledge);
					Atom.WriteToBinary(binaryWriter.BinaryWriter, this.PostUpgradeKnowledge);
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.NonRetryableError);
				}

				// Token: 0x0600AE8B RID: 44683 RVA: 0x00461304 File Offset: 0x0045F504
				private ulong SizeItemGroup()
				{
					ulong num = 0UL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(this.LastUpgradeAttemptUtcTicks);
					num += UInt64BinarySerializer.GetBinarySerializedSize(this.LastFailedAttemptUtcTicks);
					num += UInt64BinarySerializer.GetBinarySerializedSize(this.CountOfFailedAttempts);
					num += Atom.GetBinarySerializedSize(this.PreUpgradeKnowledge);
					num += Atom.GetBinarySerializedSize(this.PostUpgradeKnowledge);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(this.NonRetryableError);
				}

				// Token: 0x0600AE8C RID: 44684 RVA: 0x0046136C File Offset: 0x0045F56C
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
					this.LastUpgradeAttemptUtcTicks = UInt64BinarySerializer.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.LastFailedAttemptUtcTicks = UInt64BinarySerializer.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.CountOfFailedAttempts = UInt64BinarySerializer.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.PreUpgradeKnowledge = Atom.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.PostUpgradeKnowledge = Atom.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.NonRetryableError = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
		}
	}
}
