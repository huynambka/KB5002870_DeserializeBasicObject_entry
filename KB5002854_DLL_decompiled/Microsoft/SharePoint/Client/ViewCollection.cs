using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ViewCollection", ServerTypeId = "{03c5d7a9-9541-4482-9919-ca0cccf565a0}")]
public class ViewCollection : ClientObjectCollection<View>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ViewCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public View GetByTitle(string strTitle)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && strTitle == null)
		{
			throw ClientUtility.CreateArgumentNullException("strTitle");
		}
		Dictionary<string, View> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByTitle", out var value))
		{
			dictionary = (Dictionary<string, View>)value;
		}
		else
		{
			dictionary = new Dictionary<string, View>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByTitle"] = dictionary;
		}
		View value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(strTitle, out value2))
		{
			return value2;
		}
		value2 = new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByTitle", new object[1] { strTitle }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[strTitle] = value2;
		}
		return value2;
	}

	[Remote]
	public View GetById(Guid guidId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, View> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, View>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, View>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		View value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(guidId, out value2))
		{
			return value2;
		}
		value2 = new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { guidId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[guidId] = value2;
		}
		return value2;
	}

	[Remote]
	public View Add(ViewCreationInformation parameters)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.Title != null && parameters.Title.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("parameters.Title");
				}
				if (parameters.RowLimit > int.MaxValue)
				{
					throw ClientUtility.CreateArgumentException("parameters.RowLimit");
				}
			}
		}
		View view = new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)view).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)view).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)view);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)view);
		view.InitFromCreationInformation(parameters);
		return view;
	}
}
