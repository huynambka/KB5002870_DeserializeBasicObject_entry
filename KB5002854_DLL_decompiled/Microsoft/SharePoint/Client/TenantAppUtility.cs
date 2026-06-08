using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.TenantAppUtility", ServerTypeId = "{a7e15a67-957e-459b-8903-e1e42fa52ab1}")]
public static class TenantAppUtility
{
	[Remote]
	public static IList<TenantAppInformation> GetTenantAppInformationCollection(ClientRuntimeContext context, Web web, int lcid)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a7e15a67-957e-459b-8903-e1e42fa52ab1}", "GetTenantAppInformationCollection", new object[2] { web, lcid });
		context.AddQuery(val);
		IList<TenantAppInformation> list = new List<TenantAppInformation>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<TenantAppInformation>(list));
		return list;
	}

	[Remote]
	public static AppIconInfo GetAppIcon(ClientRuntimeContext context, Web web, Guid appInstanceId, byte[] packageFingerprint)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new AppIconInfo(context, (ObjectPath)new ObjectPathStaticMethod(context, "{a7e15a67-957e-459b-8903-e1e42fa52ab1}", "GetAppIcon", new object[3] { web, appInstanceId, packageFingerprint }));
	}

	[Remote]
	public static TenantAppInstance GetTenantAppInstance(ClientRuntimeContext context, Web web, Guid appInstance)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new TenantAppInstance(context, (ObjectPath)new ObjectPathStaticMethod(context, "{a7e15a67-957e-459b-8903-e1e42fa52ab1}", "GetTenantAppInstance", new object[2] { web, appInstance }));
	}

	[Remote]
	public static AppDetails GetAppDetails(ClientRuntimeContext context, Web web, TenantAppInstance tenantAppInstance)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new AppDetails(context, (ObjectPath)new ObjectPathStaticMethod(context, "{a7e15a67-957e-459b-8903-e1e42fa52ab1}", "GetAppDetails", new object[2] { web, tenantAppInstance }));
	}

	[Remote]
	public static ClientArrayResult<string> GetAppPermissionDescriptions(ClientRuntimeContext context, Web web, TenantAppInstance tenantAppInstance)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a7e15a67-957e-459b-8903-e1e42fa52ab1}", "GetAppPermissionDescriptions", new object[2] { web, tenantAppInstance });
		context.AddQuery(val);
		ClientArrayResult<string> val2 = new ClientArrayResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
