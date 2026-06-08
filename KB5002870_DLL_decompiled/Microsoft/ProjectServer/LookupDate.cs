using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "000A23B2-3BC1-4CA4-8DD6-165BBD9B256C", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(LookupEntryObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries('{entryid}')")]
public class LookupDate : LookupEntry
{
	[ClientCallableProperty]
	public DateTime Value
	{
		get
		{
			if (!base.EntryRow.IsLT_VALUE_DATENull())
			{
				return base.EntryRow.LT_VALUE_DATE;
			}
			return default(DateTime);
		}
		set
		{
			base.EntryRow.LT_VALUE_DATE = value;
		}
	}

	public override string FullValue => base.Converter.Date.ToString(Value);

	internal LookupDate()
	{
	}

	internal override void Initialize(LookupEntryValue value)
	{
		Value = value.DateValue;
	}
}
