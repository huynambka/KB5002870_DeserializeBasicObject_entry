using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingHierarchy : IDataModelingHierarchy, IDataModelingObject, ITranslatableObject
{
	private string tableName;

	private string name;

	private string id;

	private string description = string.Empty;

	private string displayFolder;

	private List<DataModelingHierarchyLevel> _dataModelingHierarchyLevels = new List<DataModelingHierarchyLevel>();

	private DataModelingTranslationCollection translations;

	private DataModelingHierarchyCollection parent;

	internal DataModelingSandbox Sandbox { get; private set; }

	internal Hierarchy TabularHierarchy { get; private set; }

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			string oldValue = name;
			name = value;
			OnPropertyChanged(() => Name, oldValue);
		}
	}

	public string ID
	{
		get
		{
			return id;
		}
		internal set
		{
			id = value;
		}
	}

	public string TableName
	{
		get
		{
			return tableName;
		}
		internal set
		{
			tableName = value;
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
			string oldValue = Description;
			description = (string.IsNullOrEmpty(value) ? string.Empty : value);
			OnPropertyChanged(() => Description, oldValue);
		}
	}

	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		set
		{
			string oldValue = DisplayFolder;
			displayFolder = (string.IsNullOrEmpty(value) ? string.Empty : value);
			OnPropertyChanged(() => Description, oldValue);
		}
	}

	public List<DataModelingHierarchyLevel> Levels => _dataModelingHierarchyLevels;

	public bool IsEmptyHierarchy
	{
		get
		{
			if (_dataModelingHierarchyLevels != null)
			{
				return _dataModelingHierarchyLevels.Count == 0;
			}
			return true;
		}
	}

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

	public bool IsProcessed
	{
		get
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected I4, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Invalid comparison between Unknown and I4
			if (_dataModelingHierarchyLevels.Count() == 0)
			{
				return true;
			}
			if (!parent.Table.Sandbox.IsTabularMetadata)
			{
				Hierarchy val = (from Hierarchy h in (IEnumerable)((DataModelingTableAmo)parent.Table).Dimension.Hierarchies
					where string.CompareOrdinal(((NamedComponent)h).Name, Name) == 0
					select h).SingleOrDefault();
				if (val == null)
				{
					return true;
				}
				return (int)val.ProcessingState == 1;
			}
			if (TabularHierarchy != null)
			{
				ObjectState state = TabularHierarchy.State;
				switch (state - 1)
				{
				case 0:
				case 2:
				case 7:
					return true;
				case 3:
				case 4:
				case 5:
				case 6:
					return false;
				default:
					throw new TabularNotSupportedException();
				}
			}
			return false;
		}
	}

	public string ObjectType => StorageSR.HierarchyObjectType;

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	public DataModelingHierarchy(DataModelingHierarchyCollection parentCollection, string tableNameInput)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		parent = parentCollection;
		tableName = tableNameInput;
		Sandbox = parentCollection.Sandbox;
		if (Sandbox.IsTabularMetadata && TabularHierarchy == null)
		{
			TabularHierarchy = new Hierarchy();
		}
	}

	internal DataModelingHierarchy(DataModelingHierarchyCollection parentCollection, string tableNameInput, string inputID)
		: this(parentCollection, tableNameInput)
	{
		ID = inputID;
	}

	public DataModelingHierarchy(DataModelingHierarchyCollection parentCollection, Hierarchy hier)
		: this(parentCollection, ((NamedMetadataObject)hier.Table).Name)
	{
		TabularHierarchy = hier;
		Name = ((NamedMetadataObject)hier).Name;
		Description = hier.Description;
		displayFolder = hier.DisplayFolder;
	}

	public int GetLevelIndex(string levelName)
	{
		for (int i = 0; i < _dataModelingHierarchyLevels.Count(); i++)
		{
			if (string.CompareOrdinal(_dataModelingHierarchyLevels.ElementAt(i).Name, levelName) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public DataModelingHierarchyLevel GetHierarchyLevel(string levelName)
	{
		return _dataModelingHierarchyLevels.Where((DataModelingHierarchyLevel l) => string.CompareOrdinal(l.Name, levelName) == 0).FirstOrDefault();
	}

	public void RePositionLevel(string nameOfLevelToRePosition, string nameOfReferenceLevel, bool isPositionBefore)
	{
		if (!string.IsNullOrEmpty(nameOfLevelToRePosition) && !string.IsNullOrEmpty(nameOfReferenceLevel))
		{
			DataModelingHierarchyLevel item = _dataModelingHierarchyLevels.Where((DataModelingHierarchyLevel l) => string.CompareOrdinal(l.Name, nameOfLevelToRePosition) == 0).FirstOrDefault();
			DataModelingHierarchyLevel item2 = _dataModelingHierarchyLevels.Where((DataModelingHierarchyLevel l) => string.CompareOrdinal(l.Name, nameOfReferenceLevel) == 0).FirstOrDefault();
			int num = _dataModelingHierarchyLevels.IndexOf(item2);
			int num2 = _dataModelingHierarchyLevels.IndexOf(item);
			_dataModelingHierarchyLevels.Remove(item);
			int num3 = ((num2 >= num) ? num : (num - 1));
			if (isPositionBefore)
			{
				_dataModelingHierarchyLevels.Insert(num3, item);
			}
			else
			{
				_dataModelingHierarchyLevels.Insert(num3 + 1, item);
			}
			OnLevelsUpdated();
		}
	}

	public void RePositionLevel(DataModelingHierarchyLevel levelToRePosition, int newIndex)
	{
		if (levelToRePosition == null)
		{
			return;
		}
		int num = _dataModelingHierarchyLevels.Count();
		if (newIndex >= 0 && newIndex < num)
		{
			int num2 = _dataModelingHierarchyLevels.IndexOf(levelToRePosition);
			if (num2 != -1 && num2 != newIndex)
			{
				_dataModelingHierarchyLevels.Remove(levelToRePosition);
				_dataModelingHierarchyLevels.Insert(newIndex, levelToRePosition);
				OnLevelsUpdated();
			}
		}
	}

	public void RePositionLevels(IEnumerable<DataModelingHierarchyLevel> levelsToRePosition, string referenceLevelName, bool isBeforeReferenceLevel)
	{
		if (levelsToRePosition == null || levelsToRePosition.Count() == 0)
		{
			return;
		}
		foreach (DataModelingHierarchyLevel item in levelsToRePosition)
		{
			_dataModelingHierarchyLevels.Remove(item);
		}
		int num = -1;
		for (int i = 0; i < _dataModelingHierarchyLevels.Count; i++)
		{
			if (string.CompareOrdinal(_dataModelingHierarchyLevels[i].Name, referenceLevelName) == 0)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return;
		}
		int num2 = ((!isBeforeReferenceLevel) ? (num + 1) : num);
		foreach (DataModelingHierarchyLevel item2 in levelsToRePosition)
		{
			_dataModelingHierarchyLevels.Insert(num2, item2);
			num2++;
		}
		OnLevelsUpdated();
	}

	public void InsertLevel(DataModelingHierarchyLevel newLevel, int index)
	{
		if (newLevel == null)
		{
			throw new ArgumentNullException("newLevel");
		}
		if (index < 0 || index > _dataModelingHierarchyLevels.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		_dataModelingHierarchyLevels.Insert(index, newLevel);
		OnLevelsUpdated();
	}

	public void InsertLevels(IEnumerable<DataModelingHierarchyLevel> newLevels, int index)
	{
		if (newLevels == null)
		{
			throw new ArgumentNullException("newLevels");
		}
		if (index < 0 || index > _dataModelingHierarchyLevels.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = index;
		foreach (DataModelingHierarchyLevel newLevel in newLevels)
		{
			_dataModelingHierarchyLevels.Insert(num, newLevel);
			num++;
		}
		OnLevelsUpdated();
	}

	public void AddLevel(DataModelingHierarchyLevel newLevel)
	{
		InsertLevel(newLevel, _dataModelingHierarchyLevels.Count);
	}

	public void RemoveAllLevels()
	{
		if (_dataModelingHierarchyLevels.Count > 0)
		{
			_dataModelingHierarchyLevels.Clear();
			OnLevelsUpdated();
		}
	}

	public DataModelingHierarchyLevel RemoveLevel(string levelDisplayName)
	{
		DataModelingHierarchyLevel level = _dataModelingHierarchyLevels.First((DataModelingHierarchyLevel dataModelingHierarchyLevel) => string.Compare(dataModelingHierarchyLevel.Name, levelDisplayName, StringComparison.OrdinalIgnoreCase) == 0);
		return RemoveLevel(level);
	}

	public DataModelingHierarchyLevel RemoveLevel(DataModelingHierarchyLevel level)
	{
		if (_dataModelingHierarchyLevels.IndexOf(level) != -1)
		{
			_dataModelingHierarchyLevels.Remove(level);
			if (TabularHierarchy != null && ((NamedMetadataObjectCollection<Level, Hierarchy>)(object)TabularHierarchy.Levels).ContainsName(level.Name))
			{
				((NamedMetadataObjectCollection<Level, Hierarchy>)(object)TabularHierarchy.Levels).Remove(level.Name);
			}
			OnLevelsUpdated();
			return level;
		}
		return null;
	}

	public void RenameLevel(string oldLevelDisplayName, string newLevelDisplayName)
	{
		DataModelingHierarchyLevel dataModelingHierarchyLevel = _dataModelingHierarchyLevels.First((DataModelingHierarchyLevel level) => string.Compare(level.Name, oldLevelDisplayName, StringComparison.OrdinalIgnoreCase) == 0);
		if (dataModelingHierarchyLevel != null)
		{
			dataModelingHierarchyLevel.Name = newLevelDisplayName;
		}
	}

	public void OnLevelPropertyChanged()
	{
		OnUnknownUpdate();
	}

	public void OnLevelsUpdated()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(string.Empty, (object)null));
		}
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

	private void OnUnknownUpdate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(string.Empty, (object)null));
		}
	}

	public IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		return Translations.GetAllTranslations();
	}

	public void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		description = defaultDescription;
		Translations.WriteAllTranslations(translationFeed);
	}

	public void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		collector.ParseDataModelingHierarchy(this);
		foreach (DataModelingHierarchyLevel dataModelingHierarchyLevel in _dataModelingHierarchyLevels)
		{
			dataModelingHierarchyLevel.ReadTranslationsFromModel(collector);
		}
	}

	public void WriteTranslationsToModel(ITranslationHolder holder)
	{
		foreach (DataModelingHierarchyLevel dataModelingHierarchyLevel in _dataModelingHierarchyLevels)
		{
			dataModelingHierarchyLevel.WriteTranslationsToModel(holder);
		}
		holder.WriteDataModelingHierarchy(this);
	}

	public void UpdateNowOrLater()
	{
		parent.UpdateNowOrLater();
	}
}
