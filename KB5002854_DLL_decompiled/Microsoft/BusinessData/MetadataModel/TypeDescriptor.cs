using System.ComponentModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.TypeDescriptor", ServerTypeId = "{d981a4b4-5fbd-4c46-9101-5c5e67d4ab3b}")]
public sealed class TypeDescriptor : ClientObject
{
	[Remote]
	public bool ContainsReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContainsReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["ContainsReadOnly"];
		}
	}

	[Remote]
	public bool IsCollection
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCollection");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCollection"];
		}
	}

	[Remote]
	public bool IsReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["IsReadOnly"];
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
	}

	[Remote]
	public string TypeName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TypeName");
			return (string)((ClientObject)this).ObjectData.Properties["TypeName"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TypeDescriptor(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ContainsReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContainsReadOnly"] = reader.ReadBoolean();
			break;
		case "IsCollection":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCollection"] = reader.ReadBoolean();
			break;
		case "IsReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsReadOnly"] = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "TypeName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TypeName"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<bool> ContainsLocalizedDisplayName()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ContainsLocalizedDisplayName", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> GetLocalizedDisplayName()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetLocalizedDisplayName", (object[])null);
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> GetDefaultDisplayName()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetDefaultDisplayName", (object[])null);
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<bool> IsRoot()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "IsRoot", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<bool> IsLeaf()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "IsLeaf", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public TypeDescriptorCollection GetChildTypeDescriptors()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new TypeDescriptorCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetChildTypeDescriptors", (object[])null));
	}

	[Remote]
	public TypeDescriptor GetParentTypeDescriptor()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new TypeDescriptor(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetParentTypeDescriptor", (object[])null));
	}
}
