using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Serializable]
internal sealed class RemoteExecutionResult
{
	private byte[] _serializedState;

	private byte[] _serializedVersionState;

	private UserMessages _userMessages;

	private Dictionary<string, ChildStateData> _stateDataItems = new Dictionary<string, ChildStateData>(StringComparer.Ordinal);

	private List<string> _dataAdaptersChanged;

	private string _selectedControlId;

	private bool _roundtripFromWebPartConnection;

	internal byte[] SerializedState
	{
		get
		{
			return _serializedState;
		}
		set
		{
			_serializedState = value;
		}
	}

	internal byte[] SerializedVersionState
	{
		get
		{
			return _serializedVersionState;
		}
		set
		{
			_serializedVersionState = value;
		}
	}

	internal UserMessages UserMessages => _userMessages;

	internal Dictionary<string, ChildStateData> StateDataItems => _stateDataItems;

	internal List<string> DataAdaptersChanged => _dataAdaptersChanged;

	internal string SelectedControlId => _selectedControlId;

	internal bool RoundtripFromWebPartConnection => _roundtripFromWebPartConnection;

	internal RemoteExecutionResult(byte[] serializedState, byte[] serializedVersionState, Dictionary<string, ChildStateData> stateData, List<string> dataAdaptersChanged, UserMessages userMessages, string selectedControlId, bool roundtripFromWebPartConnection)
	{
		_serializedVersionState = serializedVersionState;
		_serializedState = serializedState;
		_stateDataItems = stateData;
		_dataAdaptersChanged = dataAdaptersChanged;
		_userMessages = userMessages;
		_selectedControlId = selectedControlId;
		_roundtripFromWebPartConnection = roundtripFromWebPartConnection;
	}
}
