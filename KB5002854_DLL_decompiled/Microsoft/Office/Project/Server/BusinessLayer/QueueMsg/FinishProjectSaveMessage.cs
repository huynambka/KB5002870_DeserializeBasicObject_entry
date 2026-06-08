using System;
using System.IO;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class FinishProjectSaveMessage : ACMessage
{
	private int _projectFlags;

	internal int ProjectFlags => _projectFlags;

	internal FinishProjectSaveMessage(IQueueMessageTraceLogger wpTraceContext, Guid projGuid, string projName, int store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, int projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, int projFlags)
		: base(wpTraceContext, projGuid, projName, store, fireProjectSaveFailedEventOnFailure: true, isTransactional: false, needsBookeeping: false, userGuid, sessionGuid, sessionDescription, jobGuid, projType, modDate, revRank, modRevCounter, isOverwriteSave, isNewProject, projectOwnerGuid, WinProjConsts.QueueMessageType.FinishProjectSave)
	{
		_projectFlags = projFlags;
	}

	internal FinishProjectSaveMessage(IQueueMessageTraceLogger wpTraceContext, BinaryReader reader)
		: base(wpTraceContext, reader, WinProjConsts.QueueMessageType.FinishProjectSave)
	{
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read FinishProjectSaveMessage version");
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
		if (4 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read FinishProjectSaveMessage fields");
		}
		_projectFlags = reader.ReadInt32();
	}

	private void WriteVersion1(BinaryWriter writer)
	{
		writer.Write(_projectFlags);
	}
}
