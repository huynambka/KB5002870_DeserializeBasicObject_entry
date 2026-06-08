using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.LanguageCollection", ServerTypeId = "{a3bacb34-297f-4eb5-a478-9f0820b247ac}")]
public class LanguageCollection : ClientObjectCollection<Language>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public LanguageCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ClientResult<Language> GetById(int id)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, ClientResult<Language>> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<int, ClientResult<Language>>)value;
		}
		else
		{
			dictionary = new Dictionary<int, ClientResult<Language>>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		ClientResult<Language> value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetById", new object[1] { id });
		context.AddQuery(val);
		value2 = new ClientResult<Language>();
		context.AddQueryIdAndResultObject(val.Id, (object)value2);
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}
}
