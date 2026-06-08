using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class AjaxMinMapMethodEntry
{
	public const string NodeName = "Function";

	public const string ObfuscatedNameNodeName = "ObfuscatedName";

	public const string StartColumnAttributeName = "StartColumn";

	public const string StartLineNumberAttributeName = "StartLineNumber";

	public const string EndColumnAttributeName = "EndColumn";

	public const string EndLineNumberAttributeName = "EndLineNumber";

	private readonly string[] _requiredAttributes = new string[4] { "StartColumn", "StartLineNumber", "EndColumn", "EndLineNumber" };

	private readonly string _logPrefix;

	private int _startColumn;

	private int _startLineNumber;

	private int _endColumn;

	private int _endLineNumber;

	private List<string> _obfuscatedNames;

	public IReadOnlyList<string> ObfuscatedNames
	{
		get
		{
			if (_obfuscatedNames != null)
			{
				return _obfuscatedNames.AsReadOnly();
			}
			return null;
		}
	}

	public AjaxMinMapMethodEntry(string logPrefix)
	{
		_logPrefix = logPrefix;
	}

	public bool ContainsPosition(int lineNumber, int column)
	{
		if (IsPositionLowerOrEqualsTo(_startLineNumber, _startColumn, lineNumber, column))
		{
			return IsPositionLowerOrEqualsTo(lineNumber, column, _endLineNumber, _endColumn);
		}
		return false;
	}

	public bool TryParseFromXmlNode(XmlNode node)
	{
		if (node.ValidateElementNode(_logPrefix, "Function", _requiredAttributes) && TryParseIntAttribute(node, "StartColumn", out _startColumn) && TryParseIntAttribute(node, "StartLineNumber", out _startLineNumber) && TryParseIntAttribute(node, "EndColumn", out _endColumn) && TryParseIntAttribute(node, "EndLineNumber", out _endLineNumber) && ValidateBounds())
		{
			return TryParseObfuscatedNames(node);
		}
		return false;
	}

	private bool ValidateBounds()
	{
		if (!IsPositionLowerOrEqualsTo(_startLineNumber, _startColumn, _endLineNumber, _endColumn))
		{
			Log.ShipAssertTag(6099677u, (LogCategory)385, false, "[{0}] Invalid function bounds. [StartLineNumber: {1}] [StartColumn: {2}] [EndLineNumber: {3}] [EndColumn: {4}]", _logPrefix, _startLineNumber, _startColumn, _endLineNumber, _endColumn);
			return false;
		}
		return true;
	}

	private static bool IsPositionLowerOrEqualsTo(int leftLineNumber, int leftColumn, int rightLineNumber, int rightColumn)
	{
		if (leftLineNumber >= rightLineNumber)
		{
			if (rightLineNumber == leftLineNumber)
			{
				return leftColumn <= rightColumn;
			}
			return false;
		}
		return true;
	}

	private bool TryParseIntAttribute(XmlNode node, string attributeName, out int parsedInt)
	{
		if (!int.TryParse(node.Attributes[attributeName].Value, out parsedInt))
		{
			Log.ShipAssertTag(6099678u, (LogCategory)385, false, "[{0}] Couldn't parse {1}. [Value: {2}]", _logPrefix, attributeName, node.Attributes[attributeName].Value);
			return false;
		}
		return true;
	}

	private bool TryParseObfuscatedNames(XmlNode node)
	{
		_obfuscatedNames = new List<string>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.ValidateElementNode(_logPrefix, "ObfuscatedName") && childNode.ChildNodes.Count == 1 && childNode.FirstChild.NodeType == XmlNodeType.Text && !string.IsNullOrEmpty(childNode.FirstChild.Value))
			{
				_obfuscatedNames.Add(childNode.FirstChild.Value);
			}
		}
		return _obfuscatedNames.Count > 0;
	}
}
