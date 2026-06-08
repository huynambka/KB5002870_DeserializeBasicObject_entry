using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Serialization;

internal sealed class VersionTable : IBinarySerializable
{
	private bool _readOnly;

	private Dictionary<VersionTableEntryId, int> _versions;

	internal int this[VersionTableEntryId id]
	{
		get
		{
			return _versions[id];
		}
		set
		{
			if (_readOnly)
			{
				throw new NotSupportedException();
			}
			if (_versions.TryGetValue(id, out var value2))
			{
				if (value2 != value)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Specified version, {0}, for id, {1}, does not match previously specified version, {2}, for same id.", new object[3] { value, id, value2 }), "value");
				}
			}
			else
			{
				_versions.Add(id, value);
			}
		}
	}

	internal VersionTable()
	{
		_versions = new Dictionary<VersionTableEntryId, int>(EnumComparer.IntValue(VersionTableEntryId.DocumentSessionState));
	}

	internal VersionTable(byte[] versionBytes)
	{
		_readOnly = true;
		using MemoryStream input = new MemoryStream(versionBytes);
		using EnhancedBinaryReader reader = new EnhancedBinaryReader(input);
		Deserialize(reader);
	}

	internal void FailDueToUnexpectedVersion(VersionTableEntryId id)
	{
		Monitoring.LogEventTag(1831956856u, MonitoringEvent.IpfsUnexpectedSessionStateVersion);
		string text = string.Format(CultureInfo.InvariantCulture, "Session state version, {0}, for an object of type, {1}, does not match a known version.", new object[2]
		{
			this[id],
			id.ToString()
		});
		ULS.SendTraceTag(1831956857u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Unexpected, text);
		throw new SerializationException(text);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectMap(_versions, delegate(EnhancedBinaryWriter innerWriter, VersionTableEntryId value)
		{
			innerWriter.WriteCompressedInt((int)value);
		}, delegate(EnhancedBinaryWriter innerWriter, int value)
		{
			innerWriter.WriteCompressedInt(value);
		});
	}

	internal byte[] Serialize()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (EnhancedBinaryWriter writer = new EnhancedBinaryWriter(memoryStream))
		{
			Serialize(writer);
		}
		return memoryStream.ToArray();
	}

	private void Deserialize(EnhancedBinaryReader reader)
	{
		_versions = new Dictionary<VersionTableEntryId, int>();
		reader.ReadObjectMap(_versions, delegate(EnhancedBinaryReader innerReader, out VersionTableEntryId value)
		{
			int num = innerReader.ReadCompressedInt();
			value = (VersionTableEntryId)num;
		}, delegate(EnhancedBinaryReader innerReader, out int value)
		{
			value = innerReader.ReadCompressedInt();
		});
	}
}
