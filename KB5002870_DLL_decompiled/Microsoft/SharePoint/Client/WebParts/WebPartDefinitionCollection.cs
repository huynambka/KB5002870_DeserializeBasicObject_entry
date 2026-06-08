using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.WebParts;

[ScriptType("SP.WebParts.WebPartDefinitionCollection", ServerTypeId = "{01c986b2-57a6-49fb-b8f1-df159f5b2349}")]
public class WebPartDefinitionCollection : ClientObjectCollection<WebPartDefinition>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public WebPartDefinitionCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public WebPartDefinition GetById(Guid id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, WebPartDefinition> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, WebPartDefinition>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, WebPartDefinition>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		WebPartDefinition value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new WebPartDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	public WebPartDefinition GetByControlId(string controlId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, WebPartDefinition> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByControlId", out var value))
		{
			dictionary = (Dictionary<string, WebPartDefinition>)value;
		}
		else
		{
			dictionary = new Dictionary<string, WebPartDefinition>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByControlId"] = dictionary;
		}
		WebPartDefinition value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(controlId, out value2))
		{
			return value2;
		}
		value2 = new WebPartDefinition(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByControlId", new object[1] { controlId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[controlId] = value2;
		}
		return value2;
	}
}
