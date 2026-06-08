using System;
using System.ComponentModel;
using System.IO;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppInstance", ServerTypeId = "{211a55df-058b-4917-ac93-2b5e08b1a9fd}")]
public sealed class AppInstance : ClientObject
{
	[Remote]
	public string AppPrincipalId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppPrincipalId");
			return (string)((ClientObject)this).ObjectData.Properties["AppPrincipalId"];
		}
	}

	[Remote]
	public string AppWebFullUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppWebFullUrl");
			return (string)((ClientObject)this).ObjectData.Properties["AppWebFullUrl"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public string ImageFallbackUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ImageFallbackUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ImageFallbackUrl"];
		}
	}

	[Remote]
	public string ImageUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ImageUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ImageUrl"];
		}
	}

	[Remote]
	public bool InError
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("InError");
			return (bool)((ClientObject)this).ObjectData.Properties["InError"];
		}
	}

	[Remote]
	public string StartPage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartPage");
			return (string)((ClientObject)this).ObjectData.Properties["StartPage"];
		}
	}

	[Remote]
	public byte[] PackageFingerprint
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PackageFingerprint");
			return (byte[])((ClientObject)this).ObjectData.Properties["PackageFingerprint"];
		}
	}

	[Remote]
	public Guid ProductId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProductId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ProductId"];
		}
	}

	[Remote]
	public string RemoteAppUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemoteAppUrl");
			return (string)((ClientObject)this).ObjectData.Properties["RemoteAppUrl"];
		}
	}

	[Remote]
	public string SettingsPageUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SettingsPageUrl");
			return (string)((ClientObject)this).ObjectData.Properties["SettingsPageUrl"];
		}
	}

	[Remote]
	public Guid SiteId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteId");
			return (Guid)((ClientObject)this).ObjectData.Properties["SiteId"];
		}
	}

	[Remote]
	public AppInstanceStatus Status
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Status");
			return (AppInstanceStatus)((ClientObject)this).ObjectData.Properties["Status"];
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
	}

	[Remote]
	public Guid WebId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebId");
			return (Guid)((ClientObject)this).ObjectData.Properties["WebId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppInstance(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AppPrincipalId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppPrincipalId"] = reader.ReadString();
			break;
		case "AppWebFullUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppWebFullUrl"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ImageFallbackUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageFallbackUrl"] = reader.ReadString();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = reader.ReadString();
			break;
		case "InError":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InError"] = reader.ReadBoolean();
			break;
		case "StartPage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartPage"] = reader.ReadString();
			break;
		case "PackageFingerprint":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PackageFingerprint"] = reader.ReadByteArray();
			break;
		case "ProductId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProductId"] = reader.ReadGuid();
			break;
		case "RemoteAppUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemoteAppUrl"] = reader.ReadString();
			break;
		case "SettingsPageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SettingsPageUrl"] = reader.ReadString();
			break;
		case "SiteId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteId"] = reader.ReadGuid();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Status"] = reader.ReadEnum<AppInstanceStatus>();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "WebId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientObjectList<AppInstanceErrorDetails> GetErrorDetails()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ClientObjectList<AppInstanceErrorDetails>(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetErrorDetails", (object[])null));
	}

	[Remote]
	public ClientResult<Guid> Uninstall()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Uninstall", (object[])null);
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void Upgrade(Stream appPackageStream)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Upgrade", new object[1] { appPackageStream });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<bool> CancelAllJobs()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CancelAllJobs", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> Install()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Install", (object[])null);
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> Recycle()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Recycle", (object[])null);
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> Restore()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Restore", (object[])null);
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public App GetPreviousAppVersion()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new App(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetPreviousAppVersion", (object[])null));
	}

	[Remote]
	public void RetryAllJobs()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RetryAllJobs", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public static ClientResult<string> RetrieveAppDatabaseConnectionString(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{211a55df-058b-4917-ac93-2b5e08b1a9fd}", "RetrieveAppDatabaseConnectionString", (object[])null);
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static AppIconInfo GetAppIcon(ClientRuntimeContext context, Web hostWeb, Guid appinstanceId, byte[] packageFingerprint)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new AppIconInfo(context, (ObjectPath)new ObjectPathStaticMethod(context, "{211a55df-058b-4917-ac93-2b5e08b1a9fd}", "GetAppIcon", new object[3] { hostWeb, appinstanceId, packageFingerprint }));
	}
}
