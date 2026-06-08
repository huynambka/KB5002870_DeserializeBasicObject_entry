using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingHierarchyLevel : IDataModelingHierarchyLevel, IDataModelingObject, ITranslatableObject
{
	private ColumnRef columnRef;

	private string displayName;

	private string description;

	private HideIfValue hideValueIf;

	private DataModelingHierarchy hierarchy;

	private DataModelingTranslationCollection translations;

	public string Name
	{
		get
		{
			return displayName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			displayName = value;
			OnPropertyChanged();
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
			description = (string.IsNullOrEmpty(value) ? string.Empty : value);
			OnPropertyChanged();
		}
	}

	public HideIfValue HideValueIf
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return hideValueIf;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			hideValueIf = value;
			OnPropertyChanged();
		}
	}

	public ColumnRef ColumnRef
	{
		get
		{
			return columnRef;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			columnRef = value;
			OnPropertyChanged();
		}
	}

	public DataModelingHierarchy OwningHierarchy => hierarchy;

	public DataModelingTranslationCollection Translations
	{
		get
		{
			if (translations == null)
			{
				translations = new DataModelingTranslationCollection(null, this, null);
			}
			return translations;
		}
	}

	public IList<int> ExistingLocales => Translations.ExistingLocales;

	internal Level TabularLevel { get; private set; }

	public string ObjectType => StorageSR.HierarchyLevelObjectType;

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	public DataModelingHierarchyLevel(DataModelingHierarchy owningHierachy)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		hierarchy = owningHierachy;
		if (owningHierachy.Sandbox.IsTabularMetadata && TabularLevel == null)
		{
			TabularLevel = new Level();
		}
	}

	internal DataModelingHierarchyLevel(DataModelingHierarchy owningHierachy, Level tabularLevel)
		: this(owningHierachy)
	{
		TabularLevel = tabularLevel;
		Name = ((NamedMetadataObject)tabularLevel).Name;
		Description = tabularLevel.Description;
		ColumnRef = new ColumnRef(((NamedMetadataObject)tabularLevel.Hierarchy.Table).Name, ((NamedMetadataObject)tabularLevel.Column).Name);
		HideValueIf = (HideIfValue)0;
	}

	public IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		return Translations.GetAllTranslations();
	}

	public void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		collector.ParseDataModelingHierarchyLevel(this);
	}

	public void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		Description = defaultDescription;
		Translations.WriteAllTranslations(translationFeed);
	}

	public void WriteTranslationsToModel(ITranslationHolder holder)
	{
		holder.WriteDataModelingHierarchyLevel(this);
	}

	private void OnPropertyChanged()
	{
		hierarchy.OnLevelPropertyChanged();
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

	public void UpdateNowOrLater()
	{
		OwningHierarchy.UpdateNowOrLater();
	}
}
