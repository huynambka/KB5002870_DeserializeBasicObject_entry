using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E62BEB6E-3042-4CA0-ABED-6B01CAAFE08F", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(LookupEntryObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries('{entryid}')")]
public class LookupCost : LookupEntry
{
	[ClientCallableProperty]
	public decimal Value
	{
		get
		{
			if (!base.EntryRow.IsLT_VALUE_NUMNull())
			{
				return base.EntryRow.LT_VALUE_NUM / (decimal)CostConverter.CostMultiplier;
			}
			return 0m;
		}
		set
		{
			base.EntryRow.LT_VALUE_NUM = value * (decimal)CostConverter.CostMultiplier;
		}
	}

	public override string FullValue => base.Converter.Cost.ToString(Value);

	internal LookupCost()
	{
	}

	internal override void Initialize(LookupEntryValue value)
	{
		Value = value.NumberValue;
	}
}
