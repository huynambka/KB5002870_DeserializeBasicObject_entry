using System;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppCatalog", ServerTypeId = "{79cdee9f-257e-423b-9e94-e6404659f7ea}")]
public static class AppCatalog
{
	[Remote]
	public static ClientObjectList<AppInstance> GetAppInstances(ClientRuntimeContext context, Web web)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ClientObjectList<AppInstance>(context, (ObjectPath)new ObjectPathStaticMethod(context, "{79cdee9f-257e-423b-9e94-e6404659f7ea}", "GetAppInstances", new object[1] { web }));
	}

	[Remote]
	public static AppInstance GetAppInstance(ClientRuntimeContext context, Web web, Guid appInstanceId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new AppInstance(context, (ObjectPath)new ObjectPathStaticMethod(context, "{79cdee9f-257e-423b-9e94-e6404659f7ea}", "GetAppInstance", new object[2] { web, appInstanceId }));
	}

	[Remote]
	public static ClientObjectList<AppInstance> GetDeveloperSiteAppInstancesByIds(ClientRuntimeContext context, Site site, Guid[] appInstanceIds)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ClientObjectList<AppInstance>(context, (ObjectPath)new ObjectPathStaticMethod(context, "{79cdee9f-257e-423b-9e94-e6404659f7ea}", "GetDeveloperSiteAppInstancesByIds", new object[2] { site, appInstanceIds }));
	}

	[Remote]
	public static ClientResult<bool> IsAppSideloadingEnabled(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{79cdee9f-257e-423b-9e94-e6404659f7ea}", "IsAppSideloadingEnabled", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static AppDetails GetAppDetails(ClientRuntimeContext context, Web web, AppInstance appInstance)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new AppDetails(context, (ObjectPath)new ObjectPathStaticMethod(context, "{79cdee9f-257e-423b-9e94-e6404659f7ea}", "GetAppDetails", new object[2] { web, appInstance }));
	}

	[Remote]
	public static ClientArrayResult<string> GetAppPermissionDescriptions(ClientRuntimeContext context, Web web, AppInstance appInstance)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{79cdee9f-257e-423b-9e94-e6404659f7ea}", "GetAppPermissionDescriptions", new object[2] { web, appInstance });
		context.AddQuery(val);
		ClientArrayResult<string> val2 = new ClientArrayResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
