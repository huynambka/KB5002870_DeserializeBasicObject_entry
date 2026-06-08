using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.CalendarExceptionCollection", ServerTypeId = "{1dc8706e-36e9-4812-8740-6d353fcf82b5}")]
public class CalendarExceptionCollection : ClientObjectCollection<CalendarException>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public CalendarExceptionCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public CalendarException GetById(int id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, CalendarException> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<int, CalendarException>)value;
		}
		else
		{
			dictionary = new Dictionary<int, CalendarException>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		CalendarException value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new CalendarException(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	public CalendarException Add(CalendarExceptionCreationInformation parameters)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		CalendarException ex = new CalendarException(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObjectCollection)this).AddChild((ClientObject)(object)ex);
		return ex;
	}

	[Remote]
	public ClientResult<bool> Remove(CalendarException exception)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { exception });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		((ClientObjectCollection)this).RemoveChild((ClientObject)(object)exception);
		return val2;
	}
}
