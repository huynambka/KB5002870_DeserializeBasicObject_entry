using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal abstract class BaseList : LeafControl
{
	internal static ControlManifest BaseListControlManifest = ControlManifest.GetControlManifest("BaseList");

	private ControlField<bool> _isUnique;

	private ControlField<string> _listId;

	private ControlField<bool> _isDynamic;

	private ControlField<bool> _hasDefaultValue;

	private ControlField<ParsedXPath> _contentXPath;

	private ControlField<ParsedXPath> _valueXPath;

	private ControlField<ParsedXPath> _displayNameXPath;

	protected ControlField<List<string>> _values;

	protected ControlField<List<string>> _displayValues;

	private ControlField<ViewPath> _contentViewPath;

	private ControlField<ViewPath> _valueViewPath;

	private ControlField<ViewPath> _displayViewPath;

	internal override ControlManifest ControlManifest => BaseListControlManifest;

	internal bool IsDynamic
	{
		get
		{
			return _isDynamic.Get();
		}
		private set
		{
			_isDynamic.Set(value);
		}
	}

	internal bool HasDefaultValue
	{
		get
		{
			return _hasDefaultValue.Get();
		}
		private set
		{
			_hasDefaultValue.Set(value);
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

	private string ListId
	{
		get
		{
			return _listId.Get();
		}
		set
		{
			_listId.Set(value);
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

	internal ParsedXPath DisplayNameXPath
	{
		get
		{
			return _displayNameXPath.Get();
		}
		private set
		{
			_displayNameXPath.Set(value);
		}
	}

	internal ParsedXPath ValueXPath
	{
		get
		{
			return _valueXPath.Get();
		}
		private set
		{
			_valueXPath.Set(value);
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

	internal abstract ListSelectType MobileListType { get; }

	internal BaseList(Solution solution, XslElement element)
		: base(solution, element)
	{
		_values = new ControlField<List<string>>();
		_displayValues = new ControlField<List<string>>();
		_isUnique = new ControlField<bool>();
		_listId = new ControlField<string>();
		_isDynamic = new ControlField<bool>();
		_hasDefaultValue = new ControlField<bool>();
		_contentViewPath = new ControlField<ViewPath>();
		_valueViewPath = new ControlField<ViewPath>();
		_displayViewPath = new ControlField<ViewPath>();
		_contentXPath = new ControlField<ParsedXPath>();
		_valueXPath = new ControlField<ParsedXPath>();
		_displayNameXPath = new ControlField<ParsedXPath>();
		Values = new List<string>();
		DisplayValues = new List<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_isUnique.Serialize());
		writer.WriteStringOrNull(_listId.Serialize());
		writer.Write(_values.Serialize().Count);
		for (int i = 0; i < Values.Count; i++)
		{
			writer.Write(Values[i]);
			writer.Write(DisplayValues[i]);
		}
		writer.Write(_isDynamic.Serialize());
		writer.Write(_hasDefaultValue.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _contentXPath.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _valueXPath.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _displayNameXPath.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_isUnique.Deserialize(reader.ReadBoolean());
		_listId.Deserialize(reader.ReadStringOrNull());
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
		IsDynamic = reader.ReadBoolean();
		HasDefaultValue = reader.ReadBoolean();
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		_contentXPath.Deserialize(serializationHelper.Deserialize(reader));
		_valueXPath.Deserialize(serializationHelper.Deserialize(reader));
		_displayNameXPath.Deserialize(serializationHelper.Deserialize(reader));
	}

	internal override bool IsImmutable()
	{
		bool result = true;
		if (ContentXPath != null && !ContentXPath.IsImmutable)
		{
			result = false;
		}
		if (DisplayNameXPath != null && !DisplayNameXPath.IsImmutable)
		{
			result = false;
		}
		if (ValueXPath != null && !ValueXPath.IsImmutable)
		{
			result = false;
		}
		return result;
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(IsDynamic);
		if (ListId != null)
		{
			writer.WriteVariableReference(ListId);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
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
		writer.WriteValue(IsUnique);
		writer.WriteEndArray();
	}

	protected override void GetAsteriskOffsets(IRenderContext renderContext, out int asteriskOffsetNormal, out int asteriskOffsetTop, out int errorMessageOffsetNormal, out int errorMessageOffsetTop)
	{
		base.GetAsteriskOffsets(renderContext, out asteriskOffsetNormal, out asteriskOffsetTop, out errorMessageOffsetNormal, out errorMessageOffsetTop);
		if (renderContext.Browser.IsStandard)
		{
			FixAsteriskOffsetsStandards(renderContext, ref asteriskOffsetNormal, ref asteriskOffsetTop);
		}
		else
		{
			FixAsteriskOffsetsQuirks(renderContext, ref asteriskOffsetNormal, ref asteriskOffsetTop);
		}
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		writer.WriteStartArray();
		if (IsDynamic && ContentXPath != null)
		{
			List<Tuple2<string, string>> list = new List<Tuple2<string, string>>();
			bool flag = false;
			XPathNodeIterator xPathNodeIterator = (XPathNodeIterator)context.Evaluate(ContentXPath.GetExpression(context, ProcessorObject.ExecutionMode.Xsl));
			Hashtable hashtable = null;
			if (IsUnique)
			{
				hashtable = new Hashtable();
			}
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				bool flag2 = true;
				XPathNavigator xPathNavigator2 = item.SelectSingleNode(DisplayNameXPath.ExpressionClone);
				string text = ((xPathNavigator2 == null) ? string.Empty : xPathNavigator2.Value);
				if (IsUnique)
				{
					if (hashtable.Contains(text))
					{
						flag2 = false;
					}
					else
					{
						hashtable.Add(text, null);
					}
				}
				XPathNavigator xPathNavigator3 = item.SelectSingleNode(ValueXPath.ExpressionClone);
				string text2 = ((xPathNavigator3 == null) ? string.Empty : xPathNavigator3.Value);
				if (controlViewData.FormattedValue == text2)
				{
					flag = true;
				}
				if (flag2)
				{
					list.Add(new Tuple2<string, string>(text2, text));
				}
			}
			if (!HasDefaultValue)
			{
				writer.WriteValue(string.Empty);
				writer.WriteValue(string.Empty);
			}
			if (!flag && !string.IsNullOrEmpty(controlViewData.FormattedValue))
			{
				writer.WriteValue(controlViewData.FormattedValue);
				writer.WriteValue(controlViewData.FormattedValue);
			}
			foreach (Tuple2<string, string> item2 in list)
			{
				writer.WriteValue(item2.First);
				writer.WriteValue(item2.Second);
			}
		}
		writer.WriteEndArray();
	}

	private ParsedXPath SimplifyXPath(ParsedXPath parsedXPath)
	{
		if (ViewPathUtils.SimplifyXPath(parsedXPath, out var newXPath, base.Solution) == XPathType.Unsupported)
		{
			base.Solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedXPathCantSimplifyForBaseList, ConverterLogLocation.Create(this), _contentXPath);
		}
		return newXPath;
	}

	private void MarkDynamicSourceForRoundtrip(SnippetNavigator snippetNavigator)
	{
		ParsedXPath xPath = SimplifyXPath(ContentXPath);
		ParsedXPath xPath2 = SimplifyXPath(DisplayNameXPath);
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

	internal override void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
		snippetNavigator = view.Snippet.CreateNavigatorFromSnippetElement(base.Solution.XPathManager, base.SnippetElement.Parent);
		if (ViewPathUtils.SimplifyXPath(ContentXPath, out var newXPath, base.Solution) == XPathType.Unsupported)
		{
			base.Solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedXPathCantRegisterForCsa, ConverterLogLocation.Create(this), _contentXPath);
		}
		SnippetsForXPath snippetsForXPath = ViewPathUtils.LocateXPathInSnippet(snippetNavigator, snippetNavigator, newXPath, base.Solution, addNodesNotInSnippet: false);
		if (snippetsForXPath.ViewPathType == ViewPathType.NotInSnippet)
		{
			return;
		}
		if (snippetsForXPath.ViewPathType != ViewPathType.FullyInSnippet)
		{
			MarkDynamicSourceForRoundtrip(snippetNavigator);
			return;
		}
		if (snippetsForXPath.SnippetNavigators.Count != 1)
		{
			MarkDynamicSourceForRoundtrip(snippetNavigator);
			return;
		}
		SnippetNavigator snippetNavigator2 = snippetsForXPath.SnippetNavigators[0];
		SnippetNavigator snippetForDynamicXPath = GetSnippetForDynamicXPath(snippetNavigator, snippetNavigator2, DisplayNameXPath);
		if (snippetForDynamicXPath != null)
		{
			SnippetNavigator snippetForDynamicXPath2 = GetSnippetForDynamicXPath(snippetNavigator, snippetNavigator2, ValueXPath);
			if (snippetForDynamicXPath2 != null)
			{
				ContentViewPath = ViewPathUtils.CreateViewPath(base.SnippetElement, snippetNavigator2.SnippetElement, emptyVisitedSnippetElements);
				DisplayViewPath = ViewPathUtils.CreateViewPath(snippetNavigator2.SnippetElement, snippetForDynamicXPath.SnippetElement, snippetForDynamicXPath.VisitedRepeatingSnippets);
				ValueViewPath = ViewPathUtils.CreateViewPath(snippetNavigator2.SnippetElement, snippetForDynamicXPath2.SnippetElement, snippetForDynamicXPath2.VisitedRepeatingSnippets);
				base.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshTargetDataAction());
				snippetForDynamicXPath.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(snippetForDynamicXPath.SnippetElement, base.SnippetElement, emptyVisitedSnippetElements)));
				snippetForDynamicXPath2.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(snippetForDynamicXPath2.SnippetElement, base.SnippetElement, emptyVisitedSnippetElements)));
			}
		}
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
		if (IsMobileReadOnly(context, controlViewData, renderContext))
		{
			return;
		}
		SelectionList selectionList = new SelectionList();
		selectionList.ID = currentViewPosition + "_" + base.SnippetElement.Id;
		int selectedIndex = -1;
		selectionList.SelectType = MobileListType;
		if (!IsDynamic)
		{
			List<MobileListItem> list = new List<MobileListItem>();
			for (int i = 0; i < Values.Count; i++)
			{
				list.Add(new MobileListItem(DisplayValues[i], Values[i]));
				if (Values[i] == controlViewData.UnformattedValue)
				{
					selectedIndex = i;
				}
			}
			selectionList.DataSource = list;
			selectionList.DataBind();
		}
		else if (ContentXPath != null)
		{
			int num = 0;
			XPathNodeIterator xPathNodeIterator = context.Select(ContentXPath.ExpressionClone);
			Hashtable hashtable = null;
			if (IsUnique)
			{
				hashtable = new Hashtable();
			}
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				bool flag = true;
				XPathNavigator xPathNavigator2 = item.SelectSingleNode(DisplayNameXPath.ExpressionClone);
				if (IsUnique)
				{
					if (hashtable.Contains(xPathNavigator2.Value))
					{
						flag = false;
					}
					else
					{
						hashtable.Add(xPathNavigator2.Value, null);
					}
				}
				if (flag)
				{
					XPathNavigator xPathNavigator3 = item.SelectSingleNode(ValueXPath.ExpressionClone);
					selectionList.Items.Add(new MobileListItem(xPathNavigator2.Value, xPathNavigator3.Value));
					if (xPathNavigator3.Value == controlViewData.UnformattedValue)
					{
						selectedIndex = num;
					}
				}
				num++;
			}
		}
		selectionList.SelectedIndex = selectedIndex;
		selectionList.SelectedIndexChanged += hostingForm.OnListBoxChanged;
		control.Controls.Add(selectionList);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		return ControlMatchType.Unmatched;
	}

	internal abstract SQMDP GetListSQMId();

	protected virtual void UpdateStyleInformation(XslElement element)
	{
	}

	protected virtual void UpdateControlAttributeIfNecessary(XslElement element, AspxWriter writer)
	{
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		XslElement elementWithBindingInformation = GetElementWithBindingInformation(element);
		if (elementWithBindingInformation.Attributes.Contains("postbackModel", "http://schemas.microsoft.com/office/infopath/2003"))
		{
			XslAttribute item = elementWithBindingInformation.Attributes["postbackModel", "http://schemas.microsoft.com/office/infopath/2003"];
			element.Attributes.Add(item);
		}
		BaseList baseList = InstantiateListControl(solution, element);
		InfoPathSqm.IncrementOne(GetListSQMId());
		ConverterUtils.AddXPathBindingInformation(elementWithBindingInformation, solution, baseList);
		LeafControl.ProcessLeafControlProperties(element, baseList);
		XslInstruction parentXslIfInstruction;
		XslWhen xslWhen = DetectListType(baseList, element, out parentXslIfInstruction);
		baseList.IsDynamic = xslWhen != null;
		if (baseList.IsDynamic)
		{
			XslElement xslElement = xslWhen.SelectChild(XslInstructionType.Element) as XslElement;
			baseList.HasDefaultValue = xslElement == null || !(xslElement.Name.Name == "option");
			ParseDynamicList(parentXslIfInstruction, xslWhen, solution, baseList, ConverterLogLocation.Create(element));
			currentView.ConverterData.CalculatedControls.Add(baseList);
		}
		else
		{
			ParseFixedValues(element, currentView, baseList);
		}
		ConverterUtils.ProcessFilters(element, solution, baseList, currentView);
		XslElement element2 = FindElementForFormatting(element);
		ConverterUtils.ProcessConditionalFormatting(element2, solution, baseList, currentView);
		return baseList;
	}

	protected virtual XslElement GetElementWithBindingInformation(XslElement element)
	{
		return element;
	}

	private static XslWhen DetectListType(BaseList control, XslElement element, out XslInstruction parentXslIfInstruction)
	{
		parentXslIfInstruction = control.FindOptionsParentXslInstruction(element);
		if (element.ChildInstructions.Count == 1 && element.ChildInstructions[0].InstructionType == XslInstructionType.If)
		{
			parentXslIfInstruction = element.ChildInstructions[0];
		}
		foreach (XslInstruction childInstruction in parentXslIfInstruction.ChildInstructions)
		{
			if (!(childInstruction is XslChoose xslChoose))
			{
				continue;
			}
			foreach (XslWhen condition in xslChoose.Conditions)
			{
				if (condition != null && condition.Test == "function-available('xdXDocument:GetDOM')")
				{
					return condition;
				}
			}
		}
		return null;
	}

	private static void ParseDynamicList(XslInstruction parentXslIfInstruction, XslWhen when, Solution solution, BaseList control, ConverterLogLocation logLocation)
	{
		if (IfTrueAssert(when == null))
		{
			return;
		}
		XslForEach xslForEach = when.SelectChild(XslInstructionType.ForEach) as XslForEach;
		if (IfTrueAssert(xslForEach == null || string.IsNullOrEmpty(xslForEach.SelectXPath)))
		{
			return;
		}
		control.IsUnique = ParseUnique(when, solution, logLocation, out var contentXPath);
		if (contentXPath == null)
		{
			contentXPath = solution.XPathManager.CreateXPath(xslForEach.SelectXPath, xslForEach.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
		}
		XslElement xslElement = xslForEach.SelectChild(XslInstructionType.Element) as XslElement;
		if (IfTrueAssert(xslElement == null || !string.IsNullOrEmpty(xslElement.Name.Namespace) || xslElement.Name.Name != "option" || xslElement.Attributes.Count != 1))
		{
			return;
		}
		XslAttribute xslAttribute = xslElement.Attributes[0];
		if (IfTrueAssert(xslAttribute == null || !string.IsNullOrEmpty(xslAttribute.Name.Namespace) || xslAttribute.Name.Name != "value"))
		{
			return;
		}
		XslValueOf xslValueOf = xslAttribute.SelectChild(XslInstructionType.ValueOf) as XslValueOf;
		if (IfTrueAssert(xslValueOf == null))
		{
			return;
		}
		ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(xslValueOf.SelectXPath, xslValueOf.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
		XslValueOf xslValueOf2 = xslElement.SelectChild(XslInstructionType.ValueOf) as XslValueOf;
		if (!IfTrueAssert(xslValueOf2 == null))
		{
			ParsedXPath parsedXPath2 = solution.XPathManager.CreateXPath(xslValueOf2.SelectXPath, xslValueOf2.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
			if (contentXPath != null && parsedXPath2 != null && parsedXPath != null)
			{
				control.ContentXPath = contentXPath;
				control.DisplayNameXPath = parsedXPath2;
				control.ValueXPath = parsedXPath;
			}
			else
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterControlListCtrl, parentXslIfInstruction.LogLocation);
			}
		}
	}

	private static bool ParseUnique(XslWhen when, Solution solution, ConverterLogLocation logLocation, out ParsedXPath contentXPath)
	{
		contentXPath = null;
		foreach (XslInstruction childInstruction in when.ChildInstructions)
		{
			if (childInstruction.InstructionType != XslInstructionType.Variable)
			{
				continue;
			}
			XslVariable xslVariable = (XslVariable)childInstruction;
			if (!(xslVariable.Name.Name == "items"))
			{
				continue;
			}
			string text = null;
			XslInstruction xslInstruction = xslVariable.ChildInstructions[0];
			switch (xslInstruction.InstructionType)
			{
			case XslInstructionType.CopyOf:
			{
				XslCopyOf xslCopyOf = xslInstruction as XslCopyOf;
				if (IfTrueAssert(xslCopyOf == null))
				{
					return false;
				}
				text = xslCopyOf.SelectXPath;
				break;
			}
			case XslInstructionType.ForEach:
			{
				XslForEach xslForEach = xslInstruction as XslForEach;
				if (IfTrueAssert(xslForEach == null))
				{
					return false;
				}
				text = xslForEach.SelectXPath;
				break;
			}
			}
			if (IfTrueAssert(string.IsNullOrEmpty(text)))
			{
				return false;
			}
			contentXPath = solution.XPathManager.CreateXPath(text, xslInstruction.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, logLocation);
			return true;
		}
		return false;
	}

	private static bool IfTrueAssert(bool condition)
	{
		return condition;
	}

	private void ParseFixedValues(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, BaseList control)
	{
		string variableName;
		using ScriptWriter scriptWriter = currentView.ConverterData.ScriptRepository.RegisterVariable(out variableName);
		control.ListId = variableName;
		scriptWriter.WriteStartArray();
		XslInstruction xslInstruction = FindOptionsParentXslInstruction(element);
		foreach (XslInstruction childInstruction in xslInstruction.ChildInstructions)
		{
			string text = string.Empty;
			string empty = string.Empty;
			if (childInstruction.InstructionType != XslInstructionType.Element)
			{
				continue;
			}
			XslElement xslElement = (XslElement)childInstruction;
			XslText xslText = null;
			foreach (XslInstruction childInstruction2 in xslElement.ChildInstructions)
			{
				if (childInstruction2.InstructionType == XslInstructionType.Text)
				{
					xslText = (XslText)childInstruction2;
					break;
				}
			}
			if (xslElement.Attributes.Contains("value", string.Empty))
			{
				XslAttribute xslAttribute = xslElement.Attributes[0];
				text = RemoveDuplicatedCurlyBrackets(xslAttribute.GetValue());
			}
			empty = ((xslText == null) ? string.Empty : xslText.Value);
			scriptWriter.WriteValue(text);
			scriptWriter.WriteValue(empty);
			control.Values.Add(text);
			control.DisplayValues.Add(empty);
		}
		scriptWriter.WriteEndArray();
	}

	private static string RemoveDuplicatedCurlyBrackets(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		int num = 0;
		int num2 = 0;
		while (num2 < value.Length - 1)
		{
			int num3 = value[num2];
			if (num3 == 123 || num3 == 125)
			{
				num2++;
				if (num3 != value[num2])
				{
					return value;
				}
				stringBuilder.Append(value.Substring(num, num2 - num));
				num2++;
				num = num2;
			}
			else
			{
				num2++;
			}
		}
		stringBuilder.Append(value.Substring(num));
		return stringBuilder.ToString();
	}

	protected virtual XslInstruction FindOptionsParentXslInstruction(XslElement element)
	{
		XslInstruction result = element;
		if (element.ChildInstructions.Count == 1 && element.ChildInstructions[0].InstructionType == XslInstructionType.If)
		{
			result = element.ChildInstructions[0];
		}
		return result;
	}

	internal void RenderHtmlTemplateInternal(TemplateType templateType, HtmlTemplateWriter templateWriter)
	{
		if (templateType != TemplateType.Print)
		{
			templateWriter.WriteStartElement(HtmlElement.Select);
			AddExtraAttributesToInitialElement(templateType, templateWriter);
			HtmlTemplateWriterUtilities.WriteEventHandlers(templateWriter, ControlManifest);
			templateWriter.WriteBreak();
			templateWriter.WriteSpecialElementValue(5);
			templateWriter.WriteEndElement();
		}
		else
		{
			templateWriter.WriteStartElement(HtmlElement.Input);
			templateWriter.WriteAttribute(HtmlAttribute.Type, "text");
			templateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
			AddExtraAttributesToInitialElement(templateType, templateWriter);
			templateWriter.WriteAttribute(HtmlAttribute.HideFocus, "true");
			templateWriter.WriteBreak();
			templateWriter.WriteEndElement();
			templateWriter.WriteBreak();
		}
	}

	internal abstract BaseList InstantiateListControl(Solution solution, XslElement element);

	internal virtual void AddExtraAttributesToInitialElement(TemplateType templateType, HtmlTemplateWriter templateWriter)
	{
	}

	internal abstract string GetTemplateName(TemplateType templateType);

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		if (!scriptRepository.ContainsKnownVariable(templateName))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				RenderHtmlTemplateInternal(templateType, htmlTemplateWriter);
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		UpdateStyleInformation(element);
		UpdateControlAttributeIfNecessary(element, writer);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupWrappingSpanStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesQuirks(browser, wrappedClasses, controlClasses);
		if (browser.RootBrowserType == BrowserType.Netscape)
		{
			foreach (KeyValuePair<CssClassType, List<RuleSet>> classReference in controlClasses.ClassReferences)
			{
				foreach (RuleSet item in classReference.Value)
				{
					Border border = item.Style.Border;
					if ((border.Initialized || border.Width.AllValuesInitialized) && border.Width.AllValuesEqual && border.Width.Left.Value == 0.0)
					{
						item.Style.Border = new Border();
					}
				}
			}
		}
		if (browser.RootBrowserType != BrowserType.IE)
		{
			return;
		}
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		List<RuleSet> list2 = wrappedClasses.ClassReferences[CssClassType.Normal];
		string value = null;
		string value2 = null;
		foreach (RuleSet item2 in list)
		{
			Dictionary<string, string> declarations = item2.Style.Declarations;
			if (declarations.TryGetValue("width", out value2))
			{
				value = value2;
			}
		}
		if (!string.IsNullOrEmpty(value))
		{
			RuleSet ruleSet = list2[list.Count - 1];
			ruleSet.Style.Declarations.Add("width", value);
		}
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (browser.RootBrowserType == BrowserType.Netscape && aspxInfoPathControl.DefinesStyleProperty("height"))
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "height", "auto");
		}
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return true;
	}

	protected virtual void FixAsteriskOffsetsQuirks(IRenderContext renderContext, ref int asteriskOffsetNormal, ref int asteriskOffsetTop)
	{
		if (renderContext.Browser.RootBrowserType != BrowserType.Safari)
		{
			asteriskOffsetTop += 3;
			if (IsRtl(renderContext))
			{
				asteriskOffsetNormal += 3;
			}
			else
			{
				asteriskOffsetNormal -= 3;
			}
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		if (!scriptRepository.ContainsKnownVariable(templateName))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				RenderHtmlTemplateInternal(templateType, htmlTemplateWriter);
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		UpdateStyleInformation(element);
		UpdateControlAttributeIfNecessary(element, writer);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.ProcessNormalizedCssStandards(aspxInfoPathControl, document, browser, view);
		FixBorderStandards(aspxInfoPathControl.CssClasses.ClassReferences);
	}

	private static void FixBorderStandards(Dictionary<CssClassType, List<RuleSet>> classReferences)
	{
		int count = classReferences[CssClassType.Normal].Count;
		if (count > 0)
		{
			Border border = classReferences[CssClassType.Normal][count - 1].Style.Border;
			border.Width.AllSides = new Length(1.0, Length.LengthType.Pixel);
			border.Width.Initialized = true;
			border.Style.AllSides = new BorderStyle(BorderStyle.StyleType.Solid);
			border.Style.Initialized = true;
			border.Color.AllSides = new Microsoft.Office.InfoPath.Server.Converter.Color(System.Drawing.Color.FromArgb(220, 220, 220));
			border.Color.Initialized = true;
		}
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
	}

	protected virtual void FixAsteriskOffsetsStandards(IRenderContext renderContext, ref int asteriskOffsetNormal, ref int asteriskOffsetTop)
	{
		asteriskOffsetTop += 2;
		if (IsRtl(renderContext))
		{
			asteriskOffsetNormal += 2;
		}
		else
		{
			asteriskOffsetNormal -= 2;
		}
	}
}
