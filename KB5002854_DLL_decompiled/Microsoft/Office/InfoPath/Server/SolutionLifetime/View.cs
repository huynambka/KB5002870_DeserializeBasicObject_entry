using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.MobileControls;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class View : ISolutionComponent, IBinarySerializable
{
	internal class ConversionData
	{
		internal enum InnerNodeType
		{
			None,
			Inner,
			Descendant
		}

		private ScriptRepository _scriptRepository;

		private List<BaseControl> _calculatedControls;

		private List<ParsedXPath> _unprocessedRoots;

		private Dictionary<SnippetElement, bool> _unprocessedSnippets;

		private bool _unsafeHtmlWarningLogged;

		private int _currentMultipleBindingClassId;

		private Dictionary<XmlSchemaObject, Tuple2<EffectiveXmlSchemaDatatype, InnerNodeType>> _innerNodeMap;

		internal ScriptRepository ScriptRepository => _scriptRepository;

		internal List<BaseControl> CalculatedControls => _calculatedControls;

		internal List<ParsedXPath> UnprocessedRoots => _unprocessedRoots;

		internal Dictionary<SnippetElement, bool> UnprocessedSnippets => _unprocessedSnippets;

		internal Dictionary<XmlSchemaObject, Tuple2<EffectiveXmlSchemaDatatype, InnerNodeType>> InnerNodeMap => _innerNodeMap;

		internal bool UnsafeHtmlWarningLogged
		{
			get
			{
				return _unsafeHtmlWarningLogged;
			}
			set
			{
				_unsafeHtmlWarningLogged = value;
			}
		}

		internal int CurrentMultipleBindingClassId
		{
			get
			{
				return _currentMultipleBindingClassId;
			}
			set
			{
				_currentMultipleBindingClassId = value;
			}
		}

		internal ConversionData(Solution solution)
		{
			string variablePrefix = string.Empty;
			if (solution != null)
			{
				variablePrefix = SolutionConverter.GetUniqueId(solution);
			}
			_scriptRepository = new ScriptRepository(variablePrefix);
			_calculatedControls = new List<BaseControl>();
			_unprocessedRoots = new List<ParsedXPath>();
			_unprocessedSnippets = new Dictionary<SnippetElement, bool>();
			_innerNodeMap = new Dictionary<XmlSchemaObject, Tuple2<EffectiveXmlSchemaDatatype, InnerNodeType>>();
		}
	}

	private const string DesignModeProtected = "protected";

	private const string DesignModeNormal = "normal";

	private string _name;

	private string _caption;

	private string _printViewName;

	private bool _showMenuItem;

	private SolutionFile _file;

	private Buttons _buttons;

	private ScriptIncludes _scriptIncludes;

	private Solution _solution;

	private bool _needsWebUrl;

	private XPathNavigator _manifestElement;

	private ConversionData _converterData;

	private PredownloadImages _predownloadImages;

	private bool _readOnly;

	private bool _clientOnly;

	private bool _requiresRichTextScript;

	private bool _hasBasicRichText;

	private bool _requiresCustomControlsCSS;

	private int _richTextLCID;

	private DesignMode _designMode;

	private CustomControls _customControlsCollection;

	internal AspxDocument _mobileAspxDocument;

	private Dictionary<BrowserType, GeneratedFiles> _generatedFiles;

	private Editing _editing;

	private SnippetTree _snippet;

	private Microsoft.Office.InfoPath.Server.Controls.View _viewControl;

	private XslTransform _xsltCompiledCommand;

	private static object _xsltLockObject = new object();

	private ConditionalFormattings _conditionalFormattings;

	private Filters _filters;

	private Dictionary<XslInstruction, string> _repeatingSectionFilterList;

	internal Dictionary<XslInstruction, string> RepeatingSectionFilterList
	{
		get
		{
			return _repeatingSectionFilterList;
		}
		set
		{
			_repeatingSectionFilterList = value;
		}
	}

	internal SolutionFile OriginalFile => _file;

	internal string Name => _name;

	internal string Caption => _caption;

	internal string PrintViewName => _printViewName;

	internal bool ShowMenuItem => _showMenuItem;

	internal bool ReadOnly => _readOnly;

	internal bool ClientOnly => _clientOnly;

	internal bool RequiresRichTextScript
	{
		get
		{
			return _requiresRichTextScript;
		}
		set
		{
			_requiresRichTextScript = value;
		}
	}

	internal bool HasBasicRichText
	{
		get
		{
			return _hasBasicRichText;
		}
		set
		{
			_hasBasicRichText = value;
		}
	}

	internal bool RequiresCustomControlsCSS
	{
		get
		{
			return _requiresCustomControlsCSS;
		}
		set
		{
			_requiresCustomControlsCSS = value;
		}
	}

	internal int RichTextLCID
	{
		get
		{
			return _richTextLCID;
		}
		set
		{
			_richTextLCID = value;
		}
	}

	internal DesignMode DesignMode => _designMode;

	internal ConditionalFormattings ConditionalFormattings => _conditionalFormattings;

	internal Filters Filters => _filters;

	internal CustomControls CustomControlsCollection => _customControlsCollection;

	internal XPathNavigator ManifestElement => _manifestElement;

	internal Editing Editing => _editing;

	internal Dictionary<BrowserType, GeneratedFiles> GeneratedFiles => _generatedFiles;

	internal SnippetTree Snippet
	{
		get
		{
			return _snippet;
		}
		set
		{
			_snippet = value;
		}
	}

	internal Microsoft.Office.InfoPath.Server.Controls.View ViewControl
	{
		get
		{
			return _viewControl;
		}
		set
		{
			_viewControl = value;
		}
	}

	internal Buttons Buttons => _buttons;

	internal ScriptIncludes ScriptIncludes => _scriptIncludes;

	internal PredownloadImages PredownloadImages => _predownloadImages;

	internal ConversionData ConverterData => _converterData;

	internal bool NeedsWebUrl => _needsWebUrl;

	internal Solution Solution => _solution;

	internal XslTransform CompiledXsltCommand
	{
		get
		{
			if (_xsltCompiledCommand == null)
			{
				lock (_xsltLockObject)
				{
					if (_xsltCompiledCommand == null)
					{
						string s = null;
						using (Stream input = OriginalFile.ReadFile())
						{
							XmlReader reader = XmlReader.Create(input, SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput));
							XslStyleSheet xslStyleSheet = new XslStyleSheet(OriginalFile.Name, new ConverterLog(), SolutionConverter.GetUniqueId(_solution));
							xslStyleSheet.Parse(reader);
							XslFixUpVisitor xslFixUpVisitor = new XslFixUpVisitor();
							if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
							{
								ULS.SendTraceTag(1831954744u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering xsl fixup visit style sheet. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
							}
							try
							{
								xslFixUpVisitor.VisitStyleSheet(xslStyleSheet);
							}
							catch (XslRecursiveDepthException innerException)
							{
								throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterXslStackOverflow, innerException);
							}
							finally
							{
								if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
								{
									ULS.SendTraceTag(1831954745u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving xsl fixup visit style sheet. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
								}
							}
							s = xslFixUpVisitor.FixedUpXsl;
						}
						XslTransform xslTransform = new XslTransform();
						xslTransform.Load(XmlReader.Create(new StringReader(s)));
						_xsltCompiledCommand = xslTransform;
					}
				}
			}
			return _xsltCompiledCommand;
		}
	}

	internal AspxDocument MobileAspxDocument
	{
		get
		{
			return _mobileAspxDocument;
		}
		set
		{
			_mobileAspxDocument = value;
		}
	}

	internal View(Solution solution)
	{
		_name = string.Empty;
		_caption = string.Empty;
		_printViewName = string.Empty;
		_buttons = new Buttons();
		_scriptIncludes = new ScriptIncludes();
		_solution = solution;
		_predownloadImages = new PredownloadImages();
		_generatedFiles = new Dictionary<BrowserType, GeneratedFiles>(EnumComparer.IntValue(BrowserType.None));
		_converterData = new ConversionData(solution);
		_conditionalFormattings = new ConditionalFormattings(solution);
		_customControlsCollection = new CustomControls();
		_designMode = DesignMode.Normal;
		_filters = new Filters(solution);
		_repeatingSectionFilterList = new Dictionary<XslInstruction, string>(10);
	}

	public void Parse(XPathNavigator viewElement, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		string text = null;
		_name = viewElement.GetAttribute("name", string.Empty);
		_caption = viewElement.GetAttribute("caption", string.Empty);
		_printViewName = viewElement.GetAttribute("printView", string.Empty);
		string text2 = XPathPrintVisitor.EscapeQuotesForXPath(_name);
		XPathNavigator xPathNavigator = viewElement.SelectSingleNode("//xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension[@ref=" + text2 + "]", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_readOnly = xPathNavigator.GetAttribute("readOnly", string.Empty) == "yes";
			_clientOnly = xPathNavigator.GetAttribute("clientOnly", string.Empty) == "yes";
			text = xPathNavigator.GetAttribute("designMode", string.Empty);
		}
		string attribute;
		if ((attribute = viewElement.GetAttribute("designMode", string.Empty)) != null && attribute == "protected")
		{
			if (text != null && text.Equals("normal", StringComparison.Ordinal))
			{
				_designMode = DesignMode.Normal;
			}
			else
			{
				_designMode = DesignMode.Protected;
			}
		}
		else if (!string.IsNullOrEmpty(text) && !text.Equals("normal", StringComparison.Ordinal))
		{
			_designMode = DesignMode.Protected;
		}
		else
		{
			_designMode = DesignMode.Normal;
		}
		if (ClientOnly || DesignMode == DesignMode.Protected)
		{
			return;
		}
		if (viewElement.GetAttribute("showMenuItem", string.Empty) == "yes")
		{
			_showMenuItem = true;
		}
		_manifestElement = viewElement.Clone();
		XPathNavigator xPathNavigator2 = viewElement.SelectSingleNode("xsf:mainpane/@transform", solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			string value = xPathNavigator2.Value;
			if (_solution.Files.TryGetValue(value, out var value2))
			{
				_file = value2;
			}
			else
			{
				_solution.ConverterLog.Add(ConverterLogId.ViewSwitchNoViewXsl, ConverterLogLocation.Manifest(xPathNavigator2));
			}
		}
		_editing = new Editing();
		_editing.Parse(viewElement, solutionNamespaceManager, _solution);
		if (viewElement.SelectSingleNode("xsf:toolbar", solutionNamespaceManager) != null)
		{
			_solution.ConverterLog.Add(ConverterLogId.ViewAttributeNotSupported, ConverterLogLocation.Manifest(viewElement), "xsf:toolbar");
		}
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		bool flag = true;
		if (!_conditionalFormattings.ViewIsImmutableForFirstRequest())
		{
			flag = false;
		}
		ImmutableViewDetectionVisitor immutableViewDetectionVisitor = new ImmutableViewDetectionVisitor(Solution);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831954740u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering immutable view tree visitor. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			immutableViewDetectionVisitor.VisitControl(_viewControl);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831954741u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving immutable view tree visitor. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
		return flag & immutableViewDetectionVisitor.ViewIsImmutable;
	}

	internal void RequiresWebUrl()
	{
		_needsWebUrl = true;
	}

	internal int GetPositionInViewsCollection()
	{
		return _solution.Views.IndexOf(this);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		_conditionalFormattings.Serialize(writer);
		writer.Write(_name);
		writer.Write(_caption);
		writer.Write(_printViewName);
		writer.Write(_showMenuItem);
		writer.Write(_file.Name);
		_buttons.Serialize(writer);
		_scriptIncludes.Serialize(writer);
		_predownloadImages.Serialize(writer);
		writer.WriteObjectMap(GeneratedFiles, delegate(EnhancedBinaryWriter innerWriter, BrowserType key)
		{
			innerWriter.Write((int)key);
		});
		_editing.Serialize(writer);
		_snippet.SerializeSnippetMap(writer);
		_customControlsCollection.Serialize(writer);
		_viewControl.Serialize(writer);
		writer.Write(_needsWebUrl);
		writer.Write(_readOnly);
		writer.Write(_clientOnly);
		writer.Write(_requiresRichTextScript);
		writer.Write(_hasBasicRichText);
		writer.Write(_requiresCustomControlsCSS);
		writer.Write(_richTextLCID);
		writer.Write((short)_designMode);
		if (_solution.Information.IsMobileEnabled)
		{
			_mobileAspxDocument.Serialize(writer);
		}
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_conditionalFormattings = new ConditionalFormattings(reader, _solution);
		_name = reader.ReadString();
		_caption = reader.ReadString();
		_printViewName = reader.ReadString();
		_showMenuItem = reader.ReadBoolean();
		string key = reader.ReadString();
		_file = _solution.Files[key];
		_buttons.Deserialize(reader);
		_scriptIncludes.Deserialize(reader);
		_predownloadImages.Deserialize(reader);
		reader.ReadObjectMap(GeneratedFiles, delegate(EnhancedBinaryReader innerReader, out BrowserType newObject)
		{
			newObject = (BrowserType)innerReader.ReadInt32();
		}, delegate(EnhancedBinaryReader innerReader, out GeneratedFiles newObject)
		{
			newObject = new GeneratedFiles(innerReader, _solution);
		});
		_editing = new Editing();
		_editing.Deserialize(reader, _solution);
		_snippet = SnippetTree.DeserializeSnippetMap(reader, _solution, this);
		_customControlsCollection.Deserialize(reader, this);
		_viewControl = new Microsoft.Office.InfoPath.Server.Controls.View(_solution, null);
		_viewControl.Deserialize(reader, this);
		_needsWebUrl = reader.ReadBoolean();
		_readOnly = reader.ReadBoolean();
		_clientOnly = reader.ReadBoolean();
		_requiresRichTextScript = reader.ReadBoolean();
		_hasBasicRichText = reader.ReadBoolean();
		_requiresCustomControlsCSS = reader.ReadBoolean();
		_richTextLCID = reader.ReadInt32();
		_designMode = (DesignMode)reader.ReadInt16();
		if (_solution.Information.IsMobileEnabled)
		{
			_mobileAspxDocument = new AspxDocument(null);
			_mobileAspxDocument.Deserialize(reader, _viewControl.Solution, this);
		}
	}

	internal void RenderMobileClientViewControls(XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, MobileControl control)
	{
		MobileXmlFormView hostingForm = (MobileXmlFormView)control;
		MobileViewGenerationVisitor mobileViewGenerationVisitor = new MobileViewGenerationVisitor(context, renderContext, viewPosition, currentViewPosition, hostingForm, control);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831954785u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering mobile view tree visitor. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			mobileViewGenerationVisitor.VisitControl(_mobileAspxDocument);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831954786u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving mobile view tree visitor. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
	}
}
