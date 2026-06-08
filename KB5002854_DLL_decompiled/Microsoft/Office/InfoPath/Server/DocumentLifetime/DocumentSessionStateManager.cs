using System.IO;
using System.Runtime.Serialization;
using System.Web;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DocumentSessionStateManager : IBinarySerializable
{
	private const int SessionStateSerializationVersion = 2;

	private byte[] _documentState;

	private byte[] _documentVersions;

	private bool _reportedEvents;

	private int _previousSessionSize;

	private bool _abandoned;

	private bool _isNewState;

	public byte[] DocumentStateBytes
	{
		get
		{
			return _documentState;
		}
		set
		{
			_documentState = value;
		}
	}

	public byte[] DocumentVersionsBytes
	{
		get
		{
			return _documentVersions;
		}
		set
		{
			_documentVersions = value;
		}
	}

	public bool ReportedEvents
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

	public int PreviousSessionSize
	{
		get
		{
			return _previousSessionSize;
		}
		set
		{
			_previousSessionSize = value;
		}
	}

	public bool Abandoned
	{
		get
		{
			return _abandoned;
		}
		private set
		{
			_abandoned = value;
		}
	}

	internal static int SessionStateTimeout => FormsServiceHelper.ActiveSessionsTimeout;

	public DocumentSessionStateManager(byte[] sessionStateBytes)
	{
		using MemoryStream input = new MemoryStream(sessionStateBytes);
		using EnhancedBinaryReader reader = new EnhancedBinaryReader(input);
		Deserialize(reader);
	}

	public DocumentSessionStateManager(EnhancedBinaryReader reader)
	{
		Deserialize(reader);
	}

	private DocumentSessionStateManager(byte[] documentState, byte[] documentVersions)
	{
		_documentState = documentState;
		_documentVersions = documentVersions;
		_isNewState = true;
	}

	public void GetDocumentState(out byte[] serializedSessionState, out byte[] serializedVersionState)
	{
		if (Abandoned)
		{
			throw new SessionClosedException(InfoPathResourceManager.Ids.EditingSessionAbandoned);
		}
		serializedSessionState = _documentState;
		serializedVersionState = _documentVersions;
	}

	public VersionTable GetVersions()
	{
		if (Abandoned)
		{
			throw new SessionClosedException(InfoPathResourceManager.Ids.EditingSessionAbandoned);
		}
		return new VersionTable(DocumentVersionsBytes);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(2);
		writer.Write(_reportedEvents);
		writer.Write(_previousSessionSize);
		writer.Write(_abandoned);
		if (!_abandoned)
		{
			writer.WriteArray(_documentState, _documentState.Length);
			writer.WriteArray(_documentVersions, _documentVersions.Length);
		}
	}

	internal byte[] Serialize()
	{
		using SPChunkedStream sPChunkedStream = new SPChunkedStream();
		byte[] result = null;
		using (EnhancedBinaryWriter enhancedBinaryWriter = new EnhancedBinaryWriter(sPChunkedStream))
		{
			Serialize(enhancedBinaryWriter);
			enhancedBinaryWriter.Flush();
			result = sPChunkedStream.ToArray();
		}
		return result;
	}

	private void Deserialize(EnhancedBinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num != 2)
		{
			throw new SerializationException();
		}
		_reportedEvents = reader.ReadBoolean();
		_previousSessionSize = reader.ReadInt32();
		_abandoned = reader.ReadBoolean();
		if (!_abandoned)
		{
			_documentState = reader.ReadByteArray();
			_documentVersions = reader.ReadByteArray();
		}
	}

	private static DocumentSessionStateManager GetStateInternal(HttpContext context, string editingSessionId)
	{
		StateKey key = StateKey.ParseKey(editingSessionId);
		byte[] state = StateManager.GetManager(context).GetState(key);
		if (state == null || state.Length == 0)
		{
			ULS.SendTraceTag(1831890283u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Medium, "No session state found for {0}.", editingSessionId);
			return null;
		}
		return new DocumentSessionStateManager(state);
	}

	private static bool HasStateInternal(HttpContext context, string editingSessionId)
	{
		StateKey key = StateKey.ParseKey(editingSessionId);
		byte[] array = StateManager.GetManager(context).PeekState(key);
		return array != null;
	}

	private static void SetStateInternal(HttpContext context, string editingSessionId, DocumentSessionStateManager wrapper)
	{
		StateKey key = StateKey.ParseKey(editingSessionId);
		byte[] array = wrapper?.Serialize();
		if (array == null || array.Length == 0)
		{
			ULS.SendTraceTag(1831890284u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Medium, "No session state will be serialized for {0}.", editingSessionId);
		}
		if (wrapper == null)
		{
			StateManager.GetManager(context).DeleteState(key);
		}
		else if (wrapper._isNewState)
		{
			StateManager.GetManager(context).CreateState(key, array, SessionStateTimeout);
		}
		else
		{
			StateManager.GetManager(context).UpdateState(key, array, SessionStateTimeout);
		}
	}

	internal static void GetSessionState(HttpContext context, string editingSessionId, out byte[] serializedSessionState, out byte[] serializedVersionState)
	{
		DocumentSessionStateManager stateInternal = GetStateInternal(context, editingSessionId);
		if (stateInternal.Abandoned)
		{
			ULS.SendTraceTag(1831890286u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Medium, "Session state found for {0} was abandoned.", editingSessionId);
			throw new SessionClosedException(InfoPathResourceManager.Ids.EditingSessionAbandoned);
		}
		stateInternal.GetDocumentState(out serializedSessionState, out serializedVersionState);
	}

	internal static bool HasSessionState(HttpContext context, string editingSessionId)
	{
		return HasStateInternal(context, editingSessionId);
	}

	internal static bool IsAbandoned(HttpContext context, EventLogStart eventLogStartEvent)
	{
		if (!string.IsNullOrEmpty(eventLogStartEvent.SessionState))
		{
			return eventLogStartEvent.SessionState == "0";
		}
		if (eventLogStartEvent.OptimizedForFirstRequest || !HasSessionState(context, eventLogStartEvent.EditingId))
		{
			return false;
		}
		return GetStateInternal(context, eventLogStartEvent.EditingId)?.Abandoned ?? false;
	}

	internal static int SaveSessionState(HttpContext context, string editingSessionId, Solution solution, Document document, byte[] serializedState, byte[] serializedVersionState)
	{
		DocumentSessionStateManager documentSessionStateManager;
		if (document.StateOrigin == DocumentSessionState.StateOriginType.StateService)
		{
			documentSessionStateManager = GetStateInternal(context, editingSessionId);
			documentSessionStateManager.DocumentStateBytes = serializedState;
			documentSessionStateManager.DocumentVersionsBytes = serializedVersionState;
		}
		else
		{
			documentSessionStateManager = new DocumentSessionStateManager(serializedState, serializedVersionState);
		}
		int num = (documentSessionStateManager.PreviousSessionSize = serializedState.Length + serializedVersionState.Length);
		if (!documentSessionStateManager.ReportedEvents && EventLogThrottle.CompareThresholdAndLog(solution, EventLogThrottle.ThresholdType.SessionStateSize, num, document.IsFileAttachmentPresent))
		{
			documentSessionStateManager.ReportedEvents = true;
			documentSessionStateManager.DocumentStateBytes = null;
			throw new SessionClosedException(InfoPathResourceManager.Ids.ExceededAvailableResources);
		}
		SetStateInternal(context, editingSessionId, documentSessionStateManager);
		return num;
	}

	internal static void Abandon(HttpContext context, string editingSessionId)
	{
		DocumentSessionStateManager documentSessionStateManager = null;
		try
		{
			documentSessionStateManager = GetStateInternal(context, editingSessionId);
		}
		catch (StateServiceLocalizedException)
		{
		}
		if (documentSessionStateManager != null && !documentSessionStateManager.Abandoned)
		{
			ULS.SendTraceTag(2402397u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Verbose, "Abandoning session state for {0}.", editingSessionId);
			documentSessionStateManager.Abandoned = true;
			SetStateInternal(context, editingSessionId, documentSessionStateManager);
		}
	}

	internal static void Remove(HttpContext context, string editingSessionId)
	{
		DocumentSessionStateManager stateInternal = GetStateInternal(context, editingSessionId);
		if (stateInternal != null)
		{
			ULS.SendTraceTag(2402398u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Verbose, "Removing session state for {0}.", editingSessionId);
			SetStateInternal(context, editingSessionId, null);
		}
	}
}
