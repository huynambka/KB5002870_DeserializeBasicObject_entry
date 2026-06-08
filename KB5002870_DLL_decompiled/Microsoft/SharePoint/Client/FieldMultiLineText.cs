using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldMultiLineText", ServerTypeId = "{9ae17ecc-11a6-4433-8b51-7ecb865ffe05}")]
public class FieldMultiLineText : Field
{
	[Remote]
	public bool AllowHyperlink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowHyperlink");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowHyperlink"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowHyperlink"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowHyperlink", (object)value));
			}
		}
	}

	[Remote]
	public bool AppendOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppendOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["AppendOnly"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AppendOnly"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AppendOnly", (object)value));
			}
		}
	}

	[Remote]
	public int NumberOfLines
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NumberOfLines");
			return (int)((ClientObject)this).ObjectData.Properties["NumberOfLines"];
		}
		set
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value < 1)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
				if (value > 1000)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["NumberOfLines"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NumberOfLines", (object)value));
			}
		}
	}

	[Remote]
	public bool RestrictedMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RestrictedMode");
			return (bool)((ClientObject)this).ObjectData.Properties["RestrictedMode"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RestrictedMode"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RestrictedMode", (object)value));
			}
		}
	}

	[Remote]
	public bool RichText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RichText");
			return (bool)((ClientObject)this).ObjectData.Properties["RichText"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RichText"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RichText", (object)value));
			}
		}
	}

	[Remote]
	public bool UnlimitedLengthInDocumentLibrary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UnlimitedLengthInDocumentLibrary");
			return (bool)((ClientObject)this).ObjectData.Properties["UnlimitedLengthInDocumentLibrary"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UnlimitedLengthInDocumentLibrary"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UnlimitedLengthInDocumentLibrary", (object)value));
			}
		}
	}

	[Remote]
	public bool WikiLinking
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WikiLinking");
			return (bool)((ClientObject)this).ObjectData.Properties["WikiLinking"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldMultiLineText(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowHyperlink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowHyperlink"] = reader.ReadBoolean();
			break;
		case "AppendOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppendOnly"] = reader.ReadBoolean();
			break;
		case "NumberOfLines":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NumberOfLines"] = reader.ReadInt32();
			break;
		case "RestrictedMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RestrictedMode"] = reader.ReadBoolean();
			break;
		case "RichText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RichText"] = reader.ReadBoolean();
			break;
		case "UnlimitedLengthInDocumentLibrary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UnlimitedLengthInDocumentLibrary"] = reader.ReadBoolean();
			break;
		case "WikiLinking":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WikiLinking"] = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
