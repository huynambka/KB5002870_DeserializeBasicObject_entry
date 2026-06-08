using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RoleDefinitionCollection", ServerTypeId = "{964b9ab0-d026-4487-99d1-e06450963cc9}")]
public sealed class RoleDefinitionCollection : ClientObjectCollection<RoleDefinition>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public RoleDefinitionCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public RoleDefinition GetByName(string name)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (name == null)
			{
				throw ClientUtility.CreateArgumentNullException("name");
			}
			if (name != null && name.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("name");
			}
			if (name != null && name.Length > 255)
			{
				throw ClientUtility.CreateArgumentException("name");
			}
		}
		Dictionary<string, RoleDefinition> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByName", out var value))
		{
			dictionary = (Dictionary<string, RoleDefinition>)value;
		}
		else
		{
			dictionary = new Dictionary<string, RoleDefinition>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByName"] = dictionary;
		}
		RoleDefinition value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(name, out value2))
		{
			return value2;
		}
		value2 = new RoleDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByName", new object[1] { name }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[name] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public RoleDefinition Add(RoleDefinitionCreationInformation parameters)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.Name == null)
				{
					throw ClientUtility.CreateArgumentNullException("parameters.Name");
				}
				if (parameters.Name != null && parameters.Name.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("parameters.Name");
				}
				if (parameters.Name != null && parameters.Name.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("parameters.Name");
				}
				if (parameters.Name != null && !Regex.Match(parameters.Name, "^[^\\[\\]/\\\\:\\|<>\\+=;,\\?\\*'@]*$").Success)
				{
					throw ClientUtility.CreateArgumentException("parameters.Name");
				}
				if (parameters.Description != null && parameters.Description.Length > 512)
				{
					throw ClientUtility.CreateArgumentException("parameters.Description");
				}
				if (parameters.BasePermissions == null)
				{
					throw ClientUtility.CreateArgumentNullException("parameters.BasePermissions");
				}
			}
		}
		RoleDefinition roleDefinition = new RoleDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)roleDefinition).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)roleDefinition).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)roleDefinition);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)roleDefinition);
		roleDefinition.InitFromCreationInformation(parameters);
		return roleDefinition;
	}

	[Remote]
	public void RecreateMissingDefaultRoleDefinitions()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RecreateMissingDefaultRoleDefinitions", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public RoleDefinition GetById(int id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, RoleDefinition> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<int, RoleDefinition>)value;
		}
		else
		{
			dictionary = new Dictionary<int, RoleDefinition>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		RoleDefinition value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new RoleDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public RoleDefinition GetByType(RoleType roleType)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<RoleType, RoleDefinition> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByType", out var value))
		{
			dictionary = (Dictionary<RoleType, RoleDefinition>)value;
		}
		else
		{
			dictionary = new Dictionary<RoleType, RoleDefinition>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByType"] = dictionary;
		}
		RoleDefinition value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(roleType, out value2))
		{
			return value2;
		}
		value2 = new RoleDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByType", new object[1] { roleType }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[roleType] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}
}
