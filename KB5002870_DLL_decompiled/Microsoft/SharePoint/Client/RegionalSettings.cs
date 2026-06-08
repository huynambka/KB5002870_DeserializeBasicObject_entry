using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RegionalSettings", ServerTypeId = "{84c424a9-a1d6-46ba-8398-c46257ecd25b}")]
public class RegionalSettings : ClientObject
{
	[Remote]
	public short AdjustHijriDays
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AdjustHijriDays");
			return (short)((ClientObject)this).ObjectData.Properties["AdjustHijriDays"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AdjustHijriDays"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AdjustHijriDays", (object)value));
			}
		}
	}

	[Remote]
	public short AlternateCalendarType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlternateCalendarType");
			return (short)((ClientObject)this).ObjectData.Properties["AlternateCalendarType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AlternateCalendarType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AlternateCalendarType", (object)value));
			}
		}
	}

	[Remote]
	public string AM
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AM");
			return (string)((ClientObject)this).ObjectData.Properties["AM"];
		}
	}

	[Remote]
	public short CalendarType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CalendarType");
			return (short)((ClientObject)this).ObjectData.Properties["CalendarType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CalendarType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CalendarType", (object)value));
			}
		}
	}

	[Remote]
	public short Collation
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Collation");
			return (short)((ClientObject)this).ObjectData.Properties["Collation"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Collation"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Collation", (object)value));
			}
		}
	}

	[Remote]
	public uint CollationLCID
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CollationLCID");
			return (uint)((ClientObject)this).ObjectData.Properties["CollationLCID"];
		}
	}

	[Remote]
	public uint DateFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DateFormat");
			return (uint)((ClientObject)this).ObjectData.Properties["DateFormat"];
		}
	}

	[Remote]
	public string DateSeparator
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DateSeparator");
			return (string)((ClientObject)this).ObjectData.Properties["DateSeparator"];
		}
	}

	[Remote]
	public string DecimalSeparator
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DecimalSeparator");
			return (string)((ClientObject)this).ObjectData.Properties["DecimalSeparator"];
		}
	}

	[Remote]
	public string DigitGrouping
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DigitGrouping");
			return (string)((ClientObject)this).ObjectData.Properties["DigitGrouping"];
		}
	}

	[Remote]
	public uint FirstDayOfWeek
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FirstDayOfWeek");
			return (uint)((ClientObject)this).ObjectData.Properties["FirstDayOfWeek"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FirstDayOfWeek"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FirstDayOfWeek", (object)value));
			}
		}
	}

	[Remote]
	public short FirstWeekOfYear
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FirstWeekOfYear");
			return (short)((ClientObject)this).ObjectData.Properties["FirstWeekOfYear"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FirstWeekOfYear"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FirstWeekOfYear", (object)value));
			}
		}
	}

	[Remote]
	public LanguageCollection InstalledLanguages
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			LanguageCollection languageCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("InstalledLanguages", out var value))
			{
				languageCollection = (LanguageCollection)value;
			}
			else
			{
				languageCollection = new LanguageCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "InstalledLanguages"));
				((ClientObject)this).ObjectData.ClientObjectProperties["InstalledLanguages"] = languageCollection;
			}
			return languageCollection;
		}
	}

	[Remote]
	public bool IsEastAsia
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsEastAsia");
			return (bool)((ClientObject)this).ObjectData.Properties["IsEastAsia"];
		}
	}

	[Remote]
	public bool IsRightToLeft
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsRightToLeft");
			return (bool)((ClientObject)this).ObjectData.Properties["IsRightToLeft"];
		}
	}

	[Remote]
	public bool IsUIRightToLeft
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsUIRightToLeft");
			return (bool)((ClientObject)this).ObjectData.Properties["IsUIRightToLeft"];
		}
	}

	[Remote]
	public string ListSeparator
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListSeparator");
			return (string)((ClientObject)this).ObjectData.Properties["ListSeparator"];
		}
	}

	[Remote]
	public uint LocaleId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LocaleId");
			return (uint)((ClientObject)this).ObjectData.Properties["LocaleId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LocaleId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LocaleId", (object)value));
			}
		}
	}

	[Remote]
	public string NegativeSign
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NegativeSign");
			return (string)((ClientObject)this).ObjectData.Properties["NegativeSign"];
		}
	}

	[Remote]
	public uint NegNumberMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NegNumberMode");
			return (uint)((ClientObject)this).ObjectData.Properties["NegNumberMode"];
		}
	}

	[Remote]
	public string PM
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PM");
			return (string)((ClientObject)this).ObjectData.Properties["PM"];
		}
	}

	[Remote]
	public string PositiveSign
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PositiveSign");
			return (string)((ClientObject)this).ObjectData.Properties["PositiveSign"];
		}
	}

	[Remote]
	public bool ShowWeeks
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowWeeks");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowWeeks"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowWeeks"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowWeeks", (object)value));
			}
		}
	}

	[Remote]
	public string ThousandSeparator
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ThousandSeparator");
			return (string)((ClientObject)this).ObjectData.Properties["ThousandSeparator"];
		}
	}

	[Remote]
	public bool Time24
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Time24");
			return (bool)((ClientObject)this).ObjectData.Properties["Time24"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Time24"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Time24", (object)value));
			}
		}
	}

	[Remote]
	public uint TimeMarkerPosition
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TimeMarkerPosition");
			return (uint)((ClientObject)this).ObjectData.Properties["TimeMarkerPosition"];
		}
	}

	[Remote]
	public string TimeSeparator
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TimeSeparator");
			return (string)((ClientObject)this).ObjectData.Properties["TimeSeparator"];
		}
	}

	[Remote]
	public TimeZone TimeZone
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TimeZone timeZone;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TimeZone", out var value))
			{
				timeZone = (TimeZone)value;
			}
			else
			{
				timeZone = new TimeZone(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TimeZone"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TimeZone"] = timeZone;
			}
			return timeZone;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["TimeZone"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TimeZone", (object)value));
			}
		}
	}

	[Remote]
	public TimeZoneCollection TimeZones
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TimeZoneCollection timeZoneCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TimeZones", out var value))
			{
				timeZoneCollection = (TimeZoneCollection)value;
			}
			else
			{
				timeZoneCollection = new TimeZoneCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TimeZones"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TimeZones"] = timeZoneCollection;
			}
			return timeZoneCollection;
		}
	}

	[Remote]
	public short WorkDayEndHour
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkDayEndHour");
			return (short)((ClientObject)this).ObjectData.Properties["WorkDayEndHour"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkDayEndHour"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkDayEndHour", (object)value));
			}
		}
	}

	[Remote]
	public short WorkDays
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkDays");
			return (short)((ClientObject)this).ObjectData.Properties["WorkDays"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkDays"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkDays", (object)value));
			}
		}
	}

	[Remote]
	public short WorkDayStartHour
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkDayStartHour");
			return (short)((ClientObject)this).ObjectData.Properties["WorkDayStartHour"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkDayStartHour"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkDayStartHour", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public RegionalSettings(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AdjustHijriDays":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AdjustHijriDays"] = reader.ReadInt16();
			break;
		case "AlternateCalendarType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlternateCalendarType"] = reader.ReadInt16();
			break;
		case "AM":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AM"] = reader.ReadString();
			break;
		case "CalendarType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CalendarType"] = reader.ReadInt16();
			break;
		case "Collation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Collation"] = reader.ReadInt16();
			break;
		case "CollationLCID":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CollationLCID"] = reader.ReadUInt32();
			break;
		case "DateFormat":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DateFormat"] = reader.ReadUInt32();
			break;
		case "DateSeparator":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DateSeparator"] = reader.ReadString();
			break;
		case "DecimalSeparator":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DecimalSeparator"] = reader.ReadString();
			break;
		case "DigitGrouping":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DigitGrouping"] = reader.ReadString();
			break;
		case "FirstDayOfWeek":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FirstDayOfWeek"] = reader.ReadUInt32();
			break;
		case "FirstWeekOfYear":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FirstWeekOfYear"] = reader.ReadInt16();
			break;
		case "InstalledLanguages":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("InstalledLanguages", (object)InstalledLanguages, reader);
			((ClientObject)InstalledLanguages).FromJson(reader);
			break;
		case "IsEastAsia":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsEastAsia"] = reader.ReadBoolean();
			break;
		case "IsRightToLeft":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsRightToLeft"] = reader.ReadBoolean();
			break;
		case "IsUIRightToLeft":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsUIRightToLeft"] = reader.ReadBoolean();
			break;
		case "ListSeparator":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListSeparator"] = reader.ReadString();
			break;
		case "LocaleId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LocaleId"] = reader.ReadUInt32();
			break;
		case "NegativeSign":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NegativeSign"] = reader.ReadString();
			break;
		case "NegNumberMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NegNumberMode"] = reader.ReadUInt32();
			break;
		case "PM":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PM"] = reader.ReadString();
			break;
		case "PositiveSign":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PositiveSign"] = reader.ReadString();
			break;
		case "ShowWeeks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowWeeks"] = reader.ReadBoolean();
			break;
		case "ThousandSeparator":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ThousandSeparator"] = reader.ReadString();
			break;
		case "Time24":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Time24"] = reader.ReadBoolean();
			break;
		case "TimeMarkerPosition":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TimeMarkerPosition"] = reader.ReadUInt32();
			break;
		case "TimeSeparator":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TimeSeparator"] = reader.ReadString();
			break;
		case "TimeZone":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TimeZone", (object)TimeZone, reader);
			((ClientObject)TimeZone).FromJson(reader);
			break;
		case "TimeZones":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TimeZones", (object)TimeZones, reader);
			((ClientObject)TimeZones).FromJson(reader);
			break;
		case "WorkDayEndHour":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkDayEndHour"] = reader.ReadInt16();
			break;
		case "WorkDays":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkDays"] = reader.ReadInt16();
			break;
		case "WorkDayStartHour":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkDayStartHour"] = reader.ReadInt16();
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
	}
}
