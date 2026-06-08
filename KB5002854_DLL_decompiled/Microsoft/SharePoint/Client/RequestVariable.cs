using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RequestVariable", ServerTypeId = "{5806d374-4904-49e9-a73f-3265ee2e06c6}")]
public sealed class RequestVariable : ClientObject
{
	[Remote]
	public string Value
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Value");
			return (string)((ClientObject)this).ObjectData.Properties["Value"];
		}
	}

	public RequestVariable(ClientRuntimeContext context)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{5806d374-4904-49e9-a73f-3265ee2e06c6}", (object[])null))
	{
	}//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	//IL_0013: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public RequestVariable(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "Value")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Value"] = reader.ReadString();
		}
		return flag;
	}

	[Remote]
	public void Append(string value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Append", new object[1] { value });
		context.AddQuery(val);
	}

	[Remote]
	public void Set(string value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Set", new object[1] { value });
		context.AddQuery(val);
	}
}
