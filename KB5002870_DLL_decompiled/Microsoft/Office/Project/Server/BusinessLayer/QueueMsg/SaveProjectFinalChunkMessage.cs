using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal class SaveProjectFinalChunkMessage : SaveProjectChunkMessageBase
{
	private SerializableProjectPostSaveData saveData;

	internal SerializableProjectPostSaveData SaveData => saveData;

	public override Guid ProjectGuid => saveData.ProjGuid;

	public override string ProjectName => saveData.ProjName;

	public SaveProjectFinalChunkMessage(SerializableProjectPostSaveData saveData)
	{
		this.saveData = saveData;
	}

	protected override void Serialize(Stream stream)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(stream, saveData);
	}

	internal static SaveProjectFinalChunkMessage Deserialize(Stream stream)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		string text = "Class: SaveProjectFinalChunkMessage Method: Deserialize";
		SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)SaveProjectChunkMessageBase.ExpectedTypes, true, true, text);
		binaryFormatter.Binder = (SerializationBinder)(object)binder;
		SerializableProjectPostSaveData serializableProjectPostSaveData = (SerializableProjectPostSaveData)binaryFormatter.Deserialize(stream);
		return new SaveProjectFinalChunkMessage(serializableProjectPostSaveData);
	}

	internal override void Dispatch(WinProjTraceContext traceContext)
	{
		traceContext.SessionGuid = saveData.SessionGuid;
		traceContext.SessionDescription = saveData.SessionDescription;
		WinProj.PostSaveProjectData(saveData, traceContext);
	}
}
