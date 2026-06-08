using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlType(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
public sealed class ExpressionBinding : Binding
{
	private string expression = string.Empty;

	private string overrideDimensionId;

	private string overrideAttributeId;

	[XmlElement(IsNullable = false)]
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

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	public string OverrideDimensionID
	{
		get
		{
			if (string.IsNullOrEmpty(overrideDimensionId))
			{
				return null;
			}
			return overrideDimensionId;
		}
		set
		{
			overrideDimensionId = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	public string OverrideAttributeID
	{
		get
		{
			if (string.IsNullOrEmpty(overrideAttributeId))
			{
				return null;
			}
			return overrideAttributeId;
		}
		set
		{
			overrideAttributeId = value;
		}
	}

	public ExpressionBinding()
	{
	}

	public ExpressionBinding(string expression)
	{
		this.expression = expression;
	}

	public ExpressionBinding(string expression, string overrideDimensionId, string overrideAttributeId)
	{
		this.expression = expression;
		this.overrideDimensionId = overrideDimensionId;
		this.overrideAttributeId = overrideAttributeId;
	}

	public override Binding Clone()
	{
		return new ExpressionBinding(Expression, OverrideDimensionID, OverrideAttributeID);
	}
}
