using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FeatureCollection", ServerTypeId = "{8b9c0015-193d-4062-8e98-8d23c303eedd}")]
public sealed class FeatureCollection : ClientObjectCollection<Feature>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FeatureCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public Feature GetById(Guid featureId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, Feature> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, Feature>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, Feature>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		Feature value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(featureId, out value2))
		{
			return value2;
		}
		value2 = new Feature(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { featureId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[featureId] = value2;
		}
		return value2;
	}

	[Remote]
	public Feature Add(Guid featureId, bool force, FeatureDefinitionScope featdefScope)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Feature feature = new Feature(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[3] { featureId, force, featdefScope }));
		((ClientObject)feature).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)feature).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)feature);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)feature);
		return feature;
	}

	[Remote]
	public void Remove(Guid featureId, bool force)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[2] { featureId, force });
		context.AddQuery(val);
	}
}
