using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.UploadStatus", ServerTypeId = "{b67bb458-2b47-4e3c-8a50-f7ae33a1d7d3}")]
public class UploadStatus : ClientObject
{
	[Remote]
	public string ExpectedContentRange
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExpectedContentRange");
			return (string)((ClientObject)this).ObjectData.Properties["ExpectedContentRange"];
		}
	}

	[Remote]
	public DateTime ExpirationDateTime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExpirationDateTime");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ExpirationDateTime"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ExpirationDateTime"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ExpirationDateTime", (object)value));
			}
		}
	}

	[Remote]
	public Guid UploadId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UploadId");
			return (Guid)((ClientObject)this).ObjectData.Properties["UploadId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UploadId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UploadId", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public UploadStatus(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ExpectedContentRange":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExpectedContentRange"] = reader.ReadString();
			break;
		case "ExpirationDateTime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExpirationDateTime"] = reader.ReadDateTime();
			break;
		case "UploadId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UploadId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
