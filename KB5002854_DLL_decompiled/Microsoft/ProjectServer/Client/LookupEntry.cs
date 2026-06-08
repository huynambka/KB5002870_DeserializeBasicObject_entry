using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupEntry", ServerTypeId = "{3e819ea7-2e1b-45a1-98b2-0179382830c0}")]
public class LookupEntry : ClientObject
{
	[Remote]
	public Guid AppAlternateId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppAlternateId");
			return (Guid)((ClientObject)this).ObjectData.Properties["AppAlternateId"];
		}
	}

	[Remote]
	public string Description
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Description");
			return (string)((ClientObject)this).ObjectData.Properties["Description"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Description"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Description", (object)value));
			}
		}
	}

	[Remote]
	public string FullValue
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FullValue");
			return (string)((ClientObject)this).ObjectData.Properties["FullValue"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public string InternalName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("InternalName");
			return (string)((ClientObject)this).ObjectData.Properties["InternalName"];
		}
	}

	[Remote]
	public decimal SortIndex
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SortIndex");
			return (decimal)((ClientObject)this).ObjectData.Properties["SortIndex"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SortIndex"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SortIndex", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public LookupEntry(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AppAlternateId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppAlternateId"] = reader.ReadGuid();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "FullValue":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FullValue"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "InternalName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InternalName"] = reader.ReadString();
			break;
		case "SortIndex":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SortIndex"] = reader.ReadDecimal();
			break;
		}
		return flag;
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
