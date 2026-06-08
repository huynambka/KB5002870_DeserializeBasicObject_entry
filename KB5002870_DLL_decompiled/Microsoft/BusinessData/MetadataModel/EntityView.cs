using System.ComponentModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.EntityView", ServerTypeId = "{971264eb-8186-4b1d-9fb0-f3f9d2bdfb66}")]
public sealed class EntityView : ClientObject
{
	[Remote]
	public EntityFieldCollection Fields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EntityFieldCollection entityFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Fields", out var value))
			{
				entityFieldCollection = (EntityFieldCollection)value;
			}
			else
			{
				entityFieldCollection = new EntityFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Fields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Fields"] = entityFieldCollection;
			}
			return entityFieldCollection;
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
	public string RelatedSpecificFinderName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RelatedSpecificFinderName");
			return (string)((ClientObject)this).ObjectData.Properties["RelatedSpecificFinderName"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EntityView(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Fields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Fields", (object)Fields, reader);
			((ClientObject)Fields).FromJson(reader);
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "RelatedSpecificFinderName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RelatedSpecificFinderName"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public EntityFieldValueDictionary GetDefaultValues()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new EntityFieldValueDictionary(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetDefaultValues", (object[])null));
	}

	[Remote]
	public ClientResult<string> GetXmlSchema()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetXmlSchema", (object[])null);
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public TypeDescriptor GetTypeDescriptor(string fieldDotNotation)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new TypeDescriptor(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetTypeDescriptor", new object[1] { fieldDotNotation }));
	}

	[Remote]
	public ClientResult<string> GetType(string fieldDotNotation)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetType", new object[1] { fieldDotNotation });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
