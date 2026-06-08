namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverKeywordMap
{
	Broker = 1,
	Server = 2,
	Database = 4,
	Cursor = 8,
	Transactions = 0x10,
	Io = 0x20,
	Execution = 0x40,
	Exception = 0x80,
	Clr = 0x100,
	Errors = 0x200,
	Security = 0x400,
	Index = 0x800,
	Oledb = 0x1000,
	Session = 0x2000,
	Optimization = 0x4000,
	Fulltext = 0x8000,
	Hadr = 0x10000,
	Warnings = 0x20000
}
