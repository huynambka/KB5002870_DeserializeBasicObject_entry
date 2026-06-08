using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSWhere
{
	internal enum OperatorType
	{
		And,
		Or,
		Equal,
		NotEqual,
		Greater,
		GreaterOrEqual,
		Less,
		LessOrEqual
	}

	private RDMSOpaqueExpression rdmsOpaqueExpression;

	private RDMSColumn column;

	private OperatorType oper;

	public RDMSColumn Column
	{
		get
		{
			return column;
		}
		set
		{
			column = value;
		}
	}

	internal OperatorType Operator
	{
		get
		{
			return oper;
		}
		set
		{
			oper = value;
		}
	}

	public RDMSOpaqueExpression RDMSOpaqueExpression
	{
		get
		{
			return rdmsOpaqueExpression;
		}
		set
		{
			rdmsOpaqueExpression = value;
		}
	}

	public RDMSWhere()
	{
	}

	public RDMSWhere(RDMSOpaqueExpression rdmsOpaqueExpression)
	{
		this.rdmsOpaqueExpression = rdmsOpaqueExpression;
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		if (rdmsOpaqueExpression != null)
		{
			return rdmsOpaqueExpression.GetXmlNode(xmlDoc);
		}
		string name = "";
		switch (oper)
		{
		case OperatorType.Equal:
			name = "Equal";
			break;
		case OperatorType.NotEqual:
			name = "NotEqual";
			break;
		case OperatorType.And:
			name = "And";
			break;
		case OperatorType.Greater:
			name = "Greater";
			break;
		case OperatorType.Less:
			name = "Less";
			break;
		case OperatorType.GreaterOrEqual:
			name = "GreaterOrEqual";
			break;
		case OperatorType.LessOrEqual:
			name = "LessOrEqual";
			break;
		}
		XmlNode xmlNode = xmlDoc.CreateElement(name);
		xmlNode.AppendChild(column.GetXmlNode(xmlDoc));
		return xmlNode;
	}
}
