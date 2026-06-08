using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldDateTime", ServerTypeId = "{4f9dc9b4-d900-40eb-94b9-008abbfb22e1}")]
public class FieldDateTime : Field
{
	[Remote]
	public CalendarType DateTimeCalendarType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DateTimeCalendarType");
			return (CalendarType)((ClientObject)this).ObjectData.Properties["DateTimeCalendarType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DateTimeCalendarType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DateTimeCalendarType", (object)value));
			}
		}
	}

	[Remote]
	public DateTimeFieldFormatType DisplayFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayFormat");
			return (DateTimeFieldFormatType)((ClientObject)this).ObjectData.Properties["DisplayFormat"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisplayFormat"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisplayFormat", (object)value));
			}
		}
	}

	[Remote]
	public DateTimeFieldFriendlyFormatType FriendlyDisplayFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FriendlyDisplayFormat");
			return (DateTimeFieldFriendlyFormatType)((ClientObject)this).ObjectData.Properties["FriendlyDisplayFormat"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FriendlyDisplayFormat"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FriendlyDisplayFormat", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldDateTime(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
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
		case "DateTimeCalendarType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DateTimeCalendarType"] = reader.ReadEnum<CalendarType>();
			break;
		case "DisplayFormat":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayFormat"] = reader.ReadEnum<DateTimeFieldFormatType>();
			break;
		case "FriendlyDisplayFormat":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FriendlyDisplayFormat"] = reader.ReadEnum<DateTimeFieldFriendlyFormatType>();
			break;
		}
		return flag;
	}
}
