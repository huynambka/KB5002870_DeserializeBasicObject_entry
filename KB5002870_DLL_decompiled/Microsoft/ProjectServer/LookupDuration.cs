using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "33A4ABD4-CEA1-4C09-9347-3760045F124D", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(LookupEntryObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries('{entryid}')")]
public class LookupDuration : LookupEntry
{
	private IDuration ValueBase
	{
		get
		{
			if (base.EntryRow.IsLT_VALUE_DURNull())
			{
				return null;
			}
			DurationFormatType format = (base.EntryRow.IsLT_VALUE_DUR_FMTNull() ? DurFmt : ((DurationFormatType)base.EntryRow.LT_VALUE_DUR_FMT));
			return DurationConverter.CreateDuration(base.EntryRow.LT_VALUE_DUR, format);
		}
		set
		{
			if (value == null)
			{
				base.EntryRow.SetLT_VALUE_DURNull();
				return;
			}
			base.EntryRow.LT_VALUE_DUR = value.Value;
			base.EntryRow.LT_VALUE_DUR_FMT = (byte)(value.Format & (DurationFormatType)(-33));
		}
	}

	[ClientCallableProperty]
	public string Value
	{
		get
		{
			return FormatDuration(ValueBase);
		}
		set
		{
			TryParseDuration(value, out var duration);
			ValueBase = duration;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ValueTimeSpan
	{
		get
		{
			IDuration valueBase = ValueBase;
			if (valueBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * valueBase.Value);
		}
		set
		{
			IDuration duration = null;
			if (value != default(TimeSpan))
			{
				int value2 = (int)(value.TotalSeconds / 6.0);
				duration = ValueBase;
				if (duration == null)
				{
					DurationFormatType format = (base.EntryRow.IsLT_VALUE_DUR_FMTNull() ? DurFmt : ((DurationFormatType)base.EntryRow.LT_VALUE_DUR_FMT));
					duration = DurationConverter.CreateDuration(value2, format);
				}
				else
				{
					duration.Value = value2;
				}
			}
			ValueBase = duration;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ValueMilliseconds
	{
		get
		{
			TimeSpan valueTimeSpan = ValueTimeSpan;
			if (valueTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)valueTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan valueTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				valueTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			ValueTimeSpan = valueTimeSpan;
		}
	}

	public override string FullValue => Value;

	internal LookupDuration()
	{
	}

	internal override void Initialize(LookupEntryValue value)
	{
		Value = value.DurationValue;
	}
}
