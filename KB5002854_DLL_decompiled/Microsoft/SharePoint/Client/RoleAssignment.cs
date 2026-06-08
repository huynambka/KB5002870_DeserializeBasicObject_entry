using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RoleAssignment", ServerTypeId = "{07da03be-4d19-48f3-9c5f-7c67b134a93b}")]
public sealed class RoleAssignment : ClientObject
{
	[Remote]
	public Principal Member
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Principal principal;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Member", out var value))
			{
				principal = (Principal)value;
			}
			else
			{
				principal = new Principal(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Member"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Member"] = principal;
			}
			return principal;
		}
	}

	[Remote]
	public int PrincipalId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PrincipalId");
			return (int)((ClientObject)this).ObjectData.Properties["PrincipalId"];
		}
	}

	[Remote]
	public RoleDefinitionBindingCollection RoleDefinitionBindings
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			RoleDefinitionBindingCollection roleDefinitionBindingCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("RoleDefinitionBindings", out var value))
			{
				roleDefinitionBindingCollection = (RoleDefinitionBindingCollection)value;
			}
			else
			{
				roleDefinitionBindingCollection = new RoleDefinitionBindingCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "RoleDefinitionBindings"));
				((ClientObject)this).ObjectData.ClientObjectProperties["RoleDefinitionBindings"] = roleDefinitionBindingCollection;
			}
			return roleDefinitionBindingCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RoleAssignment(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Member":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Member", (object)Member, reader);
			((ClientObject)Member).FromJson(reader);
			break;
		case "PrincipalId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PrincipalId"] = reader.ReadInt32();
			break;
		case "RoleDefinitionBindings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RoleDefinitionBindings", (object)RoleDefinitionBindings, reader);
			((ClientObject)RoleDefinitionBindings).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public void ImportRoleDefinitionBindings(RoleDefinitionBindingCollection roleDefinitionBindings)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ImportRoleDefinitionBindings", new object[1] { roleDefinitionBindings });
		context.AddQuery(val);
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
