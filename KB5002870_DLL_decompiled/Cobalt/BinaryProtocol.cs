using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.BinaryProtocol.UserAgentSerialization;

namespace Cobalt;

public static class BinaryProtocol
{
	public class FssHttpBInputArgs
	{
		public uint RequestTrackerGroupId { get; set; }
	}

	public interface IRequestStreamObjectSerialization
	{
		BinaryRequestType BinaryRequestType { get; }

		void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter);

		void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter);

		void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes);

		void DeserializeResponseFromStreamObjects(StreamObjectParser parser);
	}

	internal static class UserAgentSerialization
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct EncodedBuildNumber
		{
			private static readonly BitField FieldMajor = new BitField(4);

			private static readonly BitField FieldBuild = new BitField(14, FieldMajor);

			private static readonly BitField FieldPr = new BitField(14, FieldBuild);

			private static readonly BitField FieldAppleMinor = new BitField(6, FieldMajor);

			private static readonly BitField FieldAppleSubMinor = new BitField(6, FieldAppleMinor);

			private static readonly BitField FieldAppleYY = new BitField(7, FieldAppleSubMinor);

			private static readonly BitField FieldAppleMM = new BitField(4, FieldAppleYY);

			private static readonly BitField FieldAppleDD = new BitField(5, FieldAppleMM);

			public static uint Encode(BuildNumber buildNumber)
			{
				BitAccessor64 bitAccessor = default(BitAccessor64);
				checked
				{
					if (buildNumber.Major < 10 || (ulong)buildNumber.Major > FieldMajor.MaxValue + 10)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Major build number must be >= 10 and <= {0}", new object[1] { FieldMajor.MaxValue + 10 }));
					}
					bitAccessor[FieldMajor] = (ulong)(buildNumber.Major - 10);
					if ((ulong)buildNumber.Build > FieldBuild.MaxValue)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Build build number must be <= {0}", new object[1] { FieldBuild }));
					}
					bitAccessor[FieldBuild] = (ulong)buildNumber.Build;
					if ((ulong)buildNumber.Pr > FieldPr.MaxValue)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Pr number must be <= {0}", new object[1] { FieldPr }));
					}
					bitAccessor[FieldPr] = (ulong)buildNumber.Pr;
					return (uint)bitAccessor.Value;
				}
			}

			public static BuildNumber Decode(uint encodedBuildNumber, UserAgentClient client = null, UserAgentPlatform platform = null)
			{
				BitAccessor64 bitAccessor = new BitAccessor64
				{
					Value = encodedBuildNumber
				};
				checked
				{
					if ((UserAgentClient.Known.OneNote.Equals(client) || UserAgentClient.Known.Word.Equals(client) || UserAgentClient.Known.Excel.Equals(client) || UserAgentClient.Known.PowerPoint.Equals(client)) && (UserAgentPlatform.Known.iOS.Equals(platform) || UserAgentPlatform.Known.MacOSX.Equals(platform) || UserAgentPlatform.Known.iPad.Equals(platform) || UserAgentPlatform.Known.iPhone.Equals(platform)))
					{
						return new BuildNumber((int)bitAccessor[FieldMajor] + 10, (int)bitAccessor[FieldAppleMinor], (int)bitAccessor[FieldAppleSubMinor], (int)bitAccessor[FieldAppleYY] * 10000 + (int)bitAccessor[FieldAppleMM] * 100 + (int)bitAccessor[FieldAppleDD]);
					}
					return new BuildNumber((int)bitAccessor[FieldMajor] + 10, 0, (int)bitAccessor[FieldBuild], (int)bitAccessor[FieldPr]);
				}
			}
		}

		public const uint StreamObjectType = 93u;

		public static void Serialize(StreamObjectWriter streamObjectWriter, UserAgent userAgent)
		{
			UserAgentSO streamObject = new UserAgentSO();
			streamObjectWriter.Write(streamObject);
			if (!userAgent.LegacyGuid.IsEmpty)
			{
				streamObjectWriter.WriteSingle(new UserAgentGuidSO
				{
					UserAgentGuid = userAgent.LegacyGuid
				});
			}
			streamObjectWriter.WriteSingle(new UserAgentClientAndPlatformSO
			{
				ClientId = Encoding.UTF8.GetBytes(userAgent.Client.Id),
				PlatformId = Encoding.UTF8.GetBytes(userAgent.Platform.Id)
			});
			if (!userAgent.ClientBuildNumber.IsNil)
			{
				streamObjectWriter.WriteSingle(new UserAgentBuildNumberSO
				{
					BuildNumber = EncodedBuildNumber.Encode(userAgent.ClientBuildNumber)
				});
			}
			streamObjectWriter.WriteEnd(streamObject);
		}

		public static UserAgent Deserialize(StreamObjectParser parser)
		{
			StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 93u);
			streamObjectParser.SeekNext<UserAgentSO>(93u);
			ArrayGuid legacyGuid = ArrayGuid.Empty;
			string text = null;
			string text2 = null;
			uint? num = null;
			while (streamObjectParser.MoveNext())
			{
				switch (streamObjectParser.TypeIdOfCurrent)
				{
				case 85u:
				{
					UserAgentGuidSO userAgentGuidSO = streamObjectParser.Current<UserAgentGuidSO>();
					legacyGuid = userAgentGuidSO.UserAgentGuid;
					break;
				}
				case 139u:
				{
					UserAgentClientAndPlatformSO userAgentClientAndPlatformSO = streamObjectParser.Current<UserAgentClientAndPlatformSO>();
					text = Encoding.UTF8.GetString(userAgentClientAndPlatformSO.ClientId);
					text2 = Encoding.UTF8.GetString(userAgentClientAndPlatformSO.PlatformId);
					break;
				}
				case 79u:
				{
					UserAgentBuildNumberSO userAgentBuildNumberSO = streamObjectParser.Current<UserAgentBuildNumberSO>();
					num = checked((uint)userAgentBuildNumberSO.BuildNumber);
					break;
				}
				}
			}
			if (text == null && text2 == null)
			{
				return new UserAgent(legacyGuid, num.HasValue ? EncodedBuildNumber.Decode(num.Value) : default(BuildNumber));
			}
			UserAgentClient userAgentClient = UserAgentClient.Get(text);
			UserAgentPlatform userAgentPlatform = UserAgentPlatform.Get(text2);
			BuildNumber clientBuildNumber = (num.HasValue ? EncodedBuildNumber.Decode(num.Value, userAgentClient, userAgentPlatform) : default(BuildNumber));
			return new UserAgent(userAgentClient, userAgentPlatform, clientBuildNumber);
		}
	}

	public enum BinaryRequestType
	{
		QueryExpectedAccess = 1,
		QueryChanges = 2,
		QueryKnowledge = 3,
		QueryDataElements = 4,
		PutChanges = 5,
		QueryDiagnosticStorageDump = 6,
		PutDiagnosticStorageDump = 7,
		QueryDiagnosticStoreInfo = 8,
		Configuration = 9,
		QueryTotalDataElementSize = 10,
		AllocateExtendedGuidRange = 11,
		GetStreamDataRequest = 12,
		SetStreamDataRequest = 13,
		CreateStreamUpdateSessionRequest = 14,
		StreamFragmentUpdateRequest = 15,
		CommitStreamUpdateRequest = 16,
		AbortStreamUpdateRequest = 17,
		GetStreamUpdateStatusRequest = 18,
		EnumerateStreamsRequest = 19,
		GetStreamManifestRequest = 20,
		GetStreamDiffGramRequest = 21,
		SetMultipleStreamsDataRequest = 22,
		GetStreamInfoRequest = 23,
		RemoveStreamsRequest = 24,
		GetPriorPerformanceTraceRequest = 25,
		GetCollabVectorClockRequest = 26,
		Unknown = 99
	}

	public static bool IsRequestTypeSupported(Type requestType)
	{
		return requestType.IsDerivedFrom<IRequestStreamObjectSerialization>();
	}

	public static bool IsRequestSupported(Request request)
	{
		return request is IRequestStreamObjectSerialization;
	}

	public static Atom SerializeRoundtripInput(RequestBatch requestBatch, RequestIdTracker requestIdTracker, Predicate<Request> requestFilter = null, Predicate<DataElement> dataElementFilter = null, uint requestTrackerGroupId = 0u, bool createNewRequestIds = true)
	{
		BinaryProtocolWriter binaryProtocolWriter = new BinaryProtocolWriter(ProtocolVersion.FssHttpB);
		binaryProtocolWriter.Start(ProtocolType.Input);
		StreamObjectWriter streamObjectWriter = new StreamObjectWriter(binaryProtocolWriter.Writer);
		TopLevelRequestSO streamObject = new TopLevelRequestSO();
		streamObjectWriter.Write(streamObject);
		if (requestBatch.CoreRequestBatchOption.Input.UserAgent != null)
		{
			UserAgentSerialization.Serialize(streamObjectWriter, requestBatch.CoreRequestBatchOption.Input.UserAgent);
		}
		CellRequestBatchOption cellRequestBatchOption = requestBatch.CellRequestBatchOption;
		if (!cellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed.IsNil)
		{
			streamObjectWriter.WriteSingle(new ExtendedGuidRangeReservationUsageSO
			{
				GuidUsed = cellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed.Guid,
				RangeUsed = cellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed.IntegerRange
			});
		}
		if (!cellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent.IsEmpty)
		{
			streamObjectWriter.WriteSingle(new TransferredExtendedGuidRangeSO
			{
				GuidUsed = cellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent,
				RangeNotToUse = Range.CreateFromMinMax(0, cellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart)
			});
		}
		if (cellRequestBatchOption.Input.HashingScheme != HashingScheme.Nil || cellRequestBatchOption.Input.ReturnUploadedDataElementSerialNumbers || cellRequestBatchOption.Input.ReturnUploadedDataElementHashes || cellRequestBatchOption.Input.RequestHashesInsteadOfData || cellRequestBatchOption.Input.ReturnDataElementHashes)
		{
			HashingRequestSO hashingRequestSO = new HashingRequestSO();
			hashingRequestSO.ReturnUploadedDataElementSerialNumbers = cellRequestBatchOption.Input.ReturnUploadedDataElementSerialNumbers;
			hashingRequestSO.ReturnUploadedDataElementHashes = cellRequestBatchOption.Input.ReturnUploadedDataElementHashes;
			hashingRequestSO.RequestHashesInsteadOfData = cellRequestBatchOption.Input.RequestHashesInsteadOfData;
			hashingRequestSO.ReturnDataElementHashes = cellRequestBatchOption.Input.ReturnDataElementHashes;
			HashingRequestSO streamObject2 = hashingRequestSO;
			streamObject2.SetHashingScheme(cellRequestBatchOption.Input.HashingScheme);
			streamObjectWriter.WriteSingle(streamObject2);
		}
		if (cellRequestBatchOption.Input.ReturnVersionIdKnowledge || cellRequestBatchOption.Input.NonGenericSchema)
		{
			streamObjectWriter.WriteSingle(new CellRequestBatchOptionsSO
			{
				ReturnVersionIdKnowledge = cellRequestBatchOption.Input.ReturnVersionIdKnowledge,
				NonGenericSchema = cellRequestBatchOption.Input.NonGenericSchema
			});
		}
		foreach (Request request in requestBatch.Requests)
		{
			if (requestFilter == null || requestFilter(request))
			{
				if (!IsRequestTypeSupported(request.GetType()))
				{
					throw new ArgumentException("RequestBatch contains unsupported request types");
				}
				IRequestStreamObjectSerialization requestStreamObjectSerialization = (IRequestStreamObjectSerialization)request;
				uint num = (createNewRequestIds ? requestIdTracker.NewId() : requestIdTracker.GetIdForRequest(request));
				ulong requestPriority = 0uL;
				if (request.RequestOptions.HasOption<WssCellRequestOption>())
				{
					requestPriority = request.WssCellRequestOption.Input.RequestPriority;
				}
				SubRequestSO subRequestSO = new SubRequestSO();
				subRequestSO.RequestId = num;
				subRequestSO.RequestType = checked((ulong)requestStreamObjectSerialization.BinaryRequestType);
				subRequestSO.RequestPriority = requestPriority;
				SubRequestSO streamObject3 = subRequestSO;
				streamObjectWriter.Write(streamObject3);
				if (request.DirectedAtSinglePartition)
				{
					PartitionIdSO partitionIdSO = new PartitionIdSO();
					partitionIdSO.PartitionId = request.PartitionId.GuidId;
					PartitionIdSO streamObject4 = partitionIdSO;
					streamObjectWriter.WriteSingle(streamObject4);
				}
				requestStreamObjectSerialization.SerializeRequestToStreamObjects(streamObjectWriter);
				streamObjectWriter.WriteEnd(streamObject3);
				if (createNewRequestIds)
				{
					requestIdTracker.MapRequestToId(request, requestTrackerGroupId, num);
				}
			}
		}
		DataElementCollectionSerialization.Serialize(cellRequestBatchOption.Input.RequestDataElementCollection, streamObjectWriter, dataElementFilter);
		CollabVectorClockSerialization.Serialize(cellRequestBatchOption.Input.CollabVectorClockUpdates, streamObjectWriter);
		streamObjectWriter.WriteEnd(streamObject);
		streamObjectWriter.Flush();
		return binaryProtocolWriter.FinishAndGetAtom();
	}

	internal static Atom SerializeRoundtripOutput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, Predicate<Request> requestFilter = null, Predicate<DataElement> dataElementFilter = null)
	{
		BinaryProtocolWriter binaryProtocolWriter = new BinaryProtocolWriter(ProtocolVersion.FssHttpB);
		SerializeRoundtripOutput(roundtrip, requestIdTracker, binaryProtocolWriter, requestFilter, dataElementFilter);
		Atom atom = binaryProtocolWriter.FinishAndGetAtom();
		RequestCategory[] requestCategories = new RequestCategory[1];
		foreach (Request request in roundtrip.GetRequests(requestCategories))
		{
			if (requestFilter == null || requestFilter(request))
			{
				CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>();
				if (metrics != null)
				{
					metrics.ResponseStreamSize = atom.Length;
				}
			}
		}
		return atom;
	}

	public static void SerializeRoundtripOutput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, BinaryProtocolWriter protocolWriter, Predicate<Request> requestFilter = null, Predicate<DataElement> dataElementFilter = null)
	{
		StreamObjectWriter streamObjectWriter = SerializeRoundtripOutputStart(protocolWriter);
		CellRequestBatchOption cellRequestBatchOption = roundtrip.CellRequestBatchOption;
		SerializeRoundtripOutputContinue(streamObjectWriter, cellRequestBatchOption.Output.ResponseDataElementCollection, dataElementFilter);
		SerializeRoundtripOutputEnd(streamObjectWriter, roundtrip, requestIdTracker, requestFilter);
	}

	internal static StreamObjectWriter SerializeRoundtripOutputStart(BinaryProtocolWriter protocolWriter)
	{
		protocolWriter.Start(ProtocolType.Output);
		StreamObjectWriter streamObjectWriter = new StreamObjectWriter(protocolWriter.Writer);
		TopLevelResponseSO topLevelResponseSO = new TopLevelResponseSO();
		topLevelResponseSO.RequestFailed = false;
		topLevelResponseSO.ReservedMustBeZero = 0uL;
		TopLevelResponseSO streamObject = topLevelResponseSO;
		streamObjectWriter.Write(streamObject);
		return streamObjectWriter;
	}

	internal static void SerializeRoundtripOutputContinue(StreamObjectWriter streamObjectWriter, IEnumerable<DataElement> dataElements, Predicate<DataElement> dataElementFilter)
	{
		DataElementCollectionSerialization.Serialize(dataElements, streamObjectWriter, dataElementFilter);
	}

	internal static void SerializeRoundtripOutputEnd(StreamObjectWriter streamObjectWriter, RequestBatch requestBatch, RequestIdTracker requestIdTracker, Predicate<Request> requestFilter = null)
	{
		foreach (Request request in requestBatch.Requests)
		{
			if (requestFilter == null || requestFilter(request))
			{
				if (!IsRequestTypeSupported(request.GetType()))
				{
					throw new ArgumentException("RequestBatch contains unsupported request types");
				}
				IRequestStreamObjectSerialization requestStreamObjectSerialization = (IRequestStreamObjectSerialization)request;
				SubResponseSO subResponseSO = new SubResponseSO();
				subResponseSO.RequestId = requestIdTracker.GetIdForRequest(request);
				subResponseSO.RequestType = checked((ulong)requestStreamObjectSerialization.BinaryRequestType);
				subResponseSO.RequestFailed = request.Error != null;
				subResponseSO.ReservedMustBeZero = 0uL;
				SubResponseSO streamObject = subResponseSO;
				streamObjectWriter.Write(streamObject);
				if (request.Error == null)
				{
					requestStreamObjectSerialization.SerializeResponseToStreamObjects(streamObjectWriter);
				}
				else
				{
					BinaryErrorSerializer.Serialize(FssHttpError.MapToFssHttpError(request.Error, forBinaryProtocol: true), streamObjectWriter);
				}
				streamObjectWriter.WriteEnd(streamObject);
			}
		}
		streamObjectWriter.WriteEnd(98u);
		streamObjectWriter.Flush();
	}

	public static void SerializeRoundtripOutputWithError(BinaryProtocolWriter protocolWriter, Error error)
	{
		if (error == null)
		{
			throw new ArgumentNullException("error");
		}
		if (protocolWriter == null)
		{
			throw new ArgumentNullException("protocolWriter");
		}
		AtomBuilder atomBuilder = new AtomBuilder();
		protocolWriter.Start(ProtocolType.Output);
		CobaltBinaryWriter binaryWriter = new CobaltBinaryWriter(atomBuilder);
		StreamObjectWriter streamObjectWriter = new StreamObjectWriter(binaryWriter);
		TopLevelResponseSO topLevelResponseSO = new TopLevelResponseSO();
		topLevelResponseSO.RequestFailed = true;
		topLevelResponseSO.ReservedMustBeZero = 0uL;
		TopLevelResponseSO streamObject = topLevelResponseSO;
		streamObjectWriter.Write(streamObject);
		BinaryErrorSerializer.Serialize(FssHttpError.MapToFssHttpError(error, forBinaryProtocol: true), streamObjectWriter);
		streamObjectWriter.WriteEnd(98u);
		streamObjectWriter.Flush();
		Atom atom = atomBuilder.FinishBuild();
		protocolWriter.AppendAtom(atom);
	}

	internal static void DeserializeRoundtripInput(RequestBatch requestBatch, RequestIdTracker requestIdTracker, BinaryProtocolReader protocolReader, FssHttpBInputArgs args = null, QuotaLimits quotaLimits = null)
	{
		if (args == null)
		{
			args = new FssHttpBInputArgs();
		}
		protocolReader.EnsureProtocolType(ProtocolType.Input);
		CellRequestBatchOption cellRequestBatchOption = requestBatch.CellRequestBatchOption;
		if (quotaLimits == null)
		{
			quotaLimits = new QuotaLimits();
		}
		StreamObjectParser streamObjectParser = protocolReader.StreamObjectParser;
		while (streamObjectParser.MoveNext())
		{
			switch (streamObjectParser.TypeIdOfCurrent)
			{
			case 93u:
			{
				UserAgent userAgent = UserAgentSerialization.Deserialize(streamObjectParser);
				if (!UserAgentPolices.IsUserAgentAllowed(userAgent))
				{
					Log.WriteTag(7438755u, ComponentId.CellStorage, Log.Level.Info, "Detected disallowed user-agent: {0}", userAgent);
					throw new ErrorExceptionTag(18998688u, ErrorValue.UnsupportedClient, "Client build not supported. Please ugrade.");
				}
				requestBatch.CoreRequestBatchOption.Input.UserAgent = userAgent;
				break;
			}
			case 66u:
			{
				StreamObjectParser streamObjectParser2 = new StreamObjectParser(streamObjectParser, 66u);
				SubRequestSO subRequestSO = streamObjectParser2.SeekNext<SubRequestSO>(66u);
				if (requestBatch.Requests.Where(IsRequestSupported).Count() >= quotaLimits.BinaryRequestCountQuota)
				{
					throw new ErrorExceptionTag(18994064u, ErrorValue.QuotaExceeded);
				}
				Request request = requestBatch.CreateRequest(TypeFromBinaryRequestType((BinaryRequestType)checked((int)subRequestSO.RequestType)));
				request.RequestOptions.Option<WssCellRequestOption>().Input.RequestPriority = subRequestSO.RequestPriority;
				requestIdTracker?.MapRequestToId(request, args.RequestTrackerGroupId, checked((uint)subRequestSO.RequestId));
				((IRequestStreamObjectSerialization)request).DeserializeRequestFromStreamObjects(streamObjectParser2, (BinaryRequestType)checked((int)subRequestSO.RequestType), quotaLimits.DataElementQuotaInBytes);
				streamObjectParser2.MoveToEnd();
				break;
			}
			case 132u:
			{
				ExtendedGuidRangeReservationUsageSO extendedGuidRangeReservationUsageSO = streamObjectParser.Current<ExtendedGuidRangeReservationUsageSO>();
				cellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed = new ExtendedGuidRange(extendedGuidRangeReservationUsageSO.GuidUsed, extendedGuidRangeReservationUsageSO.RangeUsed);
				break;
			}
			case 130u:
			{
				TransferredExtendedGuidRangeSO transferredExtendedGuidRangeSO = streamObjectParser.Current<TransferredExtendedGuidRangeSO>();
				cellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent = transferredExtendedGuidRangeSO.GuidUsed;
				cellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart = checked((uint)transferredExtendedGuidRangeSO.RangeNotToUse.Max);
				break;
			}
			case 21u:
				cellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(DataElementCollectionSerialization.Deserialize(streamObjectParser));
				break;
			case 162u:
				cellRequestBatchOption.Input.CollabVectorClockUpdates = CollabVectorClockSerialization.Deserialize(streamObjectParser);
				break;
			case 136u:
			{
				HashingRequestSO hashingRequestSO = streamObjectParser.Current<HashingRequestSO>();
				if (hashingRequestSO.GetHashingScheme() != HashingScheme.Nil)
				{
					cellRequestBatchOption.Input.HashingScheme = hashingRequestSO.GetHashingScheme();
					cellRequestBatchOption.Input.ReturnUploadedDataElementSerialNumbers = hashingRequestSO.ReturnUploadedDataElementSerialNumbers;
					cellRequestBatchOption.Input.ReturnUploadedDataElementHashes = hashingRequestSO.ReturnUploadedDataElementHashes;
					cellRequestBatchOption.Input.RequestHashesInsteadOfData = hashingRequestSO.RequestHashesInsteadOfData;
					cellRequestBatchOption.Input.ReturnDataElementHashes = hashingRequestSO.ReturnDataElementHashes;
				}
				break;
			}
			case 141u:
			{
				CellRequestBatchOptionsSO cellRequestBatchOptionsSO = streamObjectParser.Current<CellRequestBatchOptionsSO>();
				cellRequestBatchOption.Input.ReturnVersionIdKnowledge = cellRequestBatchOptionsSO.ReturnVersionIdKnowledge;
				cellRequestBatchOption.Input.NonGenericSchema = cellRequestBatchOptionsSO.NonGenericSchema;
				break;
			}
			}
		}
	}

	public static void DeserializeRoundtripOutput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, BinaryProtocolReader protocolReader, bool createRequestsIfNecessary = false, uint requestTrackerGroupId = 0u)
	{
		protocolReader.EnsureProtocolType(ProtocolType.Output);
		StreamObjectParser streamObjectParser = protocolReader.StreamObjectParser;
		TopLevelResponseSO topLevelResponseSO = streamObjectParser.SeekNext<TopLevelResponseSO>(98u);
		if (topLevelResponseSO.RequestFailed)
		{
			streamObjectParser.SeekNext(77u);
			roundtrip.FailAllRequests(FssHttpError.MapFromFssHttpError(BinaryErrorSerializer.Deserialize(streamObjectParser), forBinaryProtocol: true));
			return;
		}
		while (streamObjectParser.MoveNext())
		{
			switch (streamObjectParser.TypeIdOfCurrent)
			{
			case 65u:
			{
				StreamObjectParser streamObjectParser3 = new StreamObjectParser(streamObjectParser, 65u);
				SubResponseSO subResponseSO = streamObjectParser3.SeekNext<SubResponseSO>(65u);
				Request request = requestIdTracker.GetRequest(requestTrackerGroupId, checked((uint)subResponseSO.RequestId), createRequestsIfNecessary);
				if (request == null)
				{
					request = roundtrip.CreateRequest(TypeFromBinaryRequestType((BinaryRequestType)checked((int)subResponseSO.RequestType)));
				}
				if (((IRequestStreamObjectSerialization)request).BinaryRequestType != (BinaryRequestType)checked((int)subResponseSO.RequestType))
				{
					throw new ErrorExceptionTag(18994065u, ErrorValue.FssHttpInvalidSerialization1);
				}
				if (request.RequestBatch != roundtrip)
				{
					throw new ArgumentException("RequestIdTracker is tracking requests belonging to different RequestBatchs and therefore different roundtrips");
				}
				if (subResponseSO.RequestFailed)
				{
					streamObjectParser3.SeekNext(77u);
					request.SetCompletedWithError(FssHttpError.MapFromFssHttpError(BinaryErrorSerializer.Deserialize(streamObjectParser3), forBinaryProtocol: true));
				}
				else
				{
					((IRequestStreamObjectSerialization)request).DeserializeResponseFromStreamObjects(streamObjectParser3);
					request.SetCompletedSuccessfully();
				}
				streamObjectParser3.MoveToEnd();
				break;
			}
			case 126u:
			{
				StreamObjectParser streamObjectParser2 = new StreamObjectParser(streamObjectParser, 126u);
				while (streamObjectParser2.MoveNext())
				{
					_ = streamObjectParser.TypeIdOfCurrent;
				}
				break;
			}
			case 21u:
				roundtrip.CellRequestBatchOption.Output.ResponseDataElementCollection.AddDataElements(DataElementCollectionSerialization.Deserialize(streamObjectParser));
				break;
			}
		}
	}

	private static void GetDataElementsFromStreamObjects(StreamObjectParser parser, DataElementCollection builder)
	{
		while (parser.MoveNext())
		{
			if (parser.TypeIdOfCurrent == 21)
			{
				builder.AddDataElements(DataElementCollectionSerialization.Deserialize(parser));
				continue;
			}
			StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 0u);
			streamObjectParser.MoveNext();
			GetDataElementsFromStreamObjects(streamObjectParser, builder);
		}
	}

	public static Type TypeFromBinaryRequestType(BinaryRequestType binaryRequestType)
	{
		return binaryRequestType switch
		{
			BinaryRequestType.QueryExpectedAccess => typeof(QueryExpectedAccessRequest), 
			BinaryRequestType.QueryChanges => typeof(QueryChangesRequest), 
			BinaryRequestType.PutChanges => typeof(PutChangesRequest), 
			BinaryRequestType.QueryDiagnosticStorageDump => typeof(QueryDiagnosticStorageDumpRequest), 
			BinaryRequestType.PutDiagnosticStorageDump => typeof(PutDiagnosticStorageDumpRequest), 
			BinaryRequestType.QueryDiagnosticStoreInfo => typeof(QueryDiagnosticInfoRequest), 
			BinaryRequestType.QueryTotalDataElementSize => typeof(QueryTotalDataElementSizeRequest), 
			BinaryRequestType.AllocateExtendedGuidRange => typeof(AllocateExtendedGuidRangeRequest), 
			BinaryRequestType.GetStreamDataRequest => typeof(GetStreamDataRequest), 
			BinaryRequestType.SetStreamDataRequest => typeof(SetStreamDataRequest), 
			BinaryRequestType.CreateStreamUpdateSessionRequest => typeof(CreateStreamUpdateSessionRequest), 
			BinaryRequestType.StreamFragmentUpdateRequest => typeof(StreamFragmentUpdateRequest), 
			BinaryRequestType.CommitStreamUpdateRequest => typeof(CommitStreamUpdateRequest), 
			BinaryRequestType.AbortStreamUpdateRequest => typeof(AbortStreamUpdateRequest), 
			BinaryRequestType.GetStreamUpdateStatusRequest => typeof(GetStreamUpdateStatusRequest), 
			BinaryRequestType.EnumerateStreamsRequest => typeof(EnumerateStreamsRequest), 
			BinaryRequestType.GetStreamManifestRequest => typeof(GetStreamManifestRequest), 
			BinaryRequestType.GetStreamDiffGramRequest => typeof(GetStreamDiffGramRequest), 
			BinaryRequestType.SetMultipleStreamsDataRequest => typeof(SetMultipleStreamsDataRequest), 
			BinaryRequestType.GetStreamInfoRequest => typeof(GetStreamInfoRequest), 
			BinaryRequestType.RemoveStreamsRequest => typeof(RemoveStreamsRequest), 
			BinaryRequestType.GetPriorPerformanceTraceRequest => typeof(GetPriorPerformanceTraceRequest), 
			BinaryRequestType.GetCollabVectorClockRequest => typeof(GetCollabVectorClockRequest), 
			_ => typeof(UnknownCellRequest), 
		};
	}
}
