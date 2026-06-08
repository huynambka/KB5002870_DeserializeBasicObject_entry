using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("EngagementId")]
[EntitySet("Engagements")]
public class Engagement : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private DateTime? _CommittedFinishDate;

	private decimal? _CommittedMaxUnits;

	private DateTime? _CommittedStartDate;

	private decimal? _CommittedWork;

	private DateTime? _EngagementCreatedDate;

	private Guid _EngagementId;

	private DateTime? _EngagementModifiedDate;

	private string _EngagementName;

	private DateTime? _EngagementReviewedDate;

	private byte _EngagementStatus;

	private DateTime? _EngagementSubmittedDate;

	private Guid _ModifiedByResourceId;

	private string _ModifiedByResourceName;

	private Guid _ProjectId;

	private string _ProjectName;

	private DateTime? _ProposedFinishDate;

	private decimal? _ProposedMaxUnits;

	private DateTime? _ProposedStartDate;

	private decimal? _ProposedWork;

	private Guid _ResourceId;

	private string _ResourceName;

	private Guid? _ReviewedByResourceId;

	private string _ReviewedByResourceName;

	private Guid? _SubmittedByResourceId;

	private string _SubmittedByResourceName;

	private DataServiceCollection<EngagementsTimephasedData> _TimephasedInfo = new DataServiceCollection<EngagementsTimephasedData>((IEnumerable<EngagementsTimephasedData>)null, (TrackingMode)0);

	private DataServiceCollection<EngagementsComment> _Comment = new DataServiceCollection<EngagementsComment>((IEnumerable<EngagementsComment>)null, (TrackingMode)0);

	public DateTime? CommittedFinishDate
	{
		get
		{
			return _CommittedFinishDate;
		}
		set
		{
			_CommittedFinishDate = value;
			OnPropertyChanged("CommittedFinishDate");
		}
	}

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

	public DateTime? CommittedStartDate
	{
		get
		{
			return _CommittedStartDate;
		}
		set
		{
			_CommittedStartDate = value;
			OnPropertyChanged("CommittedStartDate");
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

	public DateTime? EngagementCreatedDate
	{
		get
		{
			return _EngagementCreatedDate;
		}
		set
		{
			_EngagementCreatedDate = value;
			OnPropertyChanged("EngagementCreatedDate");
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

	public DateTime? EngagementReviewedDate
	{
		get
		{
			return _EngagementReviewedDate;
		}
		set
		{
			_EngagementReviewedDate = value;
			OnPropertyChanged("EngagementReviewedDate");
		}
	}

	public byte EngagementStatus
	{
		get
		{
			return _EngagementStatus;
		}
		set
		{
			_EngagementStatus = value;
			OnPropertyChanged("EngagementStatus");
		}
	}

	public DateTime? EngagementSubmittedDate
	{
		get
		{
			return _EngagementSubmittedDate;
		}
		set
		{
			_EngagementSubmittedDate = value;
			OnPropertyChanged("EngagementSubmittedDate");
		}
	}

	public Guid ModifiedByResourceId
	{
		get
		{
			return _ModifiedByResourceId;
		}
		set
		{
			_ModifiedByResourceId = value;
			OnPropertyChanged("ModifiedByResourceId");
		}
	}

	public string ModifiedByResourceName
	{
		get
		{
			return _ModifiedByResourceName;
		}
		set
		{
			_ModifiedByResourceName = value;
			OnPropertyChanged("ModifiedByResourceName");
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

	public DateTime? ProposedFinishDate
	{
		get
		{
			return _ProposedFinishDate;
		}
		set
		{
			_ProposedFinishDate = value;
			OnPropertyChanged("ProposedFinishDate");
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

	public DateTime? ProposedStartDate
	{
		get
		{
			return _ProposedStartDate;
		}
		set
		{
			_ProposedStartDate = value;
			OnPropertyChanged("ProposedStartDate");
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

	public Guid? ReviewedByResourceId
	{
		get
		{
			return _ReviewedByResourceId;
		}
		set
		{
			_ReviewedByResourceId = value;
			OnPropertyChanged("ReviewedByResourceId");
		}
	}

	public string ReviewedByResourceName
	{
		get
		{
			return _ReviewedByResourceName;
		}
		set
		{
			_ReviewedByResourceName = value;
			OnPropertyChanged("ReviewedByResourceName");
		}
	}

	public Guid? SubmittedByResourceId
	{
		get
		{
			return _SubmittedByResourceId;
		}
		set
		{
			_SubmittedByResourceId = value;
			OnPropertyChanged("SubmittedByResourceId");
		}
	}

	public string SubmittedByResourceName
	{
		get
		{
			return _SubmittedByResourceName;
		}
		set
		{
			_SubmittedByResourceName = value;
			OnPropertyChanged("SubmittedByResourceName");
		}
	}

	public DataServiceCollection<EngagementsTimephasedData> TimephasedInfo
	{
		get
		{
			return _TimephasedInfo;
		}
		set
		{
			_TimephasedInfo = value;
			OnPropertyChanged("TimephasedInfo");
		}
	}

	public DataServiceCollection<EngagementsComment> Comment
	{
		get
		{
			return _Comment;
		}
		set
		{
			_Comment = value;
			OnPropertyChanged("Comment");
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
