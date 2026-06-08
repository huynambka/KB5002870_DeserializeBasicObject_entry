using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client.Utilities;
using Microsoft.SharePoint.Comments;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItem", ServerTypeId = "{53cc48c0-1777-47b7-99ca-729390f06602}")]
public class ListItem : SecurableObject
{
	public Dictionary<string, object> FieldValues
	{
		get
		{
			Dictionary<string, object> dictionary = null;
			object value = null;
			if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("$m_dict", out value))
			{
				dictionary = value as Dictionary<string, object>;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
				((ClientObject)this).ObjectData.MethodReturnObjects["$m_dict"] = dictionary;
			}
			return dictionary;
		}
	}

	public object this[string fieldName]
	{
		[PseudoRemote(Name = "GetFieldValue")]
		get
		{
			return GetFieldValue(fieldName);
		}
		[Remote(Name = "SetFieldValue")]
		set
		{
			SetFieldValue(fieldName, value);
		}
	}

	[Remote]
	public AttachmentCollection AttachmentFiles
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			AttachmentCollection attachmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AttachmentFiles", out var value))
			{
				attachmentCollection = (AttachmentCollection)value;
			}
			else
			{
				attachmentCollection = new AttachmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AttachmentFiles"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AttachmentFiles"] = attachmentCollection;
			}
			return attachmentCollection;
		}
	}

	[Remote]
	public bool CommentsDisabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CommentsDisabled");
			return (bool)((ClientObject)this).ObjectData.Properties["CommentsDisabled"];
		}
	}

	[Remote]
	public CommentsDisabledScope CommentsDisabledScope
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CommentsDisabledScope");
			return (CommentsDisabledScope)((ClientObject)this).ObjectData.Properties["CommentsDisabledScope"];
		}
	}

	[Remote]
	public ContentType ContentType
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ContentType contentType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ContentType", out var value))
			{
				contentType = (ContentType)value;
			}
			else
			{
				contentType = new ContentType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ContentType"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ContentType"] = contentType;
			}
			return contentType;
		}
	}

	[Remote]
	public string DisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayName");
			return (string)((ClientObject)this).ObjectData.Properties["DisplayName"];
		}
	}

	[Remote]
	public DlpPolicyTip GetDlpPolicyTip
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DlpPolicyTip dlpPolicyTip;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("GetDlpPolicyTip", out var value))
			{
				dlpPolicyTip = (DlpPolicyTip)value;
			}
			else
			{
				dlpPolicyTip = new DlpPolicyTip(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "GetDlpPolicyTip"));
				((ClientObject)this).ObjectData.ClientObjectProperties["GetDlpPolicyTip"] = dlpPolicyTip;
			}
			return dlpPolicyTip;
		}
	}

	[Remote]
	public BasePermissions EffectiveBasePermissions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EffectiveBasePermissions");
			return (BasePermissions)((ClientObject)this).ObjectData.Properties["EffectiveBasePermissions"];
		}
	}

	[Remote]
	public BasePermissions EffectiveBasePermissionsForUI
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EffectiveBasePermissionsForUI");
			return (BasePermissions)((ClientObject)this).ObjectData.Properties["EffectiveBasePermissionsForUI"];
		}
	}

	[Remote]
	public FieldStringValues FieldValuesAsHtml
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldStringValues fieldStringValues;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("FieldValuesAsHtml", out var value))
			{
				fieldStringValues = (FieldStringValues)value;
			}
			else
			{
				fieldStringValues = new FieldStringValues(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "FieldValuesAsHtml"));
				((ClientObject)this).ObjectData.ClientObjectProperties["FieldValuesAsHtml"] = fieldStringValues;
			}
			return fieldStringValues;
		}
	}

	[Remote]
	public FieldStringValues FieldValuesAsText
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldStringValues fieldStringValues;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("FieldValuesAsText", out var value))
			{
				fieldStringValues = (FieldStringValues)value;
			}
			else
			{
				fieldStringValues = new FieldStringValues(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "FieldValuesAsText"));
				((ClientObject)this).ObjectData.ClientObjectProperties["FieldValuesAsText"] = fieldStringValues;
			}
			return fieldStringValues;
		}
	}

	[Remote]
	public FieldStringValues FieldValuesForEdit
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldStringValues fieldStringValues;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("FieldValuesForEdit", out var value))
			{
				fieldStringValues = (FieldStringValues)value;
			}
			else
			{
				fieldStringValues = new FieldStringValues(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "FieldValuesForEdit"));
				((ClientObject)this).ObjectData.ClientObjectProperties["FieldValuesForEdit"] = fieldStringValues;
			}
			return fieldStringValues;
		}
	}

	[Remote]
	public File File
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			File file;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("File", out var value))
			{
				file = (File)value;
			}
			else
			{
				file = new File(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "File"));
				((ClientObject)this).ObjectData.ClientObjectProperties["File"] = file;
			}
			return file;
		}
	}

	[Remote]
	public FileSystemObjectType FileSystemObjectType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileSystemObjectType");
			return (FileSystemObjectType)((ClientObject)this).ObjectData.Properties["FileSystemObjectType"];
		}
	}

	[Remote]
	public Folder Folder
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Folder folder;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Folder", out var value))
			{
				folder = (Folder)value;
			}
			else
			{
				folder = new Folder(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Folder"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Folder"] = folder;
			}
			return folder;
		}
	}

	[Remote]
	public string IconOverlay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IconOverlay");
			return (string)((ClientObject)this).ObjectData.Properties["IconOverlay"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IconOverlay"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IconOverlay", (object)value));
			}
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
	public List ParentList
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			List list;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ParentList", out var value))
			{
				list = (List)value;
			}
			else
			{
				list = new List(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ParentList"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ParentList"] = list;
			}
			return list;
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
	public string ServerRedirectedEmbedUri
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRedirectedEmbedUri");
			return (string)((ClientObject)this).ObjectData.Properties["ServerRedirectedEmbedUri"];
		}
	}

	[Remote]
	public string ServerRedirectedEmbedUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRedirectedEmbedUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ServerRedirectedEmbedUrl"];
		}
	}

	[Remote]
	public string Client_Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Client_Title");
			return (string)((ClientObject)this).ObjectData.Properties["Client_Title"];
		}
	}

	[Remote]
	public ListItemVersionCollection Versions
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ListItemVersionCollection listItemVersionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Versions", out var value))
			{
				listItemVersionCollection = (ListItemVersionCollection)value;
			}
			else
			{
				listItemVersionCollection = new ListItemVersionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Versions"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Versions"] = listItemVersionCollection;
			}
			return listItemVersionCollection;
		}
	}

	internal void InitFromCreationInformation(ListItemCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["FileSystemObjectType"] = creation.UnderlyingObjectType;
			((ClientObject)this).ObjectData.Properties["Id"] = -1;
		}
	}

	internal void InitFromCreationInformationUsingPath(ListItemCreationInformationUsingPath creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["FileSystemObjectType"] = creation.UnderlyingObjectType;
			((ClientObject)this).ObjectData.Properties["Id"] = -1;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListItem(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override void InitNonPropertyFieldFromJson(string peekedName, JsonReader reader)
	{
		KeyValuePair<string, object> keyValuePair = reader.ReadKeyValue();
		FieldValues[keyValuePair.Key] = keyValuePair.Value;
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AttachmentFiles":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AttachmentFiles", (object)AttachmentFiles, reader);
			((ClientObject)AttachmentFiles).FromJson(reader);
			break;
		case "CommentsDisabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CommentsDisabled"] = reader.ReadBoolean();
			break;
		case "CommentsDisabledScope":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CommentsDisabledScope"] = reader.ReadEnum<CommentsDisabledScope>();
			break;
		case "ContentType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ContentType", (object)ContentType, reader);
			((ClientObject)ContentType).FromJson(reader);
			break;
		case "DisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayName"] = reader.ReadString();
			break;
		case "GetDlpPolicyTip":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("GetDlpPolicyTip", (object)GetDlpPolicyTip, reader);
			((ClientObject)GetDlpPolicyTip).FromJson(reader);
			break;
		case "EffectiveBasePermissions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EffectiveBasePermissions"] = reader.Read<BasePermissions>();
			break;
		case "EffectiveBasePermissionsForUI":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EffectiveBasePermissionsForUI"] = reader.Read<BasePermissions>();
			break;
		case "FieldValuesAsHtml":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("FieldValuesAsHtml", (object)FieldValuesAsHtml, reader);
			((ClientObject)FieldValuesAsHtml).FromJson(reader);
			break;
		case "FieldValuesAsText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("FieldValuesAsText", (object)FieldValuesAsText, reader);
			((ClientObject)FieldValuesAsText).FromJson(reader);
			break;
		case "FieldValuesForEdit":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("FieldValuesForEdit", (object)FieldValuesForEdit, reader);
			((ClientObject)FieldValuesForEdit).FromJson(reader);
			break;
		case "File":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("File", (object)File, reader);
			((ClientObject)File).FromJson(reader);
			break;
		case "FileSystemObjectType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileSystemObjectType"] = reader.ReadEnum<FileSystemObjectType>();
			break;
		case "Folder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Folder", (object)Folder, reader);
			((ClientObject)Folder).FromJson(reader);
			break;
		case "IconOverlay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IconOverlay"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "ParentList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ParentList", (object)ParentList, reader);
			((ClientObject)ParentList).FromJson(reader);
			break;
		case "Properties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Properties", (object)Properties, reader);
			((ClientObject)Properties).FromJson(reader);
			break;
		case "ServerRedirectedEmbedUri":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRedirectedEmbedUri"] = reader.ReadString();
			break;
		case "ServerRedirectedEmbedUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRedirectedEmbedUrl"] = reader.ReadString();
			break;
		case "Client_Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Client_Title"] = reader.ReadString();
			break;
		case "Versions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Versions", (object)Versions, reader);
			((ClientObject)Versions).FromJson(reader);
			break;
		}
		return flag;
	}

	[PseudoRemote]
	internal object GetFieldValue(string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		object value = null;
		if (FieldValues.TryGetValue(fieldName, out value))
		{
			return value;
		}
		throw new PropertyOrFieldNotInitializedException();
	}

	public override void RefreshLoad()
	{
		((ClientObject)this).RefreshLoad();
		((ClientObject)this).LoadExpandoFields();
	}

	protected override void LoadExpandoFields()
	{
		foreach (string key in FieldValues.Keys)
		{
			((ClientObject)this).Retrieve(new string[1] { key });
		}
	}

	[Remote]
	public virtual void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RefreshLoad();
	}

	[Remote]
	public void SystemUpdate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SystemUpdate", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RefreshLoad();
	}

	[Remote]
	public void UpdateOverwriteVersion()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateOverwriteVersion", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public virtual void DeleteObject()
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

	[Remote]
	public ClientResult<BasePermissions> GetUserEffectivePermissions(string userName)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && userName == null)
		{
			throw ClientUtility.CreateArgumentNullException("userName");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetUserEffectivePermissions", new object[1] { userName });
		context.AddQuery(val);
		ClientResult<BasePermissions> val2 = new ClientResult<BasePermissions>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void SetCommentsDisabled(bool value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetCommentsDisabled", new object[1] { value });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<PolicyTipUserActionResult> OverridePolicyTip(PolicyTipUserAction userAction, string justification)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "OverridePolicyTip", new object[2] { userAction, justification });
		context.AddQuery(val);
		ClientResult<PolicyTipUserActionResult> val2 = new ClientResult<PolicyTipUserActionResult>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> GetWOPIFrameUrl(SPWOPIFrameAction action)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetWOPIFrameUrl", new object[1] { action });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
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
	internal void SetFieldValue(string fieldName, object value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		FieldValues[fieldName] = value;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetFieldValue", new object[2] { fieldName, value });
		if (context != null)
		{
			context.AddQuery(val);
		}
	}

	[Remote]
	public void ParseAndSetFieldValue(string fieldName, string value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		FieldValues[fieldName] = value;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ParseAndSetFieldValue", new object[2] { fieldName, value });
		if (context != null)
		{
			context.AddQuery(val);
		}
	}

	[Remote]
	public IList<ListItemFormUpdateValue> ValidateUpdateListItem(IList<ListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && formValues == null)
		{
			throw ClientUtility.CreateArgumentNullException("formValues");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ValidateUpdateListItem", new object[3] { formValues, bNewDocumentUpdate, checkInComment });
		context.AddQuery(val);
		IList<ListItemFormUpdateValue> list = new List<ListItemFormUpdateValue>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<ListItemFormUpdateValue>(list));
		return list;
	}
}
