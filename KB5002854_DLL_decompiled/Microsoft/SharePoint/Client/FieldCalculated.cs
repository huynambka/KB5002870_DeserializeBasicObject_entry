using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldCalculated", ServerTypeId = "{f9ee4627-2914-46cd-806a-4921f96a0c72}")]
public class FieldCalculated : Field
{
	[Remote]
	public int CurrencyLocaleId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrencyLocaleId");
			return (int)((ClientObject)this).ObjectData.Properties["CurrencyLocaleId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CurrencyLocaleId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CurrencyLocaleId", (object)value));
			}
		}
	}

	[Remote]
	public DateTimeFieldFormatType DateFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DateFormat");
			return (DateTimeFieldFormatType)((ClientObject)this).ObjectData.Properties["DateFormat"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DateFormat"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DateFormat", (object)value));
			}
		}
	}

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
	public string Formula
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Formula");
			return (string)((ClientObject)this).ObjectData.Properties["Formula"];
		}
		set
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value != null && value.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("value");
			}
			((ClientObject)this).ObjectData.Properties["Formula"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Formula", (object)value));
			}
		}
	}

	[Remote]
	public FieldType OutputType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OutputType");
			return (FieldType)((ClientObject)this).ObjectData.Properties["OutputType"];
		}
		set
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value != FieldType.Text && value != FieldType.Number && value != FieldType.Integer && value != FieldType.Currency && value != FieldType.Boolean && value != FieldType.DateTime)
			{
				throw ClientUtility.CreateArgumentException("value");
			}
			((ClientObject)this).ObjectData.Properties["OutputType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OutputType", (object)value));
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
	public FieldCalculated(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CurrencyLocaleId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrencyLocaleId"] = reader.ReadInt32();
			break;
		case "DateFormat":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DateFormat"] = reader.ReadEnum<DateTimeFieldFormatType>();
			break;
		case "DisplayFormat":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayFormat"] = reader.ReadInt32();
			break;
		case "Formula":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Formula"] = reader.ReadString();
			break;
		case "OutputType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OutputType"] = reader.ReadEnum<FieldType>();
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
