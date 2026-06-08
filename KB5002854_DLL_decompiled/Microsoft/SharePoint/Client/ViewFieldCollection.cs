using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ViewFieldCollection", ServerTypeId = "{af975f76-8a94-4e6d-8325-bd1e20b7c301}")]
public class ViewFieldCollection : ClientObjectCollection<string>
{
	[Remote]
	public string SchemaXml
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SchemaXml");
			return (string)((ClientObject)this).ObjectData.Properties["SchemaXml"];
		}
	}

	private void OnAdd(string fieldName)
	{
		((ClientObjectCollection)this).Data.Add(fieldName);
	}

	private void OnRemove(string fieldName)
	{
		((ClientObjectCollection)this).Data.Remove(fieldName);
	}

	private void OnRemoveAll()
	{
		List<object> data = ((ClientObjectCollection)this).Data;
		while (data.Count > 0)
		{
			data.RemoveAt(data.Count - 1);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ViewFieldCollection(ClientRuntimeContext context, ObjectPath objectPath)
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
		if ((text = peekedName) != null && text == "SchemaXml")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SchemaXml"] = reader.ReadString();
		}
		return flag;
	}

	[Remote]
	public void MoveFieldTo(string field, int index)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (field == null)
			{
				throw ClientUtility.CreateArgumentNullException("field");
			}
			if (index < 0)
			{
				throw ClientUtility.CreateArgumentException("index");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveFieldTo", new object[2] { field, index });
		context.AddQuery(val);
	}

	[Remote]
	public void Add(string strField)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && strField == null)
		{
			throw ClientUtility.CreateArgumentNullException("strField");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Add", new object[1] { strField });
		context.AddQuery(val);
		OnAdd(strField);
	}

	[Remote]
	public void Remove(string strField)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && strField == null)
		{
			throw ClientUtility.CreateArgumentNullException("strField");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { strField });
		context.AddQuery(val);
		OnRemove(strField);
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
