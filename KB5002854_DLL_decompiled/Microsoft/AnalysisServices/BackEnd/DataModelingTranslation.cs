using System;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingTranslation : IDataModelingObject
{
	private readonly int lcid;

	private readonly DataModelingTranslationCollection owningCollection;

	private string name;

	private string description;

	public DataModelingTranslationCollection OwingCollection => owningCollection;

	public int Language => lcid;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			string oldValue = name;
			name = value;
			OnPropertyChanged(() => Name, oldValue);
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			string oldValue = description;
			description = value;
			OnPropertyChanged(() => Description, oldValue);
		}
	}

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	public DataModelingTranslation(DataModelingTranslationCollection owingCollection, int lcid)
		: this(owingCollection, lcid, null, null)
	{
	}

	public DataModelingTranslation(DataModelingTranslationCollection owingCollection, int lcid, string name)
		: this(owingCollection, lcid, name, null)
	{
	}

	public DataModelingTranslation(DataModelingTranslationCollection owningCollection, int lcid, string name, string description)
	{
		this.owningCollection = owningCollection;
		this.lcid = lcid;
		Name = name;
		Description = description;
	}

	private void OnPropertyChanged(Expression<Func<object>> property, object oldValue)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(NotifyHelper.Name<object>(property), oldValue));
		}
	}
}
