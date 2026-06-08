using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class MultiSelectListBoxCollection : CollectionControl
{
	private const string TemplateName = "MultiSelectListBoxCollection_Template";

	private const string MSLBCollectionPrintTemplateName = "MultiSelectListBoxCollectionPrint_Template";

	private const string MSLBPopulatedItemTemplateName = "MultiSelectListBoxPopulatedItem_Template";

	private const string MSLBPopulatedItemPrintTemplateName = "MultiSelectListBoxPopulatedItemPrint_Template";

	private const string MSLBCustomPlaceholderTemplateName = "MultiSelectListBoxCustomPlaceholder_Template";

	internal static ControlManifest MultiSelectListBoxCollectionControlManifest = ControlManifest.GetControlManifest("MultiSelectListBoxCollection");

	private ControlField<bool> _isDynamic;

	private ControlField<bool> _isUnique;

	private ControlField<bool> _allowCustom;

	private ControlField<List<string>> _values;

	private ControlField<List<string>> _displayValues;

	private ControlField<ParsedXPath> _contentXPath;

	private ControlField<ParsedXPath> _valueXPath;

	private ControlField<ParsedXPath> _displayXPath;

	private ControlField<ParsedXPath> _parentXPath;

	private ControlField<string> _prefix;

	private ControlField<string> _localName;

	private ControlField<ViewPath> _contentViewPath;

	private ControlField<ViewPath> _valueViewPath;

	private ControlField<ViewPath> _displayViewPath;

	private ControlField<ViewPath> _dataViewPath;

	private ControlField<MultiSelectListBoxItem> _mslbItem;

	private ControlField<bool> _selectionRequired;

	internal override ControlManifest ControlManifest => MultiSelectListBoxCollectionControlManifest;

	private bool IsDynamic
	{
		get
		{
			return _isDynamic.Get();
		}
		set
		{
			_isDynamic.Set(value);
		}
	}

	internal bool IsUnique
	{
		get
		{
			return _isUnique.Get();
		}
		set
		{
			_isUnique.Set(value);
		}
	}

	private bool AllowCustom
	{
		get
		{
			return _allowCustom.Get();
		}
		set
		{
			_allowCustom.Set(value);
		}
	}

	private List<string> Values
	{
		get
		{
			return _values.Get();
		}
		set
		{
			_values.Set(value);
		}
	}

	private List<string> DisplayValues
	{
		get
		{
			return _displayValues.Get();
		}
		set
		{
			_displayValues.Set(value);
		}
	}

	internal ParsedXPath ContentXPath
	{
		get
		{
			return _contentXPath.Get();
		}
		private set
		{
			_contentXPath.Set(value);
		}
	}

	internal ParsedXPath ValueXPath
	{
		get
		{
			return _valueXPath.Get();
		}
		set
		{
			_valueXPath.Set(value);
		}
	}

	internal ParsedXPath DisplayXPath
	{
		get
		{
			return _displayXPath.Get();
		}
		set
		{
			_displayXPath.Set(value);
		}
	}

	internal ParsedXPath ParentXPath
	{
		get
		{
			return _parentXPath.Get();
		}
		private set
		{
			_parentXPath.Set(value);
		}
	}

	internal string Prefix
	{
		get
		{
			return _prefix.Get();
		}
		private set
		{
			_prefix.Set(value);
		}
	}

	internal string LocalName
	{
		get
		{
			return _localName.Get();
		}
		private set
		{
			_localName.Set(value);
		}
	}

	private ViewPath ContentViewPath
	{
		get
		{
			return _contentViewPath.Get();
		}
		set
		{
			_contentViewPath.Set(value);
		}
	}

	private ViewPath ValueViewPath
	{
		get
		{
			return _valueViewPath.Get();
		}
		set
		{
			_valueViewPath.Set(value);
		}
	}

	private ViewPath DisplayViewPath
	{
		get
		{
			return _displayViewPath.Get();
		}
		set
		{
			_displayViewPath.Set(value);
		}
	}

	private ViewPath DataViewPath
	{
		get
		{
			return _dataViewPath.Get();
		}
		set
		{
			_dataViewPath.Set(value);
		}
	}

	private MultiSelectListBoxItem MslbItem
	{
		get
		{
			return _mslbItem.Get();
		}
		set
		{
			_mslbItem.Set(value);
		}
	}

	internal bool SelectionRequired
	{
		get
		{
			return _selectionRequired.Get();
		}
		set
		{
			_selectionRequired.Set(value);
		}
	}

	internal MultiSelectListBoxCollection(Solution solution, XslElement element)
		: base(solution, element, "MultiSelectListBoxCollection_Template")
	{
		_isDynamic = new ControlField<bool>();
		_isUnique = new ControlField<bool>();
		_allowCustom = new ControlField<bool>();
		_values = new ControlField<List<string>>();
		_displayValues = new ControlField<List<string>>();
		_contentXPath = new ControlField<ParsedXPath>();
		_valueXPath = new ControlField<ParsedXPath>();
		_displayXPath = new ControlField<ParsedXPath>();
		_parentXPath = new ControlField<ParsedXPath>();
		_prefix = new ControlField<string>();
		_localName = new ControlField<string>();
		_contentViewPath = new ControlField<ViewPath>();
		_valueViewPath = new ControlField<ViewPath>();
		_displayViewPath = new ControlField<ViewPath>();
		_dataViewPath = new ControlField<ViewPath>();
		_mslbItem = new ControlField<MultiSelectListBoxItem>();
		_selectionRequired = new ControlField<bool>();
		Values = new List<string>();
		DisplayValues = new List<string>();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_isDynamic.Serialize());
		writer.Write(_isUnique.Serialize());
		if (IsDynamic)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _contentXPath.Serialize());
			ParsedXPath.SerializationHelper.Serialize(writer, _valueXPath.Serialize());
			ParsedXPath.SerializationHelper.Serialize(writer, _displayXPath.Serialize());
		}
		else
		{
			writer.Write(_values.Serialize().Count);
			for (int i = 0; i < Values.Count; i++)
			{
				writer.Write(Values[i]);
				writer.Write(DisplayValues[i]);
			}
		}
		ParsedXPath.SerializationHelper.Serialize(writer, _parentXPath.Serialize());
		writer.Write(_prefix.Serialize());
		writer.Write(_localName.Serialize());
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		base.Deserialize(reader, view);
		_isDynamic.Deserialize(reader.ReadBoolean());
		_isUnique.Deserialize(reader.ReadBoolean());
		if (IsDynamic)
		{
			_contentXPath.Deserialize(serializationHelper.Deserialize(reader));
			_valueXPath.Deserialize(serializationHelper.Deserialize(reader));
			_displayXPath.Deserialize(serializationHelper.Deserialize(reader));
		}
		else
		{
			int num = reader.ReadInt32();
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					string item = reader.ReadString();
					string item2 = reader.ReadString();
					Values.Add(item);
					DisplayValues.Add(item2);
				}
			}
		}
		_parentXPath.Deserialize(serializationHelper.Deserialize(reader));
		_prefix.Deserialize(reader.ReadString());
		_localName.Deserialize(reader.ReadString());
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "multiselectlistbox") && base.Solution.Information.MinimalClientToOpen >= ClientVersion.InfoPath14)
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		MultiSelectListBoxCollection multiSelectListBoxCollection = new MultiSelectListBoxCollection(solution, element);
		multiSelectListBoxCollection.IsDynamic = DetectDynamic(element);
		if (multiSelectListBoxCollection.IsDynamic)
		{
			ParseDynamicValues(element, solution, multiSelectListBoxCollection, ConverterLogLocation.Create(element));
		}
		else
		{
			ParseStaticValues(element, multiSelectListBoxCollection);
		}
		currentView.ConverterData.CalculatedControls.Add(multiSelectListBoxCollection);
		multiSelectListBoxCollection.AllowCustom = DetectAllowCustom(element);
		multiSelectListBoxCollection.TabIndex = ParseTabIndex(element);
		CollectionControl.ParseCollectionControlAttributes(element, multiSelectListBoxCollection);
		ConverterUtils.ProcessConditionalFormatting(element, solution, multiSelectListBoxCollection, currentView);
		ConverterUtils.ProcessFilters(element, solution, multiSelectListBoxCollection, currentView);
		return multiSelectListBoxCollection;
	}

	private static bool DetectDynamic(XslElement element)
	{
		if (element.SelectChild(XslInstructionType.Variable) is XslVariable xslVariable && xslVariable.Name.Name == "values")
		{
			return true;
		}
		return false;
	}

	private static bool DetectAllowCustom(XslElement element)
	{
		if (element.SelectChild(XslInstructionType.If) is XslIf)
		{
			return true;
		}
		return false;
	}

	private static int? ParseTabIndex(XslElement element)
	{
		XslForEach xslForEach = element.SelectChild(XslInstructionType.ForEach) as XslForEach;
		if (IfTrueAssert(xslForEach == null))
		{
			return 0;
		}
		XslElement xslElement = xslForEach.SelectChild(XslInstructionType.Element) as XslElement;
		if (xslElement == null && xslForEach.SelectChild(XslInstructionType.If) is XslIf xslIf)
		{
			xslElement = xslIf.SelectChild(XslInstructionType.Element) as XslElement;
		}
		if (IfTrueAssert(xslElement == null || xslElement.Name.Name != "span"))
		{
			return 0;
		}
		XslElement xslElement2 = xslElement.SelectChild(XslInstructionType.Element) as XslElement;
		if (IfTrueAssert(xslElement2 == null || xslElement2.Name.Name != "input"))
		{
			return 0;
		}
		XslAttribute attribute = xslElement2.GetAttribute("tabindex");
		if (IfTrueAssert(attribute == null))
		{
			return 0;
		}
		if (int.TryParse(attribute.GetValue(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return null;
	}

	private static bool IfTrueAssert(bool condition)
	{
		return condition;
	}

	private static void ParseDynamicValues(XslElement element, Solution solution, MultiSelectListBoxCollection control, ConverterLogLocation logLocation)
	{
		XslForEach xslForEach = element.SelectChild(XslInstructionType.ForEach) as XslForEach;
		if (IfTrueAssert(xslForEach == null))
		{
			return;
		}
		string text;
		if (xslForEach.SelectXPath == "$uniqueItems")
		{
			control.IsUnique = true;
			XslVariable xslVariable = element.ChildInstructions[1] as XslVariable;
			if (IfTrueAssert(xslVariable == null || xslVariable.Name.Name != "items"))
			{
				return;
			}
			XslInstruction xslInstruction = xslVariable.ChildInstructions[0];
			if (IfTrueAssert(xslInstruction == null))
			{
				return;
			}
			if (xslInstruction is XslForEach xslForEach2)
			{
				text = xslForEach2.SelectXPath;
				if (xslForEach2.SelectChild(XslInstructionType.Element) is XslElement xslElement && xslElement.Name.Name == "attributeElement" && xslElement.SelectChild(XslInstructionType.ValueOf) is XslValueOf xslValueOf && xslValueOf.SelectXPath != ".")
				{
					text += xslValueOf.SelectXPath;
				}
			}
			else
			{
				if (!(xslInstruction is XslCopyOf xslCopyOf))
				{
					return;
				}
				text = xslCopyOf.SelectXPath;
			}
		}
		else
		{
			control.IsUnique = false;
			text = xslForEach.SelectXPath;
		}
		ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(text, xslForEach.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
		XslElement xslElement2 = xslForEach.SelectChild(XslInstructionType.Element) as XslElement;
		if (IfTrueAssert(xslElement2 == null || xslElement2.Name.Name != "span"))
		{
			return;
		}
		XslElement xslElement3 = xslElement2.SelectChild(XslInstructionType.Element) as XslElement;
		if (IfTrueAssert(xslElement3 == null || xslElement3.Name.Name != "input"))
		{
			return;
		}
		XslAttribute attribute = xslElement3.GetAttribute("onValue", "http://schemas.microsoft.com/office/infopath/2003");
		if (IfTrueAssert(attribute == null))
		{
			return;
		}
		XslValueOf xslValueOf2 = attribute.SelectChild(XslInstructionType.ValueOf) as XslValueOf;
		if (IfTrueAssert(xslValueOf2 == null))
		{
			return;
		}
		ParsedXPath parsedXPath2 = solution.XPathManager.CreateXPath(xslValueOf2.SelectXPath, xslValueOf2.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
		XslValueOf xslValueOf3 = xslElement2.SelectChild(XslInstructionType.ValueOf) as XslValueOf;
		if (!IfTrueAssert(xslValueOf3 == null))
		{
			ParsedXPath parsedXPath3 = solution.XPathManager.CreateXPath(xslValueOf3.SelectXPath, xslValueOf3.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
			if (parsedXPath != null && parsedXPath3 != null && parsedXPath2 != null)
			{
				control.ContentXPath = parsedXPath;
				control.DisplayXPath = parsedXPath3;
				control.ValueXPath = parsedXPath2;
			}
		}
	}

	private static void ParseStaticValues(XslElement element, MultiSelectListBoxCollection control)
	{
		control.IsUnique = false;
		foreach (XslInstruction childInstruction in element.ChildInstructions)
		{
			if (childInstruction.InstructionType != XslInstructionType.Element)
			{
				continue;
			}
			string item = string.Empty;
			string item2 = string.Empty;
			XslElement xslElement = (XslElement)childInstruction;
			foreach (XslInstruction childInstruction2 in xslElement.ChildInstructions)
			{
				if (childInstruction2.InstructionType == XslInstructionType.Element)
				{
					XslElement xslElement2 = (XslElement)childInstruction2;
					if (IfTrueAssert(xslElement2.Name.Name != "input"))
					{
						return;
					}
					item = xslElement2.GetAttribute("onValue", "http://schemas.microsoft.com/office/infopath/2003").GetValue();
				}
				else
				{
					if (childInstruction2.InstructionType != XslInstructionType.Text)
					{
						return;
					}
					item2 = ((XslText)childInstruction2).Value;
				}
			}
			control.Values.Add(item);
			control.DisplayValues.Add(item2);
		}
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new MultiSelectListBoxContainer(solution, element);
	}

	protected override bool SpecialCaseStyles()
	{
		return true;
	}

	protected override void RenderIsSigned(XPathNavigator context, bool allNodesSigned, ScriptWriter writer)
	{
		writer.WriteValue(InfoPathNodeMetadata.GetIsSigned(context.SelectSingleNode(ParentXPath.ExpressionClone)) && allNodesSigned);
	}

	protected override void RenderClientViewDataCollectionContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		CreateOptionLists(context, out var values, out var displayValues);
		writer.WriteStartArray();
		for (int i = 0; i < values.Count; i++)
		{
			writer.WriteValue(values[i]);
			writer.WriteValue(displayValues[i]);
		}
		writer.WriteEndArray();
	}

	internal void CreateOptionLists(XPathNavigator context, out List<string> values, out List<string> displayValues)
	{
		if (IsDynamic)
		{
			values = new List<string>();
			displayValues = new List<string>();
			XPathNodeIterator xPathNodeIterator = (XPathNodeIterator)context.Evaluate(ContentXPath.GetExpression(context, ProcessorObject.ExecutionMode.Xsl));
			{
				foreach (XPathNavigator item3 in xPathNodeIterator)
				{
					XPathNavigator xPathNavigator2 = item3.SelectSingleNode(ValueXPath.ExpressionClone);
					string item = ((xPathNavigator2 == null) ? string.Empty : xPathNavigator2.Value);
					XPathNavigator xPathNavigator3 = item3.SelectSingleNode(DisplayXPath.ExpressionClone);
					string item2 = ((xPathNavigator3 == null) ? string.Empty : xPathNavigator3.Value);
					if (!IsUnique || !displayValues.Contains(item2))
					{
						values.Add(item);
						displayValues.Add(item2);
					}
				}
				return;
			}
		}
		values = Values;
		displayValues = DisplayValues;
	}

	protected override void RenderDisabledDueToMissingBoundXmlNode(ScriptWriter writer, XPathNavigator context)
	{
		bool value = context.SelectSingleNode(ParentXPath.ExpressionClone) == null;
		writer.WriteValue(value);
	}

	protected override void RenderClientSnippetCollectionContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		DataViewPath.WriteToScript(writer);
		writer.WriteValue(IsDynamic);
		writer.WriteValue(IsUnique);
		writer.WriteValue(AllowCustom);
		if (ContentViewPath != null)
		{
			ContentViewPath.WriteToScript(writer);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		if (DisplayViewPath != null)
		{
			DisplayViewPath.WriteToScript(writer);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		if (ValueViewPath != null)
		{
			ValueViewPath.WriteToScript(writer);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteValue(SelectionRequired);
		writer.WriteValue(base.Has100PercentWidth);
		writer.WriteValue("Has100PercentWidth");
		writer.WriteEndArray();
	}

	internal override void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
		DataViewPath = ViewPathUtils.CreateViewPath(base.SnippetElement, MslbItem.SnippetElement, emptyVisitedSnippetElements);
		base.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshTargetDataAction());
		MslbItem.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(MslbItem.SnippetElement, base.SnippetElement, emptyVisitedSnippetElements)));
		if (!IsDynamic)
		{
			return;
		}
		snippetNavigator = view.Snippet.CreateNavigatorFromSnippetElement(base.Solution.XPathManager, base.SnippetElement.Parent);
		if (ViewPathUtils.SimplifyXPath(ContentXPath, out var newXPath, base.Solution) == XPathType.Unsupported)
		{
			base.Solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedXPathCantRegisterForCsa, ConverterLogLocation.Create(this), _contentXPath);
		}
		SnippetsForXPath snippetsForXPath = ViewPathUtils.LocateXPathInSnippet(snippetNavigator, snippetNavigator, newXPath, base.Solution, addNodesNotInSnippet: true);
		if (snippetsForXPath.ViewPathType == ViewPathType.NotInSnippet)
		{
			return;
		}
		if (snippetsForXPath.ViewPathType != ViewPathType.FullyInSnippet)
		{
			MarkDynamicSourceForRoundtrip(snippetNavigator);
		}
		else
		{
			if (snippetsForXPath.SnippetNavigators.Count == 0)
			{
				return;
			}
			SnippetNavigator snippetNavigator2 = snippetsForXPath.SnippetNavigators[0];
			SnippetNavigator snippetForDynamicXPath = GetSnippetForDynamicXPath(snippetNavigator, snippetNavigator2, DisplayXPath);
			if (snippetForDynamicXPath == null)
			{
				return;
			}
			SnippetNavigator snippetForDynamicXPath2 = GetSnippetForDynamicXPath(snippetNavigator, snippetNavigator2, ValueXPath);
			if (snippetForDynamicXPath2 == null)
			{
				return;
			}
			ContentViewPath = ViewPathUtils.CreateViewPath(base.SnippetElement, snippetNavigator2.SnippetElement, emptyVisitedSnippetElements);
			DisplayViewPath = ViewPathUtils.CreateViewPath(snippetNavigator2.SnippetElement, snippetForDynamicXPath.SnippetElement, snippetForDynamicXPath.VisitedRepeatingSnippets);
			ValueViewPath = ViewPathUtils.CreateViewPath(snippetNavigator2.SnippetElement, snippetForDynamicXPath2.SnippetElement, snippetForDynamicXPath2.VisitedRepeatingSnippets);
			MslbItem.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshTargetDataAction());
			foreach (SnippetNavigator snippetNavigator3 in snippetsForXPath.SnippetNavigators)
			{
				snippetForDynamicXPath = GetSnippetForDynamicXPath(snippetNavigator, snippetNavigator3, DisplayXPath);
				snippetForDynamicXPath2 = GetSnippetForDynamicXPath(snippetNavigator, snippetNavigator3, ValueXPath);
				if (snippetForDynamicXPath.SnippetElement.BaseControl is LeafControl)
				{
					snippetForDynamicXPath.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(snippetForDynamicXPath.SnippetElement, base.SnippetElement, emptyVisitedSnippetElements)));
				}
				if (snippetForDynamicXPath2.SnippetElement.BaseControl is LeafControl)
				{
					snippetForDynamicXPath2.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(snippetForDynamicXPath2.SnippetElement, base.SnippetElement, emptyVisitedSnippetElements)));
					snippetForDynamicXPath2.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(snippetForDynamicXPath2.SnippetElement, MslbItem.SnippetElement, emptyVisitedSnippetElements)));
				}
			}
		}
	}

	private void MarkDynamicSourceForRoundtrip(SnippetNavigator snippetNavigator)
	{
		ParsedXPath xPath = SimplifyXPath(ContentXPath);
		ParsedXPath xPath2 = SimplifyXPath(DisplayXPath);
		ParsedXPath xPath3 = SimplifyXPath(ValueXPath);
		foreach (SnippetNavigator snippetNavigator2 in ViewPathUtils.LocateXPathInSnippet(snippetNavigator, snippetNavigator, xPath, base.Solution, addNodesNotInSnippet: false).SnippetNavigators)
		{
			snippetNavigator2.SnippetElement.SetRoundtripModelToRequired(PostbackReason.ListBinding, snippetNavigator2.SnippetElement.GetAbsoluteXPath().ExpressionString);
			foreach (SnippetNavigator snippetNavigator3 in ViewPathUtils.LocateXPathInSnippet(snippetNavigator2, snippetNavigator2, xPath2, base.Solution, addNodesNotInSnippet: false).SnippetNavigators)
			{
				snippetNavigator3.SnippetElement.SetRoundtripModelToRequired(PostbackReason.ListBinding, snippetNavigator3.SnippetElement.GetAbsoluteXPath().ExpressionString);
			}
			foreach (SnippetNavigator snippetNavigator4 in ViewPathUtils.LocateXPathInSnippet(snippetNavigator2, snippetNavigator2, xPath3, base.Solution, addNodesNotInSnippet: false).SnippetNavigators)
			{
				snippetNavigator4.SnippetElement.SetRoundtripModelToRequired(PostbackReason.ListBinding, snippetNavigator4.SnippetElement.GetAbsoluteXPath().ExpressionString);
			}
		}
		base.SnippetElement.Parent.SetRoundtripModelToRequired(PostbackReason.ListBindingParent);
	}

	private SnippetNavigator GetSnippetForDynamicXPath(SnippetNavigator snippetNavigator, SnippetNavigator contentNavigator, ParsedXPath parsedXPath)
	{
		ParsedXPath newXPath;
		XPathType xPathType = ViewPathUtils.SimplifyXPath(parsedXPath, out newXPath, base.Solution);
		if (xPathType != XPathType.Simple)
		{
			MarkDynamicSourceForRoundtrip(snippetNavigator);
			return null;
		}
		SnippetsForXPath snippetsForXPath = ViewPathUtils.LocateXPathInSnippet(contentNavigator, contentNavigator, newXPath, base.Solution, addNodesNotInSnippet: true);
		if (snippetsForXPath.ViewPathType != ViewPathType.FullyInSnippet || snippetsForXPath.SnippetNavigators.Count != 1)
		{
			MarkDynamicSourceForRoundtrip(snippetNavigator);
			return null;
		}
		return snippetsForXPath.SnippetNavigators[0];
	}

	private ParsedXPath SimplifyXPath(ParsedXPath parsedXPath)
	{
		if (ViewPathUtils.SimplifyXPath(parsedXPath, out var newXPath, base.Solution) == XPathType.Unsupported)
		{
			base.Solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedXPathCantSimplifyForBaseList, ConverterLogLocation.Create(this), _contentXPath);
		}
		return newXPath;
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string text = null;
		switch (templateType)
		{
		default:
			return;
		case TemplateType.Editing:
			text = "MultiSelectListBoxCollection_Template";
			break;
		case TemplateType.Print:
			text = "MultiSelectListBoxCollectionPrint_Template";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(text))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(text);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 17);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
			if (templateType == TemplateType.Editing)
			{
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "MultiSelectListBoxCollection", HtmlAttribute.OnMouseOver, "OnMouseOver");
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "MultiSelectListBoxCollection", HtmlAttribute.OnMouseOut, "OnMouseOut");
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "MultiSelectListBoxCollection", HtmlAttribute.OnScroll, "OnScroll");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "overflow:auto;position:relative;");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "overflow-x:auto;overflow-y:visible;");
			}
			htmlTemplateWriter.WriteStartElement(HtmlElement.FieldSet);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding:0px; margin:0px; border: none; background-color:transparent;overflow:visible;text-decoration:inherit;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Legend);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "font-size:0; line-height:0; text-indent: -500px; position:absolute; left:-1000px");
			htmlTemplateWriter.WriteSpecialElementValue(16);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration:inherit;");
			htmlTemplateWriter.WriteControlPlaceHolder(10);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		if (!scriptRepository.ContainsKnownVariable("MultiSelectListBoxPopulatedItem_Template"))
		{
			using ScriptWriter scriptWriter2 = scriptRepository.RegisterKnownVariable("MultiSelectListBoxPopulatedItem_Template");
			HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
			htmlTemplateWriter2.WriteStartTemplate();
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Style, "text-decoration:inherit;");
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Style, "display:inline-block;white-space:nowrap;text-decoration:inherit;");
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Type, "checkbox");
			htmlTemplateWriter2.WriteBreak();
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Tabindex, 14);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter2, ControlManifest);
			htmlTemplateWriter2.WriteStartAttribute(HtmlAttribute.Value);
			htmlTemplateWriter2.WriteSpecialAttributeValue(11);
			htmlTemplateWriter2.WriteEndAttribute();
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Title, 13);
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteSpecialElementValue(12);
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndTemplate();
		}
		if (!scriptRepository.ContainsKnownVariable("MultiSelectListBoxPopulatedItemPrint_Template"))
		{
			using ScriptWriter scriptWriter3 = scriptRepository.RegisterKnownVariable("MultiSelectListBoxPopulatedItemPrint_Template");
			HtmlTemplateWriter htmlTemplateWriter3 = new HtmlTemplateWriter(scriptWriter3);
			htmlTemplateWriter3.WriteStartTemplate();
			htmlTemplateWriter3.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.Style, "display:block;");
			htmlTemplateWriter3.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.Type, "checkbox");
			htmlTemplateWriter3.WriteBreak();
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.HideFocus, "true");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter3, HtmlAttribute.Title, 13);
			htmlTemplateWriter3.WriteEndElement();
			htmlTemplateWriter3.WriteSpecialElementValue(12);
			htmlTemplateWriter3.WriteEndElement();
			htmlTemplateWriter3.WriteEndTemplate();
		}
		if (!scriptRepository.ContainsKnownVariable("MultiSelectListBoxCustomPlaceholder_Template"))
		{
			using (ScriptWriter scriptWriter4 = scriptRepository.RegisterKnownVariable("MultiSelectListBoxCustomPlaceholder_Template"))
			{
				HtmlTemplateWriter htmlTemplateWriter4 = new HtmlTemplateWriter(scriptWriter4);
				htmlTemplateWriter4.WriteStartTemplate();
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Div);
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Span);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Style, "white-space:nowrap;");
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Input);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Type, "checkbox");
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter4, HtmlAttribute.Tabindex, 14);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Value, "");
				htmlTemplateWriter4.WriteBreak();
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter4, HtmlAttribute.Title, 15);
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter4, ControlManifest);
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Input);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Type, "textbox");
				htmlTemplateWriter4.WriteBreak();
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Style, "DISABLED:true;WIDTH:70%;DISPLAY:inline-block;PADDING:1px;MARGIN:1px;BORDER: 1pt solid #dcdcdc;");
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Disabled, "true");
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter4, ControlManifest);
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteStartElement("span", element.LogLocation);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		ConverterUtils.AddStyleInformation(element, writer);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		CollectionControl.CheckIfTopLevelSectionQuirks(browser, solution, aspxInfoPathControl);
		MultiSelectListBoxCollection multiSelectListBoxCollection = control as MultiSelectListBoxCollection;
		if (browser.Type == BrowserType.None)
		{
			string value = element.GetAttribute("ref", "http://schemas.microsoft.com/office/infopath/2003").GetValue();
			ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(value, element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, element.LogLocation);
			control.SnippetElement.SetBindingXPath(parsedXPath, element.LogLocation);
			List<AstNode> xPathSteps = parsedXPath.GetXPathSteps();
			if (xPathSteps.Count > 1)
			{
				multiSelectListBoxCollection.ParentXPath = ParsedXPath.ReconstructParsedXPath(xPathSteps[1], parsedXPath.NamespaceManager);
				solution.XPathManager.RegisterXPath(multiSelectListBoxCollection.ParentXPath);
			}
			else
			{
				multiSelectListBoxCollection.ParentXPath = solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self);
			}
			multiSelectListBoxCollection.Prefix = ((Axis)xPathSteps[0]).Prefix;
			multiSelectListBoxCollection.LocalName = ((Axis)xPathSteps[0]).Name;
		}
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlQuirks((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control, solution, element);
		writer.WriteInfoPathStartControl(MultiSelectListBoxItem.MultiSelectListBoxItemControlManifest.ControlName, element.LogLocation);
		if (browser.Type == BrowserType.None)
		{
			multiSelectListBoxCollection.MslbItem = new MultiSelectListBoxItem(solution, element);
			if (multiSelectListBoxCollection.ContainerControl.SnippetElement.BindingXPath != null)
			{
				multiSelectListBoxCollection.MslbItem.SnippetElement.SetUnsafeBindingXPath(solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self));
			}
			control.SnippetElement.CopyRoundtripModelToContainer(multiSelectListBoxCollection.MslbItem.SnippetElement);
			multiSelectListBoxCollection.MslbItem.TabIndex = multiSelectListBoxCollection.TabIndex;
			ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt", "datafmt");
			ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt2", "datafmt2");
		}
		writer.WriteAttributeString("class", "xdMultiSelectFillIn");
		writer.WriteAttributeString("style", "WIDTH: 70%");
		AspxInfoPathControl aspxInfoPathControl2 = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl2.RegisterControl(browser, multiSelectListBoxCollection.MslbItem);
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (browser.Type == BrowserType.IE7Strict)
		{
			string styleProperty = aspxInfoPathControl.GetStyleProperty("overflow");
			if (!string.IsNullOrEmpty(styleProperty))
			{
				aspxInfoPathControl.RemoveStyleProperty("overflow");
			}
		}
	}

	protected override void RenderClientSnippetContentQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		RenderClientSnippetContentHelperQuirks(writer, renderContext);
		if (renderContext.Browser.Type == BrowserType.IE7Strict)
		{
			AspxInfoPathControl aspxControl = GetAspxControl(renderContext.Browser.Type);
			aspxControl.WrappedCssClasses.RenderForClientSnippet(writer);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		GetAsteriskOffsets(renderContext, out var asteriskOffsetNormal, out var asteriskOffsetTop, out var errorMessageOffsetNormal, out var errorMessageOffsetTop);
		writer.WriteValue(asteriskOffsetNormal);
		writer.WriteValue(asteriskOffsetTop);
		writer.WriteValue(errorMessageOffsetNormal);
		writer.WriteValue(errorMessageOffsetTop);
		writer.WriteEndArray();
	}

	internal void FixUpWrappingStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		if (browser.Type == BrowserType.IE7Strict)
		{
			CssBoxModelUtils.CopyStyle(controlClasses, wrappedClasses, "background-color");
		}
		CssBoxModelUtils.FixUpDisplayStyle(wrappedClasses, base.Has100PercentWidth, base.Solution);
	}

	internal override void FixUp100PercentageWidthQuirks(Browser browser, AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (!base.Has100PercentWidth)
		{
			return;
		}
		if (browser.Type == BrowserType.IE7Strict)
		{
			control.CssClasses.RemoveStyle(CssClassType.Normal, "display");
			control.WrappedCssClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
		}
		if (control.CssClasses != null && browser.RootBrowserType != BrowserType.IE)
		{
			CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control, control.CssClasses);
			control.CssClasses.RemoveStyle(CssClassType.Normal, "display");
			control.CssClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
		}
		if (control.Parent.Name == "span")
		{
			if (control.Parent.CssClasses.Contains100PercentWidth())
			{
				CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control.Parent, control.Parent.CssClasses);
			}
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string text = null;
		switch (templateType)
		{
		default:
			return;
		case TemplateType.Editing:
			text = "MultiSelectListBoxCollection_Template";
			break;
		case TemplateType.Print:
			text = "MultiSelectListBoxCollectionPrint_Template";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(text))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(text);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:inline-block;width:100%;margin:0px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
			if (templateType == TemplateType.Editing)
			{
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "MultiSelectListBoxCollection", HtmlAttribute.OnMouseOver, "OnMouseOver");
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "MultiSelectListBoxCollection", HtmlAttribute.OnMouseOut, "OnMouseOut");
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "MultiSelectListBoxCollection", HtmlAttribute.OnScroll, "OnScroll");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "overflow:auto");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "overflow-x:auto;overflow-y:visible;");
			}
			htmlTemplateWriter.WriteStartElement(HtmlElement.FieldSet);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding:0px; margin:0px; border: none; background-color:transparent;overflow:visible;text-decoration:inherit;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Legend);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "font-size:0; line-height:0; text-indent: -500px; position:absolute; left:-1000px");
			htmlTemplateWriter.WriteSpecialElementValue(16);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration:inherit;");
			htmlTemplateWriter.WriteControlPlaceHolder(10);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		if (!scriptRepository.ContainsKnownVariable("MultiSelectListBoxPopulatedItem_Template"))
		{
			using ScriptWriter scriptWriter2 = scriptRepository.RegisterKnownVariable("MultiSelectListBoxPopulatedItem_Template");
			HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
			htmlTemplateWriter2.WriteStartTemplate();
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Style, "text-decoration:inherit;");
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Style, "display:inline-block;white-space:nowrap;text-decoration:inherit;");
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Type, "checkbox");
			htmlTemplateWriter2.WriteBreak();
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Tabindex, 14);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter2, ControlManifest);
			htmlTemplateWriter2.WriteStartAttribute(HtmlAttribute.Value);
			htmlTemplateWriter2.WriteSpecialAttributeValue(11);
			htmlTemplateWriter2.WriteEndAttribute();
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Title, 13);
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteSpecialElementValue(12);
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndTemplate();
		}
		if (!scriptRepository.ContainsKnownVariable("MultiSelectListBoxPopulatedItemPrint_Template"))
		{
			using ScriptWriter scriptWriter3 = scriptRepository.RegisterKnownVariable("MultiSelectListBoxPopulatedItemPrint_Template");
			HtmlTemplateWriter htmlTemplateWriter3 = new HtmlTemplateWriter(scriptWriter3);
			htmlTemplateWriter3.WriteStartTemplate();
			htmlTemplateWriter3.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.Style, "display:block;");
			htmlTemplateWriter3.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.Type, "checkbox");
			htmlTemplateWriter3.WriteBreak();
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
			htmlTemplateWriter3.WriteAttribute(HtmlAttribute.HideFocus, "true");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter3, HtmlAttribute.Title, 13);
			htmlTemplateWriter3.WriteEndElement();
			htmlTemplateWriter3.WriteSpecialElementValue(12);
			htmlTemplateWriter3.WriteEndElement();
			htmlTemplateWriter3.WriteEndTemplate();
		}
		if (!scriptRepository.ContainsKnownVariable("MultiSelectListBoxCustomPlaceholder_Template"))
		{
			using (ScriptWriter scriptWriter4 = scriptRepository.RegisterKnownVariable("MultiSelectListBoxCustomPlaceholder_Template"))
			{
				HtmlTemplateWriter htmlTemplateWriter4 = new HtmlTemplateWriter(scriptWriter4);
				htmlTemplateWriter4.WriteStartTemplate();
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Div);
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Span);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Style, "white-space:nowrap;");
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Input);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Type, "checkbox");
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter4, HtmlAttribute.Tabindex, 14);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Value, "");
				htmlTemplateWriter4.WriteBreak();
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter4, HtmlAttribute.Title, 15);
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter4, ControlManifest);
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteStartElement(HtmlElement.Input);
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Type, "textbox");
				htmlTemplateWriter4.WriteBreak();
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Style, "DISABLED:true;WIDTH:70%;DISPLAY:inline-block;PADDING:1px;MARGIN:1px;BORDER: 1pt solid #dcdcdc;");
				htmlTemplateWriter4.WriteAttribute(HtmlAttribute.Disabled, "true");
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter4, ControlManifest);
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteEndElement();
				htmlTemplateWriter4.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteStartElement("span", element.LogLocation);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		ConverterUtils.AddStyleInformation(element, writer);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		MultiSelectListBoxCollection multiSelectListBoxCollection = control as MultiSelectListBoxCollection;
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlStandards((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control);
		writer.WriteInfoPathStartControl(MultiSelectListBoxItem.MultiSelectListBoxItemControlManifest.ControlName, element.LogLocation);
		writer.WriteAttributeString("class", "xdMultiSelectFillIn");
		writer.WriteAttributeString("style", "WIDTH: 70%");
		AspxInfoPathControl aspxInfoPathControl2 = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl2.RegisterControl(browser, multiSelectListBoxCollection.MslbItem);
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
		writer.WriteEndElement();
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		string styleProperty = aspxInfoPathControl.GetStyleProperty("overflow");
		if (!string.IsNullOrEmpty(styleProperty))
		{
			aspxInfoPathControl.RemoveStyleProperty("overflow");
		}
	}

	protected override void RenderClientSnippetContentStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		RenderClientSnippetContentHelperStandards(writer, renderContext);
		AspxInfoPathControl aspxControl = GetAspxControl(renderContext.Browser.Type);
		aspxControl.WrappedCssClasses.RenderForClientSnippet(writer);
		GetAsteriskOffsets(renderContext, out var asteriskOffsetNormal, out var asteriskOffsetTop, out var errorMessageOffsetNormal, out var errorMessageOffsetTop);
		writer.WriteValue(asteriskOffsetNormal);
		writer.WriteValue(asteriskOffsetTop);
		writer.WriteValue(errorMessageOffsetNormal);
		writer.WriteValue(errorMessageOffsetTop);
		writer.WriteEndArray();
	}

	internal void FixUpWrappingStylesStandards(AspxControlCssClasses wrappedClasses)
	{
		CssBoxModelUtils.FixUpDisplayStyle(wrappedClasses, base.Has100PercentWidth, base.Solution);
	}

	internal override void FixUp100PercentageWidthStandards(AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (!base.Has100PercentWidth)
		{
			return;
		}
		control.CssClasses.RemoveStyle(CssClassType.Normal, "display");
		control.WrappedCssClasses.SetStyle(CssClassType.Normal, "display", "block", base.Solution);
		CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control, control.WrappedCssClasses);
		if (control.Parent.Name == "span")
		{
			if (control.Parent.CssClasses.Contains100PercentWidth())
			{
				CssBoxModelUtils.Remove100PercentWidth(cssStyleSheet, control.Parent, control.Parent.CssClasses);
			}
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}
}
