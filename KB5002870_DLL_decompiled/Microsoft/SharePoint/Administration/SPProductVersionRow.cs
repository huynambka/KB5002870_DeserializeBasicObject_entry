using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Administration;

internal class SPProductVersionRow
{
	internal Guid ServerId;

	internal string Product;

	internal Version Version;

	internal string PatchableUnit = "";

	internal string PatchableUnitName = "";

	internal string PatchName = "";

	internal string PatchUrl = "";

	internal int Flags;

	internal string CustomData = "";

	internal SPProductVersionRow(SqlDataReader reader)
	{
		ServerId = reader.GetGuid(0);
		Product = reader.GetString(1);
		Version = new Version(reader.GetString(2));
		if (!reader.IsDBNull(3))
		{
			PatchableUnit = reader.GetString(3);
		}
		if (!reader.IsDBNull(4))
		{
			PatchableUnitName = reader.GetString(4);
		}
		if (!reader.IsDBNull(5))
		{
			PatchName = reader.GetString(5);
		}
		if (!reader.IsDBNull(6))
		{
			PatchUrl = reader.GetString(6);
		}
		if (!reader.IsDBNull(7))
		{
			Flags = reader.GetInt32(7);
		}
		if (!reader.IsDBNull(8))
		{
			CustomData = reader.GetString(8);
		}
	}

	internal SPProductVersionRow()
	{
	}
}
