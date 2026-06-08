using System;
using System.IO;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class ProjectAcquireWriteLockMessage : ACMessage
{
	internal const int SleepBeforeRetry = 2;

	private bool _getPendingLock;

	internal bool GetPendingLock => _getPendingLock;

	internal ProjectAcquireWriteLockMessage(IQueueMessageTraceLogger wpTraceContext, Guid projGuid, string projName, int store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, int projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, bool getPendingLock)
		: base(wpTraceContext, projGuid, projName, store, fireProjectSaveFailedEventOnFailure: true, isTransactional: false, needsBookeeping: false, userGuid, sessionGuid, sessionDescription, jobGuid, projType, modDate, revRank, modRevCounter, isOverwriteSave, isNewProject, projectOwnerGuid, WinProjConsts.QueueMessageType.AcquireWriteLock)
	{
		_getPendingLock = getPendingLock;
	}

	internal ProjectAcquireWriteLockMessage(IQueueMessageTraceLogger wpTraceContext, BinaryReader reader)
		: base(wpTraceContext, reader, WinProjConsts.QueueMessageType.AcquireWriteLock)
	{
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read ProjectAcquireWriteLockMessage version");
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
		if (1 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read ProjectAcquireWriteLockMessage fields");
		}
		_getPendingLock = System.Convert.ToBoolean(reader.ReadByte());
	}

	private void WriteVersion1(BinaryWriter writer)
	{
		writer.Write(System.Convert.ToByte(_getPendingLock));
	}
}
