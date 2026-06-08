using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "EngagementId", "TimeByDay" })]
[EntitySet("EngagementsTimephasedDataSet")]
public class EngagementsTimephasedData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal? _CommittedMaxUnits;

	private decimal? _CommittedWork;

	private Guid _EngagementId;

	private DateTime? _EngagementModifiedDate;

	private string _EngagementName;

	private Guid _ProjectId;

	private string _ProjectName;

	private decimal? _ProposedMaxUnits;

	private decimal? _ProposedWork;

	private Guid _ResourceId;

	private string _ResourceName;

	private DateTime _TimeByDay;

	private Engagement _Engagement;

	public decimal? CommittedMaxUnits
	{
		get
		{
			return _CommittedMaxUnits;
		}
		set
		{
			_CommittedMaxUnits = value;
			OnPropertyChanged("CommittedMaxUnits");
		}
	}

	public decimal? CommittedWork
	{
		get
		{
			return _CommittedWork;
		}
		set
		{
			_CommittedWork = value;
			OnPropertyChanged("CommittedWork");
		}
	}

	public Guid EngagementId
	{
		get
		{
			return _EngagementId;
		}
		set
		{
			_EngagementId = value;
			OnPropertyChanged("EngagementId");
		}
	}

	public DateTime? EngagementModifiedDate
	{
		get
		{
			return _EngagementModifiedDate;
		}
		set
		{
			_EngagementModifiedDate = value;
			OnPropertyChanged("EngagementModifiedDate");
		}
	}

	public string EngagementName
	{
		get
		{
			return _EngagementName;
		}
		set
		{
			_EngagementName = value;
			OnPropertyChanged("EngagementName");
		}
	}

	public Guid ProjectId
	{
		get
		{
			return _ProjectId;
		}
		set
		{
			_ProjectId = value;
			OnPropertyChanged("ProjectId");
		}
	}

	public string ProjectName
	{
		get
		{
			return _ProjectName;
		}
		set
		{
			_ProjectName = value;
			OnPropertyChanged("ProjectName");
		}
	}

	public decimal? ProposedMaxUnits
	{
		get
		{
			return _ProposedMaxUnits;
		}
		set
		{
			_ProposedMaxUnits = value;
			OnPropertyChanged("ProposedMaxUnits");
		}
	}

	public decimal? ProposedWork
	{
		get
		{
			return _ProposedWork;
		}
		set
		{
			_ProposedWork = value;
			OnPropertyChanged("ProposedWork");
		}
	}

	public Guid ResourceId
	{
		get
		{
			return _ResourceId;
		}
		set
		{
			_ResourceId = value;
			OnPropertyChanged("ResourceId");
		}
	}

	public string ResourceName
	{
		get
		{
			return _ResourceName;
		}
		set
		{
			_ResourceName = value;
			OnPropertyChanged("ResourceName");
		}
	}

	public DateTime TimeByDay
	{
		get
		{
			return _TimeByDay;
		}
		set
		{
			_TimeByDay = value;
			OnPropertyChanged("TimeByDay");
		}
	}

	public Engagement Engagement
	{
		get
		{
			return _Engagement;
		}
		set
		{
			_Engagement = value;
			OnPropertyChanged("Engagement");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
