using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Serializable]
internal sealed class RemoteExecutionContext : SPUserCodeExecutionContext
{
	private string _eventLogText;

	private string _editingSessionId;

	private SolutionIdentity _solutionIdentity;

	private string _saveLocation;

	private string _formId;

	private byte[] _solutionStreamData;

	private byte[] _serializedState;

	private byte[] _serializedVersionState;

	private byte[] _globalPTCData;

	private bool _newDocument;

	private bool _partialPostback;

	private bool _allowXmlEventPropagation;

	private int _calculationTimeoutMs;

	private string _requestLocation;

	private Dictionary<string, string> _inputParams;

	private Document.OpenParameters _openParams;

	private ExpFeatureId[] _flightedFeatures;

	internal string EventLogText => _eventLogText;

	internal SolutionIdentity LocalSolutionIdentity
	{
		get
		{
			return _solutionIdentity;
		}
		set
		{
			_solutionIdentity = value;
		}
	}

	internal byte[] SolutionStreamData => _solutionStreamData;

	internal byte[] SerializedState => _serializedState;

	internal byte[] SerializedVersionState => _serializedVersionState;

	internal string EditingSessionId => _editingSessionId;

	internal string SaveLocation => _saveLocation;

	internal string FormId => _formId;

	internal bool NewDocument => _newDocument;

	internal string RequestSiteLocation => _requestLocation;

	internal byte[] SerializedGlobalPTCData => _globalPTCData;

	internal bool PartialPostback => _partialPostback;

	internal bool AllowXmlEventPropagation => _allowXmlEventPropagation;

	internal int CalculationTimeoutMs => _calculationTimeoutMs;

	internal Dictionary<string, string> InputParams => _inputParams;

	internal Document.OpenParameters OpenParameters => _openParams;

	internal RemoteExecutionContext(Guid userSolutionId, string validatorsHash)
	{
		((SPUserCodeExecutionContext)this).SolutionId = userSolutionId;
		((SPUserCodeExecutionContext)this).SolutionValidatorsHash = validatorsHash;
		((SPUserCodeExecutionContext)this).ProxyOperationAssemblyName = Assembly.GetExecutingAssembly().FullName;
		((SPUserCodeExecutionContext)this).ProxyOperationTypeName = typeof(ProxyExecutorHelper).FullName;
	}

	internal void SetStreamDataFromSolution(Solution solution)
	{
		SolutionStreams streams = SolutionCache.GetStreams(solution.Information.SolutionId);
		_solutionStreamData = streams.GetBytes();
	}

	internal ExpFeatureId[] GetFlightedFeatures()
	{
		return _flightedFeatures;
	}

	internal Solution GetSolution(string assemblyRootFolder)
	{
		using SolutionStreams solutionStreams = new SolutionStreams.ReadableSolutionStreams(SolutionStreamData);
		return Solution.ConstructFromSerializedStream(ConversionContext.RuntimeSerializationContext(), solutionStreams, assemblyRootFolder, _solutionIdentity, Solution.DelayLoadOptions.DisallowDelayLoad);
	}

	internal void PrepareDataForRemote(Document document, Document.LoadingStatus documentStatus, bool partialPostback, string formId, string eventLogText, string saveLocation, EventLog eventLog, Dictionary<string, string> inputParams, Document.OpenParameters openParams)
	{
		byte[] serializedSessionState = null;
		byte[] serializedVersionState = null;
		_newDocument = documentStatus == Document.LoadingStatus.BeforeLoadingEvent;
		_partialPostback = partialPostback;
		SetStreamDataFromSolution(document.Solution);
		_editingSessionId = document.EditingSessionId;
		_saveLocation = saveLocation;
		_formId = formId;
		_eventLogText = eventLogText;
		_requestLocation = SPWeb.OriginalBaseUrl(HttpContext.Current.Request);
		_inputParams = inputParams;
		_openParams = openParams;
		_flightedFeatures = FeatureFlightingStatusRetriever.GetFlightedFeatures();
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
		{
			_allowXmlEventPropagation = formsService.AllowXmlEventPropagation;
			_calculationTimeoutMs = formsService.CalculationTimeoutMs;
		}
		else
		{
			_allowXmlEventPropagation = true;
			_calculationTimeoutMs = int.MaxValue;
		}
		document.WriteSerializedState(out serializedSessionState, out serializedVersionState);
		_serializedState = serializedSessionState;
		_serializedVersionState = serializedVersionState;
		GlobalPTCContext globalPTCContext = new GlobalPTCContext(eventLog, document);
		using MemoryStream memoryStream = new MemoryStream();
		using (EnhancedBinaryWriter writer = new EnhancedBinaryWriter(memoryStream))
		{
			((IBinarySerializable)globalPTCContext).Serialize(writer);
		}
		_globalPTCData = memoryStream.ToArray();
	}
}
