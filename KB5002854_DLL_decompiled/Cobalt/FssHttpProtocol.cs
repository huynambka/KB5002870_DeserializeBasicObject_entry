using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Reflection;
using Cobalt.Serialization;

namespace Cobalt;

public static class FssHttpProtocol
{
	public static class Versions
	{
		public const string InitialRelease = "1.0";

		public const string SupportGetDocsMetaInfo = "1.1";

		public const string SharedLocksAddToEditorsTable = "1.2";

		public const string SupportVersioningRequests = "1.3";

		public const string SupportEnumerateEditorsTable = "1.4";

		public const string SupportLargeQuotaSizes = "1.5";

		public const int SupportLargeQuotaSizesInt = 5;

		public const string CurrentVersion = "1.5";

		public const int CurrentMajorVersion = 1;

		public const int CurrentMinorVersion = 5;
	}

	internal delegate void WriteBinaryContent(uint cellRequestId);

	internal delegate Error ReadBinaryContent(RequestBatch requestBatch, RequestIdTracker requestIdTracker, uint cellRequestId, XmlReader xmlReader, bool createRequestsIfNecessary);

	public class FssHttpRequestInfo
	{
		private class InfoCache
		{
			public readonly string RequestSubTypeAttribute;

			private Type _singleType;

			private readonly Dictionary<string, Type> _requestSubTypeToType;

			public Type SingleType => _singleType;

			public InfoCache()
			{
			}

			public InfoCache(string requestSubTypeAttribute)
			{
				RequestSubTypeAttribute = requestSubTypeAttribute;
				_requestSubTypeToType = new Dictionary<string, Type>();
			}

			public void SetSingleType(Type type)
			{
				_singleType = type;
			}

			public void AddSubType(string subRequestType, Type type)
			{
				if (_requestSubTypeToType.ContainsKey(subRequestType))
				{
					throw new ArgumentException("");
				}
				_requestSubTypeToType.Add(subRequestType, type);
			}

			public Type GetRequestForRequestSubType(string requestSubType)
			{
				if (_requestSubTypeToType.TryGetValue(requestSubType, out var value))
				{
					return value;
				}
				return typeof(UnsupportedRequest);
			}
		}

		private static readonly Dictionary<string, InfoCache> FssHttpRequestTypeToInfo;

		static FssHttpRequestInfo()
		{
			FssHttpRequestTypeToInfo = new Dictionary<string, InfoCache>
			{
				{
					"AmIAlone",
					new InfoCache()
				},
				{
					"Coauth",
					new InfoCache("CoauthRequestType")
				},
				{
					"EditorsTable",
					new InfoCache("EditorsTableRequestType")
				},
				{
					"ExclusiveLock",
					new InfoCache("ExclusiveLockRequestType")
				},
				{
					"FileOperation",
					new InfoCache("FileOperation")
				},
				{
					"Properties",
					new InfoCache("Properties")
				},
				{
					"LockStatus",
					new InfoCache()
				},
				{
					"SchemaLock",
					new InfoCache("SchemaLockRequestType")
				},
				{
					"ServerTime",
					new InfoCache()
				},
				{
					"WhoAmI",
					new InfoCache()
				},
				{
					"Versioning",
					new InfoCache("VersioningRequestType")
				},
				{
					"General",
					new InfoCache("GeneralRequestType")
				}
			};
			EnsureCachedRequestTypes();
		}

		public static string GetRequestSubTypeAttribute(string fssHttpRequestType)
		{
			if (!FssHttpRequestTypeToInfo.TryGetValue(fssHttpRequestType, out var value))
			{
				throw new ArgumentException("");
			}
			return value.RequestSubTypeAttribute;
		}

		public static Type TypeFromFssHttpRequestType(string fssHttpRequestType, XmlAttributeCache xmlAttributeCache)
		{
			if (!FssHttpRequestTypeToInfo.TryGetValue(fssHttpRequestType, out var value))
			{
				return typeof(UnsupportedRequest);
			}
			if (value.RequestSubTypeAttribute == null)
			{
				return value.SingleType;
			}
			return value.GetRequestForRequestSubType(xmlAttributeCache.AttributeAsString(value.RequestSubTypeAttribute));
		}

		private static void CacheFssHttpTypeDetailsForRequest(Type requestType)
		{
			FssHttpSerializableAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<FssHttpSerializableAttribute>(requestType);
			if (singleCustomAttribute == null)
			{
				throw new ArgumentException("");
			}
			if (!FssHttpRequestTypeToInfo.TryGetValue(singleCustomAttribute.FssHttpRequestType, out var value))
			{
				throw new ArgumentException("");
			}
			if (singleCustomAttribute.FssHttpRequestSubType == null)
			{
				value.SetSingleType(requestType);
			}
			else
			{
				value.AddSubType(singleCustomAttribute.FssHttpRequestSubType, requestType);
			}
		}

