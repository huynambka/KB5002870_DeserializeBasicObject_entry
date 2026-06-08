using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.PackagingFda.Package;

namespace Cobalt;

public class PackagingFdaNew
{
	private sealed class OnDemandPackage
	{
		private readonly CobaltEndpoint _endpoint;

		private ulong? _sizeFromStore;

		private SerialNumberKnowledge _knowledge;

		private Atom _cachedPackage;

		private ArrayGuid _schemaId;

		private readonly Action<ArrayGuid> _onObservedSchemaId;

		private readonly CobaltFilePartition.FileDataExclusion _fileDataExclusion;

		public OnDemandPackage(CobaltEndpoint endpoint, Action<ArrayGuid> onObservedSchemaId, CobaltFilePartition.FileDataExclusion fileDataExclusion)
		{
			_endpoint = endpoint;
			_onObservedSchemaId = onObservedSchemaId;
			_fileDataExclusion = fileDataExclusion;
		}

		public Bytes GetStream()
		{
			Fetch(justLength: false);
			return _cachedPackage;
		}

		public ulong GetLength()
		{
			Fetch(justLength: true);
			return _sizeFromStore.Value;
		}

		private void Fetch(bool justLength)
		{
			if (_sizeFromStore.HasValue && (justLength || _cachedPackage != null))
			{
				return;
			}
			checked
			{
				using (new LogScope(ComponentId.PackagingFda, Log.Level.Verbose, "PackagingFda Refresh"))
				{
					Roundtrip roundtrip = _endpoint.CreateRoundtrip();
					QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
					if (justLength && _fileDataExclusion == CobaltFilePartition.FileDataExclusion.NoExclusion)
					{
						queryChangesRequest.Input = new QueryChangesRequest.InputType
						{
							TheFilter = new FilterIndexHierarchy(IndexNodeId.Root, FilterIndexHierarchy.Depth.TraverseFirstEdge),
							IncludeFilteredOutInKnowledge = true
						};
					}
					else if (_fileDataExclusion == CobaltFilePartition.FileDataExclusion.ExcludeObjectDataBlob)
					{
						queryChangesRequest.Input = new QueryChangesRequest.InputType
						{
							TheFilter = new FilterNot(new FilterDataElementType(DataElementType.ObjectDataBlob))
						};
					}
					QueryTotalDataElementSizeRequest queryTotalDataElementSizeRequest = null;
					if (_fileDataExclusion == CobaltFilePartition.FileDataExclusion.NoExclusion)
					{
						queryTotalDataElementSizeRequest = roundtrip.CreateRequest<QueryTotalDataElementSizeRequest>();
					}
					roundtrip.Execute();
					roundtrip.ThrowIfAnyError();
					if (queryChangesRequest.Output.IsPartialResult)
					{
						throw new ErrorExceptionTag(24478611u, ErrorValue.UnexpectedEndpointBehavior4);
					}
					if (_knowledge != null && !_knowledge.Equals(queryChangesRequest.Output.LearnedKnowledge.GetContainedKnowledge<SerialNumberKnowledge>()))
					{
						throw new ErrorExceptionTag(24478612u, ErrorValue.StoreChanged);
					}
					DataElementCollection responseDataElementCollection = roundtrip.CellRequestBatchOption.Output.ResponseDataElementCollection;
					StorageIndex dataElement = responseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId);
					if (dataElement.MapKey<StorageManifest>(IndexNodeId.Root, responseDataElementCollection, out var dataElement2) && dataElement2.SchemaId == GenericFda.SchemaId)
					{
						throw new ErrorExceptionTag(24478613u, ErrorValue.FdaSchemaInvalid);
					}
					if (dataElement2 != null)
					{
						_schemaId = dataElement2.SchemaId;
					}
					if (_onObservedSchemaId != null)
					{
						_onObservedSchemaId(_schemaId);
					}
					ulong? num = null;
					if (queryTotalDataElementSizeRequest != null)
					{
						num = 100 + unchecked(checked(queryTotalDataElementSizeRequest.Output.TotalSize * 11) / 10);
					}
					if (!justLength || _fileDataExclusion != CobaltFilePartition.FileDataExclusion.NoExclusion)
					{
						List<RevisionId> list = new List<RevisionId>(from x in dataElement.IndexEntries
							where x.IndexNodeType == IndexNodeType.RevisionId
							select x.IndexNodeId.AsRevisionId());
						list.Sort();
						byte[] array = new Guid("0DD243FB-B995-43bf-BC1C-DD2EA0FF7A4F").ToByteArray();
						int num2 = 0;
						foreach (RevisionId item in list)
						{
							byte[] array2 = item.ToByteArray();
							foreach (byte b in array2)
							{
								ref byte reference = ref array[unchecked(num2 % array.Length)];
								reference ^= b;
								num2++;
							}
						}
						ArrayGuid arrayGuid = new ArrayGuid(array);
						StorageIndex.Builder builder = new StorageIndex.Builder(new DataElementId(new ExtendedGuid(arrayGuid, 31u)), SerialNumber.Nil);
						ulong num4 = 1uL;
						foreach (IndexEntry indexEntry in dataElement.IndexEntries)
						{
							builder.AddEntry(indexEntry.ChangeSerialNumber(new SerialNumber(arrayGuid, num4)));
							num4++;
						}
						StorageIndex storageIndex = builder.FinishBuild();
						Builder<DataElement> val = ImmutableList.CreateBuilder<DataElement>();
						List<DataElement> list2 = new List<DataElement>(responseDataElementCollection.Where((DataElement dataElement3) => !(dataElement3 is StorageIndex)));
						list2.Add(storageIndex);
						List<DataElement> list3 = list2;
						list3.Sort((DataElement dataElement3, DataElement dataElement4) => dataElement3.Id.CompareTo(dataElement4.Id));
						ArrayGuid guid = ArrayGuid.XorGuid(arrayGuid, new ArrayGuid("AED93B16-3728-4854-89F6-ECE132959907"));
						ulong num5 = 1uL;
						foreach (DataElement item2 in list3)
						{
							val.Add(item2.Clone(new SerialNumber(guid, num5++)));
						}
						Package package = new Package(new PackageMetadata(arrayGuid, arrayGuid, dataElement2?.SchemaId ?? ArrayGuid.Empty, storageIndex.Id), val.ToImmutable());
						AtomBuilder atomBuilder = new AtomBuilder();
						CobaltBinaryWriter writer = new CobaltBinaryWriter(atomBuilder);
						package.Write(writer, num);
						_cachedPackage = atomBuilder.FinishBuild();
					}
					_sizeFromStore = num ?? new ulong?((ulong)_cachedPackage.Length);
					_knowledge = queryChangesRequest.Output.LearnedKnowledge.GetContainedKnowledge<SerialNumberKnowledge>();
				}
			}
		}
	}

	public class Package
	{
		public PackageMetadata Metadata { get; private set; }

		public ImmutableList<DataElement> DataElements { get; private set; }

		public Package(PackageMetadata metadata, ImmutableList<DataElement> dataElements)
		{
			Metadata = metadata;
			DataElements = dataElements;
		}

		public static Package Read(Bytes data, bool readDataElements, bool nullIfNotPackage = false)
		{
			PackageReader packageReader = new PackageReader(data, nullIfNotPackage);
			if (!packageReader.IsPackage)
			{
				return null;
			}
			ImmutableList<DataElement> dataElements = (readDataElements ? ImmutableList.ToImmutableList<DataElement>(packageReader.ReadDataElements()) : ImmutableList<DataElement>.Empty);
			return new Package(packageReader.Metadata, dataElements);
		}

		public void Write(CobaltBinaryWriter writer, ulong? requiredLength)
		{
			if (Metadata == null)
			{
				throw new InvalidOperationException("Metadata not set");
			}
			writer.Write(PackagingFormat.FileFormatTypeGuid);
			writer.Write(Metadata.FileId);
			writer.Write(Metadata.FileVersion);
			writer.Write(PackagingFormat.FileFormatId);
			writer.Write(0u);
			StreamObjectWriter streamObjectWriter = new StreamObjectWriter(writer);
			PackagingSO packagingSO = new PackagingSO();
			packagingSO.StorageIndexId = Metadata.StorageIndexId;
			packagingSO.CellSchemaId = Metadata.CellSchemaId;
			PackagingSO streamObject = packagingSO;
			streamObjectWriter.Write(streamObject);
			List<DataElement> list = new List<DataElement>((IEnumerable<DataElement>)DataElements);
			list.Sort((DataElement dataElement1, DataElement dataElement2) => dataElement1.Id.CompareTo(dataElement2.Id));
			DataElementCollectionSerialization.Serialize(list, streamObjectWriter);
			streamObjectWriter.WriteEnd(streamObject);
			checked
			{
				if (requiredLength.HasValue)
				{
					writer.Flush();
					if ((ulong)writer.Position > requiredLength.Value)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "PackagingFda: Stream length ({0}) is > required length ({1})", new object[2] { writer.Position, requiredLength.Value });
						Log.WriteTag(24478614u, ComponentId.PackagingFda, Log.Level.Critical, message);
						throw new ErrorExceptionTag(24478615u, ErrorValue.InternalImplementationFailure31, message);
					}
					ulong count = requiredLength.Value - (ulong)writer.Position;
					Utils.WriteFill(writer, 0, count);
				}
			}
		}

		public StoreAsDataElements GetStoreAsDataElements()
		{
			return new StoreAsDataElements((IEnumerable<DataElement>)DataElements, Metadata.StorageIndexId);
		}
	}

	private readonly CobaltEndpoint _endpoint;

	private ArrayGuid _lastObservedSchemaId;

	private readonly Action<ArrayGuid> _onObservedSchemaId;

	private readonly CobaltFilePartition.FileDataExclusion _fileDataExclusion;

	public ArrayGuid LastObservedSchemaId
	{
		get
		{
			return _lastObservedSchemaId;
		}
		private set
		{
			_lastObservedSchemaId = value;
			if (_onObservedSchemaId != null)
			{
				_onObservedSchemaId(_lastObservedSchemaId);
			}
		}
	}

	public PackagingFdaNew(CobaltEndpoint cobaltEndpoint, Action<ArrayGuid> onObservedSchemaId = null, CobaltFilePartition.FileDataExclusion fileDataExclusion = CobaltFilePartition.FileDataExclusion.NoExclusion)
	{
		_endpoint = cobaltEndpoint;
		_onObservedSchemaId = onObservedSchemaId;
		_fileDataExclusion = fileDataExclusion;
	}

	public Bytes GetStream()
	{
		OnDemandPackage onDemandPackage = new OnDemandPackage(_endpoint, delegate(ArrayGuid schemaId)
		{
			LastObservedSchemaId = schemaId;
		}, _fileDataExclusion);
		return new OnDemandBytes(onDemandPackage.GetStream, onDemandPackage.GetLength);
	}

	public void PutStream(ByteData data)
	{
		LastObservedSchemaId = PackagingUtils.PutStream(data, _endpoint).CellSchemaId;
	}
}
