using System;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class XPathTypedValueHost : XPathTypedValue
{
	private Document _document;

	private DataAdapter _documentAdapter;

	private string _xPath;

	private string _literal;

	private bool _allowEmptyLiteral;

	private bool _allowEmptyXPathResult;

	private bool _setThroughOM;

	public override string XPath
	{
		get
		{
			if (_xPath != null)
			{
				return _xPath;
			}
			if (_literal == null)
			{
				return string.Empty;
			}
			return _literal;
		}
		set
		{
			SetXPath(value);
			_setThroughOM = true;
		}
	}

	internal bool SetThroughOM => _setThroughOM;

	internal XPathTypedValueHost(Document document, DataAdapter documentAdapter, string value, string valueType, bool allowEmptyLiteral, bool allowEmptyXPathResult)
	{
		_document = document;
		_documentAdapter = documentAdapter;
		_allowEmptyLiteral = allowEmptyLiteral;
		_allowEmptyXPathResult = allowEmptyXPathResult;
		if (valueType == "expression")
		{
			SetXPath(value);
		}
		else if (valueType == "literal")
		{
			SetLiteral(value);
		}
		else
		{
			SetLiteral(string.Empty);
		}
	}

	internal XPathTypedValueHost(Document document, DataAdapter documentAdapter, TypedValue typedValue, bool allowEmptyLiteral, bool allowEmptyXPathResult)
	{
		_document = document;
		_documentAdapter = documentAdapter;
		_allowEmptyLiteral = allowEmptyLiteral;
		_allowEmptyXPathResult = allowEmptyXPathResult;
		if (typedValue.ValueType == "expression")
		{
			SetXPath(typedValue.Value);
		}
		else if (typedValue.ValueType == "literal")
		{
			SetLiteral(typedValue.Value);
		}
		else
		{
			SetLiteral(string.Empty);
		}
	}

	internal XPathTypedValueHost(EnhancedBinaryReader reader)
	{
		string text = reader.ReadStringOrNull();
		if (text != null)
		{
			SetLiteral(text);
		}
		string text2 = reader.ReadStringOrNull();
		if (text2 != null)
		{
			SetXPath(text2);
		}
		_allowEmptyLiteral = reader.ReadBoolean();
		_allowEmptyXPathResult = reader.ReadBoolean();
		_setThroughOM = reader.ReadBoolean();
	}

	private void SetLiteral(string literal)
	{
		_xPath = null;
		_literal = literal;
	}

	private void SetXPath(string xPath)
	{
		_xPath = xPath;
		_literal = null;
	}

	internal void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_literal);
		writer.WriteStringOrNull(_xPath);
		writer.Write(_allowEmptyLiteral);
		writer.Write(_allowEmptyXPathResult);
		writer.Write(_setThroughOM);
	}

	internal void FinishDeserialization(Document document, DataAdapter documentAdapter)
	{
		_document = document;
		_documentAdapter = documentAdapter;
	}

	private string EvaluateXPath(string xPath, bool selectSingleNode, out bool xPathEmptyResult)
	{
		xPathEmptyResult = false;
		XmlNamespaceManager xsfBasedNamespaceManager = _document.Solution.XPathManager.XsfBasedNamespaceManager;
		XPathNavigator xPathNavigator = _document.MainXml.CreateNavigator().SelectSingleNode("/*");
		object obj = null;
		ParsedXPath parsedXPath = null;
		try
		{
			XPathExpression xPathExpression = xPathNavigator.Compile(xPath);
			xPathExpression.SetContext(xsfBasedNamespaceManager);
			parsedXPath = new ParsedXPath(xPathExpression, xsfBasedNamespaceManager, null);
			obj = xPathNavigator.Evaluate(parsedXPath.GetExpression(xPathNavigator, ProcessorObject.ExecutionMode.Calculations));
		}
		catch (Microsoft.Office.InfoPath.Server.XPath.XPathException innerException)
		{
			throw new DataAdapterException(_documentAdapter.SolutionAdapter, DataAdapterExceptionType.UserReadable, innerException, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitXpathInvalid, xPath);
		}
		string text = null;
		switch (parsedXPath.ExpressionClone.ReturnType)
		{
		case XPathResultType.Number:
		case XPathResultType.String:
		case XPathResultType.Boolean:
			text = obj.ToString();
			break;
		case XPathResultType.NodeSet:
		{
			XPathNodeIterator xPathNodeIterator = (XPathNodeIterator)obj;
			StringBuilder stringBuilder = new StringBuilder();
			while (xPathNodeIterator.MoveNext())
			{
				stringBuilder.Append(xPathNodeIterator.Current.Value);
				if (selectSingleNode)
				{
					break;
				}
			}
			text = stringBuilder.ToString();
			break;
		}
		}
		if (text == null || text.Length == 0)
		{
			xPathEmptyResult = true;
			if (!_allowEmptyXPathResult)
			{
				throw new DataAdapterException(_documentAdapter.SolutionAdapter, DataAdapterExceptionType.UserReadable, null, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitXpathNoMatch, xPath);
			}
		}
		return text;
	}

	public override string Evaluate()
	{
		string evaluatedXPath = null;
		OMExceptionManager.ExecuteOMCallWithExceptions(delegate
		{
			evaluatedXPath = EvaluateInternal(out var _);
		}, XPathExceptionFilter);
		if (evaluatedXPath == null)
		{
			return string.Empty;
		}
		return evaluatedXPath;
	}

	internal string EvaluateInternal(out bool xPathEmptyResult)
	{
		xPathEmptyResult = false;
		if (_xPath != null)
		{
			return EvaluateXPath(_xPath, selectSingleNode: false, out xPathEmptyResult);
		}
		if (_literal != null)
		{
			return _literal;
		}
		return string.Empty;
	}

	internal string EvaluateSingleNode()
	{
		bool xPathEmptyResult;
		if (_xPath != null)
		{
			return EvaluateXPath(_xPath, selectSingleNode: true, out xPathEmptyResult);
		}
		if (_literal != null)
		{
			return _literal;
		}
		return string.Empty;
	}

	public override void SetStringValue(string newVal)
	{
		if (!_allowEmptyLiteral && string.IsNullOrEmpty(newVal))
		{
			throw new InvalidOperationException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSharePointSubmitFileNameEmptyOrWhiteSpace));
		}
		SetLiteral(newVal);
		_setThroughOM = true;
	}

	private static ExceptionFilterResult XPathExceptionFilter(Exception e, out Exception newException)
	{
		if (e is System.Xml.XPath.XPathException)
		{
			newException = null;
			return ExceptionFilterResult.Rethrow;
		}
		return OMExceptionManager.DefaultExceptionFilter(e, out newException);
	}
}
