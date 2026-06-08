using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class AccessAppObject : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ID { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Type { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TypeNumber { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Definition { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DescendantCountSerialization { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ParentID { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CreatedBy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ModifiedBy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime LastModified { get; private set; }

	public AccessAppObject(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DatabaseName", out var value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ID", out value) && value is int)
		{
			ID = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Type", out value))
		{
			Type = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TypeNumber", out value) && value is int)
		{
			TypeNumber = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Definition", out value))
		{
			Definition = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DescendantCountSerialization", out value))
		{
			DescendantCountSerialization = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ParentID", out value) && value is int)
		{
			ParentID = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CreatedBy", out value))
		{
			CreatedBy = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ModifiedBy", out value))
		{
			ModifiedBy = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LastModified", out value) && value is DateTime)
		{
			LastModified = (DateTime)value;
		}
	}
}
