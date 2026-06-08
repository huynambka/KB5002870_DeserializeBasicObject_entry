using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class RoundtripModelDetectionVisitor : AspxDepthFirstWalkingVisitor
{
	private Solution _solution;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	internal RoundtripModelDetectionVisitor(Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		_view = view;
		_solution = solution;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		base.VisitInfoPathControl(control);
		DataSetValidation dataSetValidation = _solution.DataSetValidation;
		SnippetElement snippetElement = control.Control.SnippetElement;
		if (snippetElement != null && snippetElement.RoundTripModel == RoundTripModel.NotNeeded)
		{
			if (CheckIfControlMayTriggerBusinessLogic(control))
			{
				_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 23);
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BUSLOGIC);
			}
			PostbackReason postbackReason = PostbackReason.Default;
			PostbackReason buttonPostbackReason = PostbackReason.Default;
			if (control.AbsoluteBinding != null && DetectRoundTripModelForUnprocessedPaths(control))
			{
				postbackReason = PostbackReason.UnprocessedPath;
			}
			if (postbackReason == PostbackReason.Default && DetectRoundTripModelForButton(control, out buttonPostbackReason))
			{
				postbackReason = buttonPostbackReason;
			}
			if (postbackReason == PostbackReason.Default && dataSetValidation != null && snippetElement.Type == SnippetEntryType.Single && snippetElement.SchemaType != null && dataSetValidation.IsKeyOrKeyRefField(snippetElement.SchemaType.SchemaObject))
			{
				postbackReason = PostbackReason.KeyOrKeyRef;
			}
			if (postbackReason == PostbackReason.Default && DetectNonGregorianDateFormatting(control))
			{
				postbackReason = PostbackReason.NonGregorianDateFormatting;
			}
			switch (postbackReason)
			{
			case PostbackReason.UnprocessedPath:
				snippetElement.SetRoundtripModelToRequired(postbackReason, snippetElement.GetAbsoluteXPath().ExpressionString);
				break;
			default:
				snippetElement.SetRoundtripModelToRequired(postbackReason);
				break;
			case PostbackReason.Default:
				break;
			}
		}
	}

	internal bool CheckIfControlMayTriggerBusinessLogic(AspxInfoPathControl control)
	{
		ParsedXPath parsedXPath = ((control.Control.SnippetElement == null || control.Control.SnippetElement.Type != SnippetEntryType.Repeating) ? control.AbsoluteBinding : control.AbsoluteItemBinding);
		if (parsedXPath == null)
		{
			return false;
		}
		foreach (DataObject dataObject in _solution.DataObjects)
		{
			foreach (ParsedXPath key in dataObject.ExternalOMSubscribers.Keys)
			{
				ParsedXPath listenerXPath = ParsedXPath.ReplaceRootWithGetDomFunctionCall(key, dataObject.Name);
				if (parsedXPath.CouldFireXmlEventForBindableXPath(listenerXPath))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal bool DetectRoundTripModelForUnprocessedPaths(AspxInfoPathControl control)
	{
		ParsedXPath parsedXPath = ((control.Control.SnippetElement == null || control.Control.SnippetElement.Type != SnippetEntryType.Repeating) ? control.AbsoluteBinding : control.AbsoluteItemBinding);
		foreach (ParsedXPath unprocessedRoot in _view.ConverterData.UnprocessedRoots)
		{
			if (parsedXPath.IsUnderOrMatch(unprocessedRoot))
			{
				return true;
			}
		}
		return false;
	}

	internal bool DetectRoundTripModelForButton(AspxControl control, out PostbackReason buttonPostbackReason)
	{
		buttonPostbackReason = PostbackReason.Default;
		AspxInfoPathControl aspxInfoPathControl = control as AspxInfoPathControl;
		if ((control.Name == Microsoft.Office.InfoPath.Server.Controls.Button.ButtonControlManifest.ControlName || control.Name == PictureButton.PictureButtonControlManifest.ControlName) && aspxInfoPathControl != null && aspxInfoPathControl.Control != null && aspxInfoPathControl.Control is Microsoft.Office.InfoPath.Server.Controls.Button)
		{
			string buttonId = ((Microsoft.Office.InfoPath.Server.Controls.Button)aspxInfoPathControl.Control).ButtonId;
			if (_view.Buttons.TryGetValue(buttonId, out var value))
			{
				return value.RequiresRoundTrip(_solution, out buttonPostbackReason);
			}
		}
		return false;
	}

	internal static bool DetectNonGregorianDateFormatting(AspxControl control)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		AspxInfoPathControl aspxInfoPathControl = control as AspxInfoPathControl;
		if (aspxInfoPathControl.Control != null && aspxInfoPathControl.Control.SnippetElement.FormattingInfo != null && aspxInfoPathControl.Control.SnippetElement.FormattingInfo is DateFormattingInfo)
		{
			DateFormattingInfo dateFormattingInfo = (DateFormattingInfo)aspxInfoPathControl.Control.SnippetElement.FormattingInfo;
			if (dateFormattingInfo.IsCalendarSet && (int)dateFormattingInfo.CalendarType != 1)
			{
				return true;
			}
		}
		return false;
	}
}
