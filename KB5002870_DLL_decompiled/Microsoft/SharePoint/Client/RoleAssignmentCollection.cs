using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RoleAssignmentCollection", ServerTypeId = "{2690207a-e174-4d49-b2ca-cff663225dc1}")]
public sealed class RoleAssignmentCollection : ClientObjectCollection<RoleAssignment>
{
	[Remote]
	public GroupCollection Groups
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			GroupCollection groupCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Groups", out var value))
			{
				groupCollection = (GroupCollection)value;
			}
			else
			{
				groupCollection = new GroupCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Groups"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Groups"] = groupCollection;
			}
			return groupCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RoleAssignmentCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObjectCollection)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		string text;
		if ((text = peekedName) != null && text == "Groups")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Groups", (object)Groups, reader);
			((ClientObject)Groups).FromJson(reader);
		}
		return flag;
	}

	[Remote]
	public RoleAssignment GetByPrincipal(Principal principalToFind)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && principalToFind == null)
		{
			throw ClientUtility.CreateArgumentNullException("principalToFind");
		}
		RoleAssignment roleAssignment = new RoleAssignment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByPrincipal", new object[1] { principalToFind }));
		((ClientObject)roleAssignment).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)roleAssignment).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)roleAssignment);
		context.AddQuery((ClientAction)(object)val);
		return roleAssignment;
	}

	[Remote]
	public RoleAssignment GetByPrincipalId(int principalId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, RoleAssignment> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByPrincipalId", out var value))
		{
			dictionary = (Dictionary<int, RoleAssignment>)value;
		}
		else
		{
			dictionary = new Dictionary<int, RoleAssignment>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByPrincipalId"] = dictionary;
		}
		RoleAssignment value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(principalId, out value2))
		{
			return value2;
		}
		value2 = new RoleAssignment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByPrincipalId", new object[1] { principalId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[principalId] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public RoleAssignment Add(Principal principal, RoleDefinitionBindingCollection roleBindings)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (principal == null)
			{
				throw ClientUtility.CreateArgumentNullException("principal");
			}
			if (roleBindings == null)
			{
				throw ClientUtility.CreateArgumentNullException("roleBindings");
			}
		}
		RoleAssignment roleAssignment = new RoleAssignment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[2] { principal, roleBindings }));
		((ClientObject)roleAssignment).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)roleAssignment).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)roleAssignment);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)roleAssignment);
		return roleAssignment;
	}
}
