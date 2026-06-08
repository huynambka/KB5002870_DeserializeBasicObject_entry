using System;
using System.IO;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class DeleteOldProjectResourceCustomFieldValuesMessage : ACMessage
{
	internal DeleteOldProjectResourceCustomFieldValuesMessage(IQueueMessageTraceLogger wpTraceContext, Guid projGuid, string projName, int store, Guid userGuid, Guid sessionGuid, string sessionDescription, Guid jobGuid, int projType, DateTime modDate, int revRank, int modRevCounter, bool isOverwriteSave, bool isNewProject, Guid projectOwnerGuid)
		: base(wpTraceContext, projGuid, projName, store, fireProjectSaveFailedEventOnFailure: true, isTransactional: false, needsBookeeping: false, userGuid, sessionGuid, sessionDescription, jobGuid, projType, modDate, revRank, modRevCounter, isOverwriteSave, isNewProject, projectOwnerGuid, WinProjConsts.QueueMessageType.DeleteOldProjectResourceCustomFieldValues)
	{
	}

	internal DeleteOldProjectResourceCustomFieldValuesMessage(IQueueMessageTraceLogger wpTraceContext, BinaryReader reader)
		: base(wpTraceContext, reader, WinProjConsts.QueueMessageType.DeleteOldProjectResourceCustomFieldValues)
	{
		if (2 + reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new QueueMessageInvalidFormatException("Insufficient data to read DeleteOldProjectResourceCustomFieldValuesMessage version");
		}
		ushort num = reader.ReadUInt16();
		if (1 == num)
		{
			ReadVersion1();
			return;
		}
		throw new QueueMessageUnsupportedVersionException("Unsupported queue message version: " + num + " of DeleteOldProjectResourceCustomFieldValuesMessage", num);
	}

	internal override void WriteTo(BinaryWriter writer)
	{
		base.WriteTo(writer);
		writer.Write((ushort)1);
		WriteVersion1();
	}

	private static void ReadVersion1()
	{
	}

	private static void WriteVersion1()
	{
	}
}
