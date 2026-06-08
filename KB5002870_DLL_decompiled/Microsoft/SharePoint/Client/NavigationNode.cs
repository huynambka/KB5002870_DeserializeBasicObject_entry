using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.NavigationNode", ServerTypeId = "{cd5d6053-7ffd-41ac-bf36-7b856320a122}")]
public sealed class NavigationNode : ClientObject
{
	[Remote]
	public NavigationNodeCollection Children
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			NavigationNodeCollection navigationNodeCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Children", out var value))
			{
				navigationNodeCollection = (NavigationNodeCollection)value;
			}
			else
			{
				navigationNodeCollection = new NavigationNodeCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Children"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Children"] = navigationNodeCollection;
			}
			return navigationNodeCollection;
		}
	}

	[Remote]
	public int Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (int)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public bool IsDocLib
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDocLib");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDocLib"];
		}
	}

	[Remote]
	public bool IsExternal
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsExternal");
			return (bool)((ClientObject)this).ObjectData.Properties["IsExternal"];
		}
	}

	[Remote]
	public bool IsVisible
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsVisible");
			return (bool)((ClientObject)this).ObjectData.Properties["IsVisible"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsVisible"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsVisible", (object)value));
			}
		}
	}

	[Remote]
	public ListTemplateType ListTemplateType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListTemplateType");
			return (ListTemplateType)((ClientObject)this).ObjectData.Properties["ListTemplateType"];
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
		set
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 256)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Title"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Title", (object)value));
			}
		}
	}

	[Remote]
	public string Url
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Url");
			return (string)((ClientObject)this).ObjectData.Properties["Url"];
		}
		set
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value != null && !Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("value");
			}
			((ClientObject)this).ObjectData.Properties["Url"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Url", (object)value));
			}
		}
	}

	internal void InitFromCreationInformation(NavigationNodeCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Title"] = creation.Title;
			((ClientObject)this).ObjectData.Properties["Url"] = creation.Url;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public NavigationNode(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Children":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Children", (object)Children, reader);
			((ClientObject)Children).FromJson(reader);
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "IsDocLib":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDocLib"] = reader.ReadBoolean();
			break;
		case "IsExternal":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsExternal"] = reader.ReadBoolean();
			break;
		case "IsVisible":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsVisible"] = reader.ReadBoolean();
			break;
		case "ListTemplateType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListTemplateType"] = reader.ReadEnum<ListTemplateType>();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Url"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RefreshLoad();
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
