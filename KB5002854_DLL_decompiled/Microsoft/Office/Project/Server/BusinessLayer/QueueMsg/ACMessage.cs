using System;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal abstract class ACMessage
{
	protected IQueueMessageTraceLogger _wpTraceContext;

	protected Guid _projGuid;

	protected string _projName;

	protected int _store;

	protected bool _fireProjectSaveFailedEventOnFailure;

	protected bool _isTransactional;

	protected bool _needsBookeeping;

	protected Guid _userGuid;

	protected Guid _sessionGuid;

	protected string _sessionDescription;

	protected DateTime _modDate;

	protected int _revRank;

	protected int _modRevCounter;

	protected int _projType;

	protected Guid _jobGuid;

	protected bool _isOverwriteSave;

	protected bool _isNewProject;

	protected Guid _projectOwnerGuid;

	private WinProjConsts.QueueMessageType _type;

	internal Guid ProjectGuid => _projGuid;

	internal string ProjectName => _projName;

	internal int Store => _store;

	internal bool FireProjectSaveFailedEventOnFailure => _fireProjectSaveFailedEventOnFailure;

	internal bool IsTransactional => _isTransactional;

	internal bool NeedsBookeeping => _needsBookeeping;

	internal Guid UserGuid => _userGuid;

	internal Guid SessionGuid => _sessionGuid;

	internal string SessionDescription => _sessionDescription;

	internal DateTime ModDate => _modDate;

	internal int RevRank => _revRank;

	internal int ModRevCounter => _modRevCounter;

	internal int ProjectType => _projType;

	internal Guid JobGuid => _jobGuid;

	internal bool IsOverwriteSave => _isOverwriteSave;

	internal bool IsNewProject => _isNewProject;

	internal Guid ProjectOwnerGuid => _projectOwnerGuid;

	internal WinProjConsts.QueueMessageType Type => _type;

	protected ACMessage(IQueueMessageTraceLogger wpTraceContext, Guid projGuid, string projName, int store, bool fireProjectSaveFailedEventOnFailure, bool isTransactional, bool needsBookeeping, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, int projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, WinProjConsts.QueueMessageType type)
	{
		_wpTraceContext = wpTraceContext;
		_projGuid = projGuid;
		_projName = projName;
		_store = store;
		_fireProjectSaveFailedEventOnFailure = fireProjectSaveFailedEventOnFailure;
		_isTransactional = isTransactional;
		_needsBookeeping = needsBookeeping;
		_userGuid = userGuid;
		_sessionGuid = sessionGuid;
		_sessionDescription = sessionDescription;
		_jobGuid = jobGuid;
		_projType = projType;
		_modDate = modDate;
		_revRank = revRank;
		_modRevCounter = modRevCounter;
		_isOverwriteSave = isOverwriteSave;
		_isNewProject = isNewProject;
		_projectOwnerGuid = projectOwnerGuid;
		_type = type;
	}

	protected ACMessage(IQueueMessageTraceLogger wpTraceContext, BinaryReader reader, WinProjConsts.QueueMessageType type)
	{
		_wpTraceContext = wpTraceContext;
		_type = type;
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read ACMessage version");
		}
		ushort num = reader.ReadUInt16();
		if (1 == num)
		{
			ReadVersion1(reader);
			return;
		}
		throw new QueueMessageUnsupportedVersionException("Unsupported queue message version: " + num, num);
	}

	internal virtual void WriteTo(BinaryWriter writer)
	{
		writer.Write((ushort)1);
		WriteVersion1(writer);
	}

	private void ReadVersion1(BinaryReader reader)
	{
		if (113 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read ACMessage fields");
		}
		_projGuid = new Guid(reader.ReadBytes(16));
		_store = reader.ReadInt32();
		_fireProjectSaveFailedEventOnFailure = System.Convert.ToBoolean(reader.ReadByte());
		_isTransactional = System.Convert.ToBoolean(reader.ReadByte());
		_needsBookeeping = System.Convert.ToBoolean(reader.ReadByte());
		_isOverwriteSave = System.Convert.ToBoolean(reader.ReadByte());
		_isNewProject = System.Convert.ToBoolean(reader.ReadByte());
		_userGuid = new Guid(reader.ReadBytes(16));
		_sessionGuid = new Guid(reader.ReadBytes(16));
		_jobGuid = new Guid(reader.ReadBytes(16));
		_projectOwnerGuid = new Guid(reader.ReadBytes(16));
		_revRank = reader.ReadInt32();
		_modRevCounter = reader.ReadInt32();
		_projType = reader.ReadInt32();
		_modDate = new DateTime(reader.ReadInt64());
		_projName = ReadString(reader);
		_sessionDescription = ReadString(reader);
	}

	private void WriteVersion1(BinaryWriter writer)
	{
		writer.Write(_projGuid.ToByteArray());
		writer.Write(_store);
		writer.Write(System.Convert.ToByte(_fireProjectSaveFailedEventOnFailure));
		writer.Write(System.Convert.ToByte(_isTransactional));
		writer.Write(System.Convert.ToByte(_needsBookeeping));
		writer.Write(System.Convert.ToByte(_isOverwriteSave));
		writer.Write(System.Convert.ToByte(_isNewProject));
		writer.Write(_userGuid.ToByteArray());
		writer.Write(_sessionGuid.ToByteArray());
		writer.Write(_jobGuid.ToByteArray());
		writer.Write(_projectOwnerGuid.ToByteArray());
		writer.Write(_revRank);
		writer.Write(_modRevCounter);
		writer.Write(_projType);
		writer.Write(_modDate.Ticks);
		WriteString(_projName, writer);
		WriteString(_sessionDescription, writer);
	}

	protected static void WriteString(string str, BinaryWriter writer)
	{
		if (str != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(str);
			if (bytes != null)
			{
				writer.Write(bytes.Length);
				if (0 < bytes.Length)
				{
					writer.Write(bytes);
				}
			}
			else
			{
				writer.Write(0);
			}
		}
		else
		{
			writer.Write(0);
		}
	}

	protected string ReadString(BinaryReader reader)
	{
		string text = null;
		if (4 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read string field size for message type " + Type);
		}
		int num = reader.ReadInt32();
		if (0 < num)
		{
			if (num + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read string value for message type " + Type);
			}
			byte[] bytes = reader.ReadBytes(num);
			return Encoding.Unicode.GetString(bytes);
		}
		return "";
	}

	protected static void WriteBytes(byte[] bytes, BinaryWriter writer)
	{
		if (bytes != null)
		{
			writer.Write(bytes.Length);
			if (0 < bytes.Length)
			{
				writer.Write(bytes);
			}
		}
		else
		{
			writer.Write(0);
		}
	}

	protected byte[] ReadBytes(BinaryReader reader)
	{
		byte[] result = null;
		if (4 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read byte array field size for message type " + Type);
		}
		int num = reader.ReadInt32();
		if (0 < num)
		{
			if (num + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read byte array field value for message type " + Type);
			}
			result = reader.ReadBytes(num);
		}
		return result;
	}

	protected static bool IsNull(object val)
	{
		if (val != null)
		{
			return DBNull.Value == val;
		}
		return true;
	}

	protected void WriteValue(DbType dbType, object val, BinaryWriter writer)
	{
		bool flag = IsNull(val);
		writer.Write(flag);
		if (!flag)
		{
			switch (dbType)
			{
			case DbType.Binary:
				WriteBytes((byte[])val, writer);
				return;
			case DbType.Boolean:
				writer.Write((bool)val);
				return;
			case DbType.Byte:
				writer.Write((byte)val);
				return;
			case DbType.DateTime:
				writer.Write(((DateTime)val).Ticks);
				return;
			case DbType.Decimal:
				writer.Write((decimal)val);
				return;
			case DbType.Double:
				writer.Write((double)val);
				return;
			case DbType.Guid:
				writer.Write(((Guid)val).ToByteArray());
				return;
			case DbType.Int16:
				writer.Write((short)val);
				return;
			case DbType.Int32:
				writer.Write((int)val);
				return;
			case DbType.AnsiString:
			case DbType.String:
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				WriteString((string)val, writer);
				return;
			}
			throw new QueueMessageUnsupportedDataTypeException("Unsupported db type: " + dbType.ToString() + " for message type " + Type, dbType);
		}
	}

	protected object ReadValue(DbType dbType, BinaryReader reader)
	{
		if (1 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read field value null flag");
		}
		if (reader.ReadBoolean())
		{
			return DBNull.Value;
		}
		switch (dbType)
		{
		case DbType.Binary:
			return ReadBytes(reader);
		case DbType.Boolean:
			if (1 + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read boolean field value");
			}
			return reader.ReadBoolean();
		case DbType.Byte:
			if (1 + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read byte field value");
			}
			return reader.ReadByte();
		case DbType.DateTime:
			if (8 + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read datetime field value");
			}
			return new DateTime(reader.ReadInt64());
		case DbType.Decimal:
			if (16 + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read decimal field value");
			}
			return reader.ReadDecimal();
		case DbType.Double:
			if (8 + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read double field value");
			}
			return reader.ReadDouble();
		case DbType.Guid:
			if (WinProjConsts.SizeOfGuid + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read guid field value");
			}
			return new Guid(reader.ReadBytes(WinProjConsts.SizeOfGuid));
		case DbType.Int16:
			if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read short field value");
			}
			return reader.ReadInt16();
		case DbType.Int32:
			if (4 + reader.BaseStream.Position > reader.BaseStream.Length)
			{
				throw new QueueMessageInvalidFormatException("Insufficient data to read boolean field value");
			}
			return reader.ReadInt32();
		case DbType.AnsiString:
		case DbType.String:
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
			return ReadString(reader);
		default:
			throw new QueueMessageUnsupportedDataTypeException("Unsupported db type: " + dbType, dbType);
		}
	}
}
