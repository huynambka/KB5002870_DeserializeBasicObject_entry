using System;
using System.IO;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class FinishProjectSaveMessage2 : ACMessage
{
	private int _projectFlags;

	private decimal _winprojProjectVersion;

	internal int ProjectFlags => _projectFlags;

	internal decimal WinprojProjectVersion => _winprojProjectVersion;

	internal FinishProjectSaveMessage2(IQueueMessageTraceLogger wpTraceContext, Guid projGuid, string projName, int store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, int projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid, int projFlags, decimal winprojProjectVersion)
		: base(wpTraceContext, projGuid, projName, store, fireProjectSaveFailedEventOnFailure: true, isTransactional: false, needsBookeeping: false, userGuid, sessionGuid, sessionDescription, jobGuid, projType, modDate, revRank, modRevCounter, isOverwriteSave, isNewProject, projectOwnerGuid, WinProjConsts.QueueMessageType.FinishProjectSave2)
	{
		_projectFlags = projFlags;
		_winprojProjectVersion = winprojProjectVersion;
	}

	internal FinishProjectSaveMessage2(IQueueMessageTraceLogger wpTraceContext, BinaryReader reader)
		: base(wpTraceContext, reader, WinProjConsts.QueueMessageType.FinishProjectSave2)
	{
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read FinishProjectSaveMessage2 version");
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
		if (20 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read FinishProjectSaveMessage2 fields");
		}
		_projectFlags = reader.ReadInt32();
		_winprojProjectVersion = reader.ReadDecimal();
	}

	private void WriteVersion1(BinaryWriter writer)
	{
		writer.Write(_projectFlags);
		writer.Write(_winprojProjectVersion);
	}
}
