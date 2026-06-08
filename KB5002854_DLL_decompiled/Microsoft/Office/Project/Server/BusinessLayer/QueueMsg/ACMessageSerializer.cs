using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class ACMessageSerializer
{
	private const int DefaultStreamSize = 4092;

	private IQueueMessageTraceLogger _wpTraceContext;

	internal ACMessageSerializer(IQueueMessageTraceLogger wpTraceContext)
	{
		_wpTraceContext = wpTraceContext;
	}

	internal ACMessage ReadFromBytes(int messageId, byte[] bytes)
	{
		byte[] buffer = Decompress(bytes);
		using BinaryReader reader = new BinaryReader(new MemoryStream(buffer), Encoding.Unicode);
		return ReadFromReader(messageId, reader);
	}

	internal static byte[] Write(ACMessage message)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("BusinessLayer - QueueMsg - Write");
		try
		{
			MemoryStream memoryStream = new MemoryStream(4092);
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.Unicode);
			WriteTo(message, binaryWriter);
			binaryWriter.Flush();
			return Compress(memoryStream.GetBuffer(), memoryStream.Length);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private ACMessage ReadFromReader(int messageId, BinaryReader reader)
	{
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read ProjectSaveMessageSerializer version");
		}
		ushort num = reader.ReadUInt16();
		if (1 == num)
		{
			return ReadVersion1(messageId, reader);
		}
		throw new QueueMessageUnsupportedVersionException("Unsupported queue message version: " + num, num);
	}

	protected static void WriteTo(ACMessage message, BinaryWriter writer)
	{
		writer.Write((ushort)1);
		WriteVersion1(message, writer);
	}

	private ACMessage ReadVersion1(int messageId, BinaryReader reader)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read ProjectSaveMessageSerializer message type");
		}
		short num = reader.ReadInt16();
		if (!Enum.IsDefined(typeof(WinProjConsts.QueueMessageType), num))
		{
			throw new QueueMessageInvalidMessageTypeException("Invalid queue message type: " + num + ", message id: " + messageId, messageId, num);
		}
		WinProjConsts.QueueMessageType queueMessageType = (WinProjConsts.QueueMessageType)num;
		SPMonitoredScope val = new SPMonitoredScope("WinProjProjectSaveQueueMessages::ReadVersion1 - " + queueMessageType, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			return queueMessageType switch
			{
				WinProjConsts.QueueMessageType.AcquireWriteLock => new ProjectAcquireWriteLockMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FireProjectCreatedEvent => new FireProjectCreatedEventMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FireProjectSavedEvent => new FireProjectSavedEventMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.UpdateWriteLock => new ProjectUpdateWriteLockMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.ReleaseWriteLock => new ProjectReleaseWriteLockMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FinishProjectSave => new FinishProjectSaveMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FinishProjectSave2 => new FinishProjectSaveMessage2(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.StartProjectSave => new StartProjectSaveMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.StartProjectSave2 => new StartProjectSaveMessage2(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.WPFailIfNotCheckedOut => new WPFailIfNotCheckedOutMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FixupAssignmentTrackingMode => new FixupAssignmentTrackingModeMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectLookupTableStructures => new DeleteOldProjectLookupTableStructuresMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectLookupTableMasks => new DeleteOldProjectLookupTableMasksMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectProjectCustomFieldValues => new DeleteOldProjectProjectCustomFieldValuesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldTaskCustomFieldValues => new DeleteOldTaskCustomFieldValuesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectLookupTables => new DeleteOldProjectLookupTablesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldAssignmentCustomFieldValues => new DeleteOldAssignmentCustomFieldValuesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectResourceCustomFieldValues => new DeleteOldProjectResourceCustomFieldValuesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectCustomFields => new DeleteOldProjectCustomFieldsMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectAssignmentBaselines => new DeleteOldProjectAssignmentBaselinesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectTaskBaselines => new DeleteOldProjectTaskBaselinesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectResourceBaselines => new DeleteOldProjectResourceBaselinesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectAssignments => new DeleteOldProjectAssignmentsMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectLinks => new DeleteOldProjectLinksMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectResources => new DeleteOldProjectResourcesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectTasks => new DeleteOldProjectTasksMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectCalendars => new DeleteOldProjectCalendarsMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.DeleteOldProjectFrontEnds => new DeleteOldProjectFrontEndsMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FixupProjectHierarchies => new FixupProjectHierarchiesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FixupInsertedProjectTypes => new FixupInsertedProjectTypesMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.RollupStaleFlagsToMaster => new RollupStaleFlagsToMasterMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.UpdateGhostTasksStaleFlags => new UpdateGhostTasksStaleFlagsMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.ValidateProjectData => new ValidateProjectDataMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.FireSwpProjectSaveFinish => new FireSWPSavedEventMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.BreakLinkFromTaskListToDocLibMpp => new BreakLinkFromTaskListToDocLibMppMessage(_wpTraceContext, reader), 
				WinProjConsts.QueueMessageType.SaveChunk => new SaveChunkMessage(_wpTraceContext, reader), 
				_ => throw new QueueMessageInvalidMessageTypeException("Invalid queue message type: " + num + ", message id: " + messageId, messageId, num), 
			};
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected static void WriteVersion1(ACMessage message, BinaryWriter writer)
	{
		writer.Write((short)message.Type);
		message.WriteTo(writer);
	}

	internal static byte[] Compress(byte[] data, long length)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProjProjectSaveQueueMessages::Compress", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			using MemoryStream memoryStream = new MemoryStream(data);
			MemoryStream memoryStream2 = new MemoryStream((int)length / 4);
			DeflateStream deflateStream = new DeflateStream(memoryStream2, CompressionMode.Compress, leaveOpen: true);
			int num = 16384;
			byte[] buffer = new byte[num];
			int num2 = memoryStream.Read(buffer, 0, num);
			while (0 < num2)
			{
				deflateStream.Write(buffer, 0, num2);
				num2 = memoryStream.Read(buffer, 0, num);
			}
			deflateStream.Flush();
			deflateStream.Close();
			memoryStream2.Flush();
			return memoryStream2.GetBuffer();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static byte[] Decompress(byte[] data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProjProjectSaveQueueMessages::Decompress", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			using MemoryStream memoryStream = new MemoryStream(data.Length * 10);
			using DeflateStream deflateStream = new DeflateStream(new MemoryStream(data), CompressionMode.Decompress, leaveOpen: true);
			int num = 16384;
			byte[] buffer = new byte[num];
			int num2 = deflateStream.Read(buffer, 0, num);
			while (0 < num2)
			{
				memoryStream.Write(buffer, 0, num2);
				num2 = deflateStream.Read(buffer, 0, num);
			}
			memoryStream.Flush();
			return memoryStream.GetBuffer();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
