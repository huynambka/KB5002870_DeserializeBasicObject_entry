using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Navigation", ServerTypeId = "{d6aa87a7-71b3-4bbe-bca7-00ab1bd7d37f}")]
public sealed class Navigation : ClientObject
{
	[Remote]
	public NavigationNodeCollection QuickLaunch
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			NavigationNodeCollection navigationNodeCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("QuickLaunch", out var value))
			{
				navigationNodeCollection = (NavigationNodeCollection)value;
			}
			else
			{
				navigationNodeCollection = new NavigationNodeCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "QuickLaunch"));
				((ClientObject)this).ObjectData.ClientObjectProperties["QuickLaunch"] = navigationNodeCollection;
			}
			return navigationNodeCollection;
		}
	}

	[Remote]
	public NavigationNodeCollection TopNavigationBar
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			NavigationNodeCollection navigationNodeCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TopNavigationBar", out var value))
			{
				navigationNodeCollection = (NavigationNodeCollection)value;
			}
			else
			{
				navigationNodeCollection = new NavigationNodeCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TopNavigationBar"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TopNavigationBar"] = navigationNodeCollection;
			}
			return navigationNodeCollection;
		}
	}

	[Remote]
	public bool UseShared
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UseShared");
			return (bool)((ClientObject)this).ObjectData.Properties["UseShared"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UseShared"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UseShared", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Navigation(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "QuickLaunch":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("QuickLaunch", (object)QuickLaunch, reader);
			((ClientObject)QuickLaunch).FromJson(reader);
			break;
		case "TopNavigationBar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TopNavigationBar", (object)TopNavigationBar, reader);
			((ClientObject)TopNavigationBar).FromJson(reader);
			break;
		case "UseShared":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UseShared"] = reader.ReadBoolean();
			break;
		}
		return flag;
	}

	[Remote]
	public NavigationNode GetNodeById(int id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, NavigationNode> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetNodeById", out var value))
		{
			dictionary = (Dictionary<int, NavigationNode>)value;
		}
		else
		{
			dictionary = new Dictionary<int, NavigationNode>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetNodeById"] = dictionary;
		}
		NavigationNode value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new NavigationNode(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetNodeById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}
}
