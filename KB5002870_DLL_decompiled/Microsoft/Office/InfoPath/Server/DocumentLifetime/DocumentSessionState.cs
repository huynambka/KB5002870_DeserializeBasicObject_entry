using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal abstract class DocumentSessionState
{
	internal enum Status
	{
		Unknown,
		Deserialized,
		Serialized
	}

	internal enum StateOriginType
	{
		Unknown,
		NewlyCreated,
		ViewState,
		StateService,
		PartialTrustInPTC,
		PartialTrustNewlyCreated,
		FirstRequestState
	}

	private const int SerializationVersion = 1;

	private StateOriginType _stateOrigin;

	private int _serializedSize;

	private Status _serializedStatus;

	private string _solutionId;

	private string _solutionVersion;

	private HostInformation _hostInformation;

	private DataObjects _dataObjects;

	private DataAdapters _dataAdapters;

	private Signatures _signatures;

	private string _xmlLocation;

	private string _timeLastModified;

	private string _originalRequestUrl;

	private bool _closing;

	private string _usernameForSessionCheck;

	private int _siteCollectionHashForSessionCheck;

	private string _currentViewName;

	private string _mobileViewPosition;

	private string _defaultViewName;

	private HybridDictionary _formBag;

	private ErrorBoard _errorBoard;

	private bool _dirty;

	private bool _saveDisabled;

	private bool _signatureInProgress;

	private string _todayAsOfLoad;

	private string _nowAsOfLoad;

	private ushort _timeZoneId;

	private string _cachedUserName;

	private DateTime _dateTimeOfCreation;

	private int _numberOfPostbacks;

	private int _lastEventLogProcessed;

	private XmlNamespaceManager _userNamespaceManager;

	private List<int> _conditionalFormattings;

	private string _saveLocation;

	private Dictionary<string, string> _options;

	private bool _new;

	private bool _isFileAttachmentPresent;

	private BitArray _reportedEvents;

	private DateTime _editingSessionDateTimeCreation;

	private XmlFormView.SubmitState _submitStatus;

	private Dictionary<string, int> _dataSetAutoIncrementMaxOrMinValues;

	private CustomControlsState _customControlsState;

	private int _latestStableId;

	private Base64DataStorage _base64DataStorage;

	private Dictionary<string, DocumentChildState.StateInfo> _childStateKeys;

	internal int SerializedSize => _serializedSize;

	internal Status SerializedStatus => _serializedStatus;

	internal static bool CanReadProperties => true;

	internal bool CanWriteProperties => SerializedStatus != Status.Serialized;

	internal StateOriginType StateOrigin => _stateOrigin;

	internal SolutionIdentity SolutionId
	{
		get
		{
			return new SolutionIdentity(_solutionId);
		}
		set
		{
			_solutionId = value.ClientSideId;
		}
	}

	internal string SolutionVersion
	{
		get
		{
			return _solutionVersion;
		}
		set
		{
			_solutionVersion = value;
		}
	}

	internal HostInformation HostInformation
	{
		get
		{
			return _hostInformation;
		}
		set
		{
			_hostInformation = value;
		}
	}

	internal DataObjects DataObjects
	{
		get
		{
			return _dataObjects;
		}
		set
		{
			_dataObjects = value;
		}
	}

	internal DataAdapters DataAdapters
	{
		get
		{
			return _dataAdapters;
		}
		set
		{
			_dataAdapters = value;
		}
	}

	internal Signatures Signatures
	{
		get
		{
			return _signatures;
		}
		set
		{
			_signatures = value;
		}
	}

	internal string XmlLocation
	{
		get
		{
			return _xmlLocation;
		}
		set
		{
			_xmlLocation = value;
		}
	}

	internal string TimeLastModified
	{
		get
		{
			return _timeLastModified;
		}
		set
		{
			_timeLastModified = value;
		}
	}

	internal string OriginalRequestUrl
	{
		get
		{
			return _originalRequestUrl;
		}
		set
		{
			_originalRequestUrl = value;
		}
	}

	internal bool Closing
	{
		get
		{
			return _closing;
		}
		set
		{
			_closing = value;
		}
	}

	internal string UsernameForSessionCheck
	{
		get
		{
			return _usernameForSessionCheck;
		}
		set
		{
			_usernameForSessionCheck = value;
		}
	}

	internal int SiteCollectionHashForSessionCheck
	{
		get
		{
			return _siteCollectionHashForSessionCheck;
		}
		set
		{
			_siteCollectionHashForSessionCheck = value;
		}
	}

	internal string CurrentViewName
	{
		get
		{
			return _currentViewName;
		}
		set
		{
			_currentViewName = value;
		}
	}

	internal virtual string MobileViewPosition
	{
		get
		{
			return _mobileViewPosition;
		}
		set
		{
			_mobileViewPosition = value;
		}
	}

	internal string DefaultViewName
	{
		get
		{
			return _defaultViewName;
		}
		set
		{
			_defaultViewName = value;
		}
	}

	internal HybridDictionary FormBag
	{
		get
		{
			return _formBag;
		}
		set
		{
			_formBag = null;
			if (value.Count != 0)
			{
				_formBag = value;
			}
		}
	}

	internal ErrorBoard ErrorBoard
	{
		get
		{
			return _errorBoard;
		}
		set
		{
			_errorBoard = value;
		}
	}

	internal bool Dirty
	{
		get
		{
			return _dirty;
		}
		set
		{
			_dirty = value;
		}
	}

	internal bool SaveDisabled
	{
		get
		{
			return _saveDisabled;
		}
		set
		{
			_saveDisabled = value;
		}
	}

	internal bool SignatureInProgress
	{
		get
		{
			return _signatureInProgress;
		}
		set
		{
			_signatureInProgress = value;
		}
	}

	internal string TodayAsOfLoad
	{
		get
		{
			return _todayAsOfLoad;
		}
		set
		{
			_todayAsOfLoad = value;
		}
	}

	internal string NowAsOfLoad
	{
		get
		{
			return _nowAsOfLoad;
		}
		set
		{
			_nowAsOfLoad = value;
		}
	}

	internal ushort TimeZoneId
	{
		get
		{
			return _timeZoneId;
		}
		set
		{
			_timeZoneId = value;
		}
	}

	internal string CachedUserName
	{
		get
		{
			return _cachedUserName;
		}
		set
		{
			_cachedUserName = value;
		}
	}

	internal DateTime DateTimeOfCreation
	{
		get
		{
			return _dateTimeOfCreation;
		}
		set
		{
			_dateTimeOfCreation = value;
		}
	}

	internal int NumberOfPostbacks
	{
		get
		{
			return _numberOfPostbacks;
		}
		set
		{
			_numberOfPostbacks = value;
		}
	}

	internal int LastEventLogProcessed
	{
		get
		{
			return _lastEventLogProcessed;
		}
		set
		{
			_lastEventLogProcessed = value;
		}
	}

	internal virtual XmlNamespaceManager UserNamespaceManager
	{
		get
		{
			return _userNamespaceManager;
		}
		set
		{
			_userNamespaceManager = value;
		}
	}

	internal List<int> ConditionalFormattings
	{
		get
		{
			return _conditionalFormattings;
		}
		set
		{
			_conditionalFormattings = value;
		}
	}

	internal virtual string SaveLocation
	{
		get
		{
			return _saveLocation;
		}
		set
		{
			_saveLocation = value;
		}
	}

	internal Dictionary<string, string> Options
	{
		get
		{
			return _options;
		}
		set
		{
			_options = value;
		}
	}

	internal bool New
	{
		get
		{
			return _new;
		}
		set
		{
			_new = value;
		}
	}

	internal bool IsFileAttachmentPresent
	{
		get
		{
			return _isFileAttachmentPresent;
		}
		set
		{
			_isFileAttachmentPresent = value;
		}
	}

	internal BitArray ReportedLogEvents
	{
		get
		{
			return _reportedEvents;
		}
		set
		{
			_reportedEvents = value;
		}
	}

	internal DateTime EditingSessionDateTimeCreation
	{
		get
		{
			return _editingSessionDateTimeCreation;
		}
		set
		{
			_editingSessionDateTimeCreation = value;
		}
	}

	internal XmlFormView.SubmitState SubmitStatus
	{
		get
		{
			return _submitStatus;
		}
		set
		{
			_submitStatus = value;
		}
	}

	internal Dictionary<string, int> DataSetAutoIncrementMaxOrMinValues
	{
		get
		{
			return _dataSetAutoIncrementMaxOrMinValues;
		}
		set
		{
			_dataSetAutoIncrementMaxOrMinValues = value;
		}
	}

	public CustomControlsState CustomControlsState
	{
		get
		{
			return _customControlsState;
		}
		set
		{
			_customControlsState = value;
		}
	}

	internal int LatestStableId
	{
		get
		{
			return _latestStableId;
		}
		set
		{
			_latestStableId = value;
		}
	}

	internal Base64DataStorage Base64DataStorage
	{
		get
		{
			return _base64DataStorage;
		}
		set
		{
			_base64DataStorage = value;
		}
	}

	internal Dictionary<string, DocumentChildState.StateInfo> ChildStateKeys
	{
		get
		{
			return _childStateKeys;
		}
		set
		{
			_childStateKeys = value;
		}
	}

	internal void MarkAsNewlyCreatedDocument()
	{
		_stateOrigin = StateOriginType.NewlyCreated;
	}

	private void SerializeVersion1(EnhancedBinaryWriter writer)
	{
		ULS.SendWatsonOnExceptionTag(1831890277u, ULSCat.msoulscat_formservices_runtime, "SerializeVersion1 failed with unhandled exception", fRethrowException: true, delegate
		{
			writer.Write(_solutionId);
			writer.WriteStringOrNull(_solutionVersion);
			writer.Write(_hostInformation);
			writer.Write(_dataObjects);
			writer.Write(_dataAdapters);
			writer.Write(_signatures);
			writer.Write(_xmlLocation);
			writer.Write(_timeLastModified);
			writer.WriteStringOrNull(_originalRequestUrl);
			writer.Write(_closing);
			writer.WriteStringOrNull(_usernameForSessionCheck);
			writer.Write(_siteCollectionHashForSessionCheck);
			writer.Write(_currentViewName);
			writer.WriteStringOrNull(_mobileViewPosition);
			writer.WriteStringOrNull(_defaultViewName);
			writer.WriteSerializable(_formBag);
			writer.Write(_errorBoard);
			writer.Write(_dirty);
			writer.Write(_saveDisabled);
			writer.Write(_signatureInProgress);
			writer.WriteStringOrNull(_todayAsOfLoad);
			writer.WriteStringOrNull(_nowAsOfLoad);
			writer.Write(_timeZoneId);
			writer.WriteStringOrNull(_cachedUserName);
			writer.Write(_dateTimeOfCreation.ToBinary());
			writer.Write(_numberOfPostbacks);
			writer.Write(_lastEventLogProcessed);
			writer.Write(new XmlNamespaceManagerSerializer(_userNamespaceManager));
			writer.WriteList(_conditionalFormattings);
			writer.WriteStringOrNull(_saveLocation);
			writer.WriteMap(_options);
			writer.Write(_new);
			writer.Write(_isFileAttachmentPresent);
			writer.WriteBitArray(_reportedEvents);
			writer.Write(_editingSessionDateTimeCreation.ToBinary());
			writer.Write((byte)_submitStatus);
			writer.WriteObjectMap(_dataSetAutoIncrementMaxOrMinValues, delegate(EnhancedBinaryWriter innerWriter, string value)
			{
				innerWriter.WriteStringOrNull(value);
			}, delegate(EnhancedBinaryWriter innerWriter, int value)
			{
				innerWriter.WriteCompressedInt(value);
			});
			writer.Write(_customControlsState);
			writer.Write(_latestStableId);
			_base64DataStorage.Serialize(writer);
			writer.WriteObjectMap(_childStateKeys);
		}, delegate(Exception exception)
		{
			ULS.SendTraceTag(1831890278u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Serialization of session state failed for form template '{0}' with exception of type '{1}' and message: '{2}'", _solutionId, exception.GetType().AssemblyQualifiedName, exception.Message);
		}, null);
	}

	private void DeserializeVersion1(EnhancedBinaryReader reader, Solution solution)
	{
		ULS.SendWatsonOnExceptionTag(1831890279u, ULSCat.msoulscat_formservices_runtime, "DeserializeVersion1 failed with unhandled exception", fRethrowException: true, delegate
		{
			_solutionId = reader.ReadString();
			_solutionVersion = reader.ReadStringOrNull();
			_hostInformation = new HostInformation(reader);
			_dataObjects = new DataObjects(reader, solution);
			_dataAdapters = new DataAdapters(reader);
			_signatures = new Signatures(reader);
			_xmlLocation = reader.ReadString();
			_timeLastModified = reader.ReadString();
			_originalRequestUrl = reader.ReadStringOrNull();
			_closing = reader.ReadBoolean();
			_usernameForSessionCheck = reader.ReadStringOrNull();
			_siteCollectionHashForSessionCheck = reader.ReadInt32();
			_currentViewName = reader.ReadString();
			_mobileViewPosition = reader.ReadStringOrNull();
			_defaultViewName = reader.ReadStringOrNull();
			_formBag = (HybridDictionary)reader.ReadSerializable();
			_errorBoard = new ErrorBoard(reader, solution);
			_dirty = reader.ReadBoolean();
			_saveDisabled = reader.ReadBoolean();
			_signatureInProgress = reader.ReadBoolean();
			_todayAsOfLoad = reader.ReadStringOrNull();
			_nowAsOfLoad = reader.ReadStringOrNull();
			_timeZoneId = reader.ReadUInt16();
			_cachedUserName = reader.ReadStringOrNull();
			_dateTimeOfCreation = DateTime.FromBinary(reader.ReadInt64());
			_numberOfPostbacks = reader.ReadInt32();
			_lastEventLogProcessed = reader.ReadInt32();
			XmlNamespaceManagerSerializer xmlNamespaceManagerSerializer = new XmlNamespaceManagerSerializer(reader, isProcessorObject: false);
			_userNamespaceManager = xmlNamespaceManagerSerializer.NamespaceManager;
			_conditionalFormattings = new List<int>();
			reader.ReadList(_conditionalFormattings);
			_saveLocation = reader.ReadStringOrNull();
			_options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			reader.ReadMap(_options);
			_new = reader.ReadBoolean();
			_isFileAttachmentPresent = reader.ReadBoolean();
			_reportedEvents = new BitArray(3);
			_reportedEvents = reader.ReadBitArray();
			_editingSessionDateTimeCreation = DateTime.FromBinary(reader.ReadInt64());
			_submitStatus = (XmlFormView.SubmitState)reader.ReadByte();
			_dataSetAutoIncrementMaxOrMinValues = new Dictionary<string, int>(StringComparer.Ordinal);
			reader.ReadObjectMap(_dataSetAutoIncrementMaxOrMinValues, delegate(EnhancedBinaryReader innerReader, out string newValue)
			{
				newValue = innerReader.ReadStringOrNull();
			}, delegate(EnhancedBinaryReader innerReader, out int newValue)
			{
				newValue = innerReader.ReadCompressedInt();
			});
			_customControlsState = new CustomControlsState(reader);
			_latestStableId = reader.ReadInt32();
			_base64DataStorage = new Base64DataStorage(null, reader);
			_childStateKeys = new Dictionary<string, DocumentChildState.StateInfo>(StringComparer.Ordinal);
			reader.ReadObjectMap(_childStateKeys);
		}, delegate(Exception exception)
		{
			ULS.SendTraceTag(1831890280u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Deerialization of session state failed for form template '{0}' with exception of type '{1}' and message: '{2}'", _solutionId, exception.GetType().AssemblyQualifiedName, exception.Message);
		}, null);
	}

	protected virtual void LoadFromSerializedState(byte[] serializedSessionState, byte[] serializedVersionState, Solution solution, StateOriginType stateOrigin)
	{
		using MemoryStream input = new MemoryStream(serializedSessionState);
		using EnhancedBinaryReader enhancedBinaryReader = new EnhancedBinaryReader(input);
		enhancedBinaryReader.VersionTable = new VersionTable(serializedVersionState);
		_serializedSize = serializedSessionState.Length + serializedVersionState.Length;
		int num = enhancedBinaryReader.VersionTable[VersionTableEntryId.DocumentSessionState];
		if (num == 1)
		{
			DeserializeVersion1(enhancedBinaryReader, solution);
			_serializedStatus = Status.Deserialized;
			_stateOrigin = stateOrigin;
		}
		else
		{
			enhancedBinaryReader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.DocumentSessionState);
		}
		if (!_reportedEvents[1] && EventLogThrottle.CompareThresholdAndLog(solution, EventLogThrottle.ThresholdType.PostbacksPerSession, _numberOfPostbacks, documentWithAttachment: false))
		{
			ReportedLogEvents[1] = true;
			throw new SessionClosedException(InfoPathResourceManager.Ids.ExceededAvailableResources);
		}
	}

	protected void WriteSerializedState(out byte[] serializedSessionState, out byte[] serializedVersionState, StateOriginType stateOrigin)
	{
		using SPChunkedStream sPChunkedStream = new SPChunkedStream();
		VersionTable versionTable = new VersionTable();
		using (EnhancedBinaryWriter enhancedBinaryWriter = new EnhancedBinaryWriter(sPChunkedStream))
		{
			enhancedBinaryWriter.VersionTable = versionTable;
			enhancedBinaryWriter.VersionTable[VersionTableEntryId.DocumentSessionState] = 1;
			ErrorBoard.ConvertNodesToTokensInErrorsCollection();
			SerializeVersion1(enhancedBinaryWriter);
			_serializedStatus = Status.Serialized;
			enhancedBinaryWriter.Flush();
			serializedSessionState = sPChunkedStream.ToArray();
		}
		serializedVersionState = versionTable.Serialize();
	}
}
