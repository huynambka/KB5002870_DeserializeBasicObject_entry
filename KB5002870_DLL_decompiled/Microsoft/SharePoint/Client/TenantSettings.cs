using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.TenantSettings", ServerTypeId = "{e9a11c41-0667-4c14-a4a5-e0d6cf67f6fa}")]
public sealed class TenantSettings : ClientObject
{
	[Remote]
	public string CorporateCatalogUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CorporateCatalogUrl");
			return (string)((ClientObject)this).ObjectData.Properties["CorporateCatalogUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TenantSettings(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "CorporateCatalogUrl")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CorporateCatalogUrl"] = reader.ReadString();
		}
		return flag;
	}

	[Remote]
	public static TenantSettings GetCurrent(ClientRuntimeContext Context)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		object value = null;
		if (!Context.StaticObjects.TryGetValue("Microsoft$SharePoint$TenantSettings$Current", out value))
		{
			value = new TenantSettings(Context, (ObjectPath)new ObjectPathStaticProperty(Context, "{e9a11c41-0667-4c14-a4a5-e0d6cf67f6fa}", "Current"));
			Context.StaticObjects["Microsoft$SharePoint$TenantSettings$Current"] = value;
		}
		return (TenantSettings)value;
	}
}
