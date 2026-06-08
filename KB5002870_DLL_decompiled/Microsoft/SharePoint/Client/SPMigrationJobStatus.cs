using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SPMigrationJobStatus", ServerTypeId = "{6f5420d8-0b1c-4212-9770-ad7a2e67b3c7}")]
public class SPMigrationJobStatus : ClientObject
{
	[Remote]
	public Guid JobId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("JobId");
			return (Guid)((ClientObject)this).ObjectData.Properties["JobId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["JobId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "JobId", (object)value));
			}
		}
	}

	[Remote]
	public MigrationJobState JobState
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("JobState");
			return (MigrationJobState)((ClientObject)this).ObjectData.Properties["JobState"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["JobState"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "JobState", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPMigrationJobStatus(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "JobId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["JobId"] = reader.ReadGuid();
			break;
		case "JobState":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["JobState"] = reader.ReadEnum<MigrationJobState>();
			break;
		}
		return flag;
	}
}
