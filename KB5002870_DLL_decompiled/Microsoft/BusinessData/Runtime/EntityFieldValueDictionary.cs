using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ScriptType("SP.BusinessData.Runtime.EntityFieldValueDictionary", ServerTypeId = "{5bc2b16a-0bee-449a-9ef0-8a504ca2ad22}")]
public sealed class EntityFieldValueDictionary : ClientObject
{
	public Dictionary<string, object> FieldValues
	{
		get
		{
			Dictionary<string, object> dictionary = null;
			object value = null;
			if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("$m_dict", out value))
			{
				dictionary = value as Dictionary<string, object>;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
				((ClientObject)this).ObjectData.MethodReturnObjects["$m_dict"] = dictionary;
			}
			return dictionary;
		}
	}

	public object this[string fieldName]
	{
		[PseudoRemote(Name = "GetFieldValue")]
		get
		{
			return GetFieldValue(fieldName);
		}
		[Remote(Name = "SetFieldValue")]
		set
		{
			SetFieldValue(fieldName, value);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EntityFieldValueDictionary(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override void InitNonPropertyFieldFromJson(string peekedName, JsonReader reader)
	{
		KeyValuePair<string, object> keyValuePair = reader.ReadKeyValue();
		FieldValues[keyValuePair.Key] = keyValuePair.Value;
	}

	[PseudoRemote]
	internal object GetFieldValue(string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		object value = null;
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

	[Remote]
	public void FromXml(string xml)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && xml == null)
		{
			throw ClientUtility.CreateArgumentNullException("xml");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "FromXml", new object[1] { xml });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<string> ToXml()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ToXml", (object[])null);
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void CreateInstance(string fieldInstanceDotNotation, string fieldDotNotation)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (fieldInstanceDotNotation == null)
			{
				throw ClientUtility.CreateArgumentNullException("fieldInstanceDotNotation");
			}
			if (fieldInstanceDotNotation != null && fieldInstanceDotNotation.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("fieldInstanceDotNotation");
			}
			if (fieldDotNotation == null)
			{
				throw ClientUtility.CreateArgumentNullException("fieldDotNotation");
			}
			if (fieldDotNotation != null && fieldDotNotation.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("fieldDotNotation");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateInstance", new object[2] { fieldInstanceDotNotation, fieldDotNotation });
		context.AddQuery(val);
	}

	[Remote]
	public void CreateCollectionInstance(string fieldDotNotation, int size)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (fieldDotNotation == null)
			{
				throw ClientUtility.CreateArgumentNullException("fieldDotNotation");
			}
			if (fieldDotNotation != null && fieldDotNotation.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("fieldDotNotation");
			}
			if (size < 0)
			{
				throw ClientUtility.CreateArgumentException("size");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateCollectionInstance", new object[2] { fieldDotNotation, size });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<int> GetCollectionSize(string fieldDotNotation)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetCollectionSize", new object[1] { fieldDotNotation });
		context.AddQuery(val);
		ClientResult<int> val2 = new ClientResult<int>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	internal void SetFieldValue(string fieldDotNotation, object value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		FieldValues[fieldDotNotation] = value;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetFieldValue", new object[2] { fieldDotNotation, value });
		if (context != null)
		{
			context.AddQuery(val);
		}
	}
}
