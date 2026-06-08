using System.ComponentModel;

namespace Microsoft.SharePoint.Client.WebParts;

[ScriptType("SP.WebParts.WebPart", ServerTypeId = "{612a6bd9-6c99-43c9-813a-8d7e19702118}")]
public class WebPart : ClientObject
{
	[Remote]
	public WebPartExportMode ExportMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExportMode");
			return (WebPartExportMode)((ClientObject)this).ObjectData.Properties["ExportMode"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ExportMode"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ExportMode", (object)value));
			}
		}
	}

	[Remote]
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Hidden"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Hidden", (object)value));
			}
		}
	}

	[Remote]
	public bool IsClosed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsClosed");
			return (bool)((ClientObject)this).ObjectData.Properties["IsClosed"];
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
	public string Subtitle
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Subtitle");
			return (string)((ClientObject)this).ObjectData.Properties["Subtitle"];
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
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Title"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Title", (object)value));
			}
		}
	}

	[Remote]
	public string TitleUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TitleUrl");
			return (string)((ClientObject)this).ObjectData.Properties["TitleUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TitleUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TitleUrl", (object)value));
			}
		}
	}

	[Remote]
	public int ZoneIndex
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ZoneIndex");
			return (int)((ClientObject)this).ObjectData.Properties["ZoneIndex"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WebPart(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ExportMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExportMode"] = reader.ReadEnum<WebPartExportMode>();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "IsClosed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsClosed"] = reader.ReadBoolean();
			break;
		case "Properties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Properties", (object)Properties, reader);
			((ClientObject)Properties).FromJson(reader);
			break;
		case "Subtitle":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Subtitle"] = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "TitleUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TitleUrl"] = reader.ReadString();
			break;
		case "ZoneIndex":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ZoneIndex"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
