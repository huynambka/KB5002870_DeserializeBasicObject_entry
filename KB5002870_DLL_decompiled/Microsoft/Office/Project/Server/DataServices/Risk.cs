using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "RiskId" })]
[EntitySet("Risks")]
public class Risk : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private string _AssignedToResource;

	private string _Category;

	private string _ContingencyPlan;

	private double? _Cost;

	private double? _CostExposure;

	private string _CreateByResource;

	private DateTime? _CreatedDate;

	private string _Description;

	private DateTime? _DueDate;

	private double? _Exposure;

	private double? _Impact;

	private bool _IsFolder;

	private string _ItemRelativeUrlPath;

	private string _MitigationPlan;

	private string _ModifiedByResource;

	private DateTime? _ModifiedDate;

	private int? _NumberOfAttachments;

	private string _Owner;

	private double? _Probability;

	private Guid _ProjectId;

	private string _ProjectName;

	private Guid _RiskId;

	private string _Status;

	private string _Title;

	private string _TriggerDescription;

	private string _TriggerTask;

	private Project _Project;

	private DataServiceCollection<Issue> _RelatedIssues = new DataServiceCollection<Issue>((IEnumerable<Issue>)null, (TrackingMode)0);

	private DataServiceCollection<Risk> _SubRisks = new DataServiceCollection<Risk>((IEnumerable<Risk>)null, (TrackingMode)0);

	private DataServiceCollection<Task> _Tasks = new DataServiceCollection<Task>((IEnumerable<Task>)null, (TrackingMode)0);

	public string AssignedToResource
	{
		get
		{
			return _AssignedToResource;
		}
		set
		{
			_AssignedToResource = value;
			OnPropertyChanged("AssignedToResource");
		}
	}

	public string Category
	{
		get
		{
			return _Category;
		}
		set
		{
			_Category = value;
			OnPropertyChanged("Category");
		}
	}

	public string ContingencyPlan
	{
		get
		{
			return _ContingencyPlan;
		}
		set
		{
			_ContingencyPlan = value;
			OnPropertyChanged("ContingencyPlan");
		}
	}

	public double? Cost
	{
		get
		{
			return _Cost;
		}
		set
		{
			_Cost = value;
			OnPropertyChanged("Cost");
		}
	}

	public double? CostExposure
	{
		get
		{
			return _CostExposure;
		}
		set
		{
			_CostExposure = value;
			OnPropertyChanged("CostExposure");
		}
	}

	public string CreateByResource
	{
		get
		{
			return _CreateByResource;
		}
		set
		{
			_CreateByResource = value;
			OnPropertyChanged("CreateByResource");
		}
	}

	public DateTime? CreatedDate
	{
		get
		{
			return _CreatedDate;
		}
		set
		{
			_CreatedDate = value;
			OnPropertyChanged("CreatedDate");
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
			OnPropertyChanged("Description");
		}
	}

	public DateTime? DueDate
	{
		get
		{
			return _DueDate;
		}
		set
		{
			_DueDate = value;
			OnPropertyChanged("DueDate");
		}
	}

	public double? Exposure
	{
		get
		{
			return _Exposure;
		}
		set
		{
			_Exposure = value;
			OnPropertyChanged("Exposure");
		}
	}

	public double? Impact
	{
		get
		{
			return _Impact;
		}
		set
		{
			_Impact = value;
			OnPropertyChanged("Impact");
		}
	}

	public bool IsFolder
	{
		get
		{
			return _IsFolder;
		}
		set
		{
			_IsFolder = value;
			OnPropertyChanged("IsFolder");
		}
	}

	public string ItemRelativeUrlPath
	{
		get
		{
			return _ItemRelativeUrlPath;
		}
		set
		{
			_ItemRelativeUrlPath = value;
			OnPropertyChanged("ItemRelativeUrlPath");
		}
	}

	public string MitigationPlan
	{
		get
		{
			return _MitigationPlan;
		}
		set
		{
			_MitigationPlan = value;
			OnPropertyChanged("MitigationPlan");
		}
	}

	public string ModifiedByResource
	{
		get
		{
			return _ModifiedByResource;
		}
		set
		{
			_ModifiedByResource = value;
			OnPropertyChanged("ModifiedByResource");
		}
	}

	public DateTime? ModifiedDate
	{
		get
		{
			return _ModifiedDate;
		}
		set
		{
			_ModifiedDate = value;
			OnPropertyChanged("ModifiedDate");
		}
	}

	public int? NumberOfAttachments
	{
		get
		{
			return _NumberOfAttachments;
		}
		set
		{
			_NumberOfAttachments = value;
			OnPropertyChanged("NumberOfAttachments");
		}
	}

	public string Owner
	{
		get
		{
			return _Owner;
		}
		set
		{
			_Owner = value;
			OnPropertyChanged("Owner");
		}
	}

	public double? Probability
	{
		get
		{
			return _Probability;
		}
		set
		{
			_Probability = value;
			OnPropertyChanged("Probability");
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

	public Guid RiskId
	{
		get
		{
			return _RiskId;
		}
		set
		{
			_RiskId = value;
			OnPropertyChanged("RiskId");
		}
	}

	public string Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
			OnPropertyChanged("Status");
		}
	}

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
			OnPropertyChanged("Title");
		}
	}

	public string TriggerDescription
	{
		get
		{
			return _TriggerDescription;
		}
		set
		{
			_TriggerDescription = value;
			OnPropertyChanged("TriggerDescription");
		}
	}

	public string TriggerTask
	{
		get
		{
			return _TriggerTask;
		}
		set
		{
			_TriggerTask = value;
			OnPropertyChanged("TriggerTask");
		}
	}

	public Project Project
	{
		get
		{
			return _Project;
		}
		set
		{
			_Project = value;
			OnPropertyChanged("Project");
		}
	}

	public DataServiceCollection<Issue> RelatedIssues
	{
		get
		{
			return _RelatedIssues;
		}
		set
		{
			_RelatedIssues = value;
			OnPropertyChanged("RelatedIssues");
		}
	}

	public DataServiceCollection<Risk> SubRisks
	{
		get
		{
			return _SubRisks;
		}
		set
		{
			_SubRisks = value;
			OnPropertyChanged("SubRisks");
		}
	}

	public DataServiceCollection<Task> Tasks
	{
		get
		{
			return _Tasks;
		}
		set
		{
			_Tasks = value;
			OnPropertyChanged("Tasks");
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
