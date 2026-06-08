using System;
using System.Collections.ObjectModel;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "52253f4e-712f-40c2-a9a3-a4f429affdf0", ValueObject = true)]
public class EngagementCreationInformation : PJClientCallable
{
	private IWork _work;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public virtual Guid ResourceId { get; set; }

	public virtual Guid ProjectId { get; set; }

	public EngagementStatus Status { get; set; }

	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public DateTime Start { get; set; }

	[ClientCallableProperty]
	public DateTime Finish { get; set; }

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

	[ClientCallableProperty]
	public Collection<EngagementTimephasedPeriodCreationInformation> TimephasedPeriodData { get; set; }

	internal bool ContainsTimephasedAndScalarValues
	{
		get
		{
			if (TimephasedPeriodData != null && TimephasedPeriodData.Count > 0)
			{
				if (!(Start != default(DateTime)) && !(Finish != default(DateTime)) && MaxUnits == 0.0)
				{
					return WorkTimeSpan != default(TimeSpan);
				}
				return true;
			}
			return false;
		}
	}

	private void SetWorkInternal(IWork work)
	{
		if (_work == null || work != null)
		{
			_work = work;
		}
	}
}
