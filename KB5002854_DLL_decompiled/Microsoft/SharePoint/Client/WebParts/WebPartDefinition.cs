using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.WebParts;

[ScriptType("SP.WebParts.WebPartDefinition", ServerTypeId = "{44bf1024-6127-432a-8e3d-fb317fb4541e}")]
public class WebPartDefinition : ClientObject
{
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
	public WebPart WebPart
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WebPart webPart;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WebPart", out var value))
			{
				webPart = (WebPart)value;
			}
			else
			{
				webPart = new WebPart(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WebPart"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WebPart"] = webPart;
			}
			return webPart;
		}
	}

	[Remote]
	public string ZoneId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ZoneId");
			return (string)((ClientObject)this).ObjectData.Properties["ZoneId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WebPartDefinition(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "WebPart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WebPart", (object)WebPart, reader);
			((ClientObject)WebPart).FromJson(reader);
			break;
		case "ZoneId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ZoneId"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public void SaveWebPartChanges()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SaveWebPartChanges", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void CloseWebPart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CloseWebPart", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void OpenWebPart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "OpenWebPart", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteWebPart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteWebPart", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void MoveWebPartTo(string zoneID, int zoneIndex)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (zoneID == null)
			{
				throw ClientUtility.CreateArgumentNullException("zoneID");
			}
			if (zoneID != null && zoneID.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("zoneID");
			}
			if (zoneID != null && zoneID.Length > 64)
			{
				throw ClientUtility.CreateArgumentException("zoneID");
			}
			if (zoneIndex < 0)
			{
				throw ClientUtility.CreateArgumentException("zoneIndex");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveWebPartTo", new object[2] { zoneID, zoneIndex });
		context.AddQuery(val);
	}
}
