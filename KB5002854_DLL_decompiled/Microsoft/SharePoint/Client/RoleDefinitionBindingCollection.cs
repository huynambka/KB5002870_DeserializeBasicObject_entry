using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RoleDefinitionBindingCollection", ServerTypeId = "{07bf1941-6953-4761-b114-58374b4aaf57}")]
public sealed class RoleDefinitionBindingCollection : ClientObjectCollection<RoleDefinition>
{
	private void OnRemoveAll()
	{
		List<object> data = ((ClientObjectCollection)this).Data;
		while (data.Count > 0)
		{
			data.RemoveAt(data.Count - 1);
		}
	}

	public RoleDefinitionBindingCollection(ClientRuntimeContext context)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{07bf1941-6953-4761-b114-58374b4aaf57}", (object[])null))
	{
	}//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	//IL_0013: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public RoleDefinitionBindingCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public void Add(RoleDefinition roleDefinition)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && roleDefinition == null)
		{
			throw ClientUtility.CreateArgumentNullException("roleDefinition");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Add", new object[1] { roleDefinition });
		context.AddQuery(val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)roleDefinition);
	}

	[Remote]
	public void Remove(RoleDefinition roleDefinition)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && roleDefinition == null)
		{
			throw ClientUtility.CreateArgumentNullException("roleDefinition");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { roleDefinition });
		context.AddQuery(val);
		((ClientObjectCollection)this).RemoveChild((ClientObject)(object)roleDefinition);
	}

	[Remote]
	public void RemoveAll()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RemoveAll", (object[])null);
		context.AddQuery(val);
		OnRemoveAll();
	}
}
