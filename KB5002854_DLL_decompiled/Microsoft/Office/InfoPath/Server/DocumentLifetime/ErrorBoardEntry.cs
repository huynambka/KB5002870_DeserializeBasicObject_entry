using System;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal abstract class ErrorBoardEntry : FormError, IBinarySerializable
{
	private interface IErrorInfoState : IBinarySerializable
	{
		string Message { get; set; }

		string DetailedMessage { get; set; }

		string Name { get; set; }

		bool ReadWrite { get; }

		ErrorInfoSerialization SerializationToken { get; }
	}

	private class GenericErrorInfo : IErrorInfoState, IBinarySerializable
	{
		private string _message;

		private string _detailedMessage;

		private string _name;

		public string Message
		{
			get
			{
				return _message;
			}
			set
			{
				_message = value;
			}
		}

		public string DetailedMessage
		{
			get
			{
				return _detailedMessage;
			}
			set
			{
				_detailedMessage = value;
			}
		}

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public bool ReadWrite => true;

		public ErrorInfoSerialization SerializationToken => ErrorInfoSerialization.GenericErrorInfo;

		internal GenericErrorInfo(string message, string detailedMessage, string name)
		{
			_message = message;
			_detailedMessage = detailedMessage;
			_name = name;
		}

		internal GenericErrorInfo(IErrorInfoState errorInfo)
		{
			_message = errorInfo.Message;
			_detailedMessage = errorInfo.DetailedMessage;
			_name = errorInfo.Name;
		}

		internal GenericErrorInfo(EnhancedBinaryReader reader)
		{
			_message = reader.ReadString();
			_detailedMessage = reader.ReadString();
			_name = string.Empty;
		}

		void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
		{
			writer.Write(_message);
			writer.Write(_detailedMessage);
		}
	}

	private class SchemaErrorInfo : IErrorInfoState, IBinarySerializable
	{
		public const int NumArgs = 3;

		private InfoPathResourceManager.Ids _shortIds;

		private InfoPathResourceManager.Ids _longIds;

		private string[] _args;

		public ErrorInfoSerialization SerializationToken
		{
			get
			{
				ErrorInfoSerialization flags = ErrorInfoSerialization.SchemaErrorInfo;
				if (_args != null)
				{
					flags |= ErrorInfoSerialization.HasArguments;
					SetArgumentFlag(0, ErrorInfoSerialization.HasFirstArgument, ref flags);
					SetArgumentFlag(1, ErrorInfoSerialization.HasSecondArgument, ref flags);
					SetArgumentFlag(2, ErrorInfoSerialization.HasThirdArgument, ref flags);
				}
				return flags;
			}
		}

		public string Message
		{
			get
			{
				return GetErrorString(_shortIds);
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public string DetailedMessage
		{
			get
			{
				return GetErrorString(_longIds);
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public string Name
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public bool ReadWrite => false;

		public SchemaErrorInfo(InfoPathResourceManager.Ids messageId, InfoPathResourceManager.Ids detailedMessageId, string[] args)
		{
			_shortIds = messageId;
			_longIds = detailedMessageId;
			_args = args;
		}

		internal SchemaErrorInfo(EnhancedBinaryReader reader, ErrorInfoSerialization serializationInfo)
		{
			_shortIds = (InfoPathResourceManager.Ids)reader.ReadCompressedInt();
			_longIds = (InfoPathResourceManager.Ids)reader.ReadCompressedInt();
			if ((serializationInfo & ErrorInfoSerialization.HasArguments) != ErrorInfoSerialization.GenericErrorInfo)
			{
				_args = new string[3];
				SetArgument(reader, 0, (serializationInfo & ErrorInfoSerialization.HasFirstArgument) != 0);
				SetArgument(reader, 1, (serializationInfo & ErrorInfoSerialization.HasSecondArgument) != 0);
				SetArgument(reader, 2, (serializationInfo & ErrorInfoSerialization.HasThirdArgument) != 0);
			}
		}

		void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteCompressedInt((int)_shortIds);
			writer.WriteCompressedInt((int)_longIds);
			if (_args == null)
			{
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				if (!string.IsNullOrEmpty(_args[i]))
				{
					writer.Write(_args[i]);
				}
			}
		}

		private string GetErrorString(InfoPathResourceManager.Ids ids)
		{
			if (ids == InfoPathResourceManager.Ids.IDS_Null)
			{
				return string.Empty;
			}
			string text = InfoPathResourceManager.GetString(ids, InfoPathResourceManager.Conversion.ConvertToManaged);
			if (_args != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, text, _args);
			}
			return text;
		}

		private void SetArgument(EnhancedBinaryReader reader, int index, bool argumentInStream)
		{
			_args[index] = (argumentInStream ? reader.ReadString() : string.Empty);
		}

		private void SetArgumentFlag(int index, ErrorInfoSerialization flag, ref ErrorInfoSerialization flags)
		{
			if (!string.IsNullOrEmpty(_args[index]))
			{
				flags |= flag;
			}
		}
	}

	private class DeclarativeErrorInfo : IErrorInfoState, IBinarySerializable
	{
		private DeclarativeValidation.ErrorCondition _errorCondition;

		public string Message
		{
			get
			{
				return _errorCondition.Tooltip;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public string DetailedMessage
		{
			get
			{
				return _errorCondition.Message;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public string Name
		{
			get
			{
				return _errorCondition.Name;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public bool ReadWrite => false;

		public ErrorInfoSerialization SerializationToken => ErrorInfoSerialization.DeclarativeErrorInfo;

		internal DeclarativeErrorInfo(DeclarativeValidation.ErrorCondition errorCondition)
		{
			_errorCondition = errorCondition;
		}

		internal DeclarativeErrorInfo(EnhancedBinaryReader reader, Solution solution)
		{
			_errorCondition = solution.DeclarativeValidation[reader.ReadCompressedInt()];
		}

		void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteCompressedInt(_errorCondition.Id);
		}
	}

	[Flags]
	private enum ErrorInfoSerialization
	{
		GenericErrorInfo = 0,
		SchemaErrorInfo = 1,
		DeclarativeErrorInfo = 2,
		HasArguments = 4,
		HasFirstArgument = 8,
		HasSecondArgument = 0x10,
		HasThirdArgument = 0x20
	}

	private const int SerializationVersion = 1;

	private XPathNavigator _xmlNode;

	private InternalErrorType _errorType;

	private ConstraintType _constraintType;

	private int _nodePositionToken;

	private XPathNavigator _siteNode;

	private int _siteNodePositionToken;

	private IErrorInfoState _errorInfo;

	public override XPathNavigator Site => _xmlNode;

	public override string Name
	{
		get
		{
			string name = _errorInfo.Name;
			if (name == null || _errorType == InternalErrorType.SystemGeneratedCode || _errorType == InternalErrorType.SystemGeneratedXsf)
			{
				return string.Empty;
			}
			return name;
		}
	}

	public override string Message
	{
		get
		{
			return _errorInfo.Message;
		}
		set
		{
			if (!_errorInfo.ReadWrite)
			{
				_errorInfo = new GenericErrorInfo(_errorInfo);
			}
			_errorInfo.Message = value;
		}
	}

	public override string DetailedMessage
	{
		get
		{
			string detailedMessage = _errorInfo.DetailedMessage;
			if (_errorType == InternalErrorType.SchemaValidation && string.IsNullOrEmpty(detailedMessage))
			{
				return null;
			}
			return detailedMessage;
		}
		set
		{
			if (!_errorInfo.ReadWrite)
			{
				_errorInfo = new GenericErrorInfo(_errorInfo);
			}
			_errorInfo.DetailedMessage = value;
		}
	}

	public override FormErrorType FormErrorType
	{
		get
		{
			switch (_errorType)
			{
			case InternalErrorType.SchemaValidation:
				return (FormErrorType)1;
			case InternalErrorType.SystemGeneratedCode:
			case InternalErrorType.SystemGeneratedXsf:
				return (FormErrorType)2;
			case InternalErrorType.UserDefined:
				return (FormErrorType)3;
			default:
				throw new InvalidOperationException();
			}
		}
	}

	public override int ErrorCode
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	internal int NodePositionToken
	{
		get
		{
			return _nodePositionToken;
		}
		set
		{
			_nodePositionToken = value;
		}
	}

	internal InternalErrorType InternalErrorType => _errorType;

	internal ConstraintType ConstraintType => _constraintType;

	internal XPathNavigator SiteNode
	{
		get
		{
			return _siteNode;
		}
		set
		{
			_siteNode = value;
		}
	}

	internal int SitePositionToken
	{
		get
		{
			return _siteNodePositionToken;
		}
		set
		{
			_siteNodePositionToken = value;
		}
	}

	internal string IntName => _errorInfo.Name;

	internal bool NameNeedsToBeSerialized => _errorInfo.ReadWrite;

	protected ErrorBoardEntry(XPathNavigator xmlNode, InternalErrorType errorType, string message, string detailedMessage, string name)
	{
		_xmlNode = xmlNode.CreateNavigator();
		_errorType = errorType;
		_constraintType = ConstraintType.UndefinedConstraint;
		_errorInfo = new GenericErrorInfo(message, detailedMessage, name);
	}

	protected ErrorBoardEntry(XPathNavigator xmlNode, InfoPathResourceManager.Ids messageId, InfoPathResourceManager.Ids detailedMessageId, string[] args)
	{
		_xmlNode = xmlNode.CreateNavigator();
		_errorType = InternalErrorType.SchemaValidation;
		_constraintType = ConstraintType.UndefinedConstraint;
		_errorInfo = new SchemaErrorInfo(messageId, detailedMessageId, args);
	}

	protected ErrorBoardEntry(XPathNavigator xmlNode, DeclarativeValidation.ErrorCondition errorInfo)
	{
		_xmlNode = xmlNode;
		_errorType = InternalErrorType.SystemGeneratedXsf;
		_constraintType = errorInfo.Constraint;
		_errorInfo = new DeclarativeErrorInfo(errorInfo);
	}

	internal ErrorBoardEntry(EnhancedBinaryReader reader, Solution solution)
	{
		if (reader.VersionTable[VersionTableEntryId.ErrorBoardEntry] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.ErrorBoardEntry);
		}
		ErrorInfoSerialization errorInfoSerialization = (ErrorInfoSerialization)reader.ReadByte();
		if ((errorInfoSerialization & ErrorInfoSerialization.SchemaErrorInfo) != ErrorInfoSerialization.GenericErrorInfo)
		{
			_errorInfo = new SchemaErrorInfo(reader, errorInfoSerialization);
		}
		else if ((errorInfoSerialization & ErrorInfoSerialization.DeclarativeErrorInfo) != ErrorInfoSerialization.GenericErrorInfo)
		{
			_errorInfo = new DeclarativeErrorInfo(reader, solution);
		}
		else
		{
			_errorInfo = new GenericErrorInfo(reader);
		}
		_nodePositionToken = reader.ReadCompressedInt();
		_siteNodePositionToken = reader.ReadCompressedInt();
	}

	internal void SetSerializedInfoFromErrorBoard(string name, InternalErrorType type)
	{
		_errorType = type;
		if (_errorInfo.ReadWrite)
		{
			_errorInfo.Name = name;
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.ErrorBoardEntry] = 1;
		writer.Write((byte)_errorInfo.SerializationToken);
		_errorInfo.Serialize(writer);
		writer.WriteCompressedInt(_nodePositionToken);
		writer.WriteCompressedInt(_siteNodePositionToken);
	}

	internal void SetXmlNode(XPathNavigator xmlNode)
	{
		_xmlNode = xmlNode;
	}
}
