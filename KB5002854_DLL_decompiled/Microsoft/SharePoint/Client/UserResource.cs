using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.UserResource", ServerTypeId = "{2b2affeb-3ccd-4996-9864-211c960e647c}")]
public sealed class UserResource : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public UserResource(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ClientResult<string> GetValueForUICulture(string cultureName)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (cultureName == null)
			{
				throw ClientUtility.CreateArgumentNullException("cultureName");
			}
			if (cultureName != null && cultureName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("cultureName");
			}
		}
		Dictionary<string, ClientResult<string>> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetValueForUICulture", out var value))
		{
			dictionary = (Dictionary<string, ClientResult<string>>)value;
		}
		else
		{
			dictionary = new Dictionary<string, ClientResult<string>>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetValueForUICulture"] = dictionary;
		}
		ClientResult<string> value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(cultureName, out value2))
		{
			return value2;
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetValueForUICulture", new object[1] { cultureName });
		context.AddQuery(val);
		value2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)value2);
		if (!context.DisableReturnValueCache)
		{
			dictionary[cultureName] = value2;
		}
		return value2;
	}

	[Remote]
	public void SetValueForUICulture(string cultureName, string value)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (cultureName == null)
			{
				throw ClientUtility.CreateArgumentNullException("cultureName");
			}
			if (cultureName != null && cultureName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("cultureName");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetValueForUICulture", new object[2] { cultureName, value });
		context.AddQuery(val);
	}
}
