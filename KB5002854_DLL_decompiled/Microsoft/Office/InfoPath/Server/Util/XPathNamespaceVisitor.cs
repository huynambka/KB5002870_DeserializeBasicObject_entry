using System.Globalization;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class XPathNamespaceVisitor : XPathVisitor
{
	private XmlNamespaceManager _dynamicNamespaceManager;

	private XmlNamespaceManager _currentNamespaceManager;

	private int _currentNamespaceCount;

	private bool _changedXPath;

	private Solution _solution;

	internal bool ChangedXPath => _changedXPath;

	internal int CurrentNamespaceCount => _currentNamespaceCount;

	internal XPathNamespaceVisitor(XmlNamespaceManager dynamicNamespaceManager, XmlNamespaceManager currentNamespaceManager, int currentNamespaceCount, Solution solution)
	{
		_dynamicNamespaceManager = dynamicNamespaceManager;
		_currentNamespaceManager = currentNamespaceManager;
		_currentNamespaceCount = currentNamespaceCount;
		_solution = solution;
	}

	internal string ProcessPrefix(string prefix)
	{
		if (string.IsNullOrEmpty(prefix))
		{
			return string.Empty;
		}
		string text = string.Empty;
		string text2 = _currentNamespaceManager.LookupNamespace(prefix);
		string text3 = _dynamicNamespaceManager.LookupPrefix(text2);
		string text4 = _dynamicNamespaceManager.LookupNamespace(prefix);
		if (text2 == null)
		{
			throw new InfoPathException(string.Format(CultureInfo.CurrentCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlUndeclaredPrefix), new object[1] { prefix }));
		}
		if (text3 == null)
		{
			if (text4 == null)
			{
				_dynamicNamespaceManager.AddNamespace(prefix, text2);
			}
			else
			{
				do
				{
					_currentNamespaceCount++;
					text = string.Format(CultureInfo.InvariantCulture, "ns{0}", new object[1] { _currentNamespaceCount });
				}
				while (_dynamicNamespaceManager.LookupNamespace(text) != null);
				_dynamicNamespaceManager.AddNamespace(text, text2);
			}
		}
		else if (!(text3 == prefix))
		{
			text = text3;
		}
		return text;
	}

	internal override void VisitAxis(Axis axis, AstNode followingContext)
	{
		string text = ProcessPrefix(axis.Prefix);
		if (!string.IsNullOrEmpty(text))
		{
			axis.Prefix = text;
			_changedXPath = true;
		}
		base.VisitAxis(axis, followingContext);
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		string text = ProcessPrefix(function.Prefix);
		if (!string.IsNullOrEmpty(text))
		{
			function.Prefix = text;
			_changedXPath = true;
		}
		if (!FunctionSupportedOnServer(function, out var extensionFunction))
		{
			throw new XPathException();
		}
		if (extensionFunction != null && extensionFunction.IsExpensiveToInitialize)
		{
			_solution.ExtensionFunctionWithExpensiveLookupExists = true;
		}
		base.VisitFunction(function, followingContext);
	}

	private bool FunctionSupportedOnServer(Function function, out ExtensionFunction extensionFunction)
	{
		extensionFunction = null;
		if (function.TypeOfFunction == Function.FunctionType.FuncUserDefined)
		{
			string text = _currentNamespaceManager.LookupNamespace(function.Prefix);
			if (text != null)
			{
				extensionFunction = ExtensionObjects.FindExtentionFunction(text, function.Name);
				if (extensionFunction != null)
				{
					return true;
				}
			}
			return false;
		}
		if (function.TypeOfFunction == Function.FunctionType.FuncID || function.TypeOfFunction == Function.FunctionType.FuncLast)
		{
			return false;
		}
		return true;
	}

	internal override void VisitFilter(Filter filter, AstNode followingContext)
	{
		_ = filter.Condition.ReturnType;
	}

	internal override void VisitVariable(Variable variable)
	{
	}
}
