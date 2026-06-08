using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelationalDataColumn : IDataModelingColumn, IDataModelingObject, ITranslatableObject
{
	private string name;

	private string friendlyName;

	private string id;

	private bool isUnique;

	private OleDbType dataType;

	private bool isIncluded;

	private bool isColumnSupported;

	private bool isPrimaryKey;

	private bool isCalculated;

	private int maxLength;

	private string description;

	private string sourceDataType;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public bool IsCalculatedTableNormalColumn => false;

	public bool IsPrivate
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsUnique
	{
		get
		{
			return isUnique;
		}
		set
		{
			isUnique = value;
		}
	}

	public OleDbType DataType
	{
		get
		{
			return dataType;
		}
		set
		{
			dataType = value;
		}
	}

	public bool IsAutoDataType => dataType == OleDbType.Empty;

	public FormatInformation FormatInformation
	{
		get
		{
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public bool IsRowNumber => false;

	public string FriendlyName
	{
		get
		{
			return friendlyName;
		}
		set
		{
			friendlyName = value;
		}
	}

	public bool IsIncluded
	{
		get
		{
			return isIncluded;
		}
		set
		{
			isIncluded = value;
		}
	}

	public bool IsColumnSupported
	{
		get
		{
			return isColumnSupported;
		}
		set
		{
			isColumnSupported = value;
		}
	}

	public bool IsPrimaryKey
	{
		get
		{
			return isPrimaryKey;
		}
		set
		{
			isPrimaryKey = value;
		}
	}

	public bool IsExternal => true;

	public int MaxLength
	{
		get
		{
			return maxLength;
		}
		set
		{
			maxLength = value;
		}
	}

	public bool IsBinaryType { get; set; }

	public bool IsCalculated
	{
		get
		{
			return isCalculated;
		}
		set
		{
			isCalculated = value;
		}
	}

	public bool IsSortable => true;

	public string Expression
	{
		get
		{
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public ProcessingState ProcessingState => (ProcessingState)1;

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public string SourceDataType
	{
		get
		{
			return sourceDataType;
		}
		set
		{
			sourceDataType = value;
		}
	}

	public DataModelingTranslationCollection Translations
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IList<int> ExistingLocales
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public DefaultAggregateFunction DefaultAggregation { get; set; }

	public bool RepresentativeColumn { get; set; }

	public bool TableDetails { get; set; }

	public int? TableDetailPosition { get; set; }

	public bool IsImageUrl { get; set; }

	public bool RepresentativeImage { get; set; }

	public int CharacterWidth { get; set; }

	public bool TableIdentifier { get; set; }

	public bool GroupOnTableIdentifier { get; set; }

	public bool IsDataCategorySet { get; set; }

	public bool IsCustomDataCategory { get; set; }

	public AttributeType DataCategory { get; set; }

	public string CustomDataCategory { get; set; }

	public string SuggestedDataCategory { get; set; }

	public DataCategorySource DataCategorySource { get; set; }

	public string ObjectType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	public RelationalDataColumn()
	{
		name = string.Empty;
		id = string.Empty;
		dataType = OleDbType.Empty;
		isIncluded = true;
		maxLength = -1;
		description = string.Empty;
		sourceDataType = string.Empty;
	}

	public void SetDescription(string value, SandboxUpdateOptions updateOptions)
	{
		Description = value;
	}

	public IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		throw new NotImplementedException();
	}

	public void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		throw new NotImplementedException();
	}

	public void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		throw new NotImplementedException();
	}

	public void WriteTranslationsToModel(ITranslationHolder holder)
	{
		throw new NotImplementedException();
	}

	public void UpdateNowOrLater()
	{
		throw new NotImplementedException();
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
