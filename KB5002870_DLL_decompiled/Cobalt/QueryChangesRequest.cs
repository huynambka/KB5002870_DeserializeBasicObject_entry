using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.QueryChangesRequest;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class QueryChangesRequest : RequestBase<QueryChangesRequest.InputType, QueryChangesRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 36u);

		public Knowledge Knowledge { get; set; }

		public ulong DataElementQuotaInBytes { get; set; }

		public Filter TheFilter { get; set; }

		public bool AllowFragments { get; set; }

		public bool IncludeFilteredOutInKnowledge { get; set; }

		public bool RoundInputKnowledgeToWholeCellChanges { get; set; }

		public VersionToken Version { get; set; }

		public bool UserContentEquivalentVersionOk { get; set; }

		public bool ReturnFileHash { get; set; }

		public bool CheckForFileExists { get; set; }

		public bool IncludeStorageManifestChanges { get; set; }

		public bool IncludeCellChanges { get; set; }

		public CellId ScopeToCellId { get; set; }

		public ImmutableList<ContentPropertyNamespaceAndId> ContentPropertiesToReturn { get; set; }

		public InputType()
		{
			IncludeStorageManifestChanges = true;
			IncludeCellChanges = true;
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			QueryChangesRequest queryChangesRequest = requestBatch.CreateRequest<QueryChangesRequest>();
			queryChangesRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			ushort num = 0;
			checked
			{
				num = (ushort)(num | (IncludeFilteredOutInKnowledge ? 2 : 0));
				num = (ushort)(num | (ReturnFileHash ? 16 : 0));
				num = (ushort)(num | (UserContentEquivalentVersionOk ? 8 : 0));
				num = (ushort)(num | (IncludeCellChanges ? 128 : 0));
				num = (ushort)(num | (AllowFragments ? 1 : 0));
				num = (ushort)(num | (RoundInputKnowledgeToWholeCellChanges ? 4 : 0));
				num = (ushort)(num | (IncludeStorageManifestChanges ? 64 : 0));
				num = (ushort)(num | (CheckForFileExists ? 32 : 0));
				ulong num2 = 0uL;
				num2 += UInt64BinarySerializer.GetBinarySerializedSize(DataElementQuotaInBytes);
				num2 += CellId.GetBinarySerializedSize(ScopeToCellId);
				num2 += 2;
				if (ContentPropertiesToReturn != null)
				{
					num2 += UInt64BinarySerializer.GetBinarySerializedSize((uint)ContentPropertiesToReturn.Count);
					Enumerator<ContentPropertyNamespaceAndId> enumerator = ContentPropertiesToReturn.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ContentPropertyNamespaceAndId current = enumerator.Current;
							num2 += ContentPropertyNamespaceAndId.GetBinarySerializedSize(current);
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					num2 += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num2);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, DataElementQuotaInBytes);
				CellId.WriteToBinary(binarySerializationWriter.BinaryWriter, ScopeToCellId);
				binarySerializationWriter.BinaryWriter.Write(num);
				if (ContentPropertiesToReturn != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)ContentPropertiesToReturn.Count);
					Enumerator<ContentPropertyNamespaceAndId> enumerator2 = ContentPropertiesToReturn.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							ContentPropertyNamespaceAndId current2 = enumerator2.Current;
							ContentPropertyNamespaceAndId.WriteToBinary(binarySerializationWriter.BinaryWriter, current2);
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
				if (Knowledge != null)
				{
					Knowledge.Serialize(writer, 2);
				}
				if (TheFilter != null)
				{
					TheFilter.Serialize(writer, 3);
				}
				if (Version != null)
				{
					Version.Serialize(writer, 4);
				}
				writer.Finish();
			}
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
					DataElementQuotaInBytes = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ScopeToCellId = CellId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ushort num = binaryItemGroupReader.BinaryReader.ReadUInt16();
							if (binaryItemGroupReader.MoreItems)
							{
								ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								Builder<ContentPropertyNamespaceAndId> val = ImmutableList.CreateBuilder<ContentPropertyNamespaceAndId>();
								for (ulong num3 = 0uL; num3 < num2; num3 = checked(num3 + 1))
								{
									ContentPropertyNamespaceAndId contentPropertyNamespaceAndId = ContentPropertyNamespaceAndId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									val.Add(contentPropertyNamespaceAndId);
								}
								ContentPropertiesToReturn = val.ToImmutable();
								AllowFragments = (num & 1) > 0;
								IncludeFilteredOutInKnowledge = (num & 2) > 0;
								RoundInputKnowledgeToWholeCellChanges = (num & 4) > 0;
								UserContentEquivalentVersionOk = (num & 8) > 0;
								ReturnFileHash = (num & 0x10) > 0;
								CheckForFileExists = (num & 0x20) > 0;
								IncludeStorageManifestChanges = (num & 0x40) > 0;
								IncludeCellChanges = (num & 0x80) > 0;
							}
						}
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
					Knowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					TheFilter = Filter.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 4:
					Version = VersionToken.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			Knowledge = ((source.Knowledge != null) ? ((Knowledge)source.Knowledge.Clone()) : null);
			DataElementQuotaInBytes = source.DataElementQuotaInBytes;
			TheFilter = ((source.TheFilter != null) ? ((Filter)source.TheFilter.Clone()) : null);
			AllowFragments = source.AllowFragments;
			IncludeFilteredOutInKnowledge = source.IncludeFilteredOutInKnowledge;
			RoundInputKnowledgeToWholeCellChanges = source.RoundInputKnowledgeToWholeCellChanges;
			Version = ((source.Version != null) ? ((VersionToken)source.Version.Clone()) : null);
			UserContentEquivalentVersionOk = source.UserContentEquivalentVersionOk;
			ReturnFileHash = source.ReturnFileHash;
			CheckForFileExists = source.CheckForFileExists;
			IncludeStorageManifestChanges = source.IncludeStorageManifestChanges;
			IncludeCellChanges = source.IncludeCellChanges;
			ScopeToCellId = source.ScopeToCellId;
			ContentPropertiesToReturn = source.ContentPropertiesToReturn;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 36u);

		public DataElementId StorageIndexId { get; set; }

		public Knowledge LearnedKnowledge { get; set; }

		public bool IsPartialResult { get; set; }

		public FileHash FileHash { get; set; }

		public bool UserContentEquivalentVersionReturned { get; set; }

		public ImmutableList<ContentProperty> QueriedContentProperties { get; set; }

		public OutputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			Request request = requestBatch.GetRequest(requestId);
			request.OutputObject = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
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
				b = (byte)(b | (IsPartialResult ? 1 : 0));
				b = (byte)(b | (UserContentEquivalentVersionReturned ? 2 : 0));
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(StorageIndexId);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, StorageIndexId);
				binarySerializationWriter.BinaryWriter.Write(b);
				if (LearnedKnowledge != null)
				{
					LearnedKnowledge.Serialize(writer, 2);
				}
				if (FileHash != null)
				{
					FileHash.Serialize(writer, 3);
				}
				writer.WriteBeginElement(4);
				if (QueriedContentProperties != null)
				{
					Enumerator<ContentProperty> enumerator = QueriedContentProperties.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current?.Serialize(writer, 1, 0);
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				writer.WriteEndElement();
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
					StorageIndexId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						byte b = binaryItemGroupReader.BinaryReader.ReadByte();
						IsPartialResult = (b & 1) > 0;
						UserContentEquivalentVersionReturned = (b & 2) > 0;
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			QueriedContentProperties = ImmutableList<ContentProperty>.Empty;
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					LearnedKnowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					FileHash = FileHash.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 4:
				{
					Builder<ContentProperty> val = ImmutableList.CreateBuilder<ContentProperty>();
					serializationReader.SkipRemainingItemGroups();
					SerializationReader serializationReader2;
					while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
					{
						if (serializationReader2.ElementId == 1)
						{
							ContentProperty contentProperty = ContentProperty.Deserialize((BinarySerializationReader)serializationReader2);
							val.Add(contentProperty);
						}
					}
					QueriedContentProperties = val.ToImmutable();
					break;
				}
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			StorageIndexId = source.StorageIndexId;
			LearnedKnowledge = ((source.LearnedKnowledge != null) ? ((Knowledge)source.LearnedKnowledge.Clone()) : null);
			IsPartialResult = source.IsPartialResult;
			FileHash = ((source.FileHash != null) ? ((FileHash)source.FileHash.Clone()) : null);
			UserContentEquivalentVersionReturned = source.UserContentEquivalentVersionReturned;
			QueriedContentProperties = source.QueriedContentProperties;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public static class LegacyFilterSupport
	{
		private class LegacyFilterListEnumerator
		{
			private readonly IEnumerator<BinaryLegacyFilterSerialization.LegacyFilter> _enumerator;

			public LegacyFilterListEnumerator(List<BinaryLegacyFilterSerialization.LegacyFilter> legacyFilters)
			{
				_enumerator = legacyFilters.GetEnumerator();
			}

			public bool ExpectNext<T>(out T legacyFilter, bool exclude) where T : BinaryLegacyFilterSerialization.LegacyFilter
			{
				legacyFilter = null;
				if (!_enumerator.MoveNext())
				{
					return false;
				}
				if (!(_enumerator.Current is T))
				{
					return false;
				}
				if (_enumerator.Current.TheOperationType != (BinaryLegacyFilterSerialization.LegacyFilter.OperationType)(exclude ? 1 : 2))
				{
					return false;
				}
				legacyFilter = (T)_enumerator.Current;
				return true;
			}

			public bool ExpectAll(bool exclude)
			{
				BinaryLegacyFilterSerialization.LegacyFilterAll legacyFilter;
				return ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterAll>(out legacyFilter, exclude);
			}

			public bool ExpectEnd()
			{
				return !_enumerator.MoveNext();
			}
		}

		public static void FilterToLegacy(Filter filter, out List<BinaryLegacyFilterSerialization.LegacyFilter> legacyFilters, out bool failIfUnsupported)
		{
			if (filter == null)
			{
				legacyFilters = null;
				failIfUnsupported = false;
				return;
			}
			legacyFilters = new List<BinaryLegacyFilterSerialization.LegacyFilter>();
			bool? failIfUnsupported2 = null;
			FilterToLegacyInternal(filter, legacyFilters, ref failIfUnsupported2);
			if (!failIfUnsupported2.HasValue)
			{
				throw new CatastrophicBugException("failIfUnsupportedInternal must be set");
			}
			failIfUnsupported = failIfUnsupported2.Value;
		}

		public static Filter FilterFromLegacy(List<BinaryLegacyFilterSerialization.LegacyFilter> legacyFilters, Filter.UnsupportedBehavior unsupportedBehavior)
		{
			List<BinaryLegacyFilterSerialization.LegacyFilter> list = new List<BinaryLegacyFilterSerialization.LegacyFilter>();
			bool flag = false;
			foreach (BinaryLegacyFilterSerialization.LegacyFilter legacyFilter24 in legacyFilters)
			{
				if (!(legacyFilter24 is BinaryLegacyFilterSerialization.LegacyFilterCustom legacyFilterCustom) || !(legacyFilterCustom.CustomFilterId == FilterCustom.BadOneNoteCustomRevisionRefactoringFilter))
				{
					list.Add(legacyFilter24);
				}
				else
				{
					flag = true;
				}
			}
			if (flag && list.Count == 1 && list[0] is BinaryLegacyFilterSerialization.LegacyFilterAll)
			{
				list.Clear();
			}
			if (list.Count == 0)
			{
				return null;
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterCustom>(out var legacyFilter, exclude: true) && legacyFilterListEnumerator.ExpectEnd() && legacyFilter.CustomFilterId == BinaryLegacyFilterSerialization.LegacyFilterCustom.CustomO15EmbeddedFilter)
			{
				try
				{
					return CobaltSerializable.Deserialize<Filter>(legacyFilter.CustomFilterData);
				}
				catch (ErrorException)
				{
				}
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator2 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator2.ExpectAll(exclude: true) && legacyFilterListEnumerator2.ExpectEnd())
			{
				return new FilterNot(new FilterAll(unsupportedBehavior), unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator3 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator3.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter2, exclude: true) && legacyFilterListEnumerator3.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterCustom>(out var legacyFilter3, exclude: false) && legacyFilterListEnumerator3.ExpectEnd())
			{
				return new FilterAnd(new FilterNot(new FilterDataElementType(legacyFilter2.DataElementType, unsupportedBehavior), unsupportedBehavior), new FilterCustom(legacyFilter3.CustomFilterId, legacyFilter3.CustomFilterData, unsupportedBehavior), unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator4 = new LegacyFilterListEnumerator(legacyFilters);
			if (legacyFilterListEnumerator4.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterCustom>(out var legacyFilter4, exclude: true) && legacyFilterListEnumerator4.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter5, exclude: true) && legacyFilterListEnumerator4.ExpectEnd())
			{
				return new FilterAnd(new FilterCustom(legacyFilter4.CustomFilterId, legacyFilter4.CustomFilterData), new FilterNot(new FilterDataElementType(legacyFilter5.DataElementType)));
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator5 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator5.ExpectAll(exclude: true) && legacyFilterListEnumerator5.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementIds>(out var legacyFilter6, exclude: false) && legacyFilterListEnumerator5.ExpectEnd())
			{
				return new FilterDataElementIds(legacyFilter6.DataElementIds, unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator6 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator6.ExpectAll(exclude: true) && legacyFilterListEnumerator6.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterIndexEntryIndexNodeType>(out var legacyFilter7, exclude: false) && legacyFilterListEnumerator6.ExpectEnd())
			{
				return new FilterIndexEntryIndexNodeType(legacyFilter7.IndexNodeType, unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator7 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator7.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter8, exclude: true) && legacyFilterListEnumerator7.ExpectEnd())
			{
				return new FilterNot(new FilterDataElementType(legacyFilter8.DataElementType, unsupportedBehavior), unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator8 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator8.ExpectAll(exclude: true) && legacyFilterListEnumerator8.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy>(out var legacyFilter9, exclude: false) && legacyFilterListEnumerator8.ExpectEnd())
			{
				return new FilterIndexHierarchy(legacyFilter9.HierarchyRoot, legacyFilter9.TheDepth, unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator9 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator9.ExpectAll(exclude: true) && legacyFilterListEnumerator9.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter10, exclude: true))
			{
				List<Filter> list2 = new List<Filter>();
				BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy legacyFilter11;
				while (legacyFilterListEnumerator9.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy>(out legacyFilter11, exclude: false))
				{
					list2.Add(new FilterIndexHierarchy(legacyFilter11.HierarchyRoot, legacyFilter11.TheDepth, unsupportedBehavior));
				}
				if (list2.Count != 0)
				{
					return new FilterAnd(new FilterNot(new FilterDataElementType(legacyFilter10.DataElementType)), FilterOr.Create(list2.ToArray()));
				}
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator10 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator10.ExpectAll(exclude: true) && legacyFilterListEnumerator10.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterCustom>(out var legacyFilter12, exclude: false) && legacyFilterListEnumerator10.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterCustom>(out var legacyFilter13, exclude: false) && !(legacyFilter13.CustomFilterId != BinaryLegacyFilterSerialization.LegacyFilterCustom.PayloadDataSize) && legacyFilter13.CustomFilterData.Length == 8 && legacyFilterListEnumerator10.ExpectEnd())
			{
				return new FilterOr(new FilterCustom(legacyFilter12.CustomFilterId, legacyFilter12.CustomFilterData, unsupportedBehavior), new FilterDataElementPayLoadSize(new CobaltBinaryReader(legacyFilter13.CustomFilterData).ReadUInt64(), FilterDataElementPayLoadSize.ComparisonType.LessThanOrEqualTo, unsupportedBehavior));
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator11 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator11.ExpectAll(exclude: true) && legacyFilterListEnumerator11.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterCustom>(out var legacyFilter14, exclude: false) && legacyFilterListEnumerator11.ExpectEnd())
			{
				return new FilterCustom(legacyFilter14.CustomFilterId, legacyFilter14.CustomFilterData, unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator12 = new LegacyFilterListEnumerator(legacyFilters);
			if (legacyFilterListEnumerator12.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterCustom>(out var legacyFilter15, exclude: true) && legacyFilterListEnumerator12.ExpectEnd())
			{
				return new FilterNot(new FilterCustom(legacyFilter15.CustomFilterId, legacyFilter15.CustomFilterData, unsupportedBehavior), unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator13 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator13.ExpectAll(exclude: true) && legacyFilterListEnumerator13.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementIds>(out var legacyFilter16, exclude: false) && legacyFilterListEnumerator13.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy>(out var legacyFilter17, exclude: false) && legacyFilterListEnumerator13.ExpectEnd())
			{
				return new FilterOr(new FilterDataElementIds(legacyFilter16.DataElementIds, unsupportedBehavior), new FilterIndexHierarchy(legacyFilter17.HierarchyRoot, legacyFilter17.TheDepth, unsupportedBehavior), unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator14 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator14.ExpectAll(exclude: true) && legacyFilterListEnumerator14.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter18, exclude: false) && legacyFilterListEnumerator14.ExpectEnd())
			{
				return new FilterDataElementType(legacyFilter18.DataElementType, unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator15 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator15.ExpectAll(exclude: true) && legacyFilterListEnumerator15.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter19, exclude: false) && legacyFilterListEnumerator15.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter20, exclude: false) && legacyFilterListEnumerator15.ExpectEnd())
			{
				return new FilterOr(new FilterDataElementType(legacyFilter19.DataElementType, unsupportedBehavior), new FilterDataElementType(legacyFilter20.DataElementType, unsupportedBehavior), unsupportedBehavior);
			}
			LegacyFilterListEnumerator legacyFilterListEnumerator16 = new LegacyFilterListEnumerator(list);
			if (legacyFilterListEnumerator16.ExpectAll(exclude: true) && legacyFilterListEnumerator16.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter21, exclude: false) && legacyFilterListEnumerator16.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter22, exclude: false) && legacyFilterListEnumerator16.ExpectNext<BinaryLegacyFilterSerialization.LegacyFilterDataElementType>(out var legacyFilter23, exclude: false) && legacyFilterListEnumerator16.ExpectEnd())
			{
				return new FilterOr(new FilterDataElementType(legacyFilter21.DataElementType, unsupportedBehavior), new FilterOr(new FilterDataElementType(legacyFilter22.DataElementType, unsupportedBehavior), new FilterDataElementType(legacyFilter23.DataElementType, unsupportedBehavior), unsupportedBehavior), unsupportedBehavior);
			}
			return new FilterUnknown();
		}

		private static void FilterToLegacyInternal(Filter filter, List<BinaryLegacyFilterSerialization.LegacyFilter> legacyFilters, ref bool? failIfUnsupported)
		{
			try
			{
				UpdateFailIfUnsupported(filter, ref failIfUnsupported);
				if (filter is FilterAnd)
				{
					FilterAnd filterAnd = (FilterAnd)filter;
					UpdateFailIfUnsupported(filterAnd.AndArg1, ref failIfUnsupported);
					UpdateFailIfUnsupported(filterAnd.AndArg2, ref failIfUnsupported);
					if (filterAnd.GetArgsAs<FilterCustom, FilterNot>(out var filter2, out var filter3))
					{
						UpdateFailIfUnsupported(filter3.NotArg, ref failIfUnsupported);
						if (filter3.NotArg is FilterDataElementType)
						{
							FilterDataElementType filterDataElementType = (FilterDataElementType)filter3.NotArg;
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude, filterDataElementType.DataElementType));
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter2.CustomFilterId, filter2.CustomFilterData));
							return;
						}
					}
					if (filterAnd.GetArgsAs<FilterNot, FilterIndexHierarchy>(out filter3, out var filter4))
					{
						UpdateFailIfUnsupported(filter3.NotArg, ref failIfUnsupported);
						if (filter4 == null || !BinaryLegacyFilterSerialization.IsDepthSupported(filter4.TheDepth))
						{
							throw new ErrorExceptionTag(35768204u, ErrorValue.FunctionalityNotSupportedInSelectedProtocol);
						}
						if (filter3.NotArg is FilterDataElementType)
						{
							FilterDataElementType filterDataElementType2 = (FilterDataElementType)filter3.NotArg;
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude, filterDataElementType2.DataElementType));
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter4.HierarchyRoot, filter4.TheDepth));
							return;
						}
					}
					if (filterAnd.GetArgsAs<FilterNot, FilterOr>(out filter3, out var filter5))
					{
						UpdateFailIfUnsupported(filter3.NotArg, ref failIfUnsupported);
						if (filter3.NotArg is FilterDataElementType)
						{
							FilterDataElementType filterDataElementType3 = (FilterDataElementType)filter3.NotArg;
							List<Filter> orChain = filter5.GetOrChain();
							if (orChain.All((Filter f) => f is FilterIndexHierarchy))
							{
								legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
								legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude, filterDataElementType3.DataElementType));
								{
									foreach (Filter item in orChain)
									{
										if (!(item is FilterIndexHierarchy filterIndexHierarchy) || !BinaryLegacyFilterSerialization.IsDepthSupported(filterIndexHierarchy.TheDepth))
										{
											throw new ErrorExceptionTag(35768205u, ErrorValue.FunctionalityNotSupportedInSelectedProtocol);
										}
										legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filterIndexHierarchy.HierarchyRoot, filterIndexHierarchy.TheDepth));
									}
									return;
								}
							}
						}
					}
				}
				if (filter is FilterDataElementIds)
				{
					FilterDataElementIds filterDataElementIds = (FilterDataElementIds)filter;
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementIds(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filterDataElementIds.DataElementIds));
					return;
				}
				if (filter is FilterIndexEntryIndexNodeType)
				{
					FilterIndexEntryIndexNodeType filterIndexEntryIndexNodeType = (FilterIndexEntryIndexNodeType)filter;
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterIndexEntryIndexNodeType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filterIndexEntryIndexNodeType.IndexNodeType));
					return;
				}
				if (filter is FilterNot)
				{
					FilterNot filterNot = (FilterNot)filter;
					UpdateFailIfUnsupported(filterNot.NotArg, ref failIfUnsupported);
					if (filterNot.NotArg is FilterAll)
					{
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
						return;
					}
					if (filterNot.NotArg is FilterDataElementType)
					{
						FilterDataElementType filterDataElementType4 = (FilterDataElementType)filterNot.NotArg;
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude, filterDataElementType4.DataElementType));
						return;
					}
					if (filterNot.NotArg is FilterCustom)
					{
						FilterCustom filterCustom = (FilterCustom)filterNot.NotArg;
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude, filterCustom.CustomFilterId, filterCustom.CustomFilterData));
						return;
					}
				}
				if (filter is FilterIndexHierarchy)
				{
					FilterIndexHierarchy filterIndexHierarchy2 = (FilterIndexHierarchy)filter;
					if (BinaryLegacyFilterSerialization.IsDepthSupported(filterIndexHierarchy2.TheDepth))
					{
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filterIndexHierarchy2.HierarchyRoot, filterIndexHierarchy2.TheDepth));
						return;
					}
				}
				if (filter is FilterCustom)
				{
					FilterCustom filterCustom2 = (FilterCustom)filter;
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filterCustom2.CustomFilterId, filterCustom2.CustomFilterData));
					return;
				}
				if (filter is FilterCellHierarchy)
				{
					FilterCellHierarchy filterCellHierarchy = (FilterCellHierarchy)filter;
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
					if (filterCellHierarchy.RootCellToStartAt == RootId.Default && filterCellHierarchy.MatchRootCell && filterCellHierarchy.IndexOfChildCell == -1)
					{
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, FilterCustom.RootCellFilter, null));
						return;
					}
					if (filterCellHierarchy.RootCellToStartAt == RootId.Default && filterCellHierarchy.MatchRootCell && filterCellHierarchy.IndexOfChildCell == 0)
					{
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, FilterCustom.RootCellAndFirstChildCellFilter, null));
						return;
					}
					throw new ErrorExceptionTag(35768206u, ErrorValue.FunctionalityNotSupportedInSelectedProtocol);
				}
				if (filter is FilterDataElementType)
				{
					FilterDataElementType filterDataElementType5 = (FilterDataElementType)filter;
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
					legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filterDataElementType5.DataElementType));
					return;
				}
				if (filter is FilterOr)
				{
					FilterOr filterOr = (FilterOr)filter;
					UpdateFailIfUnsupported(filterOr.OrArg1, ref failIfUnsupported);
					UpdateFailIfUnsupported(filterOr.OrArg2, ref failIfUnsupported);
					if (filterOr.GetArgsAs<FilterDataElementIds, FilterIndexHierarchy>(out var filter6, out var filter7) && BinaryLegacyFilterSerialization.IsDepthSupported(filter7.TheDepth))
					{
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementIds(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter6.DataElementIds));
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterIndexHierarchy(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter7.HierarchyRoot, filter7.TheDepth));
						return;
					}
					if (filterOr.GetArgsAs<FilterDataElementType, FilterDataElementType>(out var filter8, out var filter9))
					{
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter8.DataElementType));
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter9.DataElementType));
						return;
					}
					if (filterOr.GetArgsAs<FilterOr, FilterDataElementType>(out var filter10, out var filter11))
					{
						UpdateFailIfUnsupported(filter10.OrArg1, ref failIfUnsupported);
						UpdateFailIfUnsupported(filter10.OrArg2, ref failIfUnsupported);
						if (filter10.GetArgsAs<FilterDataElementType, FilterDataElementType>(out var filter12, out var filter13))
						{
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter11.DataElementType));
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter12.DataElementType));
							legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterDataElementType(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter13.DataElementType));
							return;
						}
					}
					if (filterOr.GetArgsAs<FilterCustom, FilterDataElementPayLoadSize>(out var filter14, out var filter15))
					{
						if (filter15.TheComparisonType != FilterDataElementPayLoadSize.ComparisonType.LessThanOrEqualTo)
						{
							throw new ErrorExceptionTag(35768207u, ErrorValue.FunctionalityNotSupportedInSelectedProtocol);
						}
						UpdateFailIfUnsupported(filter14, ref failIfUnsupported);
						UpdateFailIfUnsupported(filter15, ref failIfUnsupported);
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterAll(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude));
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, filter14.CustomFilterId, filter14.CustomFilterData));
						legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.AddBack, BinaryLegacyFilterSerialization.LegacyFilterCustom.PayloadDataSize, Atom.CreateFromArray(BitConverter.GetBytes(filter15.PayloadSize))));
						return;
					}
				}
			}
			catch (ErrorException ex)
			{
				if (ex.Error.ErrorValue != ErrorValue.UnsupportedQueryChangesFilter)
				{
					throw;
				}
			}
			legacyFilters.RemoveAll((BinaryLegacyFilterSerialization.LegacyFilter x) => true);
			legacyFilters.Add(new BinaryLegacyFilterSerialization.LegacyFilterCustom(BinaryLegacyFilterSerialization.LegacyFilter.OperationType.Exclude, BinaryLegacyFilterSerialization.LegacyFilterCustom.CustomO15EmbeddedFilter, CobaltSerializable.Serialize(filter)));
		}

		private static void UpdateFailIfUnsupported(Filter filter, ref bool? failIfUnsupported)
		{
			if (filter == null)
			{
				return;
			}
			if (filter.RequiredUnsupportedBehavior == Filter.UnsupportedBehavior.Fail)
			{
				if (failIfUnsupported.HasValue && !failIfUnsupported.Value)
				{
					throw new ErrorExceptionTag(35768208u, ErrorValue.FunctionalityNotSupportedInSelectedProtocol);
				}
				failIfUnsupported = true;
				return;
			}
			if (filter.RequiredUnsupportedBehavior == Filter.UnsupportedBehavior.Match)
			{
				if (failIfUnsupported.HasValue && failIfUnsupported.Value)
				{
					throw new ErrorExceptionTag(35768209u, ErrorValue.FunctionalityNotSupportedInSelectedProtocol);
				}
				failIfUnsupported = false;
				return;
			}
			throw new ErrorExceptionTag(35768210u, ErrorValue.FunctionalityNotSupportedInSelectedProtocol);
		}
	}

	public class Telemetry : RequestSpecificTelemetry
	{
		public bool NoChanges { get; private set; }

		public bool IsPartialMrtResult { get; private set; }

		public bool IsPartialDownload { get; private set; }

		public bool AllowFragments { get; private set; }

		public bool IncludeFilteredOutInKnowledge { get; private set; }

		public bool RoundInputKnowledgeToWholeCellChanges { get; private set; }

		public bool ReturnFileHash { get; private set; }

		public bool CheckForFileExists { get; private set; }

		public bool UsedGraphTraversal { get; private set; }

		public bool UserContentEquivalentVersionOk { get; private set; }

		public bool UserContentEquivalentVersionReturned { get; private set; }

		public ResourceConsumptionMetrics QueryChangesGraphTraversalResourceMetrics { get; private set; }

		public VersionToken Version { get; private set; }

		public Filter Filter { get; private set; }

		public Knowledge Knowledge { get; set; }

		public Knowledge LearnedKnowledge { get; set; }

		public ulong FileSize { get; private set; }

		public ulong ResponseStreamSize { get; set; }

		public ulong TotalBlobsRead { get; private set; }

		public ulong TotalBytesRead { get; private set; }

		public ulong TotalBlobsWritten { get; private set; }

		public ulong TotalBytesWritten { get; private set; }

		public ulong TotalBlobsDeleted { get; private set; }

		public Telemetry(QueryChangesRequest request)
		{
			if (request.Output != null)
			{
				IsPartialMrtResult = request.Output.IsPartialResult;
				UserContentEquivalentVersionReturned = request.Output.UserContentEquivalentVersionReturned;
				LearnedKnowledge = request.Output.LearnedKnowledge;
			}
			AllowFragments = request.Input.AllowFragments;
			IncludeFilteredOutInKnowledge = request.Input.IncludeFilteredOutInKnowledge;
			RoundInputKnowledgeToWholeCellChanges = request.Input.RoundInputKnowledgeToWholeCellChanges;
			ReturnFileHash = request.Input.ReturnFileHash;
			CheckForFileExists = request.Input.CheckForFileExists;
			UserContentEquivalentVersionOk = request.Input.UserContentEquivalentVersionOk;
			Version = request.Input.Version;
			Filter = request.Input.TheFilter;
			Knowledge = request.Input.Knowledge;
			CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>();
			checked
			{
				if (metrics != null)
				{
					IsPartialDownload = metrics.WasPartialRequest;
					FileSize = (metrics.OldFileSize.HasValue ? ((ulong)metrics.OldFileSize.Value) : 0);
					NoChanges = metrics.NoChanges;
					UsedGraphTraversal = metrics.QueryChangesUsedGraphTraversal;
					ResponseStreamSize = (ulong)metrics.ResponseStreamSize;
				}
				HostBlobStoreMetrics metrics2 = request.GetMetrics<HostBlobStoreMetrics>();
				if (metrics2 != null)
				{
					TotalBlobsRead = (ulong)(metrics2.ReadBlobsFound + metrics2.ChangeQueriedBlobs);
					TotalBytesRead = metrics2.ReadBlobBytes + metrics2.ChangeQueriedBlobBytes;
					TotalBlobsWritten = (ulong)metrics2.WrittenBlobs;
					TotalBytesWritten = metrics2.WrittenBlobBytes;
					TotalBlobsDeleted = (ulong)metrics2.DeletedBlobs;
				}
			}
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			QueryChangesRequestTelemetryElement element = QueryChangesRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new QueryChangesRequestTelemetryElement
			{
				NoChanges = NoChanges,
				IsPartialDownload = IsPartialDownload,
				IsPartialMrtResult = IsPartialMrtResult,
				AllowFragments = AllowFragments,
				IncludeFilteredOutInKnowledge = IncludeFilteredOutInKnowledge,
				RoundInputKnowledgeToWholeCellChanges = RoundInputKnowledgeToWholeCellChanges,
				ReturnFileHash = ReturnFileHash,
				UserContentEquivalentVersionOk = UserContentEquivalentVersionOk,
				UserContentEquivalentVersionReturned = UserContentEquivalentVersionReturned,
				CheckForFileExists = CheckForFileExists,
				UsedGraphTraversal = UsedGraphTraversal,
				QueryChangesGraphTraversalResourceMetrics = QueryChangesGraphTraversalResourceMetrics,
				Version = Version,
				Filter = Filter,
				Knowledge = Knowledge,
				LearnedKnowledge = LearnedKnowledge,
				FileSize = FileSize,
				TotalBlobsRead = TotalBlobsRead,
				TotalBytesRead = TotalBytesRead,
				TotalBlobsWritten = TotalBlobsWritten,
				TotalBytesWritten = TotalBytesWritten,
				TotalBlobsDeleted = TotalBlobsDeleted,
				ResponseStreamSize = ResponseStreamSize
			}, idOfRootElement);
		}

		protected Telemetry(QueryChangesRequestTelemetryElement element)
		{
			NoChanges = element.NoChanges;
			IsPartialDownload = element.IsPartialDownload;
			IsPartialMrtResult = element.IsPartialMrtResult;
			AllowFragments = element.AllowFragments;
			IncludeFilteredOutInKnowledge = element.IncludeFilteredOutInKnowledge;
			RoundInputKnowledgeToWholeCellChanges = element.RoundInputKnowledgeToWholeCellChanges;
			ReturnFileHash = element.ReturnFileHash;
			UserContentEquivalentVersionOk = element.UserContentEquivalentVersionOk;
			UserContentEquivalentVersionReturned = element.UserContentEquivalentVersionReturned;
			CheckForFileExists = element.CheckForFileExists;
			UsedGraphTraversal = element.UsedGraphTraversal;
			QueryChangesGraphTraversalResourceMetrics = element.QueryChangesGraphTraversalResourceMetrics;
			Version = element.Version;
			Filter = element.Filter;
			Knowledge = element.Knowledge;
			LearnedKnowledge = element.LearnedKnowledge;
			FileSize = element.FileSize;
			TotalBlobsRead = element.TotalBlobsRead;
			TotalBytesRead = element.TotalBytesRead;
			TotalBlobsWritten = element.TotalBlobsWritten;
			TotalBytesWritten = element.TotalBytesWritten;
			TotalBlobsDeleted = element.TotalBlobsDeleted;
			ResponseStreamSize = element.ResponseStreamSize;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("NoChanges", NoChanges);
			diagnosticDumpTable.AddRow("IsPartialDownload", IsPartialDownload);
			diagnosticDumpTable.AddRow("IsPartialMrtResult", IsPartialMrtResult);
			diagnosticDumpTable.AddRow("AllowFragments", AllowFragments);
			diagnosticDumpTable.AddRow("IncludeFilteredOutInKnowledge", IncludeFilteredOutInKnowledge);
			diagnosticDumpTable.AddRow("RoundInputKnowledgeToWholeCellChanges", RoundInputKnowledgeToWholeCellChanges);
			diagnosticDumpTable.AddRow("ReturnFileHash", ReturnFileHash);
			diagnosticDumpTable.AddRow("UserContentEquivalentVersionOk", UserContentEquivalentVersionOk);
			diagnosticDumpTable.AddRow("CheckForFileExists", CheckForFileExists);
			diagnosticDumpTable.AddRow("UsedGraphTraversal", UsedGraphTraversal);
			diagnosticDumpTable.AddRow("QueryChangesGraphTraversalResourceMetrics", QueryChangesGraphTraversalResourceMetrics);
			diagnosticDumpTable.AddRow("Version", Version);
			diagnosticDumpTable.AddRow("UserContentEquivalentVersionOk", UserContentEquivalentVersionOk);
			diagnosticDumpTable.AddRow("Filter", Filter);
			diagnosticDumpTable.AddRow("Knowledge", Knowledge);
			diagnosticDumpTable.AddRow("LearnedKnowledge", LearnedKnowledge);
			diagnosticDumpTable.AddRow("FileSize", FileSize);
			diagnosticDumpTable.AddRow("TotalBlobsRead", TotalBlobsRead);
			diagnosticDumpTable.AddRow("TotalBytesRead", TotalBytesRead);
			diagnosticDumpTable.AddRow("TotalBlobsWritten", TotalBlobsWritten);
			diagnosticDumpTable.AddRow("TotalBytesWritten", TotalBytesWritten);
			diagnosticDumpTable.AddRow("TotalBlobsDeleted", TotalBlobsDeleted);
			diagnosticDumpTable.AddRow("ResponseStreamSize", ResponseStreamSize);
			return diagnosticDumpTable;
		}
	}

	public override RequestKind Kind => RequestKind.QueryChangesRequest;

	public override bool FailOnFileNotFound => true;

	public override bool TargetsSpecificPartition => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.QueryChanges;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		LegacyFilterSupport.FilterToLegacy(base.Input.TheFilter, out var legacyFilters, out var failIfUnsupported);
		QueryChangesRequestSO queryChangesRequestSO = new QueryChangesRequestSO();
		queryChangesRequestSO.FailIfUnsupportedFilter = failIfUnsupported;
		queryChangesRequestSO.AllowFragments = base.Input.AllowFragments;
		queryChangesRequestSO.AllowFragmentsO15 = base.Input.AllowFragments;
		queryChangesRequestSO.IncludeFilteredOutInKnowledge = base.Input.IncludeFilteredOutInKnowledge;
		queryChangesRequestSO.RoundInputKnowledgeToWholeCellChanges = base.Input.RoundInputKnowledgeToWholeCellChanges;
		queryChangesRequestSO.ReturnFileHash = base.Input.ReturnFileHash;
		queryChangesRequestSO.CheckForFileExists = base.Input.CheckForFileExists;
		queryChangesRequestSO.UserContentEquivalentVersionOk = base.Input.UserContentEquivalentVersionOk;
		queryChangesRequestSO.ContentPropertiesToReturn = base.Input.ContentPropertiesToReturn;
		QueryChangesRequestSO streamObject = queryChangesRequestSO;
		streamObjectWriter.WriteSingle(streamObject);
		if (!base.Input.IncludeStorageManifestChanges || !base.Input.IncludeCellChanges || !base.Input.ScopeToCellId.IsNil)
		{
			QueryChangesRequestDeprecatedArgsSO queryChangesRequestDeprecatedArgsSO = new QueryChangesRequestDeprecatedArgsSO();
			queryChangesRequestDeprecatedArgsSO.IncludeStorageManifest = base.Input.IncludeStorageManifestChanges;
			queryChangesRequestDeprecatedArgsSO.IncludeCellChanges = base.Input.IncludeCellChanges;
			queryChangesRequestDeprecatedArgsSO.ScopeToCellId = base.Input.ScopeToCellId;
			queryChangesRequestDeprecatedArgsSO.ReservedMustBeZero = 0uL;
			QueryChangesRequestDeprecatedArgsSO streamObject2 = queryChangesRequestDeprecatedArgsSO;
			streamObjectWriter.WriteSingle(streamObject2);
		}
		if (base.Input.DataElementQuotaInBytes != 0)
		{
			QueryChangesDataConstraintsSO queryChangesDataConstraintsSO = new QueryChangesDataConstraintsSO();
			queryChangesDataConstraintsSO.DataElementQuota = base.Input.DataElementQuotaInBytes;
			QueryChangesDataConstraintsSO streamObject3 = queryChangesDataConstraintsSO;
			streamObjectWriter.WriteSingle(streamObject3);
		}
		if (base.Input.Version != null)
		{
			VersionToken version = base.Input.Version;
			MajorMinorVersionToken majorMinorVersionToken = version as MajorMinorVersionToken;
			if (majorMinorVersionToken != null)
			{
				QueryChangesRequestVersioningSO queryChangesRequestVersioningSO = new QueryChangesRequestVersioningSO();
				queryChangesRequestVersioningSO.MajorVersion = majorMinorVersionToken.Major;
				queryChangesRequestVersioningSO.MinorVersion = majorMinorVersionToken.Minor;
				QueryChangesRequestVersioningSO streamObject4 = queryChangesRequestVersioningSO;
				streamObjectWriter.WriteSingle(streamObject4);
			}
			else
			{
				QueryChangesRequestVersioningSO queryChangesRequestVersioningSO2 = new QueryChangesRequestVersioningSO();
				queryChangesRequestVersioningSO2.VersionToken = base.Input.Version.Serialize();
				QueryChangesRequestVersioningSO streamObject5 = queryChangesRequestVersioningSO2;
				streamObjectWriter.WriteSingle(streamObject5);
			}
		}
		if (legacyFilters != null)
		{
			foreach (BinaryLegacyFilterSerialization.LegacyFilter item in legacyFilters)
			{
				BinaryLegacyFilterSerialization.Serialize(item, streamObjectWriter);
			}
		}
		if (base.Input.Knowledge != null)
		{
			BinaryKnowledgeSerializer.Serialize(base.Input.Knowledge, streamObjectWriter);
		}
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		QueryChangesResponseSO queryChangesResponseSO = new QueryChangesResponseSO();
		queryChangesResponseSO.StorageIndexId = base.Output.StorageIndexId;
		queryChangesResponseSO.PartialResult = base.Output.IsPartialResult;
		queryChangesResponseSO.UserContentEquivalentVersionReturned = base.Output.UserContentEquivalentVersionReturned;
		queryChangesResponseSO.ReservedMustBeZero = 0uL;
		streamObjectWriter.WriteSingle(queryChangesResponseSO);
		BinaryKnowledgeSerializer.Serialize(base.Output.LearnedKnowledge, streamObjectWriter);
		if (base.Output.FileHash != null)
		{
			streamObjectWriter.WriteSingle(new FileHashSO
			{
				Type = checked((ulong)base.Output.FileHash.Type),
				Hash = base.Output.FileHash.DataHash
			});
		}
		if (base.Output.QueriedContentProperties == null)
		{
			return;
		}
		Enumerator<ContentProperty> enumerator = base.Output.QueriedContentProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ContentProperty current = enumerator.Current;
				BinaryContentPropertySerializer.Serialize(current, streamObjectWriter);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		bool flag = false;
		List<BinaryLegacyFilterSerialization.LegacyFilter> list = new List<BinaryLegacyFilterSerialization.LegacyFilter>();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 81u:
			{
				QueryChangesRequestSO queryChangesRequestSO = parser.Current<QueryChangesRequestSO>();
				flag = queryChangesRequestSO.FailIfUnsupportedFilter;
				inputType.AllowFragments = queryChangesRequestSO.AllowFragments || queryChangesRequestSO.AllowFragmentsO15;
				inputType.IncludeFilteredOutInKnowledge = queryChangesRequestSO.IncludeFilteredOutInKnowledge;
				inputType.RoundInputKnowledgeToWholeCellChanges = queryChangesRequestSO.RoundInputKnowledgeToWholeCellChanges;
				inputType.ReturnFileHash = queryChangesRequestSO.ReturnFileHash;
				inputType.CheckForFileExists = queryChangesRequestSO.CheckForFileExists;
				inputType.UserContentEquivalentVersionOk = queryChangesRequestSO.UserContentEquivalentVersionOk;
				inputType.ContentPropertiesToReturn = queryChangesRequestSO.ContentPropertiesToReturn;
				if (!inputType.IncludeFilteredOutInKnowledge && base.CoreRequestBatchOption.Input.UserAgent != null && base.CoreRequestBatchOption.Input.UserAgent.Is14Wac)
				{
					inputType.IncludeFilteredOutInKnowledge = true;
				}
				break;
			}
			case 89u:
			{
				QueryChangesDataConstraintsSO queryChangesDataConstraintsSO = parser.Current<QueryChangesDataConstraintsSO>();
				inputType.DataElementQuotaInBytes = ((queryChangesDataConstraintsSO.DataElementQuota == ulong.MaxValue) ? queryChangesDataConstraintsSO.DataElementQuota : Math.Min(queryChangesDataConstraintsSO.DataElementQuota, dataElementQuotaMaxInBytes / 2));
				break;
			}
			case 71u:
			{
				BinaryLegacyFilterSerialization.LegacyFilter legacyFilter = BinaryLegacyFilterSerialization.Deserialize(parser);
				if (legacyFilter != null)
				{
					list.Add(legacyFilter);
				}
				break;
			}
			case 16u:
				if (inputType.Knowledge != null)
				{
					throw new IOException("Invalid serialization");
				}
				inputType.Knowledge = BinaryKnowledgeSerializer.Deserialize(parser);
				break;
			case 91u:
			{
				QueryChangesRequestDeprecatedArgsSO queryChangesRequestDeprecatedArgsSO = parser.Current<QueryChangesRequestDeprecatedArgsSO>();
				inputType.IncludeStorageManifestChanges = queryChangesRequestDeprecatedArgsSO.IncludeStorageManifest;
				inputType.IncludeCellChanges = queryChangesRequestDeprecatedArgsSO.IncludeCellChanges;
				inputType.ScopeToCellId = queryChangesRequestDeprecatedArgsSO.ScopeToCellId;
				break;
			}
			case 131u:
			{
				PartitionIdSO partitionIdSO = parser.Current<PartitionIdSO>();
				PartitionId = new FilePartitionId(partitionIdSO.PartitionId);
				break;
			}
			case 48u:
			{
				QueryChangesRequestVersioningSO queryChangesRequestVersioningSO = parser.Current<QueryChangesRequestVersioningSO>();
				if (queryChangesRequestVersioningSO.VersionToken != null && queryChangesRequestVersioningSO.VersionToken.Length > 0)
				{
					inputType.Version = VersionToken.Deserialize(queryChangesRequestVersioningSO.VersionToken);
				}
				else if (queryChangesRequestVersioningSO.MajorVersion != 0 || queryChangesRequestVersioningSO.MinorVersion != 0)
				{
					inputType.Version = new MajorMinorVersionToken(queryChangesRequestVersioningSO.MajorVersion, queryChangesRequestVersioningSO.MinorVersion);
				}
				break;
			}
			}
		}
		inputType.TheFilter = LegacyFilterSupport.FilterFromLegacy(list, (!flag) ? Filter.UnsupportedBehavior.Match : Filter.UnsupportedBehavior.Fail);
		base.Input = inputType;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		Builder<ContentProperty> val = ImmutableList.CreateBuilder<ContentProperty>();
		OutputType outputType = new OutputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 95u:
			{
				QueryChangesResponseSO queryChangesResponseSO = parser.Current<QueryChangesResponseSO>();
				outputType.StorageIndexId = queryChangesResponseSO.StorageIndexId;
				outputType.IsPartialResult = queryChangesResponseSO.PartialResult;
				outputType.UserContentEquivalentVersionReturned = queryChangesResponseSO.UserContentEquivalentVersionReturned;
				break;
			}
			case 16u:
				if (outputType.LearnedKnowledge != null)
				{
					throw new IOException("Invalid serialization");
				}
				outputType.LearnedKnowledge = BinaryKnowledgeSerializer.Deserialize(parser);
				break;
			case 142u:
			{
				FileHashSO fileHashSO = parser.Current<FileHashSO>();
				outputType.FileHash = new FileHash((FileHash.HashType)checked((int)fileHashSO.Type), fileHashSO.Hash);
				break;
			}
			case 165u:
				val.Add(BinaryContentPropertySerializer.Deserialize(parser));
				break;
			}
		}
		if (((IEnumerable<ContentProperty>)val).Any())
		{
			outputType.QueriedContentProperties = val.ToImmutable();
		}
		base.Output = outputType;
	}

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}
}
