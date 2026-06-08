using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldCurrency", ServerTypeId = "{e03ca5f6-5f18-47f3-8ab4-74caba56ee1e}")]
public class FieldCurrency : FieldNumber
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldCurrency(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "CurrencyLocaleId")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrencyLocaleId"] = reader.ReadInt32();
		}
		return flag;
	}
}
