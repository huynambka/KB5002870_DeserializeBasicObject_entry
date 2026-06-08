using System;
using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class InfoPathNodeMetadata : IBinarySerializable
{
	private const uint SigCounterDefaultValue = 0u;

	private const bool IsSignatureValidDefaultValue = false;

	private const string SignedByDefaultValue = null;

	private const string SignedDateDefaultValue = null;

	private const Dictionary<string, string> NamedPropertiesDefaultValue = null;

	private const List<int> ErrorBoardNodeTokensDefaultValue = null;

	private const List<int> ErrorBoardSiteTokensDefaultValue = null;

	private const int AttachmentSizeInvalid = -1;

	private const int DefaultAttachmentSize = -2;

	private const string DefaultAttachmentFileName = "";

	private const Base64SerializationId DefaultAttachmentId = null;

	private const bool DefaultSPFileAttachmentIsServerUrl = false;

	private const string DefaultSPFileAttachmentSessionStateKey = null;

	private const int DefaultListItemId = -1;

	private const List<int> CustomControlTokensDefaultValue = null;

	private const int NodeIdDefaultValue = 0;

	private uint _sigCounter;

	private bool _isSignatureValid;

	private string _signedBy;

	private string _signedDate;

	private Dictionary<string, string> _namedProperties;

	private List<int> _errorBoardNodeTokens;

	private List<int> _errorBoardSiteTokens;

	private int _attachmentSize;

	private string _attachmentFileName;

	private Base64SerializationId _attachmentId;

	private bool _SPFileAttachmentIsServerUrl;

	private string _SPFileAttachmentSessionStateKey;

	private int _listItemId;

	private int _listItemVersion;

	private List<int> _customControlTokens;

	private int _nodeId;

	private int _collectionKey;

	private Dictionary<int, bool> FilteredNodeListDefaultValue;

	private Dictionary<int, bool> _collectionControlRowShouldFilter;

	private List<int> FilteredNewNodeRowDefaultValue;

	private List<int> _listControlNewNodeRow;

	private int FilteredDeletedRowDefaultValue = -1;

	private int _deletedRow;

	private bool _filterHasbeenExecuted;

	private bool FilterHasBeenExecutedDefaultValue;

	internal int CollectionKey
	{
		get
		{
			return _collectionKey;
		}
		set
		{
			_collectionKey = value;
		}
	}

	internal uint SigCounter
	{
		get
		{
			return _sigCounter;
		}
		set
		{
			_sigCounter = value;
		}
	}

	private bool IsSignatureValid => _isSignatureValid;

	private string SignedBy => _signedBy;

	private string SignedDate => _signedDate;

	private bool HasNamedProperties
	{
		get
		{
			if (_namedProperties != null)
			{
				return _namedProperties.Count != 0;
			}
			return false;
		}
	}

	internal Dictionary<string, string> NamedProperties
	{
		get
		{
			if (_namedProperties == null)
			{
				_namedProperties = new Dictionary<string, string>(StringComparer.Ordinal);
			}
			return _namedProperties;
		}
	}

	internal bool HasErrorBoardNodeTokens
	{
		get
		{
			if (_errorBoardNodeTokens != null)
			{
				return _errorBoardNodeTokens.Count != 0;
			}
			return false;
		}
	}

	internal List<int> ErrorBoardNodeTokens
	{
		get
		{
			if (_errorBoardNodeTokens == null)
			{
				_errorBoardNodeTokens = new List<int>();
			}
			return _errorBoardNodeTokens;
		}
	}

	internal bool HasErrorBoardSiteTokens
	{
		get
		{
			if (_errorBoardSiteTokens != null)
			{
				return _errorBoardSiteTokens.Count != 0;
			}
			return false;
		}
	}

	internal List<int> ErrorBoardSiteTokens
	{
		get
		{
			if (_errorBoardSiteTokens == null)
			{
				_errorBoardSiteTokens = new List<int>();
			}
			return _errorBoardSiteTokens;
		}
	}

	internal bool HasCustomControlTokens => _customControlTokens != null;

	internal List<int> CustomControlTokens
	{
		get
		{
			if (_customControlTokens == null)
			{
				_customControlTokens = new List<int>();
			}
			return _customControlTokens;
		}
	}

	internal Dictionary<int, bool> FilteredNodeList
	{
		get
		{
			if (_collectionControlRowShouldFilter == FilteredNodeListDefaultValue)
			{
				_collectionControlRowShouldFilter = new Dictionary<int, bool>();
			}
			return _collectionControlRowShouldFilter;
		}
		set
		{
			_collectionControlRowShouldFilter = value;
		}
	}

	internal List<int> FilterNewNodeList
	{
		get
		{
			if (_listControlNewNodeRow == FilteredNewNodeRowDefaultValue)
			{
				_listControlNewNodeRow = new List<int>();
			}
			return _listControlNewNodeRow;
		}
		set
		{
			_listControlNewNodeRow = value;
		}
	}

	internal bool FilterHasBeenExecuted
	{
		get
		{
			return _filterHasbeenExecuted;
		}
		set
		{
			_filterHasbeenExecuted = value;
		}
	}

	internal int FilterDeletedRow
	{
		get
		{
			return _deletedRow;
		}
		set
		{
			_deletedRow = value;
		}
	}

	internal bool IsAttachmentInvalid => _attachmentSize == -1;

	internal bool HasBase64DataId => _attachmentId != null;

	internal Base64SerializationId Base64DataId
	{
		get
		{
			return _attachmentId;
		}
		set
		{
			_attachmentId = value;
		}
	}

	internal string SPFileAttachmentSessionStateKey
	{
		get
		{
			return _SPFileAttachmentSessionStateKey;
		}
		set
		{
			_SPFileAttachmentSessionStateKey = value;
		}
	}

	internal bool SPFileAttachmentIsServerUrl
	{
		get
		{
			return _SPFileAttachmentIsServerUrl;
		}
		set
		{
			_SPFileAttachmentIsServerUrl = value;
		}
	}

	internal InfoPathNodeMetadata()
	{
		_sigCounter = 0u;
		_isSignatureValid = false;
		_signedBy = null;
		_signedDate = null;
		_namedProperties = null;
		_errorBoardNodeTokens = null;
		_errorBoardSiteTokens = null;
		_attachmentFileName = "";
		_attachmentSize = -2;
		_attachmentId = null;
		_SPFileAttachmentSessionStateKey = null;
		_SPFileAttachmentIsServerUrl = false;
		_customControlTokens = null;
		_collectionControlRowShouldFilter = FilteredNodeListDefaultValue;
		_deletedRow = FilteredDeletedRowDefaultValue;
		_listControlNewNodeRow = FilteredNewNodeRowDefaultValue;
		_filterHasbeenExecuted = FilterHasBeenExecutedDefaultValue;
		_listItemId = -1;
	}

	internal InfoPathNodeMetadata(EnhancedBinaryReader reader)
	{
		_sigCounter = 0u;
		_isSignatureValid = false;
		_signedBy = null;
		_signedDate = null;
		_namedProperties = null;
		_errorBoardNodeTokens = null;
		_errorBoardSiteTokens = null;
		_nodeId = 0;
		_SPFileAttachmentSessionStateKey = null;
		_SPFileAttachmentIsServerUrl = false;
		_customControlTokens = null;
		_collectionControlRowShouldFilter = FilteredNodeListDefaultValue;
		_deletedRow = FilteredDeletedRowDefaultValue;
		_listControlNewNodeRow = FilteredNewNodeRowDefaultValue;
		_filterHasbeenExecuted = FilterHasBeenExecutedDefaultValue;
		_listItemId = -1;
		_listItemVersion = 0;
		_collectionKey = reader.ReadInt32();
		if (reader.ReadBoolean())
		{
			_errorBoardNodeTokens = new List<int>();
			reader.ReadList(_errorBoardNodeTokens);
		}
		if (reader.ReadBoolean())
		{
			_errorBoardSiteTokens = new List<int>();
			reader.ReadList(_errorBoardSiteTokens);
		}
		if (reader.ReadBoolean())
		{
			_namedProperties = new Dictionary<string, string>(StringComparer.Ordinal);
			reader.ReadMap(_namedProperties);
		}
		_sigCounter = reader.ReadUInt32();
		_isSignatureValid = reader.ReadBoolean();
		_signedBy = reader.ReadStringOrNull();
		_signedDate = reader.ReadStringOrNull();
		_nodeId = reader.ReadInt32();
		_attachmentSize = reader.ReadInt32();
		_attachmentFileName = reader.ReadStringOrNull();
		if (reader.ReadBoolean())
		{
			_attachmentId = new Base64SerializationId(reader);
		}
		else
		{
			_attachmentId = null;
		}
		_SPFileAttachmentSessionStateKey = reader.ReadStringOrNull();
		_SPFileAttachmentIsServerUrl = reader.ReadBoolean();
		_listItemId = reader.ReadCompressedInt();
		_listItemVersion = reader.ReadCompressedInt();
		if (reader.ReadBoolean())
		{
			_customControlTokens = new List<int>();
			reader.ReadList(_customControlTokens);
		}
		if (reader.ReadBoolean())
		{
			_collectionControlRowShouldFilter = new Dictionary<int, bool>();
			reader.ReadObjectMap(_collectionControlRowShouldFilter, delegate(EnhancedBinaryReader innerReader, out int newValue)
			{
				newValue = innerReader.ReadCompressedInt();
			}, delegate(EnhancedBinaryReader innerReader, out bool newValue)
			{
				newValue = innerReader.ReadBoolean();
			});
		}
		if (reader.ReadBoolean())
		{
			_deletedRow = reader.ReadCompressedInt();
		}
		if (reader.ReadBoolean())
		{
			_listControlNewNodeRow = new List<int>();
			reader.ReadList(_listControlNewNodeRow);
		}
		if (reader.ReadBoolean())
		{
			_filterHasbeenExecuted = reader.ReadBoolean();
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_collectionKey);
		bool flag = _errorBoardNodeTokens != null && _errorBoardNodeTokens.Count != 0;
		writer.Write(flag);
		if (flag)
		{
			writer.WriteList(_errorBoardNodeTokens);
		}
		bool flag2 = _errorBoardSiteTokens != null && _errorBoardSiteTokens.Count != 0;
		writer.Write(flag2);
		if (flag2)
		{
			writer.WriteList(_errorBoardSiteTokens);
		}
		bool flag3 = _namedProperties != null && _namedProperties.Count != 0;
		writer.Write(flag3);
		if (flag3)
		{
			writer.WriteMap(_namedProperties);
		}
		writer.Write(_sigCounter);
		writer.Write(_isSignatureValid);
		writer.WriteStringOrNull(_signedBy);
		writer.WriteStringOrNull(_signedDate);
		writer.Write(_nodeId);
		writer.Write(_attachmentSize);
		writer.WriteStringOrNull(_attachmentFileName);
		if (_attachmentId != null)
		{
			writer.Write(value: true);
			_attachmentId.Serialize(writer);
		}
		else
		{
			writer.Write(value: false);
		}
		writer.WriteStringOrNull(_SPFileAttachmentSessionStateKey);
		writer.Write(_SPFileAttachmentIsServerUrl);
		writer.WriteCompressedInt(_listItemId);
		writer.WriteCompressedInt(_listItemVersion);
		bool flag4 = _customControlTokens != null;
		writer.Write(flag4);
		if (flag4)
		{
			writer.WriteList(_customControlTokens);
		}
		bool flag5 = _collectionControlRowShouldFilter != FilteredNodeListDefaultValue;
		writer.Write(flag5);
		if (flag5)
		{
			writer.WriteObjectMap(_collectionControlRowShouldFilter, delegate(EnhancedBinaryWriter innerWriter, int value)
			{
				innerWriter.WriteCompressedInt(value);
			}, delegate(EnhancedBinaryWriter innerWriter, bool value)
			{
				innerWriter.Write(value);
			});
		}
		bool flag6 = _deletedRow != FilteredDeletedRowDefaultValue;
		writer.Write(flag6);
		if (flag6)
		{
			writer.WriteCompressedInt(_deletedRow);
		}
		bool flag7 = _listControlNewNodeRow != FilteredNewNodeRowDefaultValue;
		writer.Write(flag7);
		if (flag7)
		{
			writer.WriteList(_listControlNewNodeRow);
		}
		bool flag8 = _filterHasbeenExecuted != FilterHasBeenExecutedDefaultValue;
		writer.Write(flag8);
		if (flag8)
		{
			writer.Write(_filterHasbeenExecuted);
		}
	}

	internal bool NeedsSerialization()
	{
		if (_sigCounter == 0 && !_isSignatureValid && !(_signedBy != null) && !(_signedDate != null) && _nodeId == 0 && (_namedProperties == null || _namedProperties.Count == 0) && _attachmentSize == -2 && _attachmentId == null && !(_SPFileAttachmentSessionStateKey != null) && !_SPFileAttachmentIsServerUrl && _listItemId == -1 && _customControlTokens == null && (_errorBoardNodeTokens == null || _errorBoardNodeTokens.Count == 0) && (_errorBoardSiteTokens == null || _errorBoardSiteTokens.Count == 0) && (_collectionControlRowShouldFilter == FilteredNodeListDefaultValue || _collectionControlRowShouldFilter.Count == 0) && _filterHasbeenExecuted == FilterHasBeenExecutedDefaultValue && _deletedRow == FilteredDeletedRowDefaultValue)
		{
			if (_listControlNewNodeRow != FilteredNewNodeRowDefaultValue)
			{
				return _listControlNewNodeRow.Count != 0;
			}
			return false;
		}
		return true;
	}

	internal static bool Exists(XPathNavigator nav)
	{
		IInfoPathNodeMetadata infoPathNodeMetadata = (IInfoPathNodeMetadata)nav;
		return infoPathNodeMetadata.Exists;
	}

	internal static bool GetIsSigned(XPathNavigator nav)
	{
		if (nav is IInfoPathNodeMetadata { Exists: not false } infoPathNodeMetadata)
		{
			return infoPathNodeMetadata.Metadata.SigCounter != 0;
		}
		return false;
	}

	internal static Dictionary<string, string> GetNamedProperties(XPathNavigator nav, bool forceCreate)
	{
		IInfoPathNodeMetadata infoPathNodeMetadata = (IInfoPathNodeMetadata)nav;
		if (!forceCreate && (!infoPathNodeMetadata.Exists || !infoPathNodeMetadata.Metadata.HasNamedProperties))
		{
			return null;
		}
		return infoPathNodeMetadata.Metadata.NamedProperties;
	}

	internal void Update(InfoPathNodeMetadata sourceMetadata)
	{
		_sigCounter = sourceMetadata.SigCounter;
		_isSignatureValid = sourceMetadata.IsSignatureValid;
		_signedBy = sourceMetadata.SignedBy;
		_signedDate = sourceMetadata.SignedDate;
		_namedProperties = sourceMetadata.NamedProperties;
		_errorBoardNodeTokens = sourceMetadata.ErrorBoardNodeTokens;
		_errorBoardSiteTokens = sourceMetadata.ErrorBoardSiteTokens;
		_customControlTokens = sourceMetadata.CustomControlTokens;
	}

	internal bool TryGetAttachmentInfo(out int fileSize, out string fileName)
	{
		if (_attachmentSize == -2 || _attachmentSize == -1)
		{
			fileSize = -2;
			fileName = "";
			return false;
		}
		fileSize = _attachmentSize;
		fileName = _attachmentFileName;
		return true;
	}

	internal void SetAttachmentInfo(bool isValid, int fileSize, string fileName)
	{
		if (!isValid)
		{
			_attachmentFileName = "";
			_attachmentSize = -1;
		}
		else if (string.IsNullOrEmpty(fileName) || fileSize < 0)
		{
			_attachmentFileName = "";
			_attachmentSize = -2;
		}
		else
		{
			_attachmentFileName = fileName;
			_attachmentSize = fileSize;
		}
	}

	internal int EnsureStableId(IRenderContext document)
	{
		if (_nodeId == 0)
		{
			_nodeId = document.GetNextStableId();
		}
		return _nodeId;
	}

	internal void SetListItemVersion(int itemId, int version)
	{
		_listItemId = itemId;
		_listItemVersion = version;
	}

	internal bool TryGetListItemVersion(out int itemId, out int version)
	{
		if (_listItemId == -1)
		{
			itemId = -1;
			version = 0;
			return false;
		}
		itemId = _listItemId;
		version = _listItemVersion;
		return true;
	}
}
