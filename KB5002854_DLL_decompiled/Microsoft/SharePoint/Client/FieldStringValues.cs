using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldStringValues", ServerTypeId = "{542fa9df-ac22-4fdb-8ba3-dab6060c2de4}")]
public class FieldStringValues : ClientObject
{
	public Dictionary<string, string> FieldValues
	{
		get
		{
			Dictionary<string, string> dictionary = null;
			object value = null;
			if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("$m_dict", out value))
			{
				dictionary = value as Dictionary<string, string>;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, string>();
				((ClientObject)this).ObjectData.MethodReturnObjects["$m_dict"] = dictionary;
			}
			return dictionary;
		}
	}

	public string this[string fieldName]
	{
		[PseudoRemote(Name = "GetFieldValue")]
		get
		{
			return GetFieldValue(fieldName);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldStringValues(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override void InitNonPropertyFieldFromJson(string peekedName, JsonReader reader)
	{
		KeyValuePair<string, object> keyValuePair = reader.ReadKeyValue();
		FieldValues[keyValuePair.Key] = (string)keyValuePair.Value;
	}

	[PseudoRemote]
	internal string GetFieldValue(string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string value = null;
		if (FieldValues.TryGetValue(fieldName, out value))
		{
			return value;
		}
		throw new PropertyOrFieldNotInitializedException();
	}

	public override void RefreshLoad()
	{
		((ClientObject)this).RefreshLoad();
		((ClientObject)this).LoadExpandoFields();
	}

	protected override void LoadExpandoFields()
	{
		foreach (string key in FieldValues.Keys)
		{
			((ClientObject)this).Retrieve(new string[1] { key });
		}
	}
}
