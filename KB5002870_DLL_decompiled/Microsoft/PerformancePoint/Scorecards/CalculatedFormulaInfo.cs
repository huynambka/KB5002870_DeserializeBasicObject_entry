using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class CalculatedFormulaInfo : IEquatable<CalculatedFormulaInfo>, IDiffable
{
	private string formula = "";

	private AliasInfoCollection aliasInfoCollection = new AliasInfoCollection();

	[XmlAttribute]
	public string Formula
	{
		get
		{
			return formula;
		}
		set
		{
			formula = value;
		}
	}

	[XmlArray]
	public virtual AliasInfoCollection AliasInfoCollection
	{
		get
		{
			return aliasInfoCollection;
		}
		set
		{
			aliasInfoCollection = value;
		}
	}

	public CalculatedFormulaInfo Clone()
	{
		CalculatedFormulaInfo calculatedFormulaInfo = new CalculatedFormulaInfo();
		calculatedFormulaInfo.CopyFrom(this);
		return calculatedFormulaInfo;
	}

	public virtual void CopyFrom(CalculatedFormulaInfo formulaInfo)
	{
		if (formulaInfo == null)
		{
			throw new ArgumentNullException("formulaInfo");
		}
		Formula = formulaInfo.Formula;
		AliasInfoCollection = formulaInfo.AliasInfoCollection.Clone();
	}

	public virtual void Validate()
	{
		foreach (AliasInfo item in aliasInfoCollection)
		{
			item.Validate();
		}
		Helper.ValidateStringFieldLength(formula, "Formula", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidCalculationFormula", Helper.GetCurrentUICulture()), ErrorCode.InvalidAliasName, Constants.TextLength);
	}

	public bool Equals(CalculatedFormulaInfo other)
	{
		if (other != null && string.Compare(other.Formula, Formula, StringComparison.CurrentCultureIgnoreCase) == 0 && AliasInfoCollection.Equals(other.AliasInfoCollection))
		{
			return true;
		}
		return false;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (oldValue == null)
		{
			oldValue = new CalculatedFormulaInfo();
		}
		CalculatedFormulaInfo calculatedFormulaInfo = oldValue as CalculatedFormulaInfo;
		DiffCollection diffCollection = new DiffCollection();
		if (calculatedFormulaInfo == null)
		{
			throw new NotSupportedException();
		}
		diffCollection.AddRange(AliasInfoCollection.Diff(calculatedFormulaInfo.AliasInfoCollection));
		Helper.CheckDiff(diffCollection, Helper.GetString("CalulatedFormulaInfo_Formula", Helper.GetCurrentUICulture()), Formula, calculatedFormulaInfo.Formula);
		return diffCollection;
	}
}
