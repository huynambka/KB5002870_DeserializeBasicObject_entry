using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseResourceCostRateTable", ServerTypeId = "{ed6883c3-c5e8-491c-8893-b030dd04ba20}")]
public class EnterpriseResourceCostRateTable : ClientObject
{
	[Remote]
	public EnterpriseResourceCostRateCollection CostRates
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseResourceCostRateCollection enterpriseResourceCostRateCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CostRates", out var value))
			{
				enterpriseResourceCostRateCollection = (EnterpriseResourceCostRateCollection)value;
			}
			else
			{
				enterpriseResourceCostRateCollection = new EnterpriseResourceCostRateCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CostRates"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CostRates"] = enterpriseResourceCostRateCollection;
			}
			return enterpriseResourceCostRateCollection;
		}
	}

	[Remote]
	public CostRateTableName Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (CostRateTableName)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EnterpriseResourceCostRateTable(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "CostRates":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CostRates", (object)CostRates, reader);
			((ClientObject)CostRates).FromJson(reader);
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadEnum<CostRateTableName>();
			break;
		}
		return flag;
	}
}
