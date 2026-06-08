using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldCollection", ServerTypeId = "{d449d756-e113-4d27-a5e7-609cbc3eba7e}")]
public class FieldCollection : ClientObjectCollection<Field>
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public Field GetByTitle(string title)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (title == null)
			{
				throw ClientUtility.CreateArgumentNullException("title");
			}
			if (title != null && title.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("title");
			}
		}
		Dictionary<string, Field> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByTitle", out var value))
		{
			dictionary = (Dictionary<string, Field>)value;
		}
		else
		{
			dictionary = new Dictionary<string, Field>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByTitle"] = dictionary;
		}
		Field value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(title, out value2))
		{
			return value2;
		}
		value2 = new Field(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByTitle", new object[1] { title }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[title] = value2;
		}
		return value2;
	}

	[Remote]
	public Field GetById(Guid id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, Field> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, Field>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, Field>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		Field value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new Field(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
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
	public Field Add(Field field)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && field == null)
		{
			throw ClientUtility.CreateArgumentNullException("field");
		}
		Field field2 = new Field(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { field }));
		((ClientObject)field2).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)field2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)field2);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)field2);
		return field2;
	}

	[Remote]
	public Field AddDependentLookup(string displayName, Field primaryLookupField, string lookupField)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Field field = new Field(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddDependentLookup", new object[3] { displayName, primaryLookupField, lookupField }));
		((ClientObject)field).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)field).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)field);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)field);
		return field;
	}

	[Remote]
	public Field AddFieldAsXml(string schemaXml, bool addToDefaultView, AddFieldOptions options)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (schemaXml == null)
			{
				throw ClientUtility.CreateArgumentNullException("schemaXml");
			}
			if (schemaXml != null && schemaXml.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("schemaXml");
			}
		}
		Field field = new Field(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddFieldAsXml", new object[3] { schemaXml, addToDefaultView, options }));
		((ClientObject)field).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)field).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)field);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)field);
		return field;
	}

	[Remote]
	public Field GetByInternalNameOrTitle(string strName)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (strName == null)
			{
				throw ClientUtility.CreateArgumentNullException("strName");
			}
			if (strName != null && strName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("strName");
			}
		}
		Dictionary<string, Field> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByInternalNameOrTitle", out var value))
		{
			dictionary = (Dictionary<string, Field>)value;
		}
		else
		{
			dictionary = new Dictionary<string, Field>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByInternalNameOrTitle"] = dictionary;
		}
		Field value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(strName, out value2))
		{
			return value2;
		}
		value2 = new Field(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByInternalNameOrTitle", new object[1] { strName }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[strName] = value2;
		}
		return value2;
	}
}
