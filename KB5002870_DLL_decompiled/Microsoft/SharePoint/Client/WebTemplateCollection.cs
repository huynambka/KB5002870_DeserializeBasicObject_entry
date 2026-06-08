using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebTemplateCollection", ServerTypeId = "{15c2ecda-d49e-4fda-97c8-c538a203dfb5}")]
public class WebTemplateCollection : ClientObjectCollection<WebTemplate>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public WebTemplateCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public WebTemplate GetByName(string name)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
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
		}
		Dictionary<string, WebTemplate> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByName", out var value))
		{
			dictionary = (Dictionary<string, WebTemplate>)value;
		}
		else
		{
			dictionary = new Dictionary<string, WebTemplate>(StringComparer.OrdinalIgnoreCase);
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByName"] = dictionary;
		}
		WebTemplate value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(name, out value2))
		{
			return value2;
		}
		value2 = new WebTemplate(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByName", new object[1] { name }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[name] = value2;
		}
		return value2;
	}
}
