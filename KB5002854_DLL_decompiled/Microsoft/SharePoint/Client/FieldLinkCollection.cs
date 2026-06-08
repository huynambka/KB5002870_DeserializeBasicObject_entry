using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldLinkCollection", ServerTypeId = "{6d87e76a-b8a8-4634-8170-082b1d454bfd}")]
public class FieldLinkCollection : ClientObjectCollection<FieldLink>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldLinkCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public FieldLink GetById(Guid id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, FieldLink> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, FieldLink>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, FieldLink>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		FieldLink value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new FieldLink(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	public FieldLink Add(FieldLinkCreationInformation parameters)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null && parameters.Field == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters.Field");
			}
		}
		FieldLink fieldLink = new FieldLink(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)fieldLink).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)fieldLink).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)fieldLink);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)fieldLink);
		fieldLink.InitFromCreationInformation(parameters);
		return fieldLink;
	}

	[Remote]
	public void Reorder(string[] internalNames)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Reorder", new object[1] { internalNames });
		context.AddQuery(val);
	}
}
