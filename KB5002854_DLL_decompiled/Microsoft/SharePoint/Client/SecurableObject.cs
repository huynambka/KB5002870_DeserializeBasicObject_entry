using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SecurableObject", ServerTypeId = "{1b1bf348-994e-44fd-823f-0748f5ad94c8}")]
public class SecurableObject : ClientObject
{
	[Remote]
	public SecurableObject FirstUniqueAncestorSecurableObject
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SecurableObject securableObject;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("FirstUniqueAncestorSecurableObject", out var value))
			{
				securableObject = (SecurableObject)value;
			}
			else
			{
				securableObject = new SecurableObject(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "FirstUniqueAncestorSecurableObject"));
				((ClientObject)this).ObjectData.ClientObjectProperties["FirstUniqueAncestorSecurableObject"] = securableObject;
			}
			return securableObject;
		}
	}

	[Remote]
	public bool HasUniqueRoleAssignments
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasUniqueRoleAssignments");
			return (bool)((ClientObject)this).ObjectData.Properties["HasUniqueRoleAssignments"];
		}
	}

	[Remote]
	public RoleAssignmentCollection RoleAssignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			RoleAssignmentCollection roleAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("RoleAssignments", out var value))
			{
				roleAssignmentCollection = (RoleAssignmentCollection)value;
			}
			else
			{
				roleAssignmentCollection = new RoleAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "RoleAssignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["RoleAssignments"] = roleAssignmentCollection;
			}
			return roleAssignmentCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SecurableObject(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "FirstUniqueAncestorSecurableObject":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("FirstUniqueAncestorSecurableObject", (object)FirstUniqueAncestorSecurableObject, reader);
			((ClientObject)FirstUniqueAncestorSecurableObject).FromJson(reader);
			break;
		case "HasUniqueRoleAssignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasUniqueRoleAssignments"] = reader.ReadBoolean();
			break;
		case "RoleAssignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RoleAssignments", (object)RoleAssignments, reader);
			((ClientObject)RoleAssignments).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public virtual void ResetRoleInheritance()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ResetRoleInheritance", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public virtual void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "BreakRoleInheritance", new object[2] { copyRoleAssignments, clearSubscopes });
		context.AddQuery(val);
	}
}
