using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ConstantParseInfo
{
	private readonly string constantValue;

	private readonly Operation operation;

	public Operation Operation => operation;

	public string ConstantValue => constantValue;

	public ConstantParseInfo(Operation tokenType)
	{
		operation = tokenType;
	}

	public ConstantParseInfo(string constantValue)
		: this(constantValue, ConstantParseType.GeneralConstantType)
	{
		operation = (Operation)0;
	}

	public ConstantParseInfo(string constantValue, ConstantParseType parseInfoType)
	{
		operation = (Operation)0;
		this.constantValue = constantValue;
	}

	public static bool operator ==(ConstantParseInfo constant1, ConstantParseInfo constant2)
	{
		return constant1.Equals(constant2);
	}

	public static bool operator !=(ConstantParseInfo constant1, ConstantParseInfo constant2)
	{
		return !constant1.Equals(constant2);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		ConstantParseInfo constantParseInfo = obj as ConstantParseInfo;
		if (constantParseInfo != null)
		{
			return Equals(constantParseInfo);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return 101 * constantValue.GetHashCode() + operation.GetHashCode();
	}

	public bool Equals(ConstantParseInfo constantInfo)
	{
		if (constantValue == constantInfo.constantValue)
		{
			return operation == constantInfo.operation;
		}
		return false;
	}

	public virtual object Evaluate()
	{
		if (ConstantValue.Equals("null"))
		{
			return null;
		}
		return int.Parse(ConstantValue, CultureInfo.InvariantCulture);
	}
}
