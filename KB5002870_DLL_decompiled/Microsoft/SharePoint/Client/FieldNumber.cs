using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldNumber", ServerTypeId = "{e32d2a19-d2a8-428c-b056-ea71ede547ce}")]
public class FieldNumber : Field
{
	[Remote]
	public int DisplayFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayFormat");
			return (int)((ClientObject)this).ObjectData.Properties["DisplayFormat"];
		}
	}

	[Remote]
	public double MaximumValue
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MaximumValue");
			return (double)((ClientObject)this).ObjectData.Properties["MaximumValue"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MaximumValue"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MaximumValue", (object)value));
			}
		}
	}

	[Remote]
	public double MinimumValue
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MinimumValue");
			return (double)((ClientObject)this).ObjectData.Properties["MinimumValue"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MinimumValue"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MinimumValue", (object)value));
			}
		}
	}

	[Remote]
	public bool ShowAsPercentage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowAsPercentage");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowAsPercentage"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowAsPercentage"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowAsPercentage", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldNumber(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DisplayFormat":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayFormat"] = reader.ReadInt32();
			break;
		case "MaximumValue":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MaximumValue"] = reader.ReadDouble();
			break;
		case "MinimumValue":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MinimumValue"] = reader.ReadDouble();
			break;
		case "ShowAsPercentage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowAsPercentage"] = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
