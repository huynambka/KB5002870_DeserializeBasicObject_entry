using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseResourceCostRate", ServerTypeId = "{91925b3f-d6e3-4a92-9f70-909cef4de6d8}")]
public class EnterpriseResourceCostRate : ClientObject
{
	[Remote]
	public double CostPerUse
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostPerUse");
			return (double)((ClientObject)this).ObjectData.Properties["CostPerUse"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CostPerUse"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CostPerUse", (object)value));
			}
		}
	}

	[Remote]
	public DateTime EffectiveStarting
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EffectiveStarting");
			return (DateTime)((ClientObject)this).ObjectData.Properties["EffectiveStarting"];
		}
	}

	[Remote]
	public DateTime EffectiveUntil
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EffectiveUntil");
			return (DateTime)((ClientObject)this).ObjectData.Properties["EffectiveUntil"];
		}
	}

	[Remote]
	public double OvertimeRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeRate");
			return (double)((ClientObject)this).ObjectData.Properties["OvertimeRate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeRate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeRate", (object)value));
			}
		}
	}

	[Remote]
	public double StandardRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StandardRate");
			return (double)((ClientObject)this).ObjectData.Properties["StandardRate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StandardRate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StandardRate", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EnterpriseResourceCostRate(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CostPerUse":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostPerUse"] = reader.ReadDouble();
			break;
		case "EffectiveStarting":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EffectiveStarting"] = reader.ReadDateTime();
			break;
		case "EffectiveUntil":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EffectiveUntil"] = reader.ReadDateTime();
			break;
		case "OvertimeRate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeRate"] = reader.ReadDouble();
			break;
		case "StandardRate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StandardRate"] = reader.ReadDouble();
			break;
		}
		return flag;
	}

	[Remote]
	public virtual ClientResult<bool> DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
