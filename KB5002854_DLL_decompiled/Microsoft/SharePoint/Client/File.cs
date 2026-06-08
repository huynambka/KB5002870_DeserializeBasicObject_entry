using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Client.Utilities;
using Microsoft.SharePoint.Client.WebParts;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.File", ServerTypeId = "{df28be1e-74b5-4b21-b73a-2bbac0a23d8a}")]
public class File : ClientObject
{
	private class OpenBinaryAsyncState
	{
		public EventHandler<OpenBinarySucceededEventArgs> SucceededCallback { get; set; }

		public EventHandler<OpenBinaryFailedEventArgs> FailedCallback { get; set; }

		public HttpWebRequest HttpWebRequest { get; set; }
	}

	[Remote]
	public User Author
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Author", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Author"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Author"] = user;
			}
			return user;
		}
	}

	[Remote]
	public User CheckedOutByUser
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CheckedOutByUser", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CheckedOutByUser"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CheckedOutByUser"] = user;
			}
			return user;
		}
	}

	[Remote]
	public string CheckInComment
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckInComment");
			return (string)((ClientObject)this).ObjectData.Properties["CheckInComment"];
		}
	}

	[Remote]
	public CheckOutType CheckOutType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckOutType");
			return (CheckOutType)((ClientObject)this).ObjectData.Properties["CheckOutType"];
		}
	}

	[Remote]
	public string ContentTag
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContentTag");
			return (string)((ClientObject)this).ObjectData.Properties["ContentTag"];
		}
	}

	[Remote]
	public CustomizedPageStatus CustomizedPageStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomizedPageStatus");
			return (CustomizedPageStatus)((ClientObject)this).ObjectData.Properties["CustomizedPageStatus"];
		}
	}

	[Remote]
	public Guid ListId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ListId"];
		}
	}

	[Remote]
	public EffectiveInformationRightsManagementSettings EffectiveInformationRightsManagementSettings
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EffectiveInformationRightsManagementSettings effectiveInformationRightsManagementSettings;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EffectiveInformationRightsManagementSettings", out var value))
			{
				effectiveInformationRightsManagementSettings = (EffectiveInformationRightsManagementSettings)value;
			}
			else
			{
				effectiveInformationRightsManagementSettings = new EffectiveInformationRightsManagementSettings(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EffectiveInformationRightsManagementSettings"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EffectiveInformationRightsManagementSettings"] = effectiveInformationRightsManagementSettings;
			}
			return effectiveInformationRightsManagementSettings;
		}
	}

	[Remote]
	public string ETag
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ETag");
			return (string)((ClientObject)this).ObjectData.Properties["ETag"];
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
	public InformationRightsManagementFileSettings InformationRightsManagementSettings
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			InformationRightsManagementFileSettings informationRightsManagementFileSettings;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("InformationRightsManagementSettings", out var value))
			{
				informationRightsManagementFileSettings = (InformationRightsManagementFileSettings)value;
			}
			else
			{
				informationRightsManagementFileSettings = new InformationRightsManagementFileSettings(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "InformationRightsManagementSettings"));
				((ClientObject)this).ObjectData.ClientObjectProperties["InformationRightsManagementSettings"] = informationRightsManagementFileSettings;
			}
			return informationRightsManagementFileSettings;
		}
	}

	[Remote]
	public bool IrmEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IrmEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["IrmEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IrmEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IrmEnabled", (object)value));
			}
		}
	}

	[Remote]
	public long Length
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Length");
			return (long)((ClientObject)this).ObjectData.Properties["Length"];
		}
	}

	[Remote]
	public FileLevel Level
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Level");
			return (FileLevel)((ClientObject)this).ObjectData.Properties["Level"];
		}
	}

	[Remote]
	public string LinkingUri
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LinkingUri");
			return (string)((ClientObject)this).ObjectData.Properties["LinkingUri"];
		}
	}

	[Remote]
	public string LinkingUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LinkingUrl");
			return (string)((ClientObject)this).ObjectData.Properties["LinkingUrl"];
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
	public User LockedByUser
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("LockedByUser", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "LockedByUser"));
				((ClientObject)this).ObjectData.ClientObjectProperties["LockedByUser"] = user;
			}
			return user;
		}
	}

	[Remote]
	public int MajorVersion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MajorVersion");
			return (int)((ClientObject)this).ObjectData.Properties["MajorVersion"];
		}
	}

	[Remote]
	public int MinorVersion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MinorVersion");
			return (int)((ClientObject)this).ObjectData.Properties["MinorVersion"];
		}
	}

	[Remote]
	public User ModifiedBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ModifiedBy", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ModifiedBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ModifiedBy"] = user;
			}
			return user;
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
	public ListPageRenderType PageRenderType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PageRenderType");
			return (ListPageRenderType)((ClientObject)this).ObjectData.Properties["PageRenderType"];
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
	public Guid SiteId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteId");
			return (Guid)((ClientObject)this).ObjectData.Properties["SiteId"];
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
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
	}

	[Remote]
	public int UIVersion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UIVersion");
			return (int)((ClientObject)this).ObjectData.Properties["UIVersion"];
		}
	}

	[Remote]
	public string UIVersionLabel
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UIVersionLabel");
			return (string)((ClientObject)this).ObjectData.Properties["UIVersionLabel"];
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UniqueId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UniqueId", (object)value));
			}
		}
	}

	[Remote]
	public FileVersionEventCollection VersionEvents
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FileVersionEventCollection fileVersionEventCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("VersionEvents", out var value))
			{
				fileVersionEventCollection = (FileVersionEventCollection)value;
			}
			else
			{
				fileVersionEventCollection = new FileVersionEventCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "VersionEvents"));
				((ClientObject)this).ObjectData.ClientObjectProperties["VersionEvents"] = fileVersionEventCollection;
			}
			return fileVersionEventCollection;
		}
	}

	[Remote]
	public FileVersionCollection Versions
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FileVersionCollection fileVersionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Versions", out var value))
			{
				fileVersionCollection = (FileVersionCollection)value;
			}
			else
			{
				fileVersionCollection = new FileVersionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Versions"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Versions"] = fileVersionCollection;
			}
			return fileVersionCollection;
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

	internal void InitFromCreationInformation(FileCreationInformation creation)
	{
		if (creation == null)
		{
			return;
		}
		((ClientObject)this).ObjectData.Properties["Name"] = creation.Url;
		if (!string.IsNullOrEmpty(creation.Url))
		{
			if (creation.Url.EndsWith("/", StringComparison.Ordinal))
			{
				throw new ArgumentException();
			}
			int num = creation.Url.LastIndexOf('/');
			if (num >= 0 && num < creation.Url.Length)
			{
				string value = creation.Url.Substring(num + 1);
				((ClientObject)this).ObjectData.Properties["Name"] = value;
			}
		}
	}

	private void CheckScope(PersonalizationScope scope)
	{
	}

	private static string MakeFullUrl(ClientContext context, string serverRelativeUrl)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (serverRelativeUrl == null)
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		if (!serverRelativeUrl.StartsWith("/"))
		{
			throw new ArgumentOutOfRangeException("serverRelativeUrl");
		}
		Uri baseUri = new Uri(((ClientRuntimeContext)context).Url);
		baseUri = new Uri(baseUri, serverRelativeUrl);
		return baseUri.AbsoluteUri;
	}

	public static void OpenBinaryDirect(ClientContext context, string serverRelativeUrl, EventHandler<OpenBinarySucceededEventArgs> succeededCallback, EventHandler<OpenBinaryFailedEventArgs> failedCallback)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (((ClientRuntimeContext)context).HasPendingRequest)
		{
			throw new ClientRequestException(Resources.GetString("NoDirectHttpRequest"));
		}
		string uriString = MakeFullUrl(context, serverRelativeUrl);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(uriString));
		context.FireExecutingWebRequestEventInternal(new WebRequestEventArgs(httpWebRequest));
		httpWebRequest.Headers[HttpRequestHeader.Translate] = "f";
		httpWebRequest.Method = "GET";
		ClientRuntimeContext.SetupRequestCredentialForPhone((ClientRuntimeContext)(object)context, httpWebRequest);
		httpWebRequest.BeginGetResponse(GetResponseCallback, new OpenBinaryAsyncState
		{
			SucceededCallback = succeededCallback,
			FailedCallback = failedCallback,
			HttpWebRequest = httpWebRequest
		});
	}

	private static void GetResponseCallback(IAsyncResult asyncResult)
	{
		if (!(asyncResult.AsyncState is OpenBinaryAsyncState openBinaryAsyncState))
		{
			return;
		}
		try
		{
			HttpWebResponse httpWebResponse = (HttpWebResponse)openBinaryAsyncState.HttpWebRequest.EndGetResponse(asyncResult);
			if (httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				string message = Resources.GetString("RequestUnexpectedResponseWithContentTypeAndStatus", new object[2] { httpWebResponse.ContentType, httpWebResponse.StatusCode });
				if (openBinaryAsyncState.FailedCallback != null)
				{
					openBinaryAsyncState.FailedCallback(openBinaryAsyncState.HttpWebRequest, new OpenBinaryFailedEventArgs(httpWebResponse.StatusCode, message));
				}
			}
			else
			{
				Stream responseStream = httpWebResponse.GetResponseStream();
				if (openBinaryAsyncState.SucceededCallback != null)
				{
					openBinaryAsyncState.SucceededCallback(openBinaryAsyncState.HttpWebRequest, new OpenBinarySucceededEventArgs(responseStream));
				}
			}
		}
		catch (WebException ex)
		{
			if (openBinaryAsyncState.FailedCallback != null)
			{
				OpenBinaryFailedEventArgs e = null;
				if (ex.Response != null)
				{
					HttpWebResponse httpWebResponse2 = ex.Response as HttpWebResponse;
					e = new OpenBinaryFailedEventArgs(httpWebResponse2.StatusCode, ex.Message);
				}
				else
				{
					e = new OpenBinaryFailedEventArgs(ex.Message);
				}
				openBinaryAsyncState.FailedCallback(openBinaryAsyncState.HttpWebRequest, e);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public File(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Author":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Author", (object)Author, reader);
			((ClientObject)Author).FromJson(reader);
			break;
		case "CheckedOutByUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CheckedOutByUser", (object)CheckedOutByUser, reader);
			((ClientObject)CheckedOutByUser).FromJson(reader);
			break;
		case "CheckInComment":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckInComment"] = reader.ReadString();
			break;
		case "CheckOutType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckOutType"] = reader.ReadEnum<CheckOutType>();
			break;
		case "ContentTag":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContentTag"] = reader.ReadString();
			break;
		case "CustomizedPageStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomizedPageStatus"] = reader.ReadEnum<CustomizedPageStatus>();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListId"] = reader.ReadGuid();
			break;
		case "EffectiveInformationRightsManagementSettings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EffectiveInformationRightsManagementSettings", (object)EffectiveInformationRightsManagementSettings, reader);
			((ClientObject)EffectiveInformationRightsManagementSettings).FromJson(reader);
			break;
		case "ETag":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ETag"] = reader.ReadString();
			break;
		case "Exists":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Exists"] = reader.ReadBoolean();
			break;
		case "InformationRightsManagementSettings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("InformationRightsManagementSettings", (object)InformationRightsManagementSettings, reader);
			((ClientObject)InformationRightsManagementSettings).FromJson(reader);
			break;
		case "IrmEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IrmEnabled"] = reader.ReadBoolean();
			break;
		case "Length":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Length"] = reader.ReadInt64();
			break;
		case "Level":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Level"] = reader.ReadEnum<FileLevel>();
			break;
		case "LinkingUri":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LinkingUri"] = reader.ReadString();
			break;
		case "LinkingUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LinkingUrl"] = reader.ReadString();
			break;
		case "ListItemAllFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ListItemAllFields", (object)ListItemAllFields, reader);
			((ClientObject)ListItemAllFields).FromJson(reader);
			break;
		case "LockedByUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("LockedByUser", (object)LockedByUser, reader);
			((ClientObject)LockedByUser).FromJson(reader);
			break;
		case "MajorVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MajorVersion"] = reader.ReadInt32();
			break;
		case "MinorVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MinorVersion"] = reader.ReadInt32();
			break;
		case "ModifiedBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ModifiedBy", (object)ModifiedBy, reader);
			((ClientObject)ModifiedBy).FromJson(reader);
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "PageRenderType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PageRenderType"] = reader.ReadEnum<ListPageRenderType>();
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
		case "SiteId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteId"] = reader.ReadGuid();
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
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "UIVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UIVersion"] = reader.ReadInt32();
			break;
		case "UIVersionLabel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UIVersionLabel"] = reader.ReadString();
			break;
		case "UniqueId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UniqueId"] = reader.ReadGuid();
			break;
		case "VersionEvents":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("VersionEvents", (object)VersionEvents, reader);
			((ClientObject)VersionEvents).FromJson(reader);
			break;
		case "Versions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Versions", (object)Versions, reader);
			((ClientObject)Versions).FromJson(reader);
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
	public static ClientResult<int> GetContentVerFromTag(ClientRuntimeContext context, string contentTag)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{df28be1e-74b5-4b21-b73a-2bbac0a23d8a}", "GetContentVerFromTag", new object[1] { contentTag });
		context.AddQuery(val);
		ClientResult<int> val2 = new ClientResult<int>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public LimitedWebPartManager GetLimitedWebPartManager(PersonalizationScope scope)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<PersonalizationScope, LimitedWebPartManager> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetLimitedWebPartManager", out var value))
		{
			dictionary = (Dictionary<PersonalizationScope, LimitedWebPartManager>)value;
		}
		else
		{
			dictionary = new Dictionary<PersonalizationScope, LimitedWebPartManager>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetLimitedWebPartManager"] = dictionary;
		}
		LimitedWebPartManager value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(scope, out value2))
		{
			return value2;
		}
		value2 = new LimitedWebPartManager(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetLimitedWebPartManager", new object[1] { scope }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[scope] = value2;
		}
		CheckScope(scope);
		return value2;
	}

	[Remote]
	public ClientResult<string> GetPreAuthorizedAccessUrl(int expirationHours)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetPreAuthorizedAccessUrl", new object[1] { expirationHours });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> GetImagePreviewUrl(int width, int height, string clientType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetImagePreviewUrl", new object[3] { width, height, clientType });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> GetImagePreviewUri(int width, int height, string clientType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetImagePreviewUri", new object[3] { width, height, clientType });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<long> StartUpload(Guid uploadId, Stream stream)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "StartUpload", new object[2] { uploadId, stream });
		context.AddQuery(val);
		ClientResult<long> val2 = new ClientResult<long>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public File StartUploadFile(Guid uploadId, Stream stream)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "StartUploadFile", new object[2] { uploadId, stream }));
	}

	[Remote]
	public ClientResult<long> ContinueUpload(Guid uploadId, long fileOffset, Stream stream)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ContinueUpload", new object[3] { uploadId, fileOffset, stream });
		context.AddQuery(val);
		ClientResult<long> val2 = new ClientResult<long>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public File FinishUpload(Guid uploadId, long fileOffset, Stream stream)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "FinishUpload", new object[3] { uploadId, fileOffset, stream }));
	}

	[Remote]
	public void CancelUpload(Guid uploadId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CancelUpload", new object[1] { uploadId });
		context.AddQuery(val);
	}

	[Remote]
	public UploadStatus GetUploadStatus(Guid uploadId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new UploadStatus(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetUploadStatus", new object[1] { uploadId }));
	}

	[Remote]
	public ClientResult<Stream> OpenBinaryStream()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "OpenBinaryStream", (object[])null);
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void SaveBinary(FileSaveBinaryInformation parameters)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && parameters == null)
		{
			throw ClientUtility.CreateArgumentNullException("parameters");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SaveBinary", new object[1] { parameters });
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

	[Remote]
	public ClientResult<Guid> RecycleWithETag(string etagMatch)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (etagMatch == null)
			{
				throw ClientUtility.CreateArgumentNullException("etagMatch");
			}
			if (etagMatch != null && etagMatch.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("etagMatch");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RecycleWithETag", new object[1] { etagMatch });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		((ClientObject)this).RemoveFromParentCollection();
		return val2;
	}

	[Remote]
	public ClientResult<Stream> ExecuteCobaltRequest(Stream inputStream)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ExecuteCobaltRequest", new object[1] { inputStream });
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void CheckOut()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CheckOut", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void UndoCheckOut()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UndoCheckOut", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void CheckIn(string comment, CheckinType checkInType)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && comment != null && comment.Length > 1023)
		{
			throw ClientUtility.CreateArgumentException("comment");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CheckIn", new object[2] { comment, checkInType });
		context.AddQuery(val);
	}

	[Remote]
	public void Publish(string comment)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && comment != null && comment.Length > 1023)
		{
			throw ClientUtility.CreateArgumentException("comment");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Publish", new object[1] { comment });
		context.AddQuery(val);
	}

	[Remote]
	public void UnPublish(string comment)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && comment != null && comment.Length > 1023)
		{
			throw ClientUtility.CreateArgumentException("comment");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UnPublish", new object[1] { comment });
		context.AddQuery(val);
	}

	[Remote]
	public void Approve(string comment)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Approve", new object[1] { comment });
		context.AddQuery(val);
	}

	[Remote]
	public void Deny(string comment)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Deny", new object[1] { comment });
		context.AddQuery(val);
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
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void MoveTo(string newUrl, MoveOperations flags)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (newUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("newUrl");
			}
			if (newUrl != null && !Uri.TryCreate(newUrl, UriKind.RelativeOrAbsolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("newUrl");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveTo", new object[2] { newUrl, flags });
		context.AddQuery(val);
	}

	[Remote]
	public void MoveToUsingPath(ResourcePath newPath, MoveOperations moveOperations)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && newPath == null)
		{
			throw ClientUtility.CreateArgumentNullException("newPath");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MoveToUsingPath", new object[2] { newPath, moveOperations });
		context.AddQuery(val);
	}

	[Remote]
	public void CopyTo(string strNewUrl, bool bOverWrite)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (strNewUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("strNewUrl");
			}
			if (strNewUrl != null && !Uri.TryCreate(strNewUrl, UriKind.RelativeOrAbsolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("strNewUrl");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CopyTo", new object[2] { strNewUrl, bOverWrite });
		context.AddQuery(val);
	}

	[Remote]
	public void CopyToUsingPath(ResourcePath newPath, bool bOverWrite)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && newPath == null)
		{
			throw ClientUtility.CreateArgumentNullException("newPath");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CopyToUsingPath", new object[2] { newPath, bOverWrite });
		context.AddQuery(val);
	}
}
