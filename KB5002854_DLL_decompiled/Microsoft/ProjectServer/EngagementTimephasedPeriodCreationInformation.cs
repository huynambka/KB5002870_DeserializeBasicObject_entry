using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "af0665d0-6c93-4a50-bbaa-0e970a188754", ValueObject = true)]
public class EngagementTimephasedPeriodCreationInformation : PJClientCallable
{
	private IWork _work;

	[ClientCallableProperty]
	public DateTime Start { get; set; }

	[ClientCallableProperty]
	public DateTime End { get; set; }

	[ClientCallableProperty]
	public double MaxUnits { get; set; }

	[ClientCallableProperty]
	public string Work
	{
		get
		{
			return FormatWork(_work);
		}
		set
		{
			IWork work;
			if (string.IsNullOrWhiteSpace(value))
			{
				work = null;
			}
			else if (!TryParseWork(value, out work))
			{
				throw new PJClientCallableException(PSErrorID.EngagementWorkValueInvalid);
			}
			SetWorkInternal(work);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			if (_work == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * _work.Value);
		}
		set
		{
			IWork workInternal = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				workInternal = work;
			}
			SetWorkInternal(workInternal);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public long WorkMilliseconds
	{
		get
		{
			TimeSpan workTimeSpan = WorkTimeSpan;
			if (workTimeSpan == default(TimeSpan))
			{
				return 0L;
			}
			return (long)workTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan workTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				workTimeSpan = TimeSpan.FromMilliseconds(value);
			}
			WorkTimeSpan = workTimeSpan;
		}
	}

	internal void SetWorkInternal(IWork work)
	{
		if (_work == null || work != null)
		{
			_work = work;
		}
	}
}