		private static void EnsureCachedRequestTypes()
		{
			CacheFssHttpTypeDetailsForRequest(typeof(CheckExclusiveLockAvailabilityRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(CheckCoauthLockAvailabilityRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(CheckSchemaLockAvailabilityRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ConvertExclusiveLockToSchemaLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ConvertExclusiveLockWithCoauthTransitionRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ConvertCoauthLockToExclusiveLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ConvertSchemaLockToExclusiveLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ExitCoauthoringRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(GetCoauthoringStatusRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(GetExclusiveLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(GetSchemaLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(JoinCoauthoringRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(LockStatusRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(MarkCoauthTransitionCompleteRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(RefreshCoauthoringSessionRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(RefreshExclusiveLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(RefreshSchemaLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ReleaseExclusiveLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ReleaseSchemaLockRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(ServerTimeRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(WhoAmIRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(AmIAloneRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(JoinEditingSessionRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(LeaveEditingSessionRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(RefreshEditingSessionRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(RemoveEditorMetadataRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(UpdateEditorMetadataRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(EnumerateEditorsRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(EditorsPropertyCheckRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(RenameFileRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(DeleteFileRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(PropertyGetRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(PropertyEnumerateRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(GetVersionListRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(RestoreVersionRequest));
			CacheFssHttpTypeDetailsForRequest(typeof(CapabilitiesRequest));
		}
	}

	internal static bool IsRoundtripInput(XmlProtocolReader xmlProtocolReader)
	{
		try
		{
			return xmlProtocolReader.FirstElementName.Equals("RequestVersion", StringComparison.InvariantCultureIgnoreCase);
		}
		catch (XmlException)
		{
			return false;
		}
	}

	internal static bool IsRoundtripOutput(XmlProtocolReader xmlProtocolReader)
	{
		try
		{
			return xmlProtocolReader.FirstElementName.Equals("ResponseVersion", StringComparison.InvariantCultureIgnoreCase);
		}
		catch (XmlException)
		{
			return false;
		}
	}

	public static bool IsRequestTypeSupported(Type requestType)
	{
		if (!requestType.IsDerivedFrom<IRequestFssHttpSerialization>())
		{
			return BinaryProtocol.IsRequestTypeSupported(requestType);
		}
		return true;
	}

	public static bool IsRequestSupported(Request request)
	{
		if (!(request is IRequestFssHttpSerialization))
		{
			return BinaryProtocol.IsRequestSupported(request);
		}
		return true;
	}

	internal static void SerializeRoundtripInput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, XmlWriter xmlWriter)
	{
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				GenericRequestBatchOption genericRequestBatchOption = roundtrip.RequestBatchOptions.OptionOrNull<GenericRequestBatchOption>() ?? new GenericRequestBatchOption();
				xmlWriter.WriteStartElement("RequestVersion", "http://schemas.microsoft.com/sharepoint/soap/");
				xmlWriter.WriteAttributeString("Version", genericRequestBatchOption.Input.ClientProtocolVersionNumber.MajorVersion.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("MinorVersion", genericRequestBatchOption.Input.ClientProtocolVersionNumber.MinorVersion.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("RequestCollection", "http://schemas.microsoft.com/sharepoint/soap/");
				xmlWriter.WriteAttributeString("CorrelationId", genericRequestBatchOption.Input.CorrelationId);
				xmlWriter.WriteStartElement("Request");
				if (!string.IsNullOrEmpty(genericRequestBatchOption.Input.DocUrl))
				{
					xmlWriter.WriteAttributeString("Url", genericRequestBatchOption.Input.DocUrl);
				}
				if (!string.IsNullOrEmpty(genericRequestBatchOption.Input.ResourceId))
				{
					xmlWriter.WriteAttributeString("ResourceID", genericRequestBatchOption.Input.ResourceId);
				}
				if (genericRequestBatchOption.Input.UseResourceId)
				{
					xmlWriter.WriteAttributeString("UseResourceID", genericRequestBatchOption.Input.UseResourceId.ToString(CultureInfo.InvariantCulture));
				}
				if (genericRequestBatchOption.Input.UseResourceId && !string.IsNullOrEmpty(genericRequestBatchOption.Input.ParentFolderResourceId))
				{
					xmlWriter.WriteAttributeString("ParentFolderResourceID", genericRequestBatchOption.Input.ParentFolderResourceId);
				}
				xmlWriter.WriteAttributeString("RequestToken", "1");
				if (genericRequestBatchOption.Input.ShouldReturnDisambiguatedFileName.HasValue)
				{
					xmlWriter.WriteAttributeString("ShouldReturnDisambiguatedFileName", genericRequestBatchOption.Input.ShouldReturnDisambiguatedFileName.Value.ToString(CultureInfo.InvariantCulture));
				}
				if (!string.IsNullOrEmpty(genericRequestBatchOption.Input.ClientPersistableFileId))
				{
					xmlWriter.WriteAttributeString("ClientPersistableFileId", genericRequestBatchOption.Input.ClientPersistableFileId);
				}
				if (roundtrip.CoreRequestBatchOption.Input.UserAgent != null)
				{
					if (!roundtrip.CoreRequestBatchOption.Input.UserAgent.LegacyGuid.IsEmpty)
					{
						xmlWriter.WriteAttributeString("UserAgent", roundtrip.CoreRequestBatchOption.Input.UserAgent.LegacyGuid.ToString());
					}
					xmlWriter.WriteAttributeString("Build", roundtrip.CoreRequestBatchOption.Input.UserAgent.ClientBuildNumber.ToString());
					xmlWriter.WriteAttributeString("UserAgentClient", roundtrip.CoreRequestBatchOption.Input.UserAgent.Client.Id);
					xmlWriter.WriteAttributeString("UserAgentPlatform", roundtrip.CoreRequestBatchOption.Input.UserAgent.Platform.Id);
				}
				if (roundtrip.CoreRequestBatchOption.Input.RoundtripClientScenario.GetUInt32Value() != 0)
				{
					xmlWriter.WriteAttributeString("MetaData", roundtrip.CoreRequestBatchOption.Input.RoundtripClientScenario.GetUInt32Value().ToString(CultureInfo.InvariantCulture));
				}
				if (roundtrip.CoreRequestBatchOption.Input.RequestRepeatInterval != 0)
				{
					xmlWriter.WriteAttributeString("Interval", roundtrip.CoreRequestBatchOption.Input.RequestRepeatInterval.ToString(CultureInfo.InvariantCulture));
				}
				if (roundtrip.CoreRequestBatchOption.Input.TestOption != 0)
				{
					xmlWriter.WriteAttributeString("TestOption", roundtrip.CoreRequestBatchOption.Input.TestOption.ToString(CultureInfo.InvariantCulture));
				}
				GenericPropertiesRequestBatchOption genericPropertiesRequestBatchOption = roundtrip.RequestBatchOptions.OptionOrNull<GenericPropertiesRequestBatchOption>();
				if (genericPropertiesRequestBatchOption != null && genericPropertiesRequestBatchOption.Input != null)
				{
					xmlWriter.WriteStartElement("GenericProperties");
					foreach (Property property in genericPropertiesRequestBatchOption.Input.Properties)
					{
						xmlWriter.WriteStartElement("Property");
						xmlWriter.WriteAttributeString("Id", property.Id);
						xmlWriter.WriteAttributeString("Value", property.Value.SerializeToXmlText());
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
				}
				DiagnosticRequestBatchOption diagnosticRequestBatchOption = roundtrip.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
				if (diagnosticRequestBatchOption != null && diagnosticRequestBatchOption.Input != null)
				{
					xmlWriter.WriteStartElement("DiagnosticOptions");
					xmlWriter.WriteAttributeString("EnableLogging", diagnosticRequestBatchOption.Input.EnableLogging ? bool.TrueString : bool.FalseString);
					xmlWriter.WriteAttributeString("VerbosityLevel", ((int)diagnosticRequestBatchOption.Input.LoggingLevel).ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("GetBuildNumber", diagnosticRequestBatchOption.Input.GetBuildNumber ? bool.TrueString : bool.FalseString);
					xmlWriter.WriteAttributeString("GetTelemetryInfo", diagnosticRequestBatchOption.Input.GetTelemetryInfo ? bool.TrueString : bool.FalseString);
					xmlWriter.WriteAttributeString("CachePerformanceTrace", diagnosticRequestBatchOption.Input.CachePerformanceTrace ? bool.TrueString : bool.FalseString);
					xmlWriter.WriteAttributeString("PerformanceTraceType", ((int)diagnosticRequestBatchOption.Input.PerformanceTraceType).ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("PerformanceTraceEventThresholdMsec", diagnosticRequestBatchOption.Input.PerformanceTraceEventThresholdMsec.ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("ForcedRequestBatchFailures", unchecked((uint)diagnosticRequestBatchOption.Input.ForcedRequestBatchFailures).ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteStartElement("EnableTags");
					if (diagnosticRequestBatchOption.Input.LoggingTags != null)
					{
						Enumerator<ComponentId> enumerator2 = diagnosticRequestBatchOption.Input.LoggingTags.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								ComponentId current2 = enumerator2.Current;
								xmlWriter.WriteStartElement("Tag");
								xmlWriter.WriteAttributeString("Id", ((int)current2).ToString(CultureInfo.InvariantCulture));
								xmlWriter.WriteEndElement();
							}
						}
						finally
						{
							((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
						}
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				IEnumerable<Request> requestsInDependencySortedOrder = roundtrip.GetRequestsInDependencySortedOrder();
				bool flag = false;
				foreach (Request item in requestsInDependencySortedOrder)
				{
					if (BinaryProtocol.IsRequestSupported(item))
					{
						if (requestIdTracker.Contains(item))
						{
							continue;
						}
						uint requestTrackerGroupId = requestIdTracker.NewId();
						xmlWriter.WriteStartElement("SubRequest");
						xmlWriter.WriteAttributeString("SubRequestToken", requestTrackerGroupId.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteAttributeString("Type", "Cell");
						FilePartitionId? partitionId = item.SinglePartitionId;
						Predicate<Request> requestFilter = delegate(Request r)
						{
							if (BinaryProtocol.IsRequestTypeSupported(r.GetType()))
							{
								FilePartitionId? singlePartitionId2 = r.SinglePartitionId;
								FilePartitionId? filePartitionId = partitionId;
								if (singlePartitionId2.HasValue == filePartitionId.HasValue)
								{
									if (singlePartitionId2.HasValue)
									{
										return singlePartitionId2.GetValueOrDefault() == filePartitionId.GetValueOrDefault();
									}
									return true;
								}
								return false;
							}
							return false;
						};
						Atom atom = BinaryProtocol.SerializeRoundtripInput(roundtrip, requestIdTracker, requestFilter, null, requestTrackerGroupId);
						XmlAttributeCache xmlAttributeCache = new XmlAttributeCache();
						SerializeDependencies(item, requestIdTracker, xmlAttributeCache);
						xmlAttributeCache.WriteAttributes(xmlWriter);
						xmlWriter.WriteStartElement("SubRequestData");
						XmlAttributeCache xmlAttributeCache2 = new XmlAttributeCache();
						Request request = item.RequestBatch.Requests.FirstOrDefault((Request x) => x is PutChangesRequest && x.SinglePartitionId == partitionId && x.RequestOptions.HasOption<WssCellRequestOption>()) ?? item;
						if (request.RequestOptions.HasOption<WssCellRequestOption>())
						{
							request.WssCellRequestOption.SerializeInputAttributes(xmlAttributeCache2);
						}
						xmlAttributeCache2.SetAttribute("BinaryDataSize", (uint)atom.Length);
						xmlAttributeCache2.WriteAttributes(xmlWriter);
						if (partitionId.HasValue)
						{
							xmlWriter.WriteAttributeString("PartitionID", partitionId.ToString());
						}
						foreach (Request item2 in requestIdTracker)
						{
							if (item2 is PutChangesRequest { SinglePartitionId: var singlePartitionId } putChangesRequest && singlePartitionId == partitionId)
							{
								xmlWriter.WriteAttributeString("BypassLockID", putChangesRequest.Input.LockId.ToString());
								break;
							}
						}
						XmlUtils.WriteBytes(xmlWriter, atom);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteEndElement();
					}
					else if (item.RequestCategory == RequestCategory.DocMetaInfoAndVersions)
					{
						if (flag)
						{
							continue;
						}
						foreach (Request request2 in roundtrip.GetRequests(RequestCategory.DocMetaInfoAndVersions))
						{
							if (request2.GetType() == typeof(VersionsRequest))
							{
								uint id = requestIdTracker.NewId();
								xmlWriter.WriteStartElement("SubRequest");
								xmlWriter.WriteAttributeString("SubRequestToken", id.ToString(CultureInfo.InvariantCulture));
								xmlWriter.WriteAttributeString("Type", "GetVersions");
								xmlWriter.WriteEndElement();
								requestIdTracker.MapRequestToId(request2, id);
							}
							else if (request2.GetType() == typeof(DocMetaInfoRequest))
							{
								uint id2 = requestIdTracker.NewId();
								xmlWriter.WriteStartElement("SubRequest");
								xmlWriter.WriteAttributeString("SubRequestToken", id2.ToString(CultureInfo.InvariantCulture));
								xmlWriter.WriteAttributeString("Type", "GetDocMetaInfo");
								xmlWriter.WriteEndElement();
								requestIdTracker.MapRequestToId(request2, id2);
							}
						}
						flag = true;
					}
					else if (item.RequestCategory == RequestCategory.Coauth || item.RequestCategory == RequestCategory.CoauthExtensions || item.RequestCategory == RequestCategory.EditorsTable || item.RequestCategory == RequestCategory.FileOperation || item.RequestCategory == RequestCategory.Versioning || item.RequestCategory == RequestCategory.Properties || item.RequestCategory == RequestCategory.General)
					{
						IRequestFssHttpSerialization requestFssHttpSerialization = item as IRequestFssHttpSerialization;
						FssHttpSerializableAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<FssHttpSerializableAttribute>(item.GetType());
						if (requestFssHttpSerialization == null || singleCustomAttribute == null)
						{
							throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Request {0} does not support MS-FSSHTTP serialization.", new object[1] { item.GetType().Name }));
						}
						uint id3 = requestIdTracker.NewId();
						xmlWriter.WriteStartElement("SubRequest");
						xmlWriter.WriteAttributeString("SubRequestToken", id3.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteAttributeString("Type", singleCustomAttribute.FssHttpRequestType);
						XmlAttributeCache xmlAttributeCache3 = new XmlAttributeCache();
						SerializeDependencies(item, requestIdTracker, xmlAttributeCache3);
						xmlAttributeCache3.WriteAttributes(xmlWriter);
						xmlWriter.WriteStartElement("SubRequestData");
						XmlAttributeCache xmlAttributeCache4 = new XmlAttributeCache();
						requestFssHttpSerialization.SerializeRequestInputToFssHttp(xmlAttributeCache4);
						string requestSubTypeAttribute = FssHttpRequestInfo.GetRequestSubTypeAttribute(singleCustomAttribute.FssHttpRequestType);
						if (requestSubTypeAttribute != null)
						{
							xmlAttributeCache4.SetAttribute(requestSubTypeAttribute, singleCustomAttribute.FssHttpRequestSubType);
						}
						xmlAttributeCache4.WriteAttributes(xmlWriter);
						requestFssHttpSerialization.SerializeRequestInputToFssHttp(xmlWriter);
						if (item is UpdateEditorMetadataRequest updateEditorMetadataRequest)
						{
							XmlUtils.WriteBytes(xmlWriter, updateEditorMetadataRequest.Input.Value);
						}
						xmlWriter.WriteEndElement();
						xmlWriter.WriteEndElement();
						requestIdTracker.MapRequestToId(item, id3);
					}
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
			}
			catch (XmlException ex)
			{
				if (ex.HResult == -2146232000)
				{
					throw new ErrorExceptionTag(18994066u, ErrorValue.QuotaExceeded);
				}
				throw new ErrorExceptionTag(18994067u, ErrorValue.InternalImplementationFailure45);
			}
		}
	}

	internal static void SerializeRoundtripOutput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, XmlWriter xmlWriter, WriteBinaryContent writeBinaryContent)
	{
		try
		{
			xmlWriter.WriteStartElement("ResponseVersion", "http://schemas.microsoft.com/sharepoint/soap/");
			GenericRequestBatchOption genericRequestBatchOption = roundtrip.RequestBatchOptions.OptionOrNull<GenericRequestBatchOption>() ?? new GenericRequestBatchOption();
			xmlWriter.WriteAttributeString("Version", genericRequestBatchOption.Output.ServerProtocolVersionNumber.MajorVersion.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("MinorVersion", genericRequestBatchOption.Output.ServerProtocolVersionNumber.MinorVersion.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("ResponseCollection", "http://schemas.microsoft.com/sharepoint/soap/");
			if (!string.IsNullOrEmpty(genericRequestBatchOption.Output.WebUrl))
			{
				xmlWriter.WriteAttributeString("WebUrl", genericRequestBatchOption.Output.WebUrl);
				xmlWriter.WriteAttributeString("WebUrlIsEncoded", genericRequestBatchOption.Output.WebUrlIsEncoded ? bool.TrueString : bool.FalseString);
			}
			xmlWriter.WriteStartElement("Response", "http://schemas.microsoft.com/sharepoint/soap/");
			if (genericRequestBatchOption.Output.DocUrl != null)
			{
				xmlWriter.WriteAttributeString("Url", genericRequestBatchOption.Output.DocUrl);
				xmlWriter.WriteAttributeString("UrlIsEncoded", genericRequestBatchOption.Output.DocUrlIsEncoded ? bool.TrueString : bool.FalseString);
			}
			xmlWriter.WriteAttributeString("RequestToken", "1");
			xmlWriter.WriteAttributeString("HealthScore", genericRequestBatchOption.Output.HealthScore.ToString());
			xmlWriter.WriteAttributeString("IntervalOverride", genericRequestBatchOption.Output.RequestIntervalOverride.ToString());
			if (!string.IsNullOrEmpty(genericRequestBatchOption.Output.ResourceId))
			{
				xmlWriter.WriteAttributeString("ResourceID", genericRequestBatchOption.Output.ResourceId);
			}
			if (!string.IsNullOrEmpty(genericRequestBatchOption.Output.SuggestedFileName))
			{
				xmlWriter.WriteAttributeString("SuggestedFileName", genericRequestBatchOption.Output.SuggestedFileName);
			}
			DiagnosticRequestBatchOption diagnosticRequestBatchOption = roundtrip.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
			if (diagnosticRequestBatchOption != null && diagnosticRequestBatchOption.Output != null)
			{
				xmlWriter.WriteStartElement("DiagnosticOptions");
				if (!diagnosticRequestBatchOption.Output.BuildNumber.IsNil)
				{
					xmlWriter.WriteAttributeString("BuildNumber", diagnosticRequestBatchOption.Output.BuildNumber.ToString());
				}
				if (diagnosticRequestBatchOption.Output.TelemetryInfo != null)
				{
					xmlWriter.WriteStartElement("TelemetryInfo");
					XmlUtils.WriteBytes(xmlWriter, CobaltSerializable.Serialize(diagnosticRequestBatchOption.Output.TelemetryInfo));
					xmlWriter.WriteEndElement();
				}
				if (diagnosticRequestBatchOption.Output.CachedPerformanceTraceKey != null)
				{
					xmlWriter.WriteStartElement("CachedPerformanceTraceKey");
					XmlUtils.WriteBytes(xmlWriter, diagnosticRequestBatchOption.Output.CachedPerformanceTraceKey);
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteStartElement("LogContent");
				XmlUtils.WriteBytes(xmlWriter, diagnosticRequestBatchOption.Output.Log);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
			}
			Request[] array = roundtrip.Requests.Where((Request x) => BinaryProtocol.IsRequestTypeSupported(x.GetType())).ToArray();
			Dictionary<uint, List<Request>> dictionary = new Dictionary<uint, List<Request>>();
			Request[] array2 = array;
			foreach (Request request in array2)
			{
				uint groupForRequest = requestIdTracker.GetGroupForRequest(request);
				dictionary.GetAddIfNot(groupForRequest).Add(request);
			}
			foreach (KeyValuePair<uint, List<Request>> item in dictionary)
			{
				uint key = item.Key;
				List<Request> value = item.Value;
				bool flag = true;
				FssHttpError fssHttpError = null;
				XmlAttributeCache xmlAttributeCache = new XmlAttributeCache();
				Request request2 = null;
				string value2 = null;
				using (List<Request>.Enumerator enumerator2 = value.GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						Request current2 = enumerator2.Current;
						ServerDiagnosticOption serverDiagnosticOption = current2.RequestOptions.OptionOrNull<ServerDiagnosticOption>();
						if (serverDiagnosticOption != null)
						{
							value2 = serverDiagnosticOption.Output.CorrelationId;
						}
						FssHttpError fssHttpError2 = FssHttpError.MapToFssHttpError(current2.Error, forBinaryProtocol: true);
						if (fssHttpError2 != null)
						{
							flag = false;
							if (fssHttpError2.ErrorType == typeof(FssHttpError.CoauthError) || fssHttpError2.IsError(ErrorValue.RequestDependencyNotSatisfied))
							{
								fssHttpError = fssHttpError2;
								request2 = current2;
							}
							if (fssHttpError2.AsCsiError == FssHttpError.CsiError.ClockReversed && roundtrip.CoreRequestBatchOption.Input.UserAgent != null && roundtrip.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.OneNote && roundtrip.CoreRequestBatchOption.Input.UserAgent.Platform == UserAgentPlatform.Known.WinDesktop && roundtrip.CoreRequestBatchOption.Input.UserAgent.ClientBuildNumber.Major == 14 && current2 is QueryChangesRequest queryChangesRequest)
							{
								OpaqueKnowledge containedKnowledge = queryChangesRequest.Input.Knowledge.GetContainedKnowledge<OpaqueKnowledge>();
								ExtendedGuid key2 = new ExtendedGuid(new Guid("{7466F934-685A-483f-AE08-A15481F2C97D}"), 1u);
								if (containedKnowledge == null || !containedKnowledge.Dictionary.ContainsKey(key2))
								{
									Knowledge.Builder builder = new Knowledge.Builder();
									OpaqueKnowledge.Builder builder2 = new OpaqueKnowledge.Builder();
									AtomBuilder atomBuilder = new AtomBuilder();
									byte[] buffer = new byte[2150];
									atomBuilder.Write(buffer, 0, 2150);
									builder2.SetData(key2, atomBuilder.FinishBuild());
									builder.AddContainedKnowledge(builder2.FinishBuild());
									queryChangesRequest.NoChanges();
									queryChangesRequest.Output.LearnedKnowledge = builder.FinishBuild();
									queryChangesRequest.ForceSetCompletedSuccessfully();
									flag = true;
									Log.WriteTag(7438784u, ComponentId.ProtocolSerialization, Log.Level.Info, "BadKnowledge thrown and O14 Onenote detected; converting to NoChanges with 2.1k knowledge response.");
								}
							}
						}
						if (xmlAttributeCache.Count == 0 && current2.RequestOptions.HasOption<WssCellRequestOption>())
						{
							current2.WssCellRequestOption.SerializeOutputAttributes(xmlAttributeCache);
						}
					}
				}
				xmlWriter.WriteStartElement("SubResponse", "http://schemas.microsoft.com/sharepoint/soap/");
				xmlWriter.WriteAttributeString("SubRequestToken", key.ToString(CultureInfo.InvariantCulture));
				if (!string.IsNullOrEmpty(value2))
				{
					xmlWriter.WriteAttributeString("ServerCorrelationId", value2);
				}
				if (flag)
				{
					xmlWriter.WriteAttributeString("ErrorCode", "Success");
					xmlWriter.WriteAttributeString("HResult", "0");
				}
				else if (fssHttpError != null && fssHttpError.IsError(ErrorValue.RequestDependencyNotSatisfied))
				{
					xmlWriter.WriteAttributeString("ErrorCode", FssHttpError.GetFssHttpDependencyResultErrorCode(request2));
					xmlWriter.WriteAttributeString("HResult", 2147500037u.ToString(CultureInfo.InvariantCulture));
				}
				else if (fssHttpError != null)
				{
					xmlWriter.WriteAttributeString("ErrorCode", fssHttpError.AsCoauthError.ToString());
					xmlWriter.WriteAttributeString("HResult", 2147500037u.ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					xmlWriter.WriteAttributeString("ErrorCode", "CellRequestFail");
					xmlWriter.WriteAttributeString("HResult", 2147500037u.ToString(CultureInfo.InvariantCulture));
				}
				if (fssHttpError == null)
				{
					xmlWriter.WriteStartElement("SubResponseData");
					xmlAttributeCache.WriteAttributes(xmlWriter);
					bool flag2 = true;
					try
					{
						writeBinaryContent(key);
					}
					catch (Exception ex)
					{
						if (HostServices.Current.IsInternalHostException(ex))
						{
							throw;
						}
						flag2 = false;
						Log.WriteTag(7438785u, ComponentId.CellStorage, Log.Level.Error, "FssHttpProtocol.SerializeRoundtripOutput threw exception while writing binary payload: {0}", ex.ToString());
					}
					finally
					{
						xmlWriter.WriteEndElement();
					}
					if (!flag2)
					{
						xmlWriter.WriteStartElement("SubResponseStreamInvalid");
						xmlWriter.WriteEndElement();
					}
				}
				xmlWriter.WriteEndElement();
			}
			foreach (Request request3 in roundtrip.Requests)
			{
				if (BinaryProtocol.IsRequestTypeSupported(request3.GetType()) || request3 is NoOpRequest)
				{
					continue;
				}
				if (request3.GetType() == typeof(VersionsRequest))
				{
					VersionsRequest versionsRequest = request3 as VersionsRequest;
					uint idForRequest = requestIdTracker.GetIdForRequest(request3);
					xmlWriter.WriteStartElement("SubResponse", "http://schemas.microsoft.com/sharepoint/soap/");
					xmlWriter.WriteAttributeString("SubRequestToken", idForRequest.ToString(CultureInfo.InvariantCulture));
					if (request3.CompletedSuccessfully)
					{
						xmlWriter.WriteAttributeString("ErrorCode", "Success");
						xmlWriter.WriteAttributeString("HResult", "0");
						versionsRequest.SerializeOutput(xmlWriter);
					}
					else
					{
						FssHttpError.WriteToXml(request3.Error, null, writeHResultValue: false, xmlWriter);
					}
					xmlWriter.WriteEndElement();
					continue;
				}
				if (request3.GetType() == typeof(DocMetaInfoRequest))
				{
					DocMetaInfoRequest docMetaInfoRequest = request3 as DocMetaInfoRequest;
					uint idForRequest2 = requestIdTracker.GetIdForRequest(request3);
					xmlWriter.WriteStartElement("SubResponse", "http://schemas.microsoft.com/sharepoint/soap/");
					xmlWriter.WriteAttributeString("SubRequestToken", idForRequest2.ToString(CultureInfo.InvariantCulture));
					if (request3.CompletedSuccessfully)
					{
						xmlWriter.WriteAttributeString("ErrorCode", "Success");
						xmlWriter.WriteAttributeString("HResult", "0");
						docMetaInfoRequest.SerializeOutput(xmlWriter);
					}
					else
					{
						FssHttpError.WriteToXml(request3.Error, null, writeHResultValue: false, xmlWriter);
					}
					xmlWriter.WriteEndElement();
					continue;
				}
				if (IsRequestTypeSupported(request3.GetType()))
				{
					IRequestFssHttpSerialization requestFssHttpSerialization = request3 as IRequestFssHttpSerialization;
					FssHttpSerializableAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<FssHttpSerializableAttribute>(request3.GetType());
					if (requestFssHttpSerialization == null || singleCustomAttribute == null)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Request {0} does not support MS-FSSHTTP serialization.", new object[1] { request3.GetType().Name }));
					}
					uint idForRequest3 = requestIdTracker.GetIdForRequest(request3);
					xmlWriter.WriteStartElement("SubResponse", "http://schemas.microsoft.com/sharepoint/soap/");
					xmlWriter.WriteAttributeString("SubRequestToken", idForRequest3.ToString(CultureInfo.InvariantCulture));
					if (request3.CompletedSuccessfully)
					{
						xmlWriter.WriteAttributeString("ErrorCode", "Success");
						xmlWriter.WriteAttributeString("HResult", "0");
						xmlWriter.WriteStartElement("SubResponseData");
						XmlAttributeCache xmlAttributeCache2 = new XmlAttributeCache();
						requestFssHttpSerialization.SerializeRequestOutputToFssHttp(xmlAttributeCache2);
						xmlAttributeCache2.WriteAttributes(xmlWriter);
						requestFssHttpSerialization.SerializeRequestOutputToFssHttp(xmlWriter);
						if (request3 is GetVersionListRequest getVersionListRequest)
						{
							getVersionListRequest.SerializeVersionListToXml(xmlWriter);
						}
						xmlWriter.WriteEndElement();
					}
					else
					{
						FssHttpError.WriteToXml(request3.Error, request3, writeHResultValue: true, xmlWriter);
						xmlWriter.WriteStartElement("SubResponseData");
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					continue;
				}
				throw new ArgumentException("RequestBatch contains unsupported request types");
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		catch (XmlException ex2)
		{
			if (ex2.HResult == -2146232000)
			{
				throw new ErrorException(ErrorValue.QuotaExceeded);
			}
			throw new ErrorException(ErrorValue.InternalImplementationFailure45);
		}
	}

	internal static void DeserializeRoundtripInput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, XmlReader xmlReader, QuotaLimits quotaLimits = null)
	{
		if (xmlReader.Name != "RequestVersion" && !xmlReader.ReadToFollowing("RequestVersion"))
		{
			return;
		}
		GenericRequestBatchOption genericRequestBatchOption = roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>();
		genericRequestBatchOption.Input.ClientProtocolVersionNumber = ProtocolVersionNumber.Current;
		try
		{
			int num = int.Parse(xmlReader.GetAttribute("Version"));
			int minor = int.Parse(xmlReader.GetAttribute("MinorVersion"));
			genericRequestBatchOption.Input.ClientProtocolVersionNumber = new ProtocolVersionNumber(num, minor);
			if (num < 2)
			{
				throw new Exception();
			}
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			throw new ErrorException(FssHttpError.MapFromFssHttpError(new FssHttpError(FssHttpError.CoauthError.IncompatibleVersion)));
		}
		if (!xmlReader.ReadToFollowing("RequestCollection"))
		{
			return;
		}
		genericRequestBatchOption.Input.CorrelationId = xmlReader.GetAttribute("CorrelationId");
		if (!xmlReader.ReadToFollowing("Request"))
		{
			return;
		}
		genericRequestBatchOption.Input.DocUrl = xmlReader.GetAttribute("Url");
		string attribute = xmlReader.GetAttribute("ShouldReturnDisambiguatedFileName");
		if (!string.IsNullOrEmpty(attribute))
		{
			genericRequestBatchOption.Input.ShouldReturnDisambiguatedFileName = Convert.ToBoolean(attribute);
		}
		genericRequestBatchOption.Input.ClientPersistableFileId = xmlReader.GetAttribute("ClientPersistableFileId");
		genericRequestBatchOption.Input.ResourceId = xmlReader.GetAttribute("ResourceID");
		string attribute2 = xmlReader.GetAttribute("UseResourceID");
		if (!string.IsNullOrEmpty(attribute2))
		{
			genericRequestBatchOption.Input.UseResourceId = bool.Parse(attribute2);
		}
		genericRequestBatchOption.Input.ParentFolderResourceId = xmlReader.GetAttribute("ParentFolderResourceID");
		string attribute3 = xmlReader.GetAttribute("Interval");
		if (!string.IsNullOrEmpty(attribute3))
		{
			roundtrip.CoreRequestBatchOption.Input.RequestRepeatInterval = ulong.Parse(attribute3);
		}
		string attribute4 = xmlReader.GetAttribute("MetaData");
		if (!string.IsNullOrEmpty(attribute4))
		{
			roundtrip.CoreRequestBatchOption.Input.RoundtripClientScenario = new RoundtripClientScenario(uint.Parse(attribute4));
		}
		string attribute5 = xmlReader.GetAttribute("TestOption");
		if (!string.IsNullOrEmpty(attribute5))
		{
			roundtrip.CoreRequestBatchOption.Input.TestOption = ulong.Parse(attribute5);
		}
		Guid.TryParse(xmlReader.GetAttribute("UserAgent"), out var result);
		ArrayGuid legacyGuid = new ArrayGuid(result);
		string attribute6 = xmlReader.GetAttribute("UserAgentClient");
		string attribute7 = xmlReader.GetAttribute("UserAgentPlatform");
		string attribute8 = xmlReader.GetAttribute("Build");
		BuildNumber clientBuildNumber = (string.IsNullOrEmpty(attribute8) ? default(BuildNumber) : new BuildNumber(attribute8));
		if (attribute6 != null)
		{
			roundtrip.CoreRequestBatchOption.Input.UserAgent = new UserAgent(UserAgentClient.Get(attribute6), UserAgentPlatform.Get(attribute7), clientBuildNumber);
		}
		else
		{
			roundtrip.CoreRequestBatchOption.Input.UserAgent = new UserAgent(legacyGuid, clientBuildNumber);
		}
		XmlReaderIterator xmlReaderIterator = new XmlReaderIterator(xmlReader);
		if (!xmlReaderIterator.GoFirstChild())
		{
			return;
		}
		while (true)
		{
			if (xmlReaderIterator.IsElement("DiagnosticOptions"))
			{
				DiagnosticRequestBatchOption diagnosticRequestBatchOption = roundtrip.RequestBatchOptions.Option<DiagnosticRequestBatchOption>();
				XmlAttributeCache elementAttributes = xmlReaderIterator.GetElementAttributes();
				diagnosticRequestBatchOption.Input.EnableLogging = elementAttributes.AttributeAsBool("EnableLogging", false);
				diagnosticRequestBatchOption.Input.LoggingLevel = (Log.Level)elementAttributes.AttributeAsUint("VerbosityLevel", 1u);
				diagnosticRequestBatchOption.Input.GetBuildNumber = elementAttributes.AttributeAsBool("GetBuildNumber", false);
				diagnosticRequestBatchOption.Input.GetTelemetryInfo = elementAttributes.AttributeAsBool("GetTelemetryInfo", false);
				diagnosticRequestBatchOption.Input.CachePerformanceTrace = elementAttributes.AttributeAsBool("CachePerformanceTrace", false);
				diagnosticRequestBatchOption.Input.PerformanceTraceType = (PerformanceTraceType)elementAttributes.AttributeAsUint("PerformanceTraceType", 0u);
				diagnosticRequestBatchOption.Input.PerformanceTraceEventThresholdMsec = elementAttributes.AttributeAsUint("PerformanceTraceEventThresholdMsec", 0u);
				diagnosticRequestBatchOption.Input.ForcedRequestBatchFailures = (ForcedRequestBatchFailures)checked((uint)elementAttributes.AttributeAsUInt64("ForcedRequestBatchFailures", 0uL));
				Builder<ComponentId> tags = ImmutableHashSet.CreateBuilder<ComponentId>();
				if (xmlReaderIterator.GoChild("EnableTags"))
				{
					xmlReaderIterator.ForEachChild(delegate
					{
						XmlAttributeCache elementAttributes2 = xmlReaderIterator.GetElementAttributes();
						tags.Add((ComponentId)elementAttributes2.AttributeAsUint("Id"));
					}, "Tag");
					xmlReaderIterator.PopToParent();
				}
				diagnosticRequestBatchOption.Input.LoggingTags = tags.ToImmutable();
			}
			if (xmlReaderIterator.IsElement("GenericProperties"))
			{
				PropertyBag properties = new PropertyBag();
				xmlReaderIterator.ForEachChild(delegate
				{
					XmlAttributeCache elementAttributes2 = xmlReaderIterator.GetElementAttributes();
					properties.Add(Property.Load(elementAttributes2.AttributeAsString("Id"), elementAttributes2.AttributeAsString("Value")));
				}, "Property");
				GenericPropertiesRequestBatchOption genericPropertiesRequestBatchOption = roundtrip.RequestBatchOptions.Option<GenericPropertiesRequestBatchOption>();
				genericPropertiesRequestBatchOption.Input.Properties = properties;
			}
			if (xmlReaderIterator.IsElement("SubRequest"))
			{
				break;
			}
			if (!xmlReaderIterator.GoNextChildOrPop())
			{
				return;
			}
		}
		int num2 = 0;
		if (quotaLimits == null)
		{
			quotaLimits = new QuotaLimits();
		}
		Request request = null;
		do
		{
			if ((num2 = checked(num2 + 1)) > quotaLimits.TotalRequestCountQuota)
			{
				throw new ErrorException(ErrorValue.QuotaExceeded);
			}
			XmlAttributeCache xmlAttributeCache = new XmlAttributeCache(xmlReader);
			XmlReader xmlReader2 = null;
			XmlAttributeCache xmlAttributeCache2 = null;
			if (xmlReader.ReadToDescendant("SubRequestData"))
			{
				xmlAttributeCache2 = new XmlAttributeCache(xmlReader);
				xmlReader2 = xmlReader;
			}
			string text = xmlAttributeCache.AttributeAsString("Type");
			if (text.Equals("Cell"))
			{
				xmlReader.MoveToContent();
				uint num3 = 0u;
				if (xmlAttributeCache.HasAttribute("SubRequestToken"))
				{
					num3 = xmlAttributeCache.AttributeAsUint("SubRequestToken");
				}
				if (roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.TrackingGroupIds)
				{
					roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.CurrentGroupId = num3;
				}
				BinaryProtocol.DeserializeRoundtripInput(roundtrip, requestIdTracker, BinaryProtocolReader.CreateInstance(CobaltStream.Get(XmlUtils.CopyXmlContentToAtom(xmlReader))), new BinaryProtocol.FssHttpBInputArgs
				{
					RequestTrackerGroupId = num3
				}, quotaLimits);
				bool flag = xmlAttributeCache.HasAttribute("DependsOn") && xmlAttributeCache.HasAttribute("DependencyType");
				bool flag2 = xmlAttributeCache2 != null && xmlAttributeCache2.Count > 0;
				if (!flag2 && !flag)
				{
					continue;
				}
				Request[] array = roundtrip.Requests.Where(BinaryProtocol.IsRequestSupported).ToArray();
				foreach (Request request2 in array)
				{
					if (requestIdTracker.GetGroupForRequest(request2) == num3)
					{
						if (flag2 && request2.RequestOptions.HasOption<WssCellRequestOption>())
						{
							request2.WssCellRequestOption.DeserializeInputAttributes(xmlAttributeCache2);
							if (xmlAttributeCache2.HasAttribute("PartitionID"))
							{
								request2.PartitionId = new FilePartitionId(xmlAttributeCache2.AttributeAsGuid("PartitionID", ArrayGuid.Empty));
							}
							if (xmlAttributeCache2.HasAttribute("BypassLockID") && request2 is PutChangesRequest)
							{
								(request2 as PutChangesRequest).Input.LockId = xmlAttributeCache2.AttributeAsLockId("BypassLockID", LockId.EmptyGuid);
							}
						}
						if (flag)
						{
							DeserializeDependencies(roundtrip, request2, xmlAttributeCache, requestIdTracker);
						}
						if (request != null && !request2.IsDependentOn(request))
						{
							RequestDependency requestDependency = RequestDependency.CreateOrderingOnlyDependency(request);
							request2.AddDependency(requestDependency, RequestDependencyType.And);
						}
					}
					request = request2;
				}
				continue;
			}
			if (text.Equals("GetVersions"))
			{
				Request request3 = roundtrip.CreateRequest(typeof(VersionsRequest));
				((VersionsRequest)request3).Input = new VersionsRequest.InputType();
				if (xmlAttributeCache.HasAttribute("SubRequestToken"))
				{
					requestIdTracker.MapRequestToId(request3, xmlAttributeCache.AttributeAsUint("SubRequestToken"));
				}
				else
				{
					request3.SetCompletedWithError(FssHttpError.MapFromFssHttpError(new FssHttpError(FssHttpError.CoauthError.InvalidArgument)));
				}
				((VersionsRequest)request3).Input = new VersionsRequest.InputType();
				if (request != null && !request3.IsDependentOn(request))
				{
					RequestDependency requestDependency2 = RequestDependency.CreateOrderingOnlyDependency(request);
					request3.AddDependency(requestDependency2, RequestDependencyType.And);
				}
				request = request3;
				continue;
			}
			if (text.Equals("GetDocMetaInfo"))
			{
				Request request4 = roundtrip.CreateRequest(typeof(DocMetaInfoRequest));
				((DocMetaInfoRequest)request4).Input = new DocMetaInfoRequest.InputType();
				if (xmlAttributeCache.HasAttribute("SubRequestToken"))
				{
					requestIdTracker.MapRequestToId(request4, xmlAttributeCache.AttributeAsUint("SubRequestToken"));
				}
				else
				{
					request4.SetCompletedWithError(FssHttpError.MapFromFssHttpError(new FssHttpError(FssHttpError.CoauthError.InvalidArgument)));
				}
				((DocMetaInfoRequest)request4).Input = new DocMetaInfoRequest.InputType();
				if (request != null && !request4.IsDependentOn(request))
				{
					RequestDependency requestDependency3 = RequestDependency.CreateOrderingOnlyDependency(request);
					request4.AddDependency(requestDependency3, RequestDependencyType.And);
				}
				request = request4;
				continue;
			}
			Type type = FssHttpRequestInfo.TypeFromFssHttpRequestType(text, xmlAttributeCache2);
			RequestAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<RequestAttribute>(type);
			if (singleCustomAttribute == null)
			{
				throw new CatastrophicBugException("TypeFromFssHttpRequestType returned a type that isn't a request type");
			}
			Request request5 = roundtrip.CreateRequest(type);
			if (!(request5 is IRequestFssHttpSerialization requestFssHttpSerialization))
			{
				request5.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
				continue;
			}
			try
			{
				requestFssHttpSerialization.DeserializeRequestInputFromFssHttp(xmlAttributeCache2);
				if (xmlReader2 != null)
				{
					requestFssHttpSerialization.DeserializeRequestInputFromFssHttp(xmlReader2);
				}
			}
			catch (XmlAttributeCache.AttributeNotExistException ex)
			{
				request5.SetCompletedWithError(FssHttpError.MapFromFssHttpError(new FssHttpError(FssHttpError.CoauthError.InvalidArgument, ex.Message)));
			}
			catch (XmlAttributeCache.AttributeWrongTypeException ex2)
			{
				request5.SetCompletedWithError(FssHttpError.MapFromFssHttpError(new FssHttpError(FssHttpError.CoauthError.InvalidArgument, ex2.Message)));
			}
			if (xmlAttributeCache.HasAttribute("SubRequestToken"))
			{
				requestIdTracker.MapRequestToId(request5, xmlAttributeCache.AttributeAsUint("SubRequestToken"));
			}
			DeserializeDependencies(roundtrip, request5, xmlAttributeCache, requestIdTracker);
			if (request != null && !request5.IsDependentOn(request))
			{
				RequestDependency requestDependency4 = RequestDependency.CreateOrderingOnlyDependency(request);
				request5.AddDependency(requestDependency4, RequestDependencyType.And);
			}
			if (request5 is UpdateEditorMetadataRequest updateEditorMetadataRequest)
			{
				xmlReader.MoveToContent();
				updateEditorMetadataRequest.Input.Value = XmlUtils.CopyXmlContentToAtom(xmlReader);
			}
			request = request5;
		}
		while (xmlReader.ReadToFollowing("SubRequest"));
	}

	internal static void DeserializeRoundtripInput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, Atom serializedInput, QuotaLimits quotaLimits = null)
	{
		DeserializeRoundtripInput(roundtrip, requestIdTracker, XmlUtils.CreateXmlReader(serializedInput, sanitize: false), quotaLimits);
	}

	internal static Error ReadBinaryContentDefault(RequestBatch requestBatch, RequestIdTracker requestIdTracker, uint cellRequestId, XmlReader xmlReader, bool createRequestsIfNecessary)
	{
		bool flag = true;
		Error result = null;
		xmlReader.MoveToContent();
		Atom atom = XmlUtils.CopyXmlContentToAtom(xmlReader);
		while (xmlReader.NodeType != XmlNodeType.EndElement || !(xmlReader.Name == "SubResponse"))
		{
			if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "SubResponseStreamInvalid")
			{
				flag = false;
				result = new Error(ErrorValue.StoreBusyRetryLater);
				break;
			}
			if (!xmlReader.Read())
			{
				break;
			}
		}
		if (flag && atom != null)
		{
			BinaryProtocol.DeserializeRoundtripOutput(requestBatch, requestIdTracker, BinaryProtocolReader.CreateInstance(CobaltStream.Get(atom)), createRequestsIfNecessary, cellRequestId);
		}
		return result;
	}

	internal static void DeserializeRoundtripOutput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, XmlReader xmlReader, ReadBinaryContent readBinaryContent, bool createRequestsIfNecessary = false)
	{
		if (xmlReader.Name != "ResponseVersion" && !xmlReader.ReadToFollowing("ResponseVersion"))
		{
			return;
		}
		ProtocolVersionNumber current = ProtocolVersionNumber.Current;
		try
		{
			int num = int.Parse(xmlReader.GetAttribute("Version"));
			int minor = int.Parse(xmlReader.GetAttribute("MinorVersion"));
			current = new ProtocolVersionNumber(num, minor);
			if (num < 2)
			{
				throw new Exception();
			}
			string attribute = xmlReader.GetAttribute("ErrorCode");
			string attribute2 = xmlReader.GetAttribute("ErrorMessage");
			if (attribute != null)
			{
				roundtrip.FailAllRequests(FssHttpError.MapFromFssHttpError(GetRequestError(attribute, attribute2)));
				return;
			}
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			throw new ErrorExceptionTag(18994068u, FssHttpError.MapFromFssHttpError(new FssHttpError(FssHttpError.CoauthError.IncompatibleVersion)));
		}
		if (!xmlReader.ReadToFollowing("Response"))
		{
			return;
		}
		XmlAttributeCache xmlAttributeCache = new XmlAttributeCache(xmlReader);
		if (xmlAttributeCache.HasAttribute("Url"))
		{
			roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>().Output.DocUrl = xmlAttributeCache.AttributeAsString("Url");
			roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>().Output.DocUrlIsEncoded = xmlAttributeCache.AttributeAsBool("UrlIsEncoded", true);
		}
		if (xmlAttributeCache.HasAttribute("ResourceID"))
		{
			roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>().Output.ResourceId = xmlAttributeCache.AttributeAsString("ResourceID");
		}
		if (xmlAttributeCache.HasAttribute("HealthScore"))
		{
			roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>().Output.HealthScore = xmlAttributeCache.AttributeAsUInt64("HealthScore");
		}
		if (xmlAttributeCache.HasAttribute("IntervalOverride"))
		{
			roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>().Output.RequestIntervalOverride = xmlAttributeCache.AttributeAsUInt64("IntervalOverride");
		}
		if (xmlAttributeCache.HasAttribute("SuggestedFileName"))
		{
			roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>().Output.SuggestedFileName = xmlAttributeCache.AttributeAsString("SuggestedFileName");
		}
		XmlReaderIterator xmlReaderIterator = new XmlReaderIterator(xmlReader);
		if (!xmlReaderIterator.GoFirstChild())
		{
			return;
		}
		while (true)
		{
			if (xmlReaderIterator.IsElement("DiagnosticOptions"))
			{
				DiagnosticRequestBatchOption diagnosticRequestBatchOption = roundtrip.RequestBatchOptions.Option<DiagnosticRequestBatchOption>();
				string value = xmlReaderIterator.GetElementAttributes().AttributeAsString("BuildNumber", "");
				if (!string.IsNullOrWhiteSpace(value))
				{
					diagnosticRequestBatchOption.Output.BuildNumber = new BuildNumber(value);
				}
				if (xmlReaderIterator.GoFirstChild())
				{
					bool flag;
					do
					{
						flag = false;
						if (xmlReaderIterator.IsElement("LogContent"))
						{
							Atom data;
							bool flag2 = xmlReaderIterator.ReadBinaryContentAndGoNextChildOrPop(out data);
							diagnosticRequestBatchOption.Output.Log = data;
							if (!flag2)
							{
								break;
							}
							flag = true;
						}
						else if (xmlReaderIterator.IsElement("TelemetryInfo"))
						{
							Atom data2;
							bool flag3 = xmlReaderIterator.ReadBinaryContentAndGoNextChildOrPop(out data2);
							try
							{
								diagnosticRequestBatchOption.Output.TelemetryInfo = CobaltSerializable.Deserialize<RequestBatchTelemetry>(data2);
							}
							catch (Exception)
							{
							}
							if (!flag3)
							{
								break;
							}
							flag = true;
						}
						else if (xmlReaderIterator.IsElement("CachedPerformanceTraceKey"))
						{
							Atom data3;
							bool flag4 = xmlReaderIterator.ReadBinaryContentAndGoNextChildOrPop(out data3);
							diagnosticRequestBatchOption.Output.CachedPerformanceTraceKey = data3;
							if (!flag4)
							{
								break;
							}
							flag = true;
						}
					}
					while (flag || xmlReaderIterator.GoNextChildOrPop());
				}
			}
			if (xmlReaderIterator.IsElement("SubResponse"))
			{
				break;
			}
			if (!xmlReaderIterator.GoNextChildOrPop())
			{
				return;
			}
		}
		do
		{
			XmlAttributeCache xmlAttributeCache2 = new XmlAttributeCache(xmlReader);
			Request request = requestIdTracker.GetRequest(xmlAttributeCache2.AttributeAsUint("SubRequestToken"), okIfNotFound: true);
			string text = xmlAttributeCache2.AttributeAsString("ErrorCode", "Success");
			string errorMessage = xmlAttributeCache2.AttributeAsString("ErrorMessage", "");
			uint num2 = xmlAttributeCache2.AttributeAsUint("HResult", 0u);
			string text2 = null;
			string text3 = null;
			if (xmlAttributeCache2.HasAttribute("CorrelationId"))
			{
				text3 = xmlAttributeCache2.AttributeAsString("CorrelationId");
			}
			if (request == null)
			{
				XmlAttributeCache xmlAttributeCache3 = (xmlReader.ReadToDescendant("SubResponseData") ? new XmlAttributeCache(xmlReader) : null);
				uint num3 = xmlAttributeCache2.AttributeAsUint("SubRequestToken");
				bool flag5 = true;
				FssHttpError requestError = GetRequestError(text, errorMessage);
				Error error = null;
				if (requestError != null)
				{
					flag5 = false;
					error = FssHttpError.MapFromFssHttpError(requestError);
				}
				if (flag5)
				{
					Error error2 = readBinaryContent(roundtrip, requestIdTracker, num3, xmlReader, createRequestsIfNecessary);
					if (error2 != null)
					{
						flag5 = false;
						error = error2;
					}
				}
				if (!flag5)
				{
					foreach (Request item in requestIdTracker)
					{
						if (BinaryProtocol.IsRequestTypeSupported(item.GetType()) && requestIdTracker.GetGroupForRequest(item) == num3)
						{
							item.ForceSetCompletedWithError(error);
						}
					}
				}
				if (xmlAttributeCache3 != null)
				{
					foreach (Request item2 in requestIdTracker)
					{
						if (requestIdTracker.GetGroupForRequest(item2) == num3)
						{
							item2.RequestOptions.Option<WssCellRequestOption>().DeserializeOutputAttributes(xmlAttributeCache3);
						}
					}
				}
				if (text2 == null && text3 == null)
				{
					continue;
				}
				foreach (Request item3 in requestIdTracker)
				{
					if (requestIdTracker.GetGroupForRequest(item3) == num3)
					{
						item3.RequestOptions.Option<ServerDiagnosticOption>().Output.CorrelationId = text3;
					}
				}
			}
			else if (text.Equals("Success", StringComparison.OrdinalIgnoreCase) && num2 == 0)
			{
				if (request.RequestCategory == RequestCategory.DocMetaInfoAndVersions)
				{
					if (request.GetType() == typeof(VersionsRequest))
					{
						VersionsRequest versionsRequest = request as VersionsRequest;
						XmlReader reader = xmlReader.ReadSubtree();
						versionsRequest.DeserializeOutput(reader);
						request.SetCompletedSuccessfully();
					}
					else if (request.GetType() == typeof(DocMetaInfoRequest))
					{
						DocMetaInfoRequest docMetaInfoRequest = request as DocMetaInfoRequest;
						docMetaInfoRequest.DeserializeOutput(xmlReader);
						request.SetCompletedSuccessfully();
					}
					continue;
				}
				XmlAttributeCache xmlAttributeCache4 = null;
				XmlReader xmlReader2 = null;
				if (xmlReader.ReadToDescendant("SubResponseData"))
				{
					xmlAttributeCache4 = new XmlAttributeCache(xmlReader);
					xmlReader2 = xmlReader;
				}
				if (!(request is IRequestFssHttpSerialization requestFssHttpSerialization))
				{
					request.SetCompletedWithError(FssHttpError.MapFromFssHttpError(new FssHttpError(FssHttpError.CoauthError.InvalidSubRequest, "Could not map this subrequest to a known request type")));
					continue;
				}
				requestFssHttpSerialization.DeserializeRequestOutputFromFssHttp(xmlAttributeCache4);
				if (xmlReader2 != null)
				{
					requestFssHttpSerialization.DeserializeRequestOutputFromFssHttp(xmlReader2);
				}
				if (request is GetVersionListRequest getVersionListRequest)
				{
					getVersionListRequest.DeserializeVersionListFromXml(xmlReader);
				}
				request.SetCompletedSuccessfully();
			}
			else
			{
				FssHttpError error3 = GetRequestError(text, errorMessage) ?? new FssHttpError(FssHttpError.CoauthError.InvalidArgument, "Received a coauth error that could not be mapped: " + text);
				request.SetCompletedWithError(FssHttpError.MapFromFssHttpError(error3));
			}
		}
		while (xmlReader.ReadToFollowing("SubResponse"));
		foreach (NoOpRequest item4 in from x in roundtrip.Requests.OfType<NoOpRequest>()
			where !x.Completed
			select x)
		{
			item4.SetCompletedSuccessfully();
		}
		roundtrip.RequestBatchOptions.Option<GenericRequestBatchOption>().Output.ServerProtocolVersionNumber = current;
	}

	internal static void DeserializeRoundtripOutput(RequestBatch roundtrip, RequestIdTracker requestIdTracker, Atom serializedOutput, bool createRequestsIfNecessary = false)
	{
		DeserializeRoundtripOutput(roundtrip, requestIdTracker, XmlUtils.CreateXmlReader(serializedOutput, sanitize: true), ReadBinaryContentDefault, createRequestsIfNecessary);
	}

	public static void SerializeRoundtripOutputWithError(Error error, XmlWriter xmlWriter)
	{
		error = error ?? new Error(ErrorValue.Unknown);
		FssHttpError fssHttpError = FssHttpError.MapToFssHttpError(error);
		xmlWriter.WriteStartElement("ResponseVersion", "http://schemas.microsoft.com/sharepoint/soap/");
		ProtocolVersionNumber current = ProtocolVersionNumber.Current;
		xmlWriter.WriteAttributeString("Version", current.MajorVersion.ToString(CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("MinorVersion", current.MinorVersion.ToString(CultureInfo.InvariantCulture));
		string value = ((fssHttpError.ErrorType == typeof(ErrorValue)) ? fssHttpError.AsErrorValue.ToString() : ((!(fssHttpError.ErrorType == typeof(FssHttpError.CoauthError))) ? fssHttpError.ToString() : fssHttpError.AsCoauthError.ToString()));
		xmlWriter.WriteAttributeString("ErrorCode", value);
		if (!string.IsNullOrEmpty(fssHttpError.Message))
		{
			xmlWriter.WriteAttributeString("ErrorMessage", fssHttpError.Message);
		}
		xmlWriter.WriteEndElement();
	}

	public static void SerializeRoundtripRequestsWithError(RequestBatch roundtrip, Error error, RequestIdTracker requestIdTracker, XmlWriter xmlWriter)
	{
		FssHttpError fssHttpError = FssHttpError.MapToFssHttpError(error);
		xmlWriter.WriteStartElement("ResponseVersion", "http://schemas.microsoft.com/sharepoint/soap/");
		GenericRequestBatchOption genericRequestBatchOption = roundtrip.RequestBatchOptions.OptionOrNull<GenericRequestBatchOption>() ?? new GenericRequestBatchOption();
		xmlWriter.WriteAttributeString("Version", genericRequestBatchOption.Output.ServerProtocolVersionNumber.MajorVersion.ToString(CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("MinorVersion", genericRequestBatchOption.Output.ServerProtocolVersionNumber.MinorVersion.ToString(CultureInfo.InvariantCulture));
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("ResponseCollection", "http://schemas.microsoft.com/sharepoint/soap/");
		xmlWriter.WriteStartElement("Response", "http://schemas.microsoft.com/sharepoint/soap/");
		if (!string.IsNullOrEmpty(genericRequestBatchOption.Output.WebUrl))
		{
			xmlWriter.WriteAttributeString("WebUrl", genericRequestBatchOption.Output.WebUrl);
			xmlWriter.WriteAttributeString("WebUrlIsEncoded", genericRequestBatchOption.Output.WebUrlIsEncoded ? bool.TrueString : bool.FalseString);
		}
		xmlWriter.WriteAttributeString("RequestToken", "1");
		xmlWriter.WriteAttributeString("HealthScore", genericRequestBatchOption.Output.HealthScore.ToString(CultureInfo.InvariantCulture));
		string value = ((fssHttpError.ErrorType == typeof(ErrorValue)) ? fssHttpError.AsErrorValue.ToString() : ((!(fssHttpError.ErrorType == typeof(FssHttpError.CoauthError))) ? fssHttpError.ToString() : fssHttpError.AsCoauthError.ToString()));
		Request[] array = roundtrip.Requests.Where((Request x) => BinaryProtocol.IsRequestTypeSupported(x.GetType())).ToArray();
		List<uint> list = new List<uint>();
		Request[] array2 = array;
		foreach (Request obj in array2)
		{
			uint groupForRequest = requestIdTracker.GetGroupForRequest(obj);
			if (!list.Contains(groupForRequest))
			{
				list.Add(groupForRequest);
			}
		}
		foreach (uint item in list)
		{
			xmlWriter.WriteStartElement("SubResponse", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteAttributeString("SubRequestToken", item.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("ErrorCode", value);
			xmlWriter.WriteAttributeString("HResult", 2147500037u.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteEndElement();
		}
		foreach (Request request in roundtrip.Requests)
		{
			if (!BinaryProtocol.IsRequestTypeSupported(request.GetType()) && !(request is NoOpRequest))
			{
				uint idForRequest = requestIdTracker.GetIdForRequest(request);
				xmlWriter.WriteStartElement("SubResponse", "http://schemas.microsoft.com/sharepoint/soap/");
				xmlWriter.WriteAttributeString("SubRequestToken", idForRequest.ToString());
				xmlWriter.WriteAttributeString("ErrorCode", value);
				xmlWriter.WriteAttributeString("HResult", 2147500037u.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	private static void SerializeDependencies(Request request, RequestIdTracker requestIdTracker, XmlAttributeCache subRequestAttributes)
	{
		if (request.Dependencies.Count == 0)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		List<Request> list = new List<Request>();
		foreach (RequestDependency dependency in request.Dependencies)
		{
			if (dependency.ResultTrigger != null && dependency.ResultTrigger.ErrorValue == ErrorValue.RequestDependencyNotSatisfied && !dependency.TriggerOnErrorIsFound)
			{
				flag4 = true;
			}
			else if (dependency.ResultTrigger == null && dependency.TriggerOnErrorIsFound)
			{
				flag = true;
			}
			else if (dependency.ResultTrigger != null && dependency.ResultTrigger.ErrorValue == ErrorValue.RequestNotSupported && dependency.TriggerOnErrorIsFound)
			{
				flag2 = true;
			}
			else if (dependency.ResultTrigger == null && !dependency.TriggerOnErrorIsFound)
			{
				flag3 = true;
			}
			else if (!(dependency.DependentOn is NoOpRequest))
			{
				throw new ArgumentException("Request " + request.GetType().ToString() + " contains dependencies not supported in the O14 FssHttp protocol");
			}
			if (!list.Contains(dependency.DependentOn) && !(dependency.DependentOn is NoOpRequest))
			{
				list.Add(dependency.DependentOn);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		uint value;
		if (list.Count <= 1)
		{
			value = ((!BinaryProtocol.IsRequestSupported(list[0])) ? requestIdTracker.GetIdForRequest(list[0]) : requestIdTracker.GetGroupForRequest(list[0]));
		}
		else
		{
			uint? num = null;
			foreach (Request item in list)
			{
				if (!BinaryProtocol.IsRequestSupported(item))
				{
					throw new ArgumentException("Request " + request.GetType().ToString() + " contains dependencies not supported in the O14 FssHttp protocol");
				}
				if (!num.HasValue)
				{
					num = requestIdTracker.GetGroupForRequest(item);
				}
				else if (num != checked((int)requestIdTracker.GetGroupForRequest(item)))
				{
					throw new ArgumentException("Request " + request.GetType().ToString() + " contains dependencies not supported in the O14 FssHttp protocol");
				}
			}
			value = num.Value;
		}
		if ((flag && flag3 && request.DependencyType == RequestDependencyType.Or) || flag4)
		{
			subRequestAttributes.SetAttribute("DependencyType", "OnExecute");
			subRequestAttributes.SetAttribute("DependsOn", value);
			return;
		}
		if (flag && flag2)
		{
			if (request.DependencyType == RequestDependencyType.Or)
			{
				subRequestAttributes.SetAttribute("DependencyType", "OnSuccessOrNotSupported");
				subRequestAttributes.SetAttribute("DependsOn", value);
				return;
			}
		}
		else
		{
			if (flag)
			{
				subRequestAttributes.SetAttribute("DependencyType", "OnSuccess");
				subRequestAttributes.SetAttribute("DependsOn", value);
				return;
			}
			if (flag2)
			{
				subRequestAttributes.SetAttribute("DependencyType", "OnNotSupported");
				subRequestAttributes.SetAttribute("DependsOn", value);
				return;
			}
			if (flag3)
			{
				subRequestAttributes.SetAttribute("DependencyType", "OnFail");
				subRequestAttributes.SetAttribute("DependsOn", value);
				return;
			}
		}
		throw new ArgumentException("Request " + request.GetType().ToString() + " contains dependencies not supported in the O14 FssHttp protocol");
	}

	private static void DeserializeDependencies(RequestBatch requestBatch, Request request, XmlAttributeCache subRequestAttributes, RequestIdTracker requestIdTracker)
	{
		if (!subRequestAttributes.HasAttribute("DependsOn") || !subRequestAttributes.HasAttribute("DependencyType"))
		{
			return;
		}
		uint num = subRequestAttributes.AttributeAsUint("DependsOn");
		string text = subRequestAttributes.AttributeAsString("DependencyType");
		List<Request> list = new List<Request>();
		Request request2 = requestIdTracker.GetRequest(num, okIfNotFound: true);
		if (request2 == null)
		{
			foreach (Request item in requestIdTracker)
			{
				if (requestIdTracker.GetGroupForRequest(item) == num)
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				throw new ErrorExceptionTag(18994069u, ErrorValue.InvalidRequestDependency);
			}
		}
		else
		{
			list.Add(request2);
		}
		if (text.Equals("OnSuccess", StringComparison.OrdinalIgnoreCase))
		{
			foreach (Request item2 in list)
			{
				FssHttpDependencies.AddDependency(request, item2, requestBatch, FssHttpDependencyType.OnSuccess);
			}
			return;
		}
		if (text.Equals("OnNotSupported", StringComparison.OrdinalIgnoreCase))
		{
			foreach (Request item3 in list)
			{
				FssHttpDependencies.AddDependency(request, item3, requestBatch, FssHttpDependencyType.OnNotSupported);
			}
			return;
		}
		if (text.Equals("OnSuccessOrNotSupported", StringComparison.OrdinalIgnoreCase))
		{
			foreach (Request item4 in list)
			{
				FssHttpDependencies.AddDependency(request, item4, requestBatch, FssHttpDependencyType.OnSuccessOrNotSupported);
			}
			return;
		}
		if (text.Equals("OnFail", StringComparison.OrdinalIgnoreCase))
		{
			foreach (Request item5 in list)
			{
				FssHttpDependencies.AddDependency(request, item5, requestBatch, FssHttpDependencyType.OnFail);
			}
			return;
		}
		if (!text.Equals("OnExecute", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		foreach (Request item6 in list)
		{
			FssHttpDependencies.AddDependency(request, item6, requestBatch, FssHttpDependencyType.OnExecute);
		}
	}

	public static CoauthStatusType CoauthStatusTypeFromString(string coauthStatus)
	{
		foreach (CoauthStatusType value in Enum.GetValues(typeof(CoauthStatusType)))
		{
			if (value.ToString().Equals(coauthStatus, StringComparison.OrdinalIgnoreCase))
			{
				return value;
			}
		}
		return CoauthStatusType.None;
	}

	public static FssHttpError GetRequestError(string errorCode, string errorMessage)
	{
		return errorCode.ToLower() switch
		{
			"success" => null, 
			"filealreadycheckedoutonserver" => new FssHttpError(FssHttpError.CoauthError.FileAlreadyCheckedOutOnServer, errorMessage), 
			"filealreadylockedonserver" => new FssHttpError(FssHttpError.CoauthError.FileAlreadyLockedOnServer, errorMessage), 
			"lockrequestfail" => new FssHttpError(FssHttpError.CoauthError.LockRequestFail, errorMessage), 
			"documentcheckoutrequired" => new FssHttpError(FssHttpError.CoauthError.DocumentCheckoutRequired, errorMessage), 
			"filenotlockedonserver" => new FssHttpError(FssHttpError.CoauthError.FileNotLockedOnServer, errorMessage), 
			"requestnotsupported" => new FssHttpError(ErrorValue.RequestNotSupported, errorMessage), 
			"invalidargument" => new FssHttpError(FssHttpError.CoauthError.InvalidArgument, errorMessage), 
			"incompatibleversion" => new FssHttpError(FssHttpError.CoauthError.IncompatibleVersion, errorMessage), 
			"invalidurl" => new FssHttpError(FssHttpError.CoauthError.InvalidUrl, errorMessage), 
			"filenotexistsorcannotbecreated" => new FssHttpError(FssHttpError.CoauthError.FileNotExistsOrCannotBeCreated, errorMessage), 
			"fileunauthorizedaccess" => new FssHttpError(FssHttpError.CoauthError.FileUnauthorizedAccess, errorMessage), 
			"invalidsubrequest" => new FssHttpError(FssHttpError.CoauthError.InvalidSubRequest, errorMessage), 
			"subrequestfail" => new FssHttpError(FssHttpError.CoauthError.SubRequestFail, errorMessage), 
			"blockedfiletype" => new FssHttpError(FssHttpError.CoauthError.BlockedFileType, errorMessage), 
			"invalidweburl" => new FssHttpError(FssHttpError.CoauthError.InvalidWebUrl, errorMessage), 
			"webserviceturnedoff" => new FssHttpError(FssHttpError.CoauthError.WebServiceTurnedOff, errorMessage), 
			"unknown" => new FssHttpError(FssHttpError.CoauthError.Unknown, errorMessage), 
			"coauthrefblobconcurrencyviolation" => new FssHttpError(FssHttpError.CoauthError.CoauthRefBlobConcurrencyViolation, errorMessage), 
			"numberofcoauthorsreachedmax" => new FssHttpError(FssHttpError.CoauthError.NumberOfCoauthorsReachedMax, errorMessage), 
			"invalidcoauthsession" => new FssHttpError(FssHttpError.CoauthError.InvalidCoauthSession, errorMessage), 
			"multipleclientsincoauthsession" => new FssHttpError(FssHttpError.CoauthError.MultipleClientsInCoauthSession, errorMessage), 
			"exitcoauthsessionasconverttoexclusivefailed" => new FssHttpError(FssHttpError.CoauthError.ExitCoauthSessionAsConvertToExclusiveFailed, errorMessage), 
			"locknotconvertedascoauthdisabled" => new FssHttpError(FssHttpError.CoauthError.LockNotConvertedAsCoauthDisabled, errorMessage), 
			"converttoschemafailedfilecheckedoutbycurrentuser" => new FssHttpError(FssHttpError.CoauthError.ConvertToSchemaFailedFileCheckedOutByCurrentUser, errorMessage), 
			"dependentrequestnotexecuted" => new FssHttpError(FssHttpError.CoauthError.DependentRequestNotExecuted, errorMessage), 
			"dependentonlyonsuccessrequestfailed" => new FssHttpError(FssHttpError.CoauthError.DependentOnlyOnSuccessRequestFailed, errorMessage), 
			"dependentonlyonfailrequestsucceeded" => new FssHttpError(FssHttpError.CoauthError.DependentOnlyOnFailRequestSucceeded, errorMessage), 
			"dependentonlyonnotsupportedrequestgetsupported" => new FssHttpError(FssHttpError.CoauthError.DependentOnlyOnNotSupportedRequestGetSupported, errorMessage), 
			"invalidrequestdependencytype" => new FssHttpError(FssHttpError.CoauthError.InvalidRequestDependencyType, errorMessage), 
			"irmdoclibarysonlysupportwebdav" => new FssHttpError(FssHttpError.CoauthError.IRMDocLibarysOnlySupportWebDAV, errorMessage), 
			"editormetadataquotareached" => new FssHttpError(FssHttpError.CoauthError.EditorMetadataQuotaReached), 
			"editormetadatastringexceedslengthlimit" => new FssHttpError(FssHttpError.CoauthError.EditorMetadataStringExceedsLengthLimit), 
			"editorclientidnotfound" => new FssHttpError(FssHttpError.CoauthError.EditorClientIdNotFound), 
			"sitereadonlymode" => new FssHttpError(FssHttpError.CoauthError.SiteReadOnlyMode), 
			"canaryerror" => new FssHttpError(FssHttpError.CoauthError.CanaryError), 
			"storebusyretrylater" => new FssHttpError(ErrorValue.StoreBusyRetryLater, errorMessage), 
			"filealreadyexists" => new FssHttpError(ErrorValue.FileAlreadyExists), 
			"resourceiddoesnotexist" => new FssHttpError(ErrorValue.ResourceIdDoesNotExist), 
			"parentfolderresourceiddoesnotexist" => new FssHttpError(ErrorValue.ParentFolderResourceIdDoesNotExist), 
			"resourceiddoesnotmatch" => new FssHttpError(ErrorValue.ResourceIdDoesNotMatch), 
			"versionnotfound" => new FssHttpError(FssHttpError.CoauthError.VersionNotFound), 
			"highlevelexceptionthrown" => new FssHttpError(ErrorValue.UnhandledException), 
			"invalidserialization" => new FssHttpError(ErrorValue.InvalidSerialization), 
			"unknownrequest" => new FssHttpError(ErrorValue.RequestNotSupported), 
			"operationnotcompatiblewithalleditors" => new FssHttpError(ErrorValue.OperationNotCompatibleWithAllEditors), 
			"invalidresourceidformat" => new FssHttpError(ErrorValue.InvalidResourceIdFormat), 
			_ => null, 
		};
	}

	public static LockType LockTypeFromString(string lockTypeString)
	{
		foreach (LockType value in Enum.GetValues(typeof(LockType)))
		{
			if (value.ToString().Equals(lockTypeString, StringComparison.OrdinalIgnoreCase))
			{
				return value;
			}
		}
		return LockType.None;
	}

	public static ExclusiveLockReturnReasonType ExclusiveLockReturnReasonTypeFromString(string exclusiveLockReturnReasonTypeString)
	{
		foreach (ExclusiveLockReturnReasonType value in Enum.GetValues(typeof(ExclusiveLockReturnReasonType)))
		{
			if (value.ToString().Equals(exclusiveLockReturnReasonTypeString, StringComparison.OrdinalIgnoreCase))
			{
				return value;
			}
		}
		return ExclusiveLockReturnReasonType.None;
	}
}
