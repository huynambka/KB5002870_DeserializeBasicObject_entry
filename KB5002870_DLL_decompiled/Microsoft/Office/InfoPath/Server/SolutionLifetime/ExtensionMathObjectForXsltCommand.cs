using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionMathObjectForXsltCommand
{
	private XsltContext _xsltContext;

	private XmlDocument _docContext;

	internal ExtensionMathObjectForXsltCommand(XmlDocument docContext, XsltContext xsltContext)
	{
		_xsltContext = xsltContext;
		_docContext = docContext;
	}

	public object avg(XPathNavigator[] nodes)
	{
		return AvgInternal(new XsltCommandArgumentNodeIterator(nodes), _docContext.CreateNavigator());
	}

	public object max(XPathNavigator[] nodes)
	{
		return MaxInternal(new XsltCommandArgumentNodeIterator(nodes), _docContext.CreateNavigator());
	}

	public object min(XPathNavigator[] nodes)
	{
		return MinInternal(new XsltCommandArgumentNodeIterator(nodes), _docContext.CreateNavigator());
	}

	public static object nz(XPathNavigator[] nodes)
	{
		return NzInternal(new XsltCommandArgumentNodeIterator(nodes));
	}

	public object eval(XPathNavigator[] nodes, string expression)
	{
		return EvalInternal(_xsltContext, new XsltCommandArgumentNodeIterator(nodes), expression);
	}

	internal static XPathNodeIterator AvgInternal(XPathNodeIterator nodeIterator, XPathNavigator docContext)
	{
		double num = 0.0;
		int num2 = 0;
		foreach (XPathNavigator item in nodeIterator)
		{
			string value = item.Value;
			if (!string.IsNullOrEmpty(value))
			{
				if (!double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
				{
					return MathFunctionIterator.CreateOnValue(double.NaN.ToString(CultureInfo.InvariantCulture), docContext);
				}
				num += result;
				num2++;
			}
		}
		if (num2 > 0)
		{
			return MathFunctionIterator.CreateOnValue((num / (double)num2).ToString(CultureInfo.InvariantCulture), docContext);
		}
		return MathFunctionIterator.CreateEmpty();
	}

	internal static XPathNodeIterator MaxInternal(XPathNodeIterator nodeIterator, XPathNavigator docContext)
	{
		double num = 0.0;
		int num2 = 0;
		foreach (XPathNavigator item in nodeIterator)
		{
			string value = item.Value;
			if (!string.IsNullOrEmpty(value))
			{
				if (!double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
				{
					return MathFunctionIterator.CreateOnValue(double.NaN.ToString(CultureInfo.InvariantCulture), docContext);
				}
				if (num2 == 0 || result > num)
				{
					num = result;
				}
				num2++;
			}
		}
		if (num2 > 0)
		{
			return MathFunctionIterator.CreateOnValue(num.ToString(CultureInfo.InvariantCulture), docContext);
		}
		return MathFunctionIterator.CreateEmpty();
	}

	internal static XPathNodeIterator MinInternal(XPathNodeIterator nodeIterator, XPathNavigator docContext)
	{
		double num = 0.0;
		int num2 = 0;
		foreach (XPathNavigator item in nodeIterator)
		{
			string value = item.Value;
			if (!string.IsNullOrEmpty(value))
			{
				if (!double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
				{
					return MathFunctionIterator.CreateOnValue(double.NaN.ToString(CultureInfo.InvariantCulture), docContext);
				}
				if (num2 == 0 || result < num)
				{
					num = result;
				}
				num2++;
			}
		}
		if (num2 > 0)
		{
			return MathFunctionIterator.CreateOnValue(num.ToString(CultureInfo.InvariantCulture), docContext);
		}
		return MathFunctionIterator.CreateEmpty();
	}

	internal static XPathNodeIterator NzInternal(XPathNodeIterator nodeIterator)
	{
		bool flag = false;
		foreach (XPathNavigator item in nodeIterator)
		{
			string value = item.Value;
			if (value.Length == 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			XmlElement xmlElement = xmlDocument.CreateElement("root");
			foreach (XPathNavigator item2 in nodeIterator)
			{
				string text = item2.Value;
				if (text.Length == 0)
				{
					text = "0";
				}
				XmlElement xmlElement2 = xmlDocument.CreateElement("item");
				xmlElement2.InnerText = text;
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement.CreateNavigator().Select("item");
		}
		return nodeIterator;
	}

	internal static XPathNodeIterator EvalInternal(XsltContext xsltContext, XPathNodeIterator nodeIterator, string expression)
	{
		XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		XmlElement xmlElement = xmlDocument.CreateElement("root");
		XPathExpression xPathExpression = xmlElement.CreateNavigator().Compile(expression);
		xPathExpression.SetContext(xsltContext);
		foreach (XPathNavigator item in nodeIterator)
		{
			string innerText = Calculations.CalculatedField.ConvertExecutionResultToString(item.Evaluate(xPathExpression));
			XmlElement xmlElement2 = xmlDocument.CreateElement("item");
			xmlElement2.InnerText = innerText;
			xmlElement.AppendChild(xmlElement2);
		}
		return xmlElement.CreateNavigator().Select("item");
	}
}
