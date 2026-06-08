using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class SaveProjectChunkMessage : SaveProjectChunkMessageBase
{
	private SerializableProjectSaveData saveData;

	internal SerializableProjectSaveData SaveData => saveData;

	public override Guid ProjectGuid => saveData.ProjGuid;

	public override string ProjectName => saveData.ProjName;

	public SaveProjectChunkMessage(SerializableProjectSaveData saveData)
	{
		this.saveData = saveData;
	}

	protected override void Serialize(Stream stream)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(stream, saveData);
	}

	internal static SaveProjectChunkMessage Deserialize(Stream stream)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		string text = "Class: SaveProjectChunkMessage Method: Deserialize";
		SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)SaveProjectChunkMessageBase.ExpectedTypes, true, true, text);
		binaryFormatter.Binder = (SerializationBinder)(object)binder;
		SerializableProjectSaveData serializableProjectSaveData = (SerializableProjectSaveData)binaryFormatter.Deserialize(stream);
		return new SaveProjectChunkMessage(serializableProjectSaveData);
	}

	internal override void Dispatch(WinProjTraceContext traceContext)
	{
		traceContext.SessionGuid = saveData.SessionGuid;
		traceContext.SessionDescription = saveData.SessionDescription;
		WinProj.SaveProjectData(saveData, traceContext, projNeedsTaskListSync: true);
	}
}
