using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Audit", ServerTypeId = "{1307502c-2a94-4c1e-8ba6-30da4b0391f1}")]
public sealed class Audit : ClientObject
{
	[Remote]
	public AuditMaskType AuditFlags
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AuditFlags");
			return (AuditMaskType)((ClientObject)this).ObjectData.Properties["AuditFlags"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AuditFlags"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AuditFlags", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Audit(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "AuditFlags")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AuditFlags"] = reader.ReadEnum<AuditMaskType>();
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
