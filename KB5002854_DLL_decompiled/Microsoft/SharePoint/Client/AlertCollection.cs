using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AlertCollection", ServerTypeId = "{86531f9b-b741-453d-96fc-5f05f038000a}")]
public class AlertCollection : ClientObjectCollection<Alert>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public AlertCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public Alert GetById(Guid idAlert)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, Alert> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<Guid, Alert>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, Alert>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		Alert value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(idAlert, out value2))
		{
			return value2;
		}
		value2 = new Alert(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { idAlert }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[idAlert] = value2;
		}
		return value2;
	}

	[Remote]
	public ClientResult<bool> Contains(Guid idAlert)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Contains", new object[1] { idAlert });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> Add(AlertCreationInformation alertCreationInformation)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (alertCreationInformation == null)
			{
				throw ClientUtility.CreateArgumentNullException("alertCreationInformation");
			}
			if (alertCreationInformation != null && alertCreationInformation.User == null)
			{
				throw ClientUtility.CreateArgumentNullException("alertCreationInformation.User");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Add", new object[1] { alertCreationInformation });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void DeleteAlertAtIndex(int index)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteAlertAtIndex", new object[1] { index });
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteAlert(Guid idAlert)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteAlert", new object[1] { idAlert });
		context.AddQuery(val);
	}
}
