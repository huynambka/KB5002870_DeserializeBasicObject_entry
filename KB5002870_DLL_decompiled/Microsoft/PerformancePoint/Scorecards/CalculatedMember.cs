using System;
using System.Globalization;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class CalculatedMember : Member
{
	private string _expression = string.Empty;

	[XmlAttribute]
	public string Expression
	{
		get
		{
			return _expression;
		}
		set
		{
			_expression = value;
		}
	}

	public CalculatedMember()
	{
	}

	public CalculatedMember(string expression)
	{
		_expression = expression;
	}

	public override object Clone()
	{
		CalculatedMember calculatedMember = new CalculatedMember();
		calculatedMember.CopyFrom(this);
		return calculatedMember;
	}

	protected override void CopyFrom(Member element)
	{
		base.CopyFrom(element);
		if (element is CalculatedMember calculatedMember)
		{
			_expression = calculatedMember.Expression;
		}
	}

	public override string ToString()
	{
		return _expression;
	}

	public override void SerializeToXml(XmlTextWriter writer)
	{
		if (writer != null && base.UniqueName != null)
		{
			writer.WriteStartElement("msf");
			writer.WriteAttributeString("UniqueName", null, base.UniqueName);
			writer.WriteAttributeString("Caption", null, base.Caption);
			writer.WriteAttributeString("DimensionName", null, base.DimensionName);
			writer.WriteAttributeString("DimensionUniqueName", null, base.DimensionUniqueName);
			writer.WriteAttributeString("MemberType", null, base.MemberType.ToString());
			writer.WriteAttributeString("Expression", null, Expression);
			if (MemberType.Operation == base.MemberType && base.MemberOperation != null)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(MemberOperation));
				xmlSerializer.Serialize(writer, base.MemberOperation);
			}
			writer.WriteEndElement();
		}
	}

	public override void Validate()
	{
		base.Validate();
		if (Expression != null && Expression.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidMember", Helper.GetCurrentUICulture()), new object[2] { "DisplayName", base.UniqueName }), ErrorCode.InvalidMember);
		}
	}

	public string GetClause()
	{
		return string.Format(CultureInfo.InvariantCulture, "MEMBER {0} as " + ((string.Compare(Expression, Constants.NullExpression, StringComparison.OrdinalIgnoreCase) == 0) ? (Constants.NullExpression + " ") : "'AGGREGATE({1})'"), new object[2] { base.UniqueName, Expression });
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is CalculatedMember calculatedMember))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(calculatedMember);
		Helper.CheckDiff(diffCollection, Helper.GetString("Member_Expression", Helper.GetCurrentUICulture()), Expression, calculatedMember.Expression);
		return diffCollection;
	}
}
