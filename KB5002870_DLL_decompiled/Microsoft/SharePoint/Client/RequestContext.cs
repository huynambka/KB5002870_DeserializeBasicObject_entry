using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RequestContext", ServerTypeId = "{3747adcd-a3c3-41b9-bfab-4a64dd2f1e0a}")]
internal sealed class RequestContext : ClientObject
{
	[Remote]
	public List List
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			List list;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("List", out var value))
			{
				list = (List)value;
			}
			else
			{
				list = new List(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "List"));
				((ClientObject)this).ObjectData.ClientObjectProperties["List"] = list;
			}
			return list;
		}
	}

	[Remote]
	public Site Site
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Site site;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Site", out var value))
			{
				site = (Site)value;
			}
			else
			{
				site = new Site(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Site"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Site"] = site;
			}
			return site;
		}
	}

	[Remote]
	public Web Web
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Web web;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Web", out var value))
			{
				web = (Web)value;
			}
			else
			{
				web = new Web(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Web"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Web"] = web;
			}
			return web;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RequestContext(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "List":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("List", (object)List, reader);
			((ClientObject)List).FromJson(reader);
			break;
		case "Site":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Site", (object)Site, reader);
			((ClientObject)Site).FromJson(reader);
			break;
		case "Web":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Web", (object)Web, reader);
			((ClientObject)Web).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public RequestContext GetRemoteContext()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new RequestContext(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetRemoteContext", (object[])null));
	}

	[Remote]
	public static RequestContext GetCurrent(ClientRuntimeContext Context)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		object value = null;
		if (!Context.StaticObjects.TryGetValue("Microsoft$SharePoint$SPContext$Current", out value))
		{
			value = new RequestContext(Context, (ObjectPath)new ObjectPathStaticProperty(Context, "{3747adcd-a3c3-41b9-bfab-4a64dd2f1e0a}", "Current"));
			Context.StaticObjects["Microsoft$SharePoint$SPContext$Current"] = value;
		}
		return (RequestContext)value;
	}
}
