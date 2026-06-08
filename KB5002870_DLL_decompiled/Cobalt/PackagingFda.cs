using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.PackagingFda.Package;

namespace Cobalt;

public class PackagingFda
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
						throw new ErrorExceptionTag(18994127u, ErrorValue.UnexpectedEndpointBehavior4);
					}
					if (_knowledge != null && !_knowledge.Equals(queryChangesRequest.Output.LearnedKnowledge.GetContainedKnowledge<SerialNumberKnowledge>()))
					{
						throw new ErrorExceptionTag(18994128u, ErrorValue.StoreChanged);
					}
					DataElementCollection responseDataElementCollection = roundtrip.CellRequestBatchOption.Output.ResponseDataElementCollection;
					StorageIndex dataElement = responseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId);
					if (dataElement.MapKey<StorageManifest>(IndexNodeId.Root, responseDataElementCollection, out var dataElement2) && dataElement2.SchemaId == GenericFda.SchemaId)
					{
						throw new ErrorExceptionTag(18994129u, ErrorValue.FdaSchemaInvalid);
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
						List<DataElement> list2 = new List<DataElement>();
						List<DataElement> list3 = new List<DataElement>(responseDataElementCollection.Where((DataElement dataElement3) => !(dataElement3 is StorageIndex)));
						list3.Add(storageIndex);
						List<DataElement> list4 = list3;
						list4.Sort((DataElement dataElement3, DataElement dataElement4) => dataElement3.Id.CompareTo(dataElement4.Id));
						ArrayGuid guid = ArrayGuid.XorGuid(arrayGuid, new ArrayGuid("AED93B16-3728-4854-89F6-ECE132959907"));
						ulong num5 = 1uL;
						foreach (DataElement item2 in list4)
						{
							list2.Add(item2.Clone(new SerialNumber(guid, num5++)));
						}
						Package package = new Package();
						package.FileId = arrayGuid;
						package.FileVersion = arrayGuid;
						package.StorageIndexId = storageIndex.Id;
						package.CellSchemaId = dataElement2?.SchemaId ?? ArrayGuid.Empty;
						package.DataElements = list2;
						Package package2 = package;
						AtomBuilder atomBuilder = new AtomBuilder();
						CobaltBinaryWriter writer = new CobaltBinaryWriter(atomBuilder);
						package2.Write(writer, num);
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
		public const ulong HeaderOverheadSize = 100uL;

		private const int FakeTocHeaderSize = 1216;

		public static readonly ArrayGuid FileFormatId = new ArrayGuid("638DE92F-A6D4-4bc1-9A36-B3FC2511A5B7");

		private static readonly ArrayGuid FileFormatTypeGuid = new ArrayGuid("7B5C52E4-D88C-4DA7-AEB1-5378D02996D3");

		private static readonly Atom O14CompatibleOneNoteTocHeaderAtom = Atom.CreateFromArray(new Guid("43FF2FA1-EFD9-4C76-9EE2-10EA5722765F").ToByteArray());

		private static readonly Atom FakeTocFileVersionAtom = Atom.CreateFromArray(new Guid("F9996637-F0D5-4f1e-8A6D-6CFAA28EBA2C").ToByteArray());

		public ArrayGuid FileId { get; set; }

		public ArrayGuid FileVersion { get; set; }

		public ArrayGuid CellSchemaId { get; set; }

		public DataElementId StorageIndexId { get; set; }

		public List<DataElement> DataElements { get; set; }

		public static Package Read(Bytes data, bool readDataElements, bool nullIfNotPackage = false)
		{
			try
			{
				CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(new StreamFromBytes(StripHeaderIfHybrid(data)));
				Package package = new Package();
				if (data.Length <= 44 && nullIfNotPackage)
				{
					return null;
				}
				ArrayGuid arrayGuid = cobaltBinaryReader.ReadGuid();
				ArrayGuid fileId = cobaltBinaryReader.ReadGuid();
				ArrayGuid fileVersion = cobaltBinaryReader.ReadGuid();
				ArrayGuid arrayGuid2 = cobaltBinaryReader.ReadGuid();
				cobaltBinaryReader.ReadUInt32();
				package.FileId = fileId;
				package.FileVersion = fileVersion;
				if (arrayGuid != FileFormatTypeGuid || arrayGuid2 != FileFormatId)
				{
					if (nullIfNotPackage)
					{
						return null;
					}
					throw new ErrorExceptionTag(18994130u, ErrorValue.PackagingFdaFormatInvalid);
				}
				StreamObjectParser streamObjectParser = new StreamObjectParser(cobaltBinaryReader, 122u, okIfNotAtomBased: true);
				while (streamObjectParser.MoveNext())
				{
					switch (streamObjectParser.TypeIdOfCurrent)
					{
					case 122u:
					{
						PackagingSO packagingSO = streamObjectParser.Current<PackagingSO>();
						package.StorageIndexId = packagingSO.StorageIndexId;
						package.CellSchemaId = packagingSO.CellSchemaId;
						break;
					}
					case 21u:
						if (readDataElements)
						{
							package.DataElements = new List<DataElement>(DataElementCollectionSerialization.Deserialize(streamObjectParser));
						}
						break;
					}
				}
				if (package.StorageIndexId.IsNil || (readDataElements && package.DataElements == null))
				{
					throw new ErrorExceptionTag(18994131u, ErrorValue.PackagingFdaFormatInvalid);
				}
				return package;
			}
			catch (EndOfStreamException)
			{
				throw new ErrorExceptionTag(18994132u, ErrorValue.PackagingFdaFormatInvalid);
			}
		}

		public void Write(CobaltBinaryWriter writer, ulong? requiredLength)
		{
			writer.Write(FileFormatTypeGuid);
			writer.Write(FileId);
			writer.Write(FileVersion);
			writer.Write(FileFormatId);
			writer.Write(0u);
			StreamObjectWriter streamObjectWriter = new StreamObjectWriter(writer);
			PackagingSO packagingSO = new PackagingSO();
			packagingSO.StorageIndexId = StorageIndexId;
			packagingSO.CellSchemaId = CellSchemaId;
			PackagingSO streamObject = packagingSO;
			streamObjectWriter.Write(streamObject);
			List<DataElement> list = new List<DataElement>(DataElements);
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
						Log.WriteTag(7438788u, ComponentId.PackagingFda, Log.Level.Critical, message);
						throw new ErrorExceptionTag(18998691u, ErrorValue.InternalImplementationFailure31, message);
					}
					ulong count = requiredLength.Value - (ulong)writer.Position;
					Utils.WriteFill(writer, 0, count);
				}
			}
		}

		public static Bytes StripHeaderIfHybrid(Bytes bytes)
		{
			if (bytes.Length <= 1216)
			{
				return bytes;
			}
			if (!Bytes.AreEqualBytes(O14CompatibleOneNoteTocHeaderAtom, new BytesRange(bytes, Range.CreateFromFirstAndSize(0, 16))))
			{
				return bytes;
			}
			if (!Bytes.AreEqualBytes(FakeTocFileVersionAtom, new BytesRange(bytes, Range.CreateFromFirstAndSize(212, 16))))
			{
				return bytes;
			}
			return Atom.CreateFromBytesCopy(bytes).MakeAtom(Range.CreateFromFirstAndSize(1216, checked((ulong)bytes.Length - 1216)));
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

	public PackagingFda(CobaltEndpoint cobaltEndpoint, Action<ArrayGuid> onObservedSchemaId = null, CobaltFilePartition.FileDataExclusion fileDataExclusion = CobaltFilePartition.FileDataExclusion.NoExclusion)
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

	public void PutStream(Atom data)
	{
		Package package = Package.Read(data, readDataElements: true);
		Roundtrip roundtrip = _endpoint.CreateRoundtrip();
		roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(package.DataElements);
		PutChangesRequest putChangesRequest = roundtrip.PutChanges();
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexId = package.StorageIndexId,
			ImplyNullExpectedIfNoMapping = false
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		LastObservedSchemaId = package.CellSchemaId;
	}

	public void PutStream(Bytes package)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		new StreamFromBytes(package).OurCopyTo(atomBuilder);
		PutStream(atomBuilder.FinishBuild());
	}

	public static bool IsPackage(Bytes data, out ArrayGuid cellSchemaId)
	{
		cellSchemaId = ArrayGuid.Empty;
		try
		{
			Package package = Package.Read(data, readDataElements: false, nullIfNotPackage: true);
			if (package == null)
			{
				return false;
			}
			cellSchemaId = package.CellSchemaId;
			return true;
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			return false;
		}
	}
}
