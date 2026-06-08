using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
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
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal abstract class BaseControl : IBinarySerializable
{
	internal const string RoundTripDesignerSettingAttribute = "postbackModel";

	private const string RoundTripDesignerSettingAuto = "auto";

	private const string RoundTripDesignerSettingManual = "never";

	private const string RoundTripDesignerSettingAlways = "always";

	internal static ControlManifest BaseControlManifest = ControlManifest.GetControlManifest("BaseControl");

	private ControlField<SnippetElement> _snippetElement;

	private ControlField<Solution> _solution;

	private ControlField<List<ConditionalFormattingCollection>> _conditionalFormattingList;

	private ControlField<bool> _disableEditing;

	private ControlField<Direction> _direction;

	private ControlField<AspxInfoPathControl> _mobileInfoPathControl;

	private ControlField<EffectiveXmlSchemaDatatype.PersistedEffectiveXmlSchemaDatatype> _datatypepersisted;

	private Dictionary<BrowserType, AspxInfoPathControl> _aspxControls;

	protected ControlField<int> _formattingDictionaryIndex;

	protected ControlField<int> _formattingListIndex;

	private ControlField<EffectiveXmlSchemaDatatype> _datatype;

	private ControlField<bool> _hasFilters;

	private ControlField<Dictionary<string, string>> _objectTagDictionary;

	private ControlField<bool> _hasObjectTag;

	private ControlField<ParsedXPath> _filterExpression;

	private ControlField<string> _stringFilterExpression;

	private ControlField<bool> _isFilterAuxDom;

	private ControlField<string> _selectSourceField;

	private ControlField<string> _auxDomName;

	private ControlField<bool> _hasFilterBeenExecuted;

	private ControlField<bool> _hasDependentFields;

	private ControlField<int?> _tabIndex;

	private ControlField<int> _maxTabIndexInSubtree;

	private ControlField<bool?> _has100PercentWidth;

	private ControlField<FilterDependentFields> _filterDependentFields;

	private ControlField<ParsedXPath> _filterSourceField;

	private ControlField<string> _textAlign;

	internal virtual ControlManifest ControlManifest => BaseControlManifest;

	internal ParsedXPath FilterSourceField
	{
		get
		{
			return _filterSourceField.Get();
		}
		set
		{
			_filterSourceField.Set(value);
		}
	}

	internal Dictionary<string, string> ObjectTagDictionary
	{
		get
		{
			return _objectTagDictionary.Get();
		}
		set
		{
			_objectTagDictionary.Set(value);
		}
	}

	internal bool HasObjectTag
	{
		get
		{
			return _hasObjectTag.Get();
		}
		set
		{
			_hasObjectTag.Set(value);
		}
	}

	internal ParsedXPath FilterExpression
	{
		get
		{
			return _filterExpression.Get();
		}
		set
		{
			_filterExpression.Set(value);
		}
	}

	internal string FilterCondition
	{
		get
		{
			return _stringFilterExpression.Get();
		}
		set
		{
			_stringFilterExpression.Set(value);
		}
	}

	internal bool IsFilterAuxDom
	{
		get
		{
			return _isFilterAuxDom.Get();
		}
		set
		{
			_isFilterAuxDom.Set(value);
		}
	}

	internal bool HasDependentFields
	{
		get
		{
			return _hasDependentFields.Get();
		}
		set
		{
			_hasDependentFields.Set(value);
		}
	}

	internal FilterDependentFields FilterDependentFields
	{
		get
		{
			return _filterDependentFields.Get();
		}
		set
		{
			_filterDependentFields.Set(value);
		}
	}

	internal string SelectSourceField
	{
		get
		{
			return _selectSourceField.Get();
		}
		set
		{
			_selectSourceField.Set(value);
		}
	}

	internal string AuxDomName
	{
		get
		{
			return _auxDomName.Get();
		}
		set
		{
			_auxDomName.Set(value);
		}
	}

	protected virtual bool ControlQualifiesForRunTimeRoundTripOptimization => false;

	internal List<ConditionalFormattingCollection> ConditionalFormattings
	{
		get
		{
			return _conditionalFormattingList.Get();
		}
		set
		{
			_conditionalFormattingList.Set(value);
		}
	}

	internal int FormattingDictionaryIndex
	{
		get
		{
			return _formattingDictionaryIndex.Get();
		}
		set
		{
			_formattingDictionaryIndex.Set(value);
		}
	}

	internal int FormattingListIndex
	{
		get
		{
			return _formattingListIndex.Get();
		}
		set
		{
			_formattingListIndex.Set(value);
		}
	}

	internal SnippetElement SnippetElement
	{
		get
		{
			return _snippetElement.Get();
		}
		set
		{
			_snippetElement.Set(value);
		}
	}

	internal EffectiveXmlSchemaDatatype EffectiveXmlSchemaDatatype
	{
		get
		{
			return _datatype.Get();
		}
		set
		{
			_datatype.Set(value);
		}
	}

	internal Solution Solution => _solution.Get();

	internal bool DisableEditing
	{
		get
		{
			return _disableEditing.Get();
		}
		set
		{
			_disableEditing.Set(value);
		}
	}

	internal Direction Direction
	{
		get
		{
			return _direction.Get();
		}
		set
		{
			_direction.Set(value);
		}
	}

	internal ConverterLogLocation LogLocation => GetAspxControl(BrowserType.None).LogLocation;

	internal EffectiveXmlSchemaDatatype.PersistedEffectiveXmlSchemaDatatype Datatypepersisted
	{
		get
		{
			return _datatypepersisted.Get();
		}
		set
		{
			_datatypepersisted.Set(value);
		}
	}

	internal virtual bool AllowBindingToStructuralTypes => true;

	internal virtual bool CanBeMarkedForPostback => true;

	internal AspxInfoPathControl MobileInfoPathControl
	{
		get
		{
			return _mobileInfoPathControl.Get();
		}
		set
		{
			_mobileInfoPathControl.Set(value);
		}
	}

	internal virtual bool MapControl => true;

	internal bool HasFilters
	{
		get
		{
			return _hasFilters.Get();
		}
		set
		{
			_hasFilters.Set(value);
		}
	}

	internal int? TabIndex
	{
		get
		{
			return _tabIndex.Get();
		}
		set
		{
			_tabIndex.Set(value);
		}
	}

	internal int MaxTabIndexInSubtree
	{
		get
		{
			return _maxTabIndexInSubtree.Get();
		}
		set
		{
			_maxTabIndexInSubtree.Set(value);
		}
	}

	internal bool Has100PercentWidth
	{
		get
		{
			bool? value = _has100PercentWidth.Get();
			if (!value.HasValue)
			{
				AspxInfoPathControl aspxControl = GetAspxControl(BrowserType.None);
				value = aspxControl.CssClasses.Contains100PercentWidth();
				_has100PercentWidth.Set(value);
			}
			return value.Value;
		}
		set
		{
			_has100PercentWidth.Set(value);
		}
	}

	internal string TextAlign
	{
		get
		{
			return _textAlign.Get();
		}
		set
		{
			_textAlign.Set(value);
		}
	}

	internal AspxInfoPathControl GetAspxControl(BrowserType browserType)
	{
		if (_aspxControls == null)
		{
			return null;
		}
		if (_aspxControls.Count == 0)
		{
			return null;
		}
		return _aspxControls[browserType];
	}

	internal void SetAspxControl(BrowserType browserType, AspxInfoPathControl control)
	{
		if (_aspxControls != null)
		{
			_aspxControls[browserType] = control;
			control.Control = this;
		}
	}

	internal BaseControl(Solution solution, XslElement element)
	{
		_snippetElement = new ControlField<SnippetElement>();
		_solution = new ControlField<Solution>();
		_conditionalFormattingList = new ControlField<List<ConditionalFormattingCollection>>(4);
		if (this is RichTextCollection)
		{
			_conditionalFormattingList.DisableUpdatesControl();
		}
		_formattingListIndex = new ControlField<int>();
		_formattingDictionaryIndex = new ControlField<int>();
		_disableEditing = new ControlField<bool>();
		_direction = new ControlField<Direction>(3);
		_mobileInfoPathControl = new ControlField<AspxInfoPathControl>();
		_datatypepersisted = new ControlField<EffectiveXmlSchemaDatatype.PersistedEffectiveXmlSchemaDatatype>(2);
		_datatype = new ControlField<EffectiveXmlSchemaDatatype>(2);
		_hasFilters = new ControlField<bool>();
		_objectTagDictionary = new ControlField<Dictionary<string, string>>();
		_hasObjectTag = new ControlField<bool>();
		_filterExpression = new ControlField<ParsedXPath>();
		_stringFilterExpression = new ControlField<string>();
		_isFilterAuxDom = new ControlField<bool>();
		_selectSourceField = new ControlField<string>();
		_auxDomName = new ControlField<string>();
		_hasFilterBeenExecuted = new ControlField<bool>();
		_hasDependentFields = new ControlField<bool>(5);
		_has100PercentWidth = new ControlField<bool?>();
		_tabIndex = new ControlField<int?>();
		_maxTabIndexInSubtree = new ControlField<int>();
		_hasFilterBeenExecuted.DisableUpdatesControl();
		if (SolutionInformation.IsConversionInProgress)
		{
			_aspxControls = new Dictionary<BrowserType, AspxInfoPathControl>();
		}
		_snippetElement.Initialize(new SnippetElement());
		SnippetElement.BaseControl = this;
		_solution.Initialize(solution);
		_conditionalFormattingList.Initialize(new List<ConditionalFormattingCollection>());
		_formattingListIndex.DisableUpdatesControl();
		_formattingListIndex.Initialize(-1);
		_formattingDictionaryIndex.Initialize(-1);
		HandleControlId(element);
		HandleRoundTripSettings(element, this);
		_datatypepersisted.Initialize(new EffectiveXmlSchemaDatatype.PersistedEffectiveXmlSchemaDatatype());
		_has100PercentWidth.Initialize(null);
		_tabIndex.Initialize(null);
		_maxTabIndexInSubtree.Initialize(0);
		_maxTabIndexInSubtree.DisableUpdatesControl();
		_filterDependentFields = new ControlField<FilterDependentFields>();
		_filterDependentFields.DisableUpdatesControl();
		_filterSourceField = new ControlField<ParsedXPath>();
		_filterSourceField.DisableUpdatesControl();
		_textAlign = new ControlField<string>();
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(SnippetElement.SerializedId);
		writer.Write(_disableEditing.Serialize());
		writer.Write((int)_direction.Serialize());
		writer.Write(_hasFilters.Serialize());
		if (HasFilters)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _filterExpression.Serialize());
			writer.Write(_isFilterAuxDom.Serialize());
			if (_isFilterAuxDom.Serialize())
			{
				writer.Write(_auxDomName.Serialize());
			}
			writer.Write(HasDependentFields);
			if (HasDependentFields)
			{
				FilterDependentFields.Serialize(writer);
			}
			writer.Write(_filterSourceField.Get() != null);
			if (_filterSourceField.Get() != null)
			{
				ParsedXPath.SerializationHelper.Serialize(writer, _filterSourceField.Serialize());
			}
		}
		writer.Write(_hasObjectTag.Serialize());
		if (HasObjectTag)
		{
			writer.WriteMap(_objectTagDictionary.Serialize());
		}
		writer.Write(_formattingListIndex.Serialize());
		writer.Write(_formattingDictionaryIndex.Serialize());
		_datatypepersisted.Serialize().Serialize(writer);
		writer.WriteIntOrNull(_tabIndex.Serialize());
		writer.Write(_maxTabIndexInSubtree.Serialize());
		writer.WriteBooleanOrNull(_has100PercentWidth.Serialize());
	}

	public virtual void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		int serializedId = reader.ReadInt32();
		_snippetElement.Deserialize(view.Snippet.GetSnippetById(serializedId));
		SnippetElement.BaseControl = this;
		_disableEditing.Deserialize(reader.ReadBoolean());
		_direction.Deserialize((Direction)reader.ReadInt32());
		_hasFilters.Deserialize(reader.ReadBoolean());
		if (HasFilters)
		{
			ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(Solution.XPathManager);
			_filterExpression.Deserialize(serializationHelper.Deserialize(reader));
			_isFilterAuxDom.Deserialize(reader.ReadBoolean());
			if (IsFilterAuxDom)
			{
				_auxDomName.Deserialize(reader.ReadString());
			}
			HasDependentFields = reader.ReadBoolean();
			if (HasDependentFields)
			{
				if (FilterDependentFields == null)
				{
					FilterDependentFields = new FilterDependentFields(view.Solution, reader);
				}
				FilterDependentFields.Register(this);
			}
			if (reader.ReadBoolean())
			{
				_filterSourceField.Deserialize(serializationHelper.Deserialize(reader));
			}
		}
		_hasObjectTag.Deserialize(reader.ReadBoolean());
		if (HasObjectTag)
		{
			_objectTagDictionary.Deserialize(new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase));
			reader.ReadMap(ObjectTagDictionary);
		}
		_formattingListIndex.Deserialize(reader.ReadInt32());
		_formattingDictionaryIndex.Deserialize(reader.ReadInt32());
		if (FormattingListIndex >= 0)
		{
			ConditionalFormattings = view.ConditionalFormattings.ConditionalFormattingCollection[FormattingListIndex];
			foreach (ConditionalFormattingCollection conditionalFormatting in ConditionalFormattings)
			{
				conditionalFormatting.BaseControl = this;
			}
		}
		_datatypepersisted.Deserialize(new EffectiveXmlSchemaDatatype.PersistedEffectiveXmlSchemaDatatype());
		Datatypepersisted.Deserialize(reader);
		_tabIndex.Deserialize(reader.ReadIntOrNull());
		_maxTabIndexInSubtree.Deserialize(reader.ReadInt32());
		_has100PercentWidth.Deserialize(reader.ReadBooleanOrNull());
	}

	public virtual string SerializationTypeName()
	{
		return ControlManifest.ControlName;
	}

	internal bool IsRtl(IRenderContext renderContext)
	{
		return IsRtl(renderContext.CurrentView.ViewControl);
	}

	internal bool IsRtl(View view)
	{
		if (Direction != Direction.RTL)
		{
			if (Direction == Direction.Inherit)
			{
				return view.Direction == Direction.RTL;
			}
			return false;
		}
		return true;
	}

	internal void HandleControlId(XslElement element)
	{
		if (element != null)
		{
			string controlId = ConverterUtils.GetControlId(element);
			SnippetElement.CtrlId = controlId;
			element.LogLocation.ControlId = controlId;
		}
	}

	internal static void HandleRoundTripSettings(XslElement element, BaseControl control)
	{
		if (element == null)
		{
			return;
		}
		XslAttribute attribute = element.GetAttribute("postbackModel", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			string value = attribute.GetValue();
			switch (value)
			{
			case "auto":
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1819960375u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Attribute {0}, Model: {1}", value, control.SnippetElement.RoundTripModel);
				}
				break;
			case "never":
				control.SnippetElement.SetRoundtripModelToForbidden();
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1819960376u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Attribute {0}, Model: {1}", value, control.SnippetElement.RoundTripModel);
				}
				break;
			case "always":
				control.SnippetElement.SetRoundtripModelToAlways();
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1819960377u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Attribute {0}, Model: {1}", value, control.SnippetElement.RoundTripModel);
				}
				break;
			default:
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1819960624u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Unknown Attribute {0}, Model: {1}", value, control.SnippetElement.RoundTripModel);
				}
				break;
			}
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819960625u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: No Attribute, Model: {0}", control.SnippetElement.RoundTripModel);
		}
	}

	internal void ClearConverterControls()
	{
		_aspxControls = null;
	}

	internal virtual bool IsImmutable()
	{
		return true;
	}

	internal ConditionalFormattingCollection Formatting(int appliedConditionalFormatting)
	{
		if (appliedConditionalFormatting < 0)
		{
			return null;
		}
		return ConditionalFormattings[appliedConditionalFormatting];
	}

	internal virtual void ProcessPostSnippetInitializations()
	{
	}

	internal virtual void ProcessXmlToEdit(XmlToEdit xmlToEdit)
	{
	}

	internal virtual void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
	}

	protected string RegisterExpression(ParsedXPath expression, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator)
	{
		string expressionName;
		PostbackReason postbackReason;
		List<SnippetNavigator> list = ViewPathUtils.FindSourcesInSnippet(view, snippetNavigator, expression, out expressionName, AutoAnnotate.Sources | AutoAnnotate.Target, Solution, out postbackReason, isFilterExpression: false);
		if (list != null)
		{
			SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshTargetDataAction());
			{
				foreach (SnippetNavigator item in list)
				{
					SnippetElement snippetElement = item.SnippetElement;
					snippetElement.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(snippetElement, SnippetElement, item.VisitedRepeatingSnippets)));
				}
				return expressionName;
			}
		}
		return null;
	}

	internal virtual bool ExplicitlyAddXmlToEdits()
	{
		return false;
	}

	internal virtual EditingMenuItem[] RenderControlSpecificMenuScript(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, ViewScriptVariableDispenser viewScriptVariableDispenser)
	{
		return new EditingMenuItem[0];
	}

	internal virtual int CalculateConditionalFormattings(XPathNavigator context, IRenderContext renderContext)
	{
		int result = -1;
		for (int i = 0; i < ConditionalFormattings.Count; i++)
		{
			ConditionalFormattingCollection collection = ConditionalFormattings[i];
			if (ConditionalFormattingCollection.EvaluateExpression(context, collection))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	internal virtual bool SetAttachment(byte[] fileBuffer, string fileName, XPathNavigator node)
	{
		return false;
	}

	public virtual string FormatStylesToOverrideSPDefaultCss(string style)
	{
		return style;
	}

	internal static string AddImportant(string fullStyle, string[] stylesToFix)
	{
		char[] separator = new char[1] { ';' };
		char[] separator2 = new char[1] { ':' };
		if (string.IsNullOrEmpty(fullStyle) || stylesToFix == null || stylesToFix.Length == 0)
		{
			return fullStyle;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = fullStyle.Split(separator);
		bool flag = true;
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(separator2);
			if (!flag)
			{
				stringBuilder.Append(';');
			}
			flag = false;
			stringBuilder.Append(text);
			if (array3.Length == 0)
			{
				continue;
			}
			foreach (string value in stylesToFix)
			{
				if (array3[0].Trim().Equals(value, StringComparison.InvariantCultureIgnoreCase) && !text.ToLowerInvariant().Contains("!important"))
				{
					stringBuilder.Append(" !important");
				}
			}
		}
		if (fullStyle.EndsWith(";"))
		{
			stringBuilder.Append(';');
		}
		return stringBuilder.ToString();
	}

	protected virtual bool SpecialCaseStyles()
	{
		return false;
	}

	protected virtual void RenderClientSnippetContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected virtual void GetAsteriskOffsets(IRenderContext renderContext, out int asteriskOffsetNormal, out int asteriskOffsetTop, out int errorMessageOffsetNormal, out int errorMessageOffsetTop)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		asteriskOffsetNormal = 0;
		asteriskOffsetTop = 0;
		errorMessageOffsetNormal = 0;
		errorMessageOffsetTop = 0;
		bool flag = IsRtl(renderContext);
		AspxInfoPathControl aspxControl = GetAspxControl(renderContext.Browser.Type);
		AspxControlCssClasses cssClasses = aspxControl.CssClasses;
		if (cssClasses != null && cssClasses.ClassReferences != null && cssClasses.ClassReferences[CssClassType.Normal] != null && cssClasses.ClassReferences[CssClassType.Normal].Count > 0)
		{
			CssStyle effectiveCssStyle = cssClasses.GetEffectiveCssStyle(CssClassType.Normal, "border");
			Border border = effectiveCssStyle.Border;
			if (border != null && ((border.Width != null) & border.Width.Initialized))
			{
				num = GetLength(border.Width.Left);
				num3 = GetLength(border.Width.Right);
				num2 = GetLength(border.Width.Top);
			}
			CssStyle effectiveCssStyle2 = cssClasses.GetEffectiveCssStyle(CssClassType.Normal, "margin");
			Thickness margin = effectiveCssStyle2.Margin;
			if (margin != null && margin.Initialized)
			{
				num5 = GetLength(margin.Left);
				num4 = GetLength(margin.Top);
				num6 = GetLength(margin.Right);
			}
		}
		AspxControlCssClasses wrappedCssClasses = aspxControl.WrappedCssClasses;
		if (wrappedCssClasses != null && wrappedCssClasses.ClassReferences != null && wrappedCssClasses.ClassReferences[CssClassType.Normal] != null && cssClasses.ClassReferences[CssClassType.Normal].Count > 0)
		{
			CssStyle effectiveCssStyle3 = wrappedCssClasses.GetEffectiveCssStyle(CssClassType.Normal, "padding");
			if (effectiveCssStyle3 != null && effectiveCssStyle3.Initialized && effectiveCssStyle3.Padding.Initialized)
			{
				Thickness padding = effectiveCssStyle3.Padding;
				num8 = GetLength(padding.Left);
				num7 = GetLength(padding.Top);
				num9 = GetLength(padding.Right);
			}
			Border border2 = wrappedCssClasses.GetEffectiveCssStyle(CssClassType.Normal, "border").Border;
			if (border2 != null && ((border2.Width != null) & border2.Width.Initialized))
			{
				num11 = GetLength(border2.Width.Left);
				num12 = GetLength(border2.Width.Right);
				num10 = GetLength(border2.Width.Top);
			}
		}
		int num13 = num5 + num - num8;
		int num14 = -num6 - num3 + num9;
		asteriskOffsetTop = num4 + num2 - num7;
		asteriskOffsetNormal = (flag ? num13 : num14);
		errorMessageOffsetNormal = (flag ? (num9 + num12) : (-num8 - num11));
		errorMessageOffsetTop = -num7 - num10;
	}

	protected static int GetLength(Length length)
	{
		if (length != null && length.Initialized && !double.IsNaN(length.Value))
		{
			Length length2 = CssBoxModelUtils.ConvertLengthToBoxModelUnit(length, Length.LengthType.Pixel);
			if (length2.Initialized)
			{
				return Convert.ToInt32(length2.Value);
			}
		}
		return 0;
	}

	protected abstract void RenderClientSnippetDataInformationContent(ScriptWriter writer);

	protected virtual void RenderClientSnippetDataInformation(ScriptWriter writer)
	{
		writer.WriteStartArray();
		RenderClientSnippetDataInformationContent(writer);
		writer.WriteStartArray();
		if (SnippetElement != null)
		{
			SnippetElement.DataActions.WriteActions(writer);
		}
		writer.WriteEndArray();
		writer.WriteEndArray();
	}

	internal void RenderClientViewData(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		RenderClientViewDataInternal(context, renderContext, writer, renderData: true);
	}

	internal void RenderEmptyClientViewData(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		RenderClientViewDataInternal(context, renderContext, writer, renderData: false);
	}

	private void RenderClientViewDataInternal(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer, bool renderData)
	{
		int conditionalFormattingToApply = CalculateConditionalFormattings(context, renderContext);
		bool isMslb = this is MultiSelectListBoxCollection;
		writer.WriteStartArray();
		writer.WriteValue(SnippetElement.SerializedId);
		RenderClientViewDataContent(context, renderContext, writer, renderData);
		WriteConditionalFormattingInformation(writer, conditionalFormattingToApply, isMslb);
		WriteConditionalDisablingInformation(writer, conditionalFormattingToApply);
		WriteConditionalVisibleInformation(writer, conditionalFormattingToApply, isMslb);
		WriteRoundTripInformation(renderContext, writer);
		WriteFilterInformation(context, renderContext, writer);
		writer.WriteEndArray();
	}

	private void WriteRoundTripInformation(IRenderContext renderContext, ScriptWriter writer)
	{
		RuntimeRoundTripModel value = CalculateRuntimeRoundTripModel(renderContext, SnippetElement);
		writer.WriteValue((int)value);
	}

	private void WriteConditionalVisibleInformation(ScriptWriter writer, int conditionalFormattingToApply, bool isMslb)
	{
		if (conditionalFormattingToApply >= 0 && conditionalFormattingToApply < ConditionalFormattings.Count && (SnippetElement.Type != SnippetEntryType.Repeating || isMslb))
		{
			writer.WriteValue(ConditionalFormattings[conditionalFormattingToApply].Visibility);
		}
		else
		{
			writer.WriteValue(value: false);
		}
	}

	private void WriteConditionalDisablingInformation(ScriptWriter writer, int conditionalFormattingToApply)
	{
		if (conditionalFormattingToApply >= 0 && conditionalFormattingToApply < ConditionalFormattings.Count)
		{
			writer.WriteValue(ConditionalFormattings[conditionalFormattingToApply].Disable);
		}
		else
		{
			writer.WriteValue(value: false);
		}
	}

	private void WriteConditionalFormattingInformation(ScriptWriter writer, int conditionalFormattingToApply, bool isMslb)
	{
		if (conditionalFormattingToApply >= 0 && conditionalFormattingToApply < ConditionalFormattings.Count && (SnippetElement.Type != SnippetEntryType.Repeating || isMslb))
		{
			writer.WriteValue(ConditionalFormattings[conditionalFormattingToApply].FormattingIndex);
		}
		else
		{
			writer.WriteValue(-1);
		}
	}

	protected void WriteFilterInformation(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		if (SnippetElement.Parent == null || SnippetElement.Parent.BaseControl == null || !SnippetElement.Parent.BaseControl.HasFilters)
		{
			return;
		}
		Document document = renderContext as Document;
		bool value = true;
		if (!(SnippetElement.Parent.BaseControl is CollectionControl collectionControl) || document == null)
		{
			return;
		}
		Dictionary<int, bool> dictionary = null;
		context?.MoveToParent();
		IInfoPathNodeMetadata infoPathNodeMetadata = context as IInfoPathNodeMetadata;
		bool filterHasBeenExecuted = infoPathNodeMetadata.Metadata.FilterHasBeenExecuted;
		dictionary = infoPathNodeMetadata.Metadata.FilteredNodeList;
		if (!filterHasBeenExecuted)
		{
			if (dictionary != null && dictionary.TryGetValue(collectionControl.CurrentRowCount, out value))
			{
				writer.WriteValue(value);
			}
		}
		else if (dictionary != null && dictionary.TryGetValue(collectionControl.CurrentRowCount, out value))
		{
			writer.WriteValue(value);
		}
		else
		{
			writer.WriteValue(value: true);
		}
	}

	protected virtual string ProcessXmlValueForControl(string xmlValue)
	{
		return xmlValue;
	}

	protected virtual string GenerateValueForProcessing(ControlViewData controlViewData)
	{
		return controlViewData.SelectedValue.Value;
	}

	internal virtual SnippetNavigator AdjustConditionalFormattingTargetNavigator(Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator targetNavigator)
	{
		return targetNavigator;
	}

	internal virtual string GetFormattedValue(XPathNavigator selectedValue, string unformattedValue)
	{
		FormattingInfo formattingInfo = SnippetElement.FormattingInfo;
		if (formattingInfo != null && GenericUtils.IsDatatypeValid(SnippetElement, unformattedValue))
		{
			return formattingInfo.Format(unformattedValue);
		}
		return unformattedValue;
	}

	internal virtual ControlViewData GetControlViewData(XPathNavigator context, IRenderContext renderContext)
	{
		ControlViewData controlViewData = new ControlViewData
		{
			RuntimeMultipleBinding = -1
		};
		if (SnippetElement.Type == SnippetEntryType.Unbindable)
		{
			controlViewData.UnformattedValue = "";
			controlViewData.FormattedValue = "";
			controlViewData.SelectedValue = null;
			controlViewData.Unbound = true;
			controlViewData.Disabled = false;
		}
		else
		{
			if (SnippetElement.BindingXPath != null)
			{
				XPathNodeIterator xPathNodeIterator = context.Select(SnippetElement.BindingXPath.ExpressionClone);
				if (xPathNodeIterator.MoveNext())
				{
					controlViewData.SelectedValue = xPathNodeIterator.Current.Clone();
					if (xPathNodeIterator.MoveNext())
					{
						controlViewData.Disabled = true;
					}
					else
					{
						controlViewData.Signed = InfoPathNodeMetadata.GetIsSigned(xPathNodeIterator.Current);
						if (SnippetElement.MultipleBindingClass != -1)
						{
							controlViewData.RuntimeMultipleBinding = renderContext.MultipleBindingState.GetMultipleBindingClassId(controlViewData.SelectedValue);
						}
					}
				}
				else
				{
					controlViewData.Unbound = true;
					controlViewData.Disabled = true;
				}
			}
			if (controlViewData.SelectedValue == null)
			{
				controlViewData.UnformattedValue = "";
				controlViewData.FormattedValue = "";
				controlViewData.Unbound = true;
				controlViewData.Disabled = true;
			}
			else
			{
				controlViewData.UnformattedValue = ProcessXmlValueForControl(GenerateValueForProcessing(controlViewData));
				FormattingInfo formattingInfo = SnippetElement.FormattingInfo;
				if (formattingInfo != null && controlViewData.SelectedValue != null && GenericUtils.IsDatatypeValid(SnippetElement, controlViewData.UnformattedValue))
				{
					controlViewData.FormattedValue = GetFormattedValue(controlViewData.SelectedValue, controlViewData.UnformattedValue);
				}
				else
				{
					controlViewData.FormattedValue = GetFormattedValue(controlViewData.SelectedValue, controlViewData.UnformattedValue);
				}
			}
		}
		return controlViewData;
	}

	internal bool RenderMobileClientViewControls(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, MobileXmlFormView hostingForm, AspxInfoPathControl aspxControl, MobileControl control)
	{
		return RenderMobileClientViewData(sender, context, renderContext, viewPosition, currentViewPosition, aspxControl, hostingForm, control);
	}

	internal bool RenderMobileClientViewData(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl control)
	{
		int num = CalculateConditionalFormattings(context, renderContext);
		if (num < 0 || (num >= 0 && !ConditionalFormattings[num].Visibility && (!ConditionalFormattings[num].Disable || (ConditionalFormattings[num].Disable && RenderDisabled()))))
		{
			return RenderMobileClientViewDataContent(sender, context, renderContext, viewPosition, currentViewPosition, aspxControl, hostingForm, control, num);
		}
		return false;
	}

	internal virtual bool RenderDisabled()
	{
		return false;
	}

	internal virtual void RegisterScriptReferences(ScriptIncludes includes, AspxInfoPathControl aspxControl)
	{
		includes.AddFileReference(ScriptIncludes.ScriptFile.Core);
	}

	internal virtual void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		if (HasFilters)
		{
			images.AddImage(ServerFile.FilterRefreshSelected);
			images.AddImage(ServerFile.FilterRefreshUnselected);
		}
	}

	protected static RuntimeRoundTripModel CalculateRuntimeRoundTripModel(IRenderContext renderContext, SnippetElement snippet)
	{
		RuntimeRoundTripModel runtimeRoundTripModel = RuntimeRoundTripModel.NotNeeded;
		ParsedXPath parsedXPath = snippet.ItemBindingXPath;
		if (parsedXPath == null)
		{
			parsedXPath = snippet.BindingXPath;
		}
		if (parsedXPath != null)
		{
			string domName = parsedXPath.DomName;
			runtimeRoundTripModel = ((string.IsNullOrEmpty(domName) || renderContext.DataAdapters == null || renderContext.DataAdapters[domName].DataSize <= 16384) ? RuntimeRoundTripModel.NotNeeded : RuntimeRoundTripModel.Required);
		}
		else
		{
			runtimeRoundTripModel = RuntimeRoundTripModel.NotNeeded;
		}
		return CalculateDataFormattingRuntimeRoundTripModel(renderContext, snippet, runtimeRoundTripModel);
	}

	protected static RuntimeRoundTripModel CalculateDataFormattingRuntimeRoundTripModel(IRenderContext renderContext, SnippetElement snippet, RuntimeRoundTripModel currentRoundTripModel)
	{
		RuntimeRoundTripModel result = currentRoundTripModel;
		if (currentRoundTripModel != RuntimeRoundTripModel.Required && !(Thread.CurrentThread.CurrentCulture.Calendar is GregorianCalendar))
		{
			if (DateFormattingInfo.HasStarDateFormatting(snippet.FormattingInfo))
			{
				result = RuntimeRoundTripModel.Required;
			}
			else if (snippet.MultipleBindingClass != -1)
			{
				foreach (SnippetElement item in renderContext.CurrentView.Snippet.GetMultiplyBoundSnippet(snippet.MultipleBindingClass))
				{
					if (DateFormattingInfo.HasStarDateFormatting(item.FormattingInfo))
					{
						result = RuntimeRoundTripModel.Required;
					}
				}
			}
		}
		return result;
	}

	protected abstract void RenderClientViewDataContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer, bool renderData);

	protected abstract bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting);

	internal static string BuildMobileControlId(string currentViewPosition, string snippetElementId)
	{
		return currentViewPosition + "_" + snippetElementId;
	}

	internal static string BuildMobileControlId(string currentViewPosition, string snippetElementId, int index)
	{
		return currentViewPosition + "_" + snippetElementId + index.ToString(CultureInfo.InvariantCulture);
	}

	internal static bool IsMobileControlVisible(string viewPosition, string controlViewPosition)
	{
		if (viewPosition.Length > controlViewPosition.Length)
		{
			return false;
		}
		if (controlViewPosition.StartsWith(viewPosition, StringComparison.Ordinal))
		{
			if (controlViewPosition.Length > viewPosition.Length)
			{
				return controlViewPosition[viewPosition.Length] == '_';
			}
			return true;
		}
		return false;
	}

	internal static bool IsMobileControlRendered(string viewPosition, string controlViewPosition)
	{
		if (viewPosition.Length <= controlViewPosition.Length)
		{
			return IsMobileControlVisible(viewPosition, controlViewPosition);
		}
		if (viewPosition.StartsWith(controlViewPosition, StringComparison.Ordinal))
		{
			return viewPosition[controlViewPosition.Length] == '_';
		}
		return false;
	}

	internal virtual void OnControlTreeVisit(ControlTreeVisitor visitor)
	{
	}

	internal abstract bool ContainsErrors(XPathNavigator context, IRenderContext renderContext);

	internal virtual ControlMatchType DetectControl(XslElement element)
	{
		if (Solution.Information.MinimalClientToOpen >= ControlManifest.MinInfoPathVersion && ConverterUtils.CompareXctName(element, ControlManifest.XctName))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal abstract BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution);

	internal virtual void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
	}

	internal abstract void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType);

	internal abstract void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement);

	protected virtual void RenderClientSnippetContentQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	internal void RenderClientSnippetQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(SnippetElement.SerializedId);
		writer.WriteValue(SnippetElement.Id);
		writer.WriteValue(ControlManifest.ScriptClass);
		AspxInfoPathControl aspxControl = GetAspxControl(renderContext.Browser.Type);
		if ((aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.Repeating || aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.VirtualCollection || aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.SingleCollection) && !aspxControl.Control.SpecialCaseStyles())
		{
			AspxControlCssClasses aspxControlCssClasses = new AspxControlCssClasses();
			aspxControlCssClasses.RenderForClientSnippet(writer);
		}
		else
		{
			if (aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.CollectionItem && !aspxControl.Control.SpecialCaseStyles())
			{
				aspxControl = aspxControl.Control.SnippetElement.Parent.BaseControl.GetAspxControl(renderContext.Browser.Type);
			}
			aspxControl.CssClasses.RenderForClientSnippet(writer);
		}
		writer.WriteValue((int)SnippetElement.RoundTripModel);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819960629u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Value {0}, string {1}, Id: {2}", (int)SnippetElement.RoundTripModel, SnippetElement.RoundTripModel.ToString(), SnippetElement.Id);
		}
		writer.WriteValue((int)SnippetElement.Type);
		RenderClientSnippetContentQuirks(writer, renderContext);
		RenderClientSnippetDataInformation(writer);
		writer.WriteLiteralValue(ControlManifest.StripWrappingSpan ? ScriptWriter.Literal.False : ScriptWriter.Literal.True);
		writer.WriteValue((int)SnippetElement.PostbackReason);
		writer.WriteValue((int)Direction);
		writer.WriteLiteralValue(ControlManifest.ShowHoverState ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.ShowSelectionState ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.SupportsAsterisk ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.SupportsErrorTip ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.SupportsSignIcon ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.ContentEditable ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		if (TabIndex.HasValue)
		{
			writer.WriteValue(TabIndex.Value);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteValue(MaxTabIndexInSubtree);
		writer.WriteValue((int)ControlManifest.GetRoutedScriptEvents());
		writer.WriteEndArray();
	}

	internal virtual void FixUp100PercentageWidthQuirks(Browser browser, AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
	}

	internal virtual void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
	}

	internal abstract void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType);

	internal abstract void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement);

	protected virtual void RenderClientSnippetContentStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	internal void RenderClientSnippetStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(SnippetElement.SerializedId);
		writer.WriteValue(SnippetElement.Id);
		writer.WriteValue(ControlManifest.ScriptClass);
		AspxInfoPathControl aspxControl = GetAspxControl(renderContext.Browser.Type);
		if ((aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.Repeating || aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.VirtualCollection || aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.SingleCollection) && !aspxControl.Control.SpecialCaseStyles())
		{
			AspxControlCssClasses aspxControlCssClasses = new AspxControlCssClasses();
			aspxControlCssClasses.RenderForClientSnippet(writer);
		}
		else
		{
			if (aspxControl.Control.ControlManifest.SnippetEntryType == SnippetEntryType.CollectionItem && !aspxControl.Control.SpecialCaseStyles())
			{
				aspxControl = aspxControl.Control.SnippetElement.Parent.BaseControl.GetAspxControl(renderContext.Browser.Type);
			}
			aspxControl.CssClasses.RenderForClientSnippet(writer);
		}
		writer.WriteValue((int)SnippetElement.RoundTripModel);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819960630u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Value {0}, string {1}, Id: {2}", (int)SnippetElement.RoundTripModel, SnippetElement.RoundTripModel.ToString(), SnippetElement.Id);
		}
		writer.WriteValue((int)SnippetElement.Type);
		RenderClientSnippetContentStandards(writer, renderContext);
		RenderClientSnippetDataInformation(writer);
		writer.WriteLiteralValue(ControlManifest.StripWrappingSpan ? ScriptWriter.Literal.False : ScriptWriter.Literal.True);
		writer.WriteValue((int)SnippetElement.PostbackReason);
		writer.WriteValue((int)Direction);
		writer.WriteLiteralValue(ControlManifest.ShowHoverState ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.ShowSelectionState ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.SupportsAsterisk ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.SupportsErrorTip ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.SupportsSignIcon ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		writer.WriteLiteralValue(ControlManifest.ContentEditable ? ScriptWriter.Literal.True : ScriptWriter.Literal.False);
		if (TabIndex.HasValue)
		{
			writer.WriteValue(TabIndex.Value);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteValue(MaxTabIndexInSubtree);
		writer.WriteValue((int)ControlManifest.GetRoutedScriptEvents());
		writer.WriteEndArray();
	}

	internal virtual void FixUp100PercentageWidthStandards(AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
	}
}
