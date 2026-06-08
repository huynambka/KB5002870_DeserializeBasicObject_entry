using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class SaveChunkMessage : ACMessage
{
	private static Type[] ExpectedTypes = new Type[13]
	{
		typeof(SaveChunkBatch),
		typeof(bool),
		typeof(short),
		typeof(int),
		typeof(string),
		typeof(byte[]),
		typeof(List<object>),
		typeof(List<byte[]>),
		typeof(DBChangeBatch),
		typeof(List<DBChangeBatch>),
		typeof(SProcCommand),
		typeof(SProcCommand.Parameter),
		typeof(List<SProcCommand.Parameter>)
	};

	private SaveChunkBatch _data;

	internal SaveChunkBatch Data => _data;

	internal SaveChunkMessage(IQueueMessageTraceLogger wpTraceContext, Guid projGuid, string projName, int store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, int projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, bool isTransactional, SaveChunkBatch data)
		: base(wpTraceContext, projGuid, projName, store, fireProjectSaveFailedEventOnFailure: true, isTransactional, isTransactional, userGuid, sessionGuid, sessionDescription, jobGuid, projType, modDate, revRank, modRevCounter, isOverwriteSave, isNewProject, projectOwnerGuid, WinProjConsts.QueueMessageType.SaveChunk)
	{
		_data = data;
	}

	internal SaveChunkMessage(IQueueMessageTraceLogger wpTraceContext, BinaryReader reader)
		: base(wpTraceContext, reader, WinProjConsts.QueueMessageType.SaveChunk)
	{
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read SaveChunkMessage version");
		}
		ushort num = reader.ReadUInt16();
		if (1 == num)
		{
			ReadVersion1(reader);
			return;
		}
		throw new QueueMessageUnsupportedVersionException("Unsupported queue message version: " + num, num);
	}

	internal override void WriteTo(BinaryWriter writer)
	{
		base.WriteTo(writer);
		writer.Write((ushort)1);
		WriteVersion1(writer);
	}

	private void ReadVersion1(BinaryReader reader)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		SPMonitoredScope val = new SPMonitoredScope("SaveChunkMessage - Deserialize _data", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			string text = "Class: SaveChunkMessage Method: ReadVersion1";
			SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)ExpectedTypes, true, true, text);
			binaryFormatter.Binder = (SerializationBinder)(object)binder;
			_data = (SaveChunkBatch)binaryFormatter.Deserialize(reader.BaseStream);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (_data == null)
		{
			throw new QueueMessageInvalidFormatException("Failed to deserialize SaveChunk data");
		}
	}

	private void WriteVersion1(BinaryWriter writer)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		SPMonitoredScope val = new SPMonitoredScope("SaveChunkMessage - Serialize _data", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			binaryFormatter.Serialize(writer.BaseStream, _data);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
