using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class SolutionConverter
{
	internal const string Version = "1";

	private SolutionConverter()
	{
	}

	internal static void ConvertSolution(Solution solution)
	{
		ULS.SendTraceTag(1831876974u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Convertering a solution.");
		solution.StopWatch.Resume();
		ConverterDocument converterDocument = new ConverterDocument(solution);
		solution.Views.TrimClientOnlyViews();
		foreach (Microsoft.Office.InfoPath.Server.SolutionLifetime.View value in solution.Views.Values)
		{
			ULS.SendTraceTag(1831876975u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Convertering view {0}.", value.Name);
			converterDocument.CurrentView = value;
			ConvertView(solution, converterDocument);
		}
	}

	internal static Direction GetViewDirection(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, ConverterLog log)
	{
		Direction result = Direction.Inherit;
		foreach (KeyValuePair<string, string> bodyAttribute in view.ViewControl.BodyAttributes)
		{
			if (!(bodyAttribute.Key == "style"))
			{
				continue;
			}
			string value = null;
			CssScanner scanner = new CssScanner(log, ConverterLogLocation.NoInformation(), bodyAttribute.Value);
			CssStyle cssStyle = new CssStyle();
			cssStyle.Parse(scanner);
			if (cssStyle.Declarations.TryGetValue("direction", out value))
			{
				if (value.Equals("rtl", StringComparison.OrdinalIgnoreCase))
				{
					result = Direction.RTL;
				}
				else if (value.Equals("ltr", StringComparison.OrdinalIgnoreCase))
				{
					result = Direction.LTR;
				}
			}
		}
		return result;
	}

	internal static void ConvertView(Solution solution, ConverterDocument converterDocument)
	{
		Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView = converterDocument.CurrentView;
		Dictionary<BrowserType, AspxDocument> dictionary = ConvertViewXslToAspx(currentView, solution);
		Direction viewDirection = GetViewDirection(currentView, solution.ConverterLog);
		if (viewDirection == Direction.Inherit)
		{
			if (currentView.ViewControl.Direction == Direction.Inherit)
			{
				currentView.ViewControl.Direction = Direction.LTR;
			}
		}
		else
		{
			currentView.ViewControl.Direction = viewDirection;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			if (solution == null)
			{
				ULS.SendTraceTag(1831876976u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering solution converter view visitors. FormTemplate: NULL");
			}
			else
			{
				ULS.SendTraceTag(1831876977u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering solution converter view visitors. FormTemplate: {0}", solution.Information.Name.ToString());
			}
		}
		try
		{
			foreach (KeyValuePair<BrowserType, AspxDocument> item in dictionary)
			{
				Browser browser = Browser.Browsers[item.Key];
				AspxDocument value = item.Value;
				converterDocument.Browser = browser;
				if (browser.Type == BrowserType.None)
				{
					currentView.Editing.ValidateXmlToEditBindingXPaths(solution);
					BindingVisitor bindingVisitor = new BindingVisitor(solution);
					bindingVisitor.VisitControl(value);
					SnippetGenerationVisitor snippetGenerationVisitor = new SnippetGenerationVisitor(currentView, solution);
					snippetGenerationVisitor.VisitControl(value);
					currentView.Snippet = snippetGenerationVisitor.Snippet;
					currentView.Snippet.CreateStepSnippetTree(solution, currentView);
					BigFragmentDetectionVisitor bigFragmentDetectionVisitor = new BigFragmentDetectionVisitor();
					bigFragmentDetectionVisitor.VisitControl(value);
					solution.Base64NodeNames.AddNodesFromView(solution, currentView);
					Base64FragmentDetectionVisitors base64FragmentDetectionVisitors = new Base64FragmentDetectionVisitors(solution);
					base64FragmentDetectionVisitors.VisitControl(currentView.ViewControl);
					ProcessPostSnippetInitializations processPostSnippetInitializations = new ProcessPostSnippetInitializations();
					processPostSnippetInitializations.VisitControl(value);
					currentView.Editing.AnnotateSnippet(currentView.Snippet, solution);
					OutOfContextBindingDetectionVisitor outOfContextBindingDetectionVisitor = new OutOfContextBindingDetectionVisitor(currentView);
					outOfContextBindingDetectionVisitor.VisitControl(value);
					FormattingAnnotator formattingAnnotator = new FormattingAnnotator(solution);
					formattingAnnotator.VisitControl(value);
					RoundtripModelDetectionVisitor roundtripModelDetectionVisitor = new RoundtripModelDetectionVisitor(solution, currentView);
					roundtripModelDetectionVisitor.VisitControl(value);
					SnippetIdResolutionVisitor snippetIdResolutionVisitor = new SnippetIdResolutionVisitor();
					snippetIdResolutionVisitor.VisitControl(value);
					ScriptIncludeVisitor scriptIncludeVisitor = new ScriptIncludeVisitor(currentView.ScriptIncludes);
					scriptIncludeVisitor.VisitControl(value);
					PredownloadImagesVisitor predownloadImagesVisitor = new PredownloadImagesVisitor(currentView.PredownloadImages);
					predownloadImagesVisitor.VisitControl(value);
					RulesVisitor rulesVisitor = new RulesVisitor(solution, currentView);
					rulesVisitor.VisitControl(value);
					currentView.Filters.AnnotateView(solution, currentView);
					ULS.SendTraceTag(5825561u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Calculations.Annotate view {0} of solution {1}", currentView.Name, solution.Information.Name);
					solution.Calculations.AnnotateView(currentView);
					solution.DeclarativeValidation.AnnotateView(currentView);
					currentView.ConditionalFormattings.AnnotateView(solution, currentView);
					solution.Rules.AnnotateView(currentView);
					currentView.Snippet.AnnotateSnippetForInnerNodes(currentView);
					currentView.Snippet.AnnotateSnippetForMultipleBinding();
				}
				try
				{
					solution.ConverterLog.SupressNewEntries = browser.Type != BrowserType.None;
					HtmlFixupVisitor htmlFixupVisitor = new HtmlFixupVisitor(solution.ConverterLog, browser);
					htmlFixupVisitor.VisitControl(value);
					if (browser.Type != BrowserType.Mobile)
					{
						ConvertBrowserSpecificView(solution, converterDocument, value);
					}
					else
					{
						ConvertMobileBrowserSpecificView(converterDocument, value);
					}
				}
				finally
				{
					solution.ConverterLog.SupressNewEntries = false;
				}
			}
		}
		finally
		{
			converterDocument.Browser = null;
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831876978u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving solution converter view visitors. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
			}
		}
	}

	internal static string GetUniqueId(Solution solution)
	{
		SolutionIdentity solutionId = solution.Information.SolutionId;
		return NonAdminSolution.CreateFileNameSafeHash(solutionId.ClientSideId, 16);
	}

	private static string GetViewNumber(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		return view.GetPositionInViewsCollection().ToString(CultureInfo.InvariantCulture);
	}

	private static string GetUniqueViewId(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		string viewNumber = GetViewNumber(view);
		string uniqueId = GetUniqueId(view.Solution);
		return uniqueId + "_" + viewNumber;
	}

	internal static void ConvertBrowserSpecificView(Solution solution, ConverterDocument converterDocument, AspxDocument aspxDocument)
	{
		Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView = converterDocument.CurrentView;
		Browser browser = converterDocument.Browser;
		string uniqueId = GetUniqueId(solution);
		string viewNumber = GetViewNumber(currentView);
		GeneratedFiles generatedFiles = new GeneratedFiles(viewNumber, browser);
		CssNormalizationVisitor cssNormalizationVisitor = new CssNormalizationVisitor(solution.ConverterLog, browser, currentView);
		cssNormalizationVisitor.VisitControl(aspxDocument);
		PostCssNormalizationVisitor postCssNormalizationVisitor = new PostCssNormalizationVisitor(solution.ConverterLog, aspxDocument, browser, currentView);
		postCssNormalizationVisitor.VisitControl(aspxDocument);
		CssControlStateStylesVisitor cssControlStateStylesVisitor = new CssControlStateStylesVisitor(solution.ConverterLog, browser);
		cssControlStateStylesVisitor.VisitControl(aspxDocument);
		CssConditionalFormattingVisitor cssConditionalFormattingVisitor = new CssConditionalFormattingVisitor(solution.ConverterLog);
		cssConditionalFormattingVisitor.VisitControl(aspxDocument);
		BrowserCompatFixupVisitor browserCompatFixupVisitor = new BrowserCompatFixupVisitor(solution.ConverterLog, browser);
		browserCompatFixupVisitor.VisitControl(aspxDocument);
		if (browser.RenderType == RenderType.Strict)
		{
			CssStandardModeRenderVisitor cssStandardModeRenderVisitor = new CssStandardModeRenderVisitor(solution.ConverterLog, browser);
			cssStandardModeRenderVisitor.VisitControl(aspxDocument);
		}
		WrappedCssLayoutFixipVisitor wrappedCssLayoutFixipVisitor = new WrappedCssLayoutFixipVisitor(browser);
		wrappedCssLayoutFixipVisitor.VisitControl(aspxDocument);
		CssMinimalRenderingVisitor cssMinimalRenderingVisitor = new CssMinimalRenderingVisitor(solution.ConverterLog, browser);
		cssMinimalRenderingVisitor.VisitControl(aspxDocument);
		currentView.ViewControl.ExtractUsedBodyStyles(aspxDocument.BodyRuleSets);
		using (SPChunkedStream stream = new SPChunkedStream())
		{
			byte[] uncompressedData = null;
			using (TextWriter textWriter = new StreamWriter(stream))
			{
				string text = "FormResourceGlobal_" + viewNumber + "_" + uniqueId;
				using (ScriptWriter scriptWriter = new ScriptWriter(textWriter))
				{
					scriptWriter.WriteStartFunctionDeclaration(text);
				}
				ScriptRepository scriptRepository = currentView.ConverterData.ScriptRepository.Clone(textWriter);
				scriptRepository.OutputVariableType = ScriptRepository.VariableType.Global;
				ControlViewScriptGenerationVisitor controlViewScriptGenerationVisitor = new ControlViewScriptGenerationVisitor(browser, solution, currentView, scriptRepository);
				controlViewScriptGenerationVisitor.VisitControl(currentView.ViewControl);
				using ScriptWriter scriptWriter2 = new ScriptWriter(textWriter);
				string text2 = "g_objSnippetTree_" + viewNumber + "_" + uniqueId;
				scriptWriter2.WriteStartGlobalVariableDeclaration(text2);
				if (converterDocument.Browser.IsStandard)
				{
					currentView.ViewControl.RenderClientSnippetStandards(scriptWriter2, converterDocument);
				}
				else
				{
					currentView.ViewControl.RenderClientSnippetQuirks(scriptWriter2, converterDocument);
				}
				scriptWriter2.WriteEndVariableDeclaration();
				scriptWriter2.WriteStartGlobalVariableDeclaration("g_arrStructuralEditingContextMenu_" + viewNumber + "_" + uniqueId);
				EditingMenuParser.GenerateEditingMenuScript(scriptWriter2, converterDocument, currentView, aspxDocument);
				scriptWriter2.WriteEndVariableDeclaration();
				textWriter.Write("\r\n");
				textWriter.Write(string.Format(CultureInfo.InvariantCulture, "NotifyScriptLoadedAndExecuteWaitingJobs(\"{0}\");", new object[1] { text2 }));
				scriptWriter2.WriteEndFunctionDeclaration();
				textWriter.Write("\r\n");
				scriptWriter2.WriteStartFunctionCall(text);
				scriptWriter2.WriteEndFunctionCall();
				textWriter.Write(";");
				string text3 = UrlManager.GetConverterGeneratedFilePath("/FormResource.aspx", solution.Information.SolutionId.ClientSideId, Convert.ToInt32(viewNumber, CultureInfo.InvariantCulture), browser.Name, ConverterGeneratedFile.ViewScript);
				if (text3.IndexOf("/") == 0)
				{
					text3 = text3.Remove(0, 1);
				}
				textWriter.Write("\r\n");
				textWriter.Write(string.Format(CultureInfo.InvariantCulture, "if (typeof(RegisterModuleInit) != \"undefined\" && RegisterModuleInit != null) {{ RegisterModuleInit(\"{0}\", {1}); }}", new object[2] { text3, text }));
				textWriter.Flush();
				uncompressedData = stream.ToArray();
			}
			SolutionFile viewScriptFile = new SolutionFile(solution, "view_" + viewNumber + ".js", uncompressedData, SolutionFile.CompressType.ProvideCompressedVersion);
			generatedFiles.ViewScriptFile = viewScriptFile;
		}
		using (SPChunkedStream stream2 = new SPChunkedStream())
		{
			byte[] uncompressedData2 = null;
			using (TextWriter textWriter2 = new StreamWriter(stream2))
			{
				CssGenerationVisitor cssGenerationVisitor = new CssGenerationVisitor(textWriter2, solution.ConverterLog, browser, currentView);
				cssGenerationVisitor.VisitControl(aspxDocument);
				textWriter2.Flush();
				uncompressedData2 = stream2.ToArray();
			}
			SolutionFile cssFile = new SolutionFile(solution, "view_" + GetViewNumber(currentView) + ".css", uncompressedData2, SolutionFile.CompressType.ProvideCompressedVersion);
			generatedFiles.CssFile = cssFile;
		}
		currentView.GeneratedFiles.Add(browser.Type, generatedFiles);
	}

	internal static void ConvertMobileBrowserSpecificView(ConverterDocument converterDocument, AspxDocument aspxDocument)
	{
		Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView = converterDocument.CurrentView;
		currentView.MobileAspxDocument = aspxDocument;
	}

	internal static Dictionary<BrowserType, AspxDocument> ConvertViewXslToAspx(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, Solution solution)
	{
		XslStyleSheet xslStyleSheet = null;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831876979u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering converting view xsl to aspx. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
		}
		XslToAspxVisitor xslToAspxVisitor;
		try
		{
			using (Stream input = view.OriginalFile.ReadFile())
			{
				XmlReader reader = XmlReader.Create(input, SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput));
				xslStyleSheet = new XslStyleSheet(view.OriginalFile.Name, solution.ConverterLog, GetUniqueViewId(view));
				try
				{
					xslStyleSheet.Parse(reader);
				}
				catch (XmlException ex)
				{
					solution.ConverterLog.Add(ConverterLogId.ConverterXslParseInvalidXml, ConverterLogLocation.Create(null, view.OriginalFile.Name, ex.LineNumber, ex.LinePosition), view.Name, ex.Message);
				}
			}
			TemplateMatchupVisitor templateMatchupVisitor = new TemplateMatchupVisitor(solution.ConverterLog);
			templateMatchupVisitor.VisitStyleSheet(xslStyleSheet);
			AttributeAndStyleFixupVisitor attributeAndStyleFixupVisitor = new AttributeAndStyleFixupVisitor(solution.ConverterLog);
			attributeAndStyleFixupVisitor.VisitStyleSheet(xslStyleSheet);
			RichTextControlFixup richTextControlFixup = new RichTextControlFixup();
			richTextControlFixup.VisitStyleSheet(xslStyleSheet);
			FileAttachmentFixup fileAttachmentFixup = new FileAttachmentFixup();
			fileAttachmentFixup.VisitStyleSheet(xslStyleSheet);
			xslToAspxVisitor = new XslToAspxVisitor(solution, view);
			xslToAspxVisitor.VisitStyleSheet(xslStyleSheet);
		}
		catch (XslRecursiveDepthException)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterXslStackOverflow, (xslStyleSheet != null) ? xslStyleSheet.LogLocation : ConverterLogLocation.NoInformation());
			return null;
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831876980u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving converting view xsl to aspx. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
			}
		}
		Dictionary<BrowserType, AspxDocument> dictionary = new Dictionary<BrowserType, AspxDocument>(EnumComparer.IntValue(BrowserType.None));
		foreach (KeyValuePair<BrowserType, AspxWriter> writer in xslToAspxVisitor.Writers)
		{
			dictionary.Add(writer.Key, writer.Value.Document);
		}
		return dictionary;
	}
}
