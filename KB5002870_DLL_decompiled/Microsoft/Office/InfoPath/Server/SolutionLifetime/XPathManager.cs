using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XPathManager : ISolutionComponent, IBinarySerializable
{
	internal enum StaticXPath
	{
		Self,
		Root,
		True
	}

	private XPathNavigator _xPathNavigator;

	private XmlNamespaceManager _dynamicNamespaceManager;

	private XmlNamespaceManager _xsfBasedNamespaceManager;

	private Solution _solution;

	private int _currentToken;

	private int _currentNamespaceCount;

	private Dictionary<int, ParsedXPath> _tokenToXPathExpressionMap;

	internal XmlNamespaceManager XsfBasedNamespaceManager => _xsfBasedNamespaceManager;

	internal XPathManager(Solution solution)
	{
		NameTable table = ((solution != null) ? solution.NameTable : new NameTable());
		_tokenToXPathExpressionMap = new Dictionary<int, ParsedXPath>();
		_xPathNavigator = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput).CreateNavigator();
		_dynamicNamespaceManager = new ProcessorObject(table);
		_xsfBasedNamespaceManager = new ProcessorObject(table);
		_solution = solution;
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		foreach (KeyValuePair<string, string> item in documentClassNode.GetNamespacesInScope(XmlNamespaceScope.All))
		{
			_dynamicNamespaceManager.AddNamespace(item.Key, item.Value);
			_xsfBasedNamespaceManager.AddNamespace(item.Key, item.Value);
		}
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal ParsedXPath DeserializeParsedXPathFromToken(int token)
	{
		return _tokenToXPathExpressionMap[token];
	}

	internal ParsedXPath CreateXPath(string xPath, XmlNamespaceManager xmlNamespaceManager, ConverterLogId messageId, ConverterLogLocation logLocation)
	{
		ParsedXPath parsedXPath = null;
		try
		{
			return CreateXPath(xPath, xmlNamespaceManager);
		}
		catch (Exception ex)
		{
			if (ex is ConverterException)
			{
				throw;
			}
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			if (messageId != ConverterLogId.ConverterInvalidXPath)
			{
				_solution.ConverterLog.Add(messageId, logLocation, xPath);
			}
			else
			{
				_solution.ConverterLog.Add(messageId, logLocation, xPath, ex.Message);
			}
			Exception innerException = new Microsoft.Office.InfoPath.Server.XPath.XPathException(ex.Message);
			throw new ConverterException(_solution.ConverterLog, ex.Message, innerException);
		}
	}

	internal ParsedXPath CreateXPath(StaticXPath staticXPath)
	{
		return staticXPath switch
		{
			StaticXPath.Self => CreateXPathWithoutPrefixes("."), 
			StaticXPath.Root => CreateXPathWithoutPrefixes("/"), 
			StaticXPath.True => CreateXPathWithoutPrefixes("true()"), 
			_ => throw new ArgumentException(string.Empty, "staticXPath"), 
		};
	}

	private ParsedXPath CreateXPath(string xPath, XmlNamespaceManager xmlNamespaceManager)
	{
		ParsedXPath parsedXPath = ParseAndFixupXPath(xPath, xmlNamespaceManager);
		foreach (KeyValuePair<int, ParsedXPath> item in _tokenToXPathExpressionMap)
		{
			if (string.Compare(item.Value.ExpressionString, parsedXPath.ExpressionString, StringComparison.Ordinal) != 0)
			{
				continue;
			}
			bool flag = true;
			foreach (string item2 in xmlNamespaceManager)
			{
				string strA = item.Value.NamespaceManager.LookupPrefix(item2);
				string strB = xmlNamespaceManager.LookupPrefix(item2);
				if (string.Compare(strA, strB, StringComparison.Ordinal) != 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return item.Value;
			}
		}
		_currentToken++;
		_tokenToXPathExpressionMap.Add(_currentToken, parsedXPath);
		parsedXPath.Token = _currentToken;
		return parsedXPath;
	}

	internal void RegisterXPath(ParsedXPath xPath)
	{
		_currentToken++;
		_tokenToXPathExpressionMap.Add(_currentToken, xPath);
		xPath.Token = _currentToken;
	}

	private ParsedXPath CreateXPathWithoutPrefixes(string xPath)
	{
		return CreateXPath(xPath, _dynamicNamespaceManager);
	}

	internal static XmlNamespaceManager GetNamespaceManagerFromNavigator(XPathNavigator navigatorWithNamespaceScope)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		foreach (KeyValuePair<string, string> item in navigatorWithNamespaceScope.GetNamespacesInScope(XmlNamespaceScope.All))
		{
			xmlNamespaceManager.AddNamespace(item.Key, item.Value);
		}
		return xmlNamespaceManager;
	}

	internal string GetNamespaceForPrefix(string prefix)
	{
		return _dynamicNamespaceManager.LookupNamespace(prefix);
	}

	private ParsedXPath ParseAndFixupXPath(string xPath, XmlNamespaceManager xmlNamespaceManager)
	{
		AstNode astNode = null;
		try
		{
			astNode = XPathParser.ParseXPathExpresion(xPath);
		}
		catch (XPathRecursiveDepthException)
		{
			ULS.SendTraceTag(1831954804u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Encountered an XPath that was too complex to parse: {0}", xPath);
			throw;
		}
		catch (Microsoft.Office.InfoPath.Server.XPath.XPathException ex2)
		{
			ULS.SendTraceTag(1831954805u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Encountered an invalid XPath: {0}, {1}", xPath, ex2.Message);
			throw;
		}
		XPathNamespaceVisitor xPathNamespaceVisitor = new XPathNamespaceVisitor(_dynamicNamespaceManager, xmlNamespaceManager, _currentNamespaceCount, _solution);
		SystemXmlEnumMixupVisitor systemXmlEnumMixupVisitor = new SystemXmlEnumMixupVisitor();
		try
		{
			xPathNamespaceVisitor.VisitAstNode(astNode);
			_currentNamespaceCount = xPathNamespaceVisitor.CurrentNamespaceCount;
			systemXmlEnumMixupVisitor.VisitAstNode(astNode);
		}
		catch (XPathRecursiveDepthException)
		{
			ULS.SendTraceTag(1831954806u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Encountered an XPath that was too complex to parse: {0}", xPath);
			throw;
		}
		XPathExpression xPathExpression = _xPathNavigator.Compile((xPathNamespaceVisitor.ChangedXPath || systemXmlEnumMixupVisitor.ShouldReprintXPath) ? XPathPrintVisitor.Print(astNode) : xPath);
		xPathExpression.SetContext(_dynamicNamespaceManager);
		return new ParsedXPath(xPathExpression, _dynamicNamespaceManager, astNode);
	}

	internal ProcessorObject CloneProcessorObject()
	{
		return ((ProcessorObject)_dynamicNamespaceManager).Clone();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		XmlNamespaceManagerSerializer.Serialize(_dynamicNamespaceManager, writer);
		XmlNamespaceManagerSerializer.Serialize(_xsfBasedNamespaceManager, writer);
		writer.WriteObjectMap(_tokenToXPathExpressionMap);
		writer.Write(_currentToken);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_dynamicNamespaceManager = new ProcessorObject(_solution.NameTable);
		XmlNamespaceManagerSerializer.Deserialize(_dynamicNamespaceManager, reader);
		_xsfBasedNamespaceManager = new ProcessorObject(_solution.NameTable);
		XmlNamespaceManagerSerializer.Deserialize(_xsfBasedNamespaceManager, reader);
		reader.ReadObjectMap(_tokenToXPathExpressionMap, delegate(EnhancedBinaryReader innerReader, out ParsedXPath newObject)
		{
			newObject = new ParsedXPath(null, _dynamicNamespaceManager, null);
			newObject.Deserialize(reader, _xPathNavigator);
		});
		_currentToken = reader.ReadInt32();
	}

	internal void RemoveNonDeserializedXPaths()
	{
		List<ParsedXPath> list = new List<ParsedXPath>(_tokenToXPathExpressionMap.Count / 2);
		foreach (KeyValuePair<int, ParsedXPath> item in _tokenToXPathExpressionMap)
		{
			if (!item.Value.WasDeserialized)
			{
				list.Add(item.Value);
			}
		}
		foreach (ParsedXPath item2 in list)
		{
			_tokenToXPathExpressionMap.Remove(item2.Token);
		}
	}

	internal int Complexity()
	{
		return _tokenToXPathExpressionMap.Count;
	}
}
