using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class Operand : AstNode
{
	private XPathResultType type;

	private object val;

	public override AstType Type => AstType.ConstantOperand;

	public override XPathResultType ReturnType => type;

	public object OperandValue
	{
		get
		{
			return val;
		}
		set
		{
			val = value;
		}
	}

	public Operand(string val)
	{
		type = XPathResultType.String;
		this.val = val;
	}

	public Operand(double val)
	{
		type = XPathResultType.Number;
		this.val = val;
	}

	public Operand(bool val)
	{
		type = XPathResultType.Boolean;
		this.val = val;
	}

	internal override AstNode Clone()
	{
		return ReturnType switch
		{
			XPathResultType.String => new Operand((string)OperandValue), 
			XPathResultType.Number => new Operand((double)OperandValue), 
			XPathResultType.Boolean => new Operand((bool)OperandValue), 
			_ => null, 
		};
	}

	internal void FixUpForXsltCommand(XmlNamespaceManager namespaceManager)
	{
		XPathResultType returnType = ReturnType;
		if (returnType != XPathResultType.String)
		{
			return;
		}
		string[] array = ((string)OperandValue).Split(':');
		if (array.Length == 2)
		{
			string text = array[0];
			string nameToFixUp = array[1];
			string text2 = namespaceManager.LookupNamespace(text);
			if (text2 != null && (ExtensionObjects.ExtensionFunctions.ContainsKey(text2) || text2 == "http://schemas.microsoft.com/office/infopath/2003/xslt/formatting"))
			{
				OperandValue = text + ":" + XslXPathFixUpVisitor.FixUpNameForXsltCommand(nameToFixUp);
			}
		}
	}
}
