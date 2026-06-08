using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingUserMeasure : DataModelingMeasure
{
	private UserFormatInformationProvider userFormatInformationProvider;

	public new virtual string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			string text = base.Name;
			base.Name = value;
			if (string.CompareOrdinal(text, base.Name) != 0)
			{
				OnPropertyChanged(() => Name, text);
			}
		}
	}

	public new virtual string Formula
	{
		get
		{
			return base.Formula;
		}
		set
		{
			string oldValue = base.Formula;
			base.Formula = value;
			OnPropertyChanged(() => Formula, oldValue);
		}
	}

	public new virtual string Table
	{
		get
		{
			return base.Table;
		}
		set
		{
			string oldValue = base.Table;
			base.Table = value;
			OnPropertyChanged(() => Table, oldValue);
		}
	}

	public new virtual bool IsPrivate
	{
		get
		{
			return base.IsPrivate;
		}
		set
		{
			if (IsPrivate != value)
			{
				bool flag = base.IsPrivate;
				base.IsPrivate = value;
				OnPropertyChanged(() => IsPrivate, flag);
			}
		}
	}

	public new virtual string Description
	{
		get
		{
			return base.Description;
		}
		set
		{
			string oldValue = base.Description;
			base.Description = value;
			OnPropertyChanged(() => Description, oldValue);
		}
	}

	public new virtual int? TableDetailsPosition
	{
		get
		{
			return base.TableDetailsPosition;
		}
		set
		{
			int? tableDetailsPosition = base.TableDetailsPosition;
			base.TableDetailsPosition = value;
			OnPropertyChanged(() => TableDetailsPosition, tableDetailsPosition);
		}
	}

	public new virtual string DisplayFolder
	{
		get
		{
			return base.DisplayFolder;
		}
		set
		{
			string oldValue = base.DisplayFolder;
			base.DisplayFolder = value;
			OnPropertyChanged(() => DisplayFolder, oldValue);
		}
	}

	public new FormatInformation FormatInformation
	{
		get
		{
			return userFormatInformationProvider.FormatInformation;
		}
		set
		{
			FormatInformation formatInformation = base.FormatInformation;
			userFormatInformationProvider.FormatInformation = value;
			OnPropertyChanged(() => FormatInformation, formatInformation);
		}
	}

	public DataModelingUserMeasure()
	{
		base.FormatInformationProvider = new UserFormatInformationProvider();
		userFormatInformationProvider = (UserFormatInformationProvider)base.FormatInformationProvider;
	}

	internal DataModelingUserMeasure(DataModelingMeasureDescription description)
		: base(description, new UserFormatInformationProvider(description.FormatInformation))
	{
		userFormatInformationProvider = (UserFormatInformationProvider)base.FormatInformationProvider;
	}

	internal DataModelingUserMeasure(DataModelingMeasure sourceMeasure)
		: base(sourceMeasure.Name, sourceMeasure.Description, sourceMeasure.Table, sourceMeasure.Formula, sourceMeasure.IsPrivate, sourceMeasure.TableDetailsPosition, ((DataModelingUserMeasure)sourceMeasure).Annotations, sourceMeasure.MdxSupportMeasures, ((DataModelingUserMeasure)sourceMeasure).MdxSupportKpi, new UserFormatInformationProvider(sourceMeasure.FormatInformation), sourceMeasure.DisplayFolder)
	{
		userFormatInformationProvider = (UserFormatInformationProvider)base.FormatInformationProvider;
	}

	public virtual DataModelingUserMeasure Clone()
	{
		DataModelingUserMeasure dataModelingUserMeasure = new DataModelingUserMeasure();
		CopyTo(dataModelingUserMeasure);
		return dataModelingUserMeasure;
	}

	protected internal override string GetAnnotationTypeString()
	{
		return "User";
	}

	public override IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		return base.Translations.GetAllTranslations();
	}

	public override void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		collector.ParseDataModelingMeasure(this);
	}

	public override void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		base.Translations.WriteAllTranslations(translationFeed);
		Description = defaultDescription;
	}

	public override void WriteTranslationsToModel(ITranslationHolder holder)
	{
		holder.WriteDataModelingMeasure(this);
	}

	protected void CopyTo(DataModelingUserMeasure destMeasure)
	{
		destMeasure.Formula = Formula;
		destMeasure.FormatInformation = FormatInformation.Clone();
		destMeasure.Description = Description;
		destMeasure.IsPrivate = IsPrivate;
		destMeasure.Translations.CopyFrom(base.Translations);
	}

	internal static DataModelingMeasureDescription ReadAnnotations(AnnotationCollection annotations)
	{
		DataModelingMeasureDescription dataModelingMeasureDescription = new DataModelingMeasureDescription();
		dataModelingMeasureDescription.Name = annotations.GetText("FullName");
		dataModelingMeasureDescription.TableName = annotations.GetText("Table");
		DataModelingMeasureDescription dataModelingMeasureDescription2 = dataModelingMeasureDescription;
		if (string.IsNullOrEmpty(dataModelingMeasureDescription2.Name))
		{
			throw new Exception("measure name annotation is missing");
		}
		return dataModelingMeasureDescription2;
	}
}
