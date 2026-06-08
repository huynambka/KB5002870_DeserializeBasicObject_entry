using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListTemplateCollection", ServerTypeId = "{23748d10-16a1-4946-a38b-98fdec0e0ec8}")]
public class ListTemplateCollection : ClientObjectCollection<ListTemplate>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListTemplateCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ListTemplate GetByName(string name)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, ListTemplate> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByName", out var value))
		{
			dictionary = (Dictionary<string, ListTemplate>)value;
		}
		else
		{
			dictionary = new Dictionary<string, ListTemplate>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByName"] = dictionary;
		}
		ListTemplate value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(name, out value2))
		{
			return value2;
		}
		value2 = new ListTemplate(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByName", new object[1] { name }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[name] = value2;
		}
		return value2;
	}
}
