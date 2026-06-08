using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Folder", ServerTypeId = "{dbe8175a-505d-4eff-bec4-6c809709808b}")]
public class Folder : ClientObject
{
	[Remote]
	public IList<ContentTypeId> ContentTypeOrder
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContentTypeOrder");
			return (IList<ContentTypeId>)((ClientObject)this).ObjectData.Properties["ContentTypeOrder"];
		}
	}

	[Remote]
	public bool Exists
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Exists");
			return (bool)((ClientObject)this).ObjectData.Properties["Exists"];
		}
	}

	[Remote]
	public FileCollection Files
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FileCollection fileCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Files", out var value))
			{
				fileCollection = (FileCollection)value;
			}
			else
			{
				fileCollection = new FileCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Files"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Files"] = fileCollection;
			}
			return fileCollection;
		}
	}

	[Remote]
	public bool IsWOPIEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsWOPIEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["IsWOPIEnabled"];
		}
	}

	[Remote]
	public ListItem ListItemAllFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ListItem listItem;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ListItemAllFields", out var value))
			{
				listItem = (ListItem)value;
			}
			else
			{
				listItem = new ListItem(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ListItemAllFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ListItemAllFields"] = listItem;
			}
			return listItem;
		}
	}

	[Remote]
	public int ItemCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemCount");
			return (int)((ClientObject)this).ObjectData.Properties["ItemCount"];
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[Remote]
	public Folder ParentFolder
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Folder folder;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ParentFolder", out var value))
			{
				folder = (Folder)value;
			}
			else
			{
				folder = new Folder(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ParentFolder"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ParentFolder"] = folder;
			}
			return folder;
		}
	}

	[Remote]
	public string ProgID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProgID");
			return (string)((ClientObject)this).ObjectData.Properties["ProgID"];
		}
	}

	[Remote]
	public PropertyValues Properties
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PropertyValues propertyValues;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Properties", out var value))
			{
				propertyValues = (PropertyValues)value;
			}
			else
			{
				propertyValues = new PropertyValues(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Properties"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Properties"] = propertyValues;
			}
			return propertyValues;
		}
	}

	[Remote]
	public ResourcePath ServerRelativePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ServerRelativePath"];
		}
	}

	[Remote]
	public string ServerRelativeUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativeUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"];
		}
	}

	[Remote]
	public StorageMetrics StorageMetrics
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StorageMetrics storageMetrics;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("StorageMetrics", out var value))
			{
				storageMetrics = (StorageMetrics)value;
			}
			else
			{
				storageMetrics = new StorageMetrics(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "StorageMetrics"));
				((ClientObject)this).ObjectData.ClientObjectProperties["StorageMetrics"] = storageMetrics;
			}
			return storageMetrics;
		}
	}

	[Remote]
	public FolderCollection Folders
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FolderCollection folderCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Folders", out var value))
			{
				folderCollection = (FolderCollection)value;
			}
			else
			{
				folderCollection = new FolderCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Folders"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Folders"] = folderCollection;
			}
			return folderCollection;
		}
	}

	[Remote]
	public DateTime TimeCreated
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TimeCreated");
			return (DateTime)((ClientObject)this).ObjectData.Properties["TimeCreated"];
		}
	}

	[Remote]
	public DateTime TimeLastModified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TimeLastModified");
			return (DateTime)((ClientObject)this).ObjectData.Properties["TimeLastModified"];
		}
	}

	[Remote]
	public IList<ContentTypeId> UniqueContentTypeOrder
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UniqueContentTypeOrder");
			return (IList<ContentTypeId>)((ClientObject)this).ObjectData.Properties["UniqueContentTypeOrder"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UniqueContentTypeOrder"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UniqueContentTypeOrder", (object)value));
			}
		}
	}

	[Remote]
	public Guid UniqueId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UniqueId");
			return (Guid)((ClientObject)this).ObjectData.Properties["UniqueId"];
		}
	}

	[Remote]
	public string WelcomePage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WelcomePage");
			return (string)((ClientObject)this).ObjectData.Properties["WelcomePage"];
		}
		set
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
			((ClientObject)this).ObjectData.Properties["WelcomePage"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WelcomePage", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Folder(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ContentTypeOrder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContentTypeOrder"] = reader.ReadList<ContentTypeId>();
			break;
		case "Exists":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Exists"] = reader.ReadBoolean();
			break;
		case "Files":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Files", (object)Files, reader);
			((ClientObject)Files).FromJson(reader);
			break;
		case "IsWOPIEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsWOPIEnabled"] = reader.ReadBoolean();
			break;
		case "ListItemAllFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ListItemAllFields", (object)ListItemAllFields, reader);
			((ClientObject)ListItemAllFields).FromJson(reader);
			break;
		case "ItemCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemCount"] = reader.ReadInt32();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "ParentFolder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ParentFolder", (object)ParentFolder, reader);
			((ClientObject)ParentFolder).FromJson(reader);
			break;
		case "ProgID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProgID"] = reader.ReadString();
			break;
		case "Properties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Properties", (object)Properties, reader);
			((ClientObject)Properties).FromJson(reader);
			break;
		case "ServerRelativePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativePath"] = reader.Read<ResourcePath>();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = reader.ReadString();
			break;
		case "StorageMetrics":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("StorageMetrics", (object)StorageMetrics, reader);
			((ClientObject)StorageMetrics).FromJson(reader);
			break;
		case "Folders":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Folders", (object)Folders, reader);
			((ClientObject)Folders).FromJson(reader);
			break;
		case "TimeCreated":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TimeCreated"] = reader.ReadDateTime();
			break;
		case "TimeLastModified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TimeLastModified"] = reader.ReadDateTime();
			break;
		case "UniqueContentTypeOrder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UniqueContentTypeOrder"] = reader.ReadList<ContentTypeId>();
			break;
		case "UniqueId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UniqueId"] = reader.ReadGuid();
			break;
		case "WelcomePage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WelcomePage"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public ChangeCollection GetListItemChanges(ChangeQuery query)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && query == null)
		{
			throw ClientUtility.CreateArgumentNullException("query");
		}
		return new ChangeCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetListItemChanges", new object[1] { query }));
	}

	[Remote]
	public ChangeCollection GetChanges(ChangeQuery query)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && query == null)
		{
			throw ClientUtility.CreateArgumentNullException("query");
		}
		return new ChangeCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetChanges", new object[1] { query }));
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void MoveTo(string newUrl)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveTo", new object[1] { newUrl });
		context.AddQuery(val);
	}

	[Remote]
	public void MoveToUsingPath(ResourcePath newPath)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && newPath == null)
		{
			throw ClientUtility.CreateArgumentNullException("newPath");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveToUsingPath", new object[1] { newPath });
		context.AddQuery(val);
	}

	[Remote]
	public void AddSubFolder(string leafName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "AddSubFolder", new object[1] { leafName });
		context.AddQuery(val);
	}

	[Remote]
	public void AddSubFolderUsingPath(ResourcePath leafPath)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && leafPath == null)
		{
			throw ClientUtility.CreateArgumentNullException("leafPath");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "AddSubFolderUsingPath", new object[1] { leafPath });
		context.AddQuery(val);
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
		((ClientObject)this).RemoveFromParentCollection();
		return val2;
	}
}
