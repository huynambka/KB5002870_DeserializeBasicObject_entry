using System;
using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ConditionalFormattingCollection : IBinarySerializable
{
	private ParsedXPath _condition;

	private string _formatting;

	private bool _disable;

	private bool _visibility;

	private BaseControl _baseControl;

	private Solution _solution;

	private int _formattingIndex;

	private string _disableXmlToEdit;

	internal string Formatting => _formatting;

	internal int FormattingIndex
	{
		get
		{
			return _formattingIndex;
		}
		set
		{
			_formattingIndex = value;
		}
	}

	internal string DisableXmlToEdit
	{
		get
		{
			return _disableXmlToEdit;
		}
		set
		{
			_disableXmlToEdit = value;
		}
	}

	internal BaseControl BaseControl
	{
		get
		{
			return _baseControl;
		}
		set
		{
			_baseControl = value;
		}
	}

	internal ParsedXPath Condition => _condition;

	internal bool Disable => _disable;

	internal bool Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
		}
	}

	internal Solution Solution => _solution;

	public ConditionalFormattingCollection(ParsedXPath condition, string formatting, bool disable, string disableXmlToEdit, BaseControl control, Solution solution, int formattingIndex)
	{
		_condition = condition;
		_formatting = control.FormatStylesToOverrideSPDefaultCss(formatting);
		_disable = disable;
		_disableXmlToEdit = disableXmlToEdit;
		_baseControl = control;
		_formattingIndex = formattingIndex;
		_solution = solution;
		string text = "";
		if (formatting != null)
		{
			text = _formatting;
		}
		if (text.Contains("FONT-WEIGHT: bold"))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMBOLD);
		}
		if (text.Contains("FONT-STYLE: italic"))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMITALIC);
		}
		if (text.Contains("TEXT-DECORATION: underline"))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMUNDERLINE);
		}
		if (text.Contains("TEXT-DECORATION: line-through"))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMSTRIKETHROUGH);
		}
		if (disable)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMDISABLED);
		}
		if (text.Contains("DISPLAY: none"))
		{
			_visibility = true;
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMHIDE);
		}
		if (text.Contains("BACKGROUND-COLOR:"))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMBGCOLOR);
		}
		if (text.StartsWith("COLOR:", StringComparison.Ordinal) || text.Contains("; COLOR:"))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMFGCOLOR);
		}
	}

	internal ConditionalFormattingCollection(EnhancedBinaryReader reader, Solution solution)
	{
		_condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		_disable = reader.ReadBoolean();
		_visibility = reader.ReadBoolean();
		_formatting = reader.ReadStringOrNull();
		_formattingIndex = reader.ReadInt32();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		writer.Write(_disable);
		writer.Write(_visibility);
		writer.WriteStringOrNull(_formatting);
		writer.Write(_formattingIndex);
	}

	internal static bool UpdateConditionalFormatting(ParsedXPath condition, bool conditionalDisability, List<ConditionalFormattingCollection> list, int itemNum, bool replicateRichClientBug, bool allowDuplicates)
	{
		bool result = false;
		int num = 0;
		foreach (ConditionalFormattingCollection item in list)
		{
			if (condition.ExpressionString == item._condition.ExpressionString && num == itemNum)
			{
				item.UpdateConditionalFormatting(conditionalDisability);
				if (!allowDuplicates)
				{
					result = true;
				}
			}
			num++;
			if (replicateRichClientBug && num > itemNum)
			{
				break;
			}
		}
		return result;
	}

	internal static bool EvaluateExpression(XPathNavigator liveTarget, ConditionalFormattingCollection collection)
	{
		return DeclarativeValidation.EvaluateCondition(liveTarget, collection.Condition.GetExpression(liveTarget, ProcessorObject.ExecutionMode.Xsl));
	}

	internal ConditionalFormattingCollection LightCopy()
	{
		ConditionalFormattingCollection conditionalFormattingCollection = new ConditionalFormattingCollection(_condition, _formatting, _disable, _disableXmlToEdit, _baseControl, _solution, _formattingIndex);
		conditionalFormattingCollection.Visibility = _visibility;
		return conditionalFormattingCollection;
	}

	internal void UpdateConditionalFormatting(bool conditionalDisable)
	{
		_disable = conditionalDisable;
		if (conditionalDisable)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONDFORMDISABLED);
		}
	}

	internal static bool AddConditionalFormattingToList(List<ConditionalFormattingCollection> list, ConditionalFormattingCollection container, bool AllowDuplicates)
	{
		if (!AllowDuplicates)
		{
			foreach (ConditionalFormattingCollection item in list)
			{
				if (item._condition.ExpressionString == container._condition.ExpressionString)
				{
					return false;
				}
			}
		}
		list.Add(container);
		return true;
	}

	internal bool ViewIsImmutableForFirstRequest()
	{
		return _condition.IsImmutable;
	}
}
