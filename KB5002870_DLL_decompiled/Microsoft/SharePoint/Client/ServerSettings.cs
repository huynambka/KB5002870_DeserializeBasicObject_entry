using System;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ServerSettings", ServerTypeId = "{adfa7b3e-a27c-4288-9b6c-a8ea51bf082d}")]
public static class ServerSettings
{
	[Remote]
	public static ClientObjectList<AlternateUrl> GetAlternateUrls(ClientRuntimeContext context)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ClientObjectList<AlternateUrl>(context, (ObjectPath)new ObjectPathStaticMethod(context, "{adfa7b3e-a27c-4288-9b6c-a8ea51bf082d}", "GetAlternateUrls", (object[])null));
	}

	[Remote]
	public static ClientResult<Language[]> GetGlobalInstalledLanguages(ClientRuntimeContext context, int compatibilityLevel)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{adfa7b3e-a27c-4288-9b6c-a8ea51bf082d}", "GetGlobalInstalledLanguages", new object[1] { compatibilityLevel });
		context.AddQuery(val);
		ClientResult<Language[]> val2 = new ClientResult<Language[]>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<bool> IsSharePointOnline(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{adfa7b3e-a27c-4288-9b6c-a8ea51bf082d}", "IsSharePointOnline", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
