using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingMeasure : IDataModelingMeasure, IDataModelingObject, ITranslatableObject, IDataModelingCompatibilityObject
{
	private string name;

	private string table;

	private bool visible;

	private bool isPrivate;

	private Dictionary<string, string> annotations;

	private string formula;

	private IFormatInformationProvider formatInformationProvider;

	private string description;

	private bool isSimple;

	private int? tableDetailPosition;

	private string displayFolder;

	private readonly bool wasCalculationPropertyVisibleOnLoad;

	private DataModelingTranslationCollection translations;

	private List<MdxSupportMeasure> mdxSupportMeasures;

	private MdxSupportKpi mdxSupportKpi;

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

	public string Table
	{
		get
		{
			return table;
		}
		protected set
		{
			table = value;
		}
	}

	public bool Visible => visible;

	public bool IsPrivate
	{
		get
		{
			return isPrivate;
		}
		protected set
		{
			isPrivate = value;
		}
	}

	public string Formula
	{
		get
		{
			return formula;
		}
		protected set
		{
			formula = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		protected set
		{
			description = value;
		}
	}

	public int? TableDetailsPosition
	{
		get
		{
			return tableDetailPosition;
		}
		protected set
		{
			tableDetailPosition = value;
		}
	}

	public bool IsSimple
	{
		get
		{
			return isSimple;
		}
		protected set
		{
			isSimple = value;
		}
	}

	public bool WasCalculationPropertyVisibleOnLoad => wasCalculationPropertyVisibleOnLoad;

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

	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		protected set
		{
			displayFolder = value;
		}
	}

	internal FormatInformation FormatInformation
	{
		get
		{
			if (formatInformationProvider == null)
			{
				return null;
			}
			return formatInformationProvider.GetFormatInformation();
		}
	}

	internal Measure TabularMeasure { get; set; }

	protected IDictionary<string, string> Annotations => annotations;

	internal IList<MdxSupportMeasure> MdxSupportMeasures => mdxSupportMeasures;

	protected MdxSupportKpi MdxSupportKpi
	{
		get
		{
			return mdxSupportKpi;
		}
		set
		{
			mdxSupportKpi = value;
		}
	}

	protected IFormatInformationProvider FormatInformationProvider
	{
		get
		{
			return formatInformationProvider;
		}
		set
		{
			formatInformationProvider = value;
		}
	}

	public int CompatibilityLevel => 1103;

	public virtual string ObjectType => StorageSR.MeasureObjectType;

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	protected DataModelingMeasure()
	{
		annotations = new Dictionary<string, string>();
		mdxSupportMeasures = new List<MdxSupportMeasure>();
		description = string.Empty;
		wasCalculationPropertyVisibleOnLoad = true;
	}

	protected DataModelingMeasure(DataModelingMeasureDescription description)
		: this(description.Name, description.TableName, description.Formula, description.Visible, description.CalculationPropertyVisible)
	{
	}

	protected DataModelingMeasure(string inputName, string inputTable, string inputFormula, bool inputVisible, bool isCalcPropertyVisible = true)
	{
		name = inputName;
		table = inputTable;
		formula = inputFormula;
		visible = inputVisible;
		wasCalculationPropertyVisibleOnLoad = isCalcPropertyVisible;
	}

	protected DataModelingMeasure(string inputName, string inputDescription, string inputTable, string inputFormula, bool inputIsPrivate, int? tableDetailPosition, IDictionary<string, string> inputAnnotations, IEnumerable<MdxSupportMeasure> inputMdxSupportMeasures, MdxSupportKpi inputMdxSupportKpi, IFormatInformationProvider formatInformationProvider, string displayFolder, bool isSimple = false, bool isCalcPropertyVisible = true)
	{
		if (!DataModelingSandbox.IsCalledFromExcel && inputAnnotations == null)
		{
			throw new ArgumentNullException("inputAnnotations");
		}
		name = inputName;
		table = inputTable;
		formula = inputFormula;
		isPrivate = inputIsPrivate;
		if (inputAnnotations != null)
		{
			annotations = new Dictionary<string, string>(inputAnnotations);
		}
		else
		{
			annotations = new Dictionary<string, string>();
		}
		if (inputMdxSupportMeasures != null)
		{
			mdxSupportMeasures = new List<MdxSupportMeasure>(inputMdxSupportMeasures);
		}
		else
		{
			mdxSupportMeasures = new List<MdxSupportMeasure>();
		}
		mdxSupportKpi = inputMdxSupportKpi;
		this.formatInformationProvider = formatInformationProvider;
		description = inputDescription;
		wasCalculationPropertyVisibleOnLoad = isCalcPropertyVisible;
		this.isSimple = isSimple;
		this.tableDetailPosition = tableDetailPosition;
		this.displayFolder = displayFolder;
	}

	protected DataModelingMeasure(DataModelingMeasureDescription description, IFormatInformationProvider formatInformationProvider)
		: this(description.Name, description.Description, description.TableName, description.Formula, description.IsPrivate, description.TableDetailPosition, description.Annotations, description.MdxSupportMeasures, description.MdxSupportKpi, formatInformationProvider, description.DisplayFolder, description.IsSimple, description.CalculationPropertyVisible)
	{
	}

	internal IEnumerable<KeyValuePair<string, string>> EnumerateAnnotations()
	{
		return annotations;
	}

	internal void UpdateSupportMeasures()
	{
		UpdateSupportMeasures(Name, Table);
	}

	internal MdxSupportKpi GetMdxSupportKpi()
	{
		return mdxSupportKpi;
	}

	internal void CopyTranslations(DataModelingSandbox sandbox, DataModelingTranslationCollection origTranslations)
	{
		if (translations == null)
		{
			translations = new DataModelingTranslationCollection(origTranslations);
			return;
		}
		translations.Clear();
		foreach (DataModelingTranslation origTranslation in origTranslations)
		{
			Translations.Add(origTranslation);
		}
	}

	protected virtual void UpdateSupportMeasures(string name, string tableName)
	{
	}

	protected virtual void OnPropertyChanged(Expression<Func<object>> property, object oldValue)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(NotifyHelper.Name<object>(property), oldValue));
		}
	}

	protected virtual void OnUnknownUpdate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(string.Empty, (object)null));
		}
	}

	protected internal abstract string GetAnnotationTypeString();

	public abstract IDictionary<string, IDictionary<int, string>> GetAllTranslations();

	public abstract void ReadTranslationsFromModel(ITranslationCollector collector);

	public abstract void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription);

	public abstract void WriteTranslationsToModel(ITranslationHolder holder);

	public void UpdateNowOrLater()
	{
	}
}
