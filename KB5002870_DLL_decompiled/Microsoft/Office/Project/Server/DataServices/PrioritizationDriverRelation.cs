using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "PrioritizationId", "BusinessDriver1Id", "BusinessDriver2Id" })]
[EntitySet("PrioritizationDriverRelations")]
public class PrioritizationDriverRelation : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _BusinessDriver1Id;

	private string _BusinessDriver1Name;

	private Guid _BusinessDriver2Id;

	private string _BusinessDriver2Name;

	private Guid _PrioritizationId;

	private string _PrioritizationName;

	private string _RelationValue;

	private Prioritization _Prioritization;

	private BusinessDriver _BusinessDriver1;

	private BusinessDriver _BusinessDriver2;

	public Guid BusinessDriver1Id
	{
		get
		{
			return _BusinessDriver1Id;
		}
		set
		{
			_BusinessDriver1Id = value;
			OnPropertyChanged("BusinessDriver1Id");
		}
	}

	public string BusinessDriver1Name
	{
		get
		{
			return _BusinessDriver1Name;
		}
		set
		{
			_BusinessDriver1Name = value;
			OnPropertyChanged("BusinessDriver1Name");
		}
	}

	public Guid BusinessDriver2Id
	{
		get
		{
			return _BusinessDriver2Id;
		}
		set
		{
			_BusinessDriver2Id = value;
			OnPropertyChanged("BusinessDriver2Id");
		}
	}

	public string BusinessDriver2Name
	{
		get
		{
			return _BusinessDriver2Name;
		}
		set
		{
			_BusinessDriver2Name = value;
			OnPropertyChanged("BusinessDriver2Name");
		}
	}

	public Guid PrioritizationId
	{
		get
		{
			return _PrioritizationId;
		}
		set
		{
			_PrioritizationId = value;
			OnPropertyChanged("PrioritizationId");
		}
	}

	public string PrioritizationName
	{
		get
		{
			return _PrioritizationName;
		}
		set
		{
			_PrioritizationName = value;
			OnPropertyChanged("PrioritizationName");
		}
	}

	public string RelationValue
	{
		get
		{
			return _RelationValue;
		}
		set
		{
			_RelationValue = value;
			OnPropertyChanged("RelationValue");
		}
	}

	public Prioritization Prioritization
	{
		get
		{
			return _Prioritization;
		}
		set
		{
			_Prioritization = value;
			OnPropertyChanged("Prioritization");
		}
	}

	public BusinessDriver BusinessDriver1
	{
		get
		{
			return _BusinessDriver1;
		}
		set
		{
			_BusinessDriver1 = value;
			OnPropertyChanged("BusinessDriver1");
		}
	}

	public BusinessDriver BusinessDriver2
	{
		get
		{
			return _BusinessDriver2;
		}
		set
		{
			_BusinessDriver2 = value;
			OnPropertyChanged("BusinessDriver2");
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
