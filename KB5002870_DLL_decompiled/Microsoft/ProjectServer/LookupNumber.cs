using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "3D9AB7CD-E571-4C22-ABC6-78AA17FB4816", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(LookupEntryObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries('{entryid}')")]
public class LookupNumber : LookupEntry
{
	[ClientCallableProperty]
	public decimal Value
	{
		get
		{
			if (!base.EntryRow.IsLT_VALUE_NUMNull())
			{
				return base.EntryRow.LT_VALUE_NUM;
			}
			return 0m;
		}
		set
		{
			base.EntryRow.LT_VALUE_NUM = value;
		}
	}

	public override string FullValue => base.Converter.Number.ToString(Value);

	internal LookupNumber()
	{
	}

	internal override void Initialize(LookupEntryValue value)
	{
		Value = value.NumberValue;
	}
}
