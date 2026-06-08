using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldRatingScale", ServerTypeId = "{66d84fdd-bdb2-4e21-bed0-67f3eab33de4}")]
public class FieldRatingScale : FieldMultiChoice
{
	[Remote]
	public int GridEndNumber
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GridEndNumber");
			return (int)((ClientObject)this).ObjectData.Properties["GridEndNumber"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GridEndNumber"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GridEndNumber", (object)value));
			}
		}
	}

	[Remote]
	public string GridNAOptionText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GridNAOptionText");
			return (string)((ClientObject)this).ObjectData.Properties["GridNAOptionText"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GridNAOptionText"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GridNAOptionText", (object)value));
			}
		}
	}

	[Remote]
	public int GridStartNumber
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GridStartNumber");
			return (int)((ClientObject)this).ObjectData.Properties["GridStartNumber"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GridStartNumber"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GridStartNumber", (object)value));
			}
		}
	}

	[Remote]
	public string GridTextRangeAverage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GridTextRangeAverage");
			return (string)((ClientObject)this).ObjectData.Properties["GridTextRangeAverage"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GridTextRangeAverage"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GridTextRangeAverage", (object)value));
			}
		}
	}

	[Remote]
	public string GridTextRangeHigh
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GridTextRangeHigh");
			return (string)((ClientObject)this).ObjectData.Properties["GridTextRangeHigh"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GridTextRangeHigh"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GridTextRangeHigh", (object)value));
			}
		}
	}

	[Remote]
	public string GridTextRangeLow
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GridTextRangeLow");
			return (string)((ClientObject)this).ObjectData.Properties["GridTextRangeLow"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GridTextRangeLow"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GridTextRangeLow", (object)value));
			}
		}
	}

	[Remote]
	public int RangeCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RangeCount");
			return (int)((ClientObject)this).ObjectData.Properties["RangeCount"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldRatingScale(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "GridEndNumber":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GridEndNumber"] = reader.ReadInt32();
			break;
		case "GridNAOptionText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GridNAOptionText"] = reader.ReadString();
			break;
		case "GridStartNumber":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GridStartNumber"] = reader.ReadInt32();
			break;
		case "GridTextRangeAverage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GridTextRangeAverage"] = reader.ReadString();
			break;
		case "GridTextRangeHigh":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GridTextRangeHigh"] = reader.ReadString();
			break;
		case "GridTextRangeLow":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GridTextRangeLow"] = reader.ReadString();
			break;
		case "RangeCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RangeCount"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
