using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class NamedSetSetting : ICloneable, IDiffable
{
	private string expression;

	private bool isCustomFormula;

	[XmlAttribute]
	public string Expression
	{
		get
		{
			return expression;
		}
		set
		{
			expression = value;
		}
	}

	[XmlAttribute]
	public bool IsCustomFormula
	{
		get
		{
			return isCustomFormula;
		}
		set
		{
			isCustomFormula = value;
		}
	}

	public virtual object Clone()
	{
		NamedSetSetting namedSetSetting = new NamedSetSetting();
		namedSetSetting.CopyFrom(this);
		return namedSetSetting;
	}

	public virtual void CopyFrom(NamedSetSetting clone)
	{
		if (clone == null)
		{
			throw new ArgumentNullException("clone");
		}
		expression = clone.expression;
		isCustomFormula = clone.isCustomFormula;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is NamedSetSetting namedSetSetting))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("NamedSetSetting_Expression"), expression, namedSetSetting.expression);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("NamedSetSetting_IsCustomFormula"), isCustomFormula, namedSetSetting.isCustomFormula);
		return diffCollection;
	}

	public virtual void Validate()
	{
		if (Expression == null || Expression.Trim().Length == 0 || Expression.Length > Constants.LongTextLength)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidNamedSetSetting"), new object[2]
			{
				"Expression",
				GetType()
			});
			throw new BpmException(msg, ErrorCode.InvalidNamedSetSetting);
		}
	}

	public override string ToString()
	{
		return IsCustomFormula ? string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("NamedSetSetting_ItemIsCustomFormulaFormat"), new object[1] { Expression }) : Expression;
	}
}
