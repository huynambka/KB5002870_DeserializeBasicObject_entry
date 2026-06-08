using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RoleDefinition", ServerTypeId = "{aa7ecb4a-9c7e-4ad9-bd20-58a2775e5ad7}")]
public sealed class RoleDefinition : ClientObject
{
	[Remote]
	public BasePermissions BasePermissions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BasePermissions");
			return (BasePermissions)((ClientObject)this).ObjectData.Properties["BasePermissions"];
		}
		set
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
			((ClientObject)this).ObjectData.Properties["BasePermissions"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BasePermissions", (object)value));
			}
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
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value != null && value.Length > 512)
			{
				throw ClientUtility.CreateArgumentException("value");
			}
			((ClientObject)this).ObjectData.Properties["Description"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Description", (object)value));
			}
		}
	}

	[Remote]
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
		}
	}

	[Remote]
	public int Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (int)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
		set
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Name"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Name", (object)value));
			}
		}
	}

	[Remote]
	public int Order
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Order");
			return (int)((ClientObject)this).ObjectData.Properties["Order"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Order"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Order", (object)value));
			}
		}
	}

	[Remote]
	public RoleType RoleTypeKind
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RoleTypeKind");
			return (RoleType)((ClientObject)this).ObjectData.Properties["RoleTypeKind"];
		}
	}

	internal void InitFromCreationInformation(RoleDefinitionCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Description"] = creation.Description;
			((ClientObject)this).ObjectData.Properties["Name"] = creation.Name;
			((ClientObject)this).ObjectData.Properties["Order"] = creation.Order;
			((ClientObject)this).ObjectData.Properties["BasePermissions"] = creation.BasePermissions;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RoleDefinition(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "BasePermissions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BasePermissions"] = reader.Read<BasePermissions>();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Order":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Order"] = reader.ReadInt32();
			break;
		case "RoleTypeKind":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RoleTypeKind"] = reader.ReadEnum<RoleType>();
			break;
		}
		return flag;
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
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
