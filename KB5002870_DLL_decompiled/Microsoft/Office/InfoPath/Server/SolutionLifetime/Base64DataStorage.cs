using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class Base64DataStorage : IBinarySerializable
{
	internal class Base64DataItem : IBinarySerializable
	{
		private enum DataTypeInSessionState
		{
			Unknown,
			Utf8String,
			ByteArray
		}

		private string _base64Value;

		private byte[] _byteValue;

		private Base64SerializationId _itemId;

		private Base64ItemState _state;

		private DataTypeInSessionState _sessionDataType;

		private byte[] _sessionData;

		internal Base64SerializationId ItemId => _itemId;

		internal Base64ItemState State
		{
			get
			{
				return _state;
			}
			set
			{
				_state = value;
			}
		}

		internal Base64DataItem(string base64Value, Base64SerializationId id)
		{
			_state = Base64ItemState.New;
			_base64Value = base64Value;
			_itemId = id;
			_sessionDataType = DataTypeInSessionState.Unknown;
		}

		internal Base64DataItem(EnhancedBinaryReader reader)
		{
			_state = (Base64ItemState)reader.ReadCompressedInt();
			_sessionDataType = (DataTypeInSessionState)reader.ReadCompressedInt();
			_itemId = new Base64SerializationId(reader);
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			Base64ItemState i = ComputePersistedState();
			writer.WriteCompressedInt((int)i);
			writer.WriteCompressedInt((int)_sessionDataType);
			_itemId.Serialize(writer);
		}

		private Base64ItemState ComputePersistedState()
		{
			Base64ItemState result;
			switch (_state)
			{
			case Base64ItemState.NoChange:
				result = Base64ItemState.DelayLoad;
				break;
			case Base64ItemState.Removed:
			case Base64ItemState.DelayLoad:
				result = _state;
				break;
			case Base64ItemState.Updated:
			case Base64ItemState.New:
			{
				result = Base64ItemState.DelayLoad;
				int byteLength;
				if (_byteValue != null)
				{
					_sessionData = _byteValue;
					_sessionDataType = DataTypeInSessionState.ByteArray;
				}
				else if (Base64Enumerator.TryComputeByteLength(_base64Value, Base64Enumerator.Mode.NoExtraCharacters, out byteLength) && (byteLength + 2) / 3 * 4 == _base64Value.Length)
				{
					_sessionData = Convert.FromBase64String(_base64Value);
					_sessionDataType = DataTypeInSessionState.ByteArray;
				}
				else
				{
					_sessionData = Encoding.UTF8.GetBytes(_base64Value);
					_sessionDataType = DataTypeInSessionState.Utf8String;
				}
				break;
			}
			default:
				result = Base64ItemState.Removed;
				_sessionData = null;
				break;
			}
			return result;
		}

		internal string GetDataAsString()
		{
			if (_base64Value != null)
			{
				return _base64Value;
			}
			if (_byteValue != null)
			{
				return Convert.ToBase64String(_byteValue);
			}
			ULS.SendTraceTag(1831955066u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Unsupported state during GetDataAsString. Failing with generic exception");
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}

		internal byte[] GetDataAsBytes()
		{
			if (_base64Value != null)
			{
				return Convert.FromBase64String(_base64Value);
			}
			if (_byteValue != null)
			{
				return _byteValue;
			}
			ULS.SendTraceTag(1831955249u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Unsupported state during GetDataAsBytes. Failing with generic exception");
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}

		internal void SetValue(string base64value)
		{
			_state = Base64ItemState.Updated;
			_base64Value = base64value;
			_byteValue = null;
		}

		internal void EnsureData(Document document)
		{
			if (State == Base64ItemState.DelayLoad)
			{
				OMSecurityContext.ExecuteOMCall(document.Solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
				{
					byte[] childState = DocumentChildState.GetChildState(document, ItemId.AsString());
					SetSessionData(childState);
				});
			}
			else if (State == Base64ItemState.Removed)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
		}

		internal void EnsureData(StateKey stateKey)
		{
			if (State == Base64ItemState.DelayLoad)
			{
				byte[] sessionData = StateManager.GetManager(HttpContext.Current).PeekState(stateKey);
				SetSessionData(sessionData);
			}
			else if (State == Base64ItemState.Removed)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
		}

		private void SetSessionData(byte[] data)
		{
			if (_sessionDataType == DataTypeInSessionState.ByteArray)
			{
				_base64Value = null;
				_byteValue = data;
				_state = Base64ItemState.NoChange;
				return;
			}
			if (_sessionDataType == DataTypeInSessionState.Utf8String)
			{
				_base64Value = Encoding.UTF8.GetString(data);
				_byteValue = null;
				_state = Base64ItemState.NoChange;
				return;
			}
			ULS.SendTraceTag(1831955251u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Base64DataItem:SetSessionData - unknown session data type. sessionData={0}, sessionDataType={1}", (_sessionData == null) ? "null" : "not null", _sessionDataType);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}

		internal byte[] GetSessionData()
		{
			return _sessionData;
		}
	}

	private Document _document;

	private Dictionary<Base64SerializationId, Base64DataItem> _dataItems;

	private Dictionary<Base64SerializationId, Base64ItemState> _activeIds;

	internal bool IsEmpty => _dataItems.Count == 0;

	internal Document Document
	{
		get
		{
			return _document;
		}
		set
		{
			_document = value;
		}
	}

	internal Base64DataStorage(Document document)
	{
		_document = document;
		_dataItems = new Dictionary<Base64SerializationId, Base64DataItem>();
		_activeIds = new Dictionary<Base64SerializationId, Base64ItemState>();
	}

	internal string GetAttachmentDataAsString(Base64SerializationId id)
	{
		if (_dataItems.TryGetValue(id, out var value))
		{
			value.EnsureData(Document);
			return value.GetDataAsString();
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
	}

	internal Base64DataItem GetItem(Base64SerializationId id)
	{
		if (_dataItems.TryGetValue(id, out var value))
		{
			return value;
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
	}

	internal Base64DataStorage(Document document, EnhancedBinaryReader reader)
	{
		_document = document;
		List<Base64DataItem> list = new List<Base64DataItem>();
		reader.ReadObjectList(list, delegate(EnhancedBinaryReader innerReader, out Base64DataItem item)
		{
			item = new Base64DataItem(innerReader);
		});
		_dataItems = new Dictionary<Base64SerializationId, Base64DataItem>();
		list.ForEach(delegate(Base64DataItem item)
		{
			_dataItems.Add(item.ItemId, item);
		});
		_activeIds = new Dictionary<Base64SerializationId, Base64ItemState>();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		CleanupLostItems();
		List<Base64DataItem> list = new List<Base64DataItem>();
		foreach (Base64DataItem value in _dataItems.Values)
		{
			if (value.State != Base64ItemState.Removed)
			{
				list.Add(value);
			}
		}
		writer.WriteObjectList(list, delegate(EnhancedBinaryWriter innerWriter, Base64DataItem item)
		{
			item.Serialize(innerWriter);
		});
		AddBase64ToSessionState();
	}

	internal void AddBase64ToSessionState()
	{
		if (GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress))
		{
			return;
		}
		foreach (Base64DataItem value in _dataItems.Values)
		{
			switch (value.State)
			{
			case Base64ItemState.Updated:
			case Base64ItemState.New:
				DocumentChildState.SetChildState(Document, value.ItemId.AsString(), value.GetSessionData());
				break;
			case Base64ItemState.Removed:
				DocumentChildState.DeleteChildState(Document, value.ItemId.AsString());
				break;
			}
		}
	}

	internal void Update(Base64SerializationId base64SerializationId, string base64value)
	{
		_dataItems[base64SerializationId].SetValue(base64value);
	}

	internal void Add(Base64SerializationId base64SerializationId, string base64value)
	{
		Base64DataItem base64DataItem = new Base64DataItem(base64value, base64SerializationId);
		_dataItems.Add(base64DataItem.ItemId, base64DataItem);
	}

	internal void Remove(Base64SerializationId base64SerializationId)
	{
		_dataItems[base64SerializationId].State = Base64ItemState.Removed;
	}

	private void CleanupLostItems()
	{
		foreach (Base64SerializationId key in _dataItems.Keys)
		{
			if (!_activeIds.ContainsKey(key))
			{
				Remove(key);
			}
		}
	}

	internal void ReportActiveNode(Base64SerializationId base64SerializationId, Base64ItemState base64ItemState)
	{
		_activeIds.Add(base64SerializationId, base64ItemState);
	}
}
