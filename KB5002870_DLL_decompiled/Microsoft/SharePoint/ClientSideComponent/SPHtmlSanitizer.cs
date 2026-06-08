using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class SPHtmlSanitizer
{
	private const string InputHtml = "InputHtml";

	private const string OutputHtml = "OutputHtml";

	internal static string SanitizeHtml(string inputHtml)
	{
		if (string.IsNullOrWhiteSpace(inputHtml))
		{
			return string.Empty;
		}
		object value = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPHtmlSanitizer.SPHtmlSanitizer", TaggingUtilities.ReserveTag(20997914u), TaggingUtilities.ReserveTag(20997915u), TaggingUtilities.ReserveTag(20997916u));
		try
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "SPHtmlSanitizerDelegateControl";
			delegateControl.CreateChildControlsInternal();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("InputHtml", inputHtml);
			dictionary.Add("OutputHtml", string.Empty);
			delegateControl.CallFormSaveForChildren(dictionary);
			if (!dictionary.TryGetValue("OutputHtml", out value))
			{
				ULS.SendTraceTag(20997917u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHtmlSanitizer::SanitizeHtml HTML sanitization failed. Input html = {0}", inputHtml);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20997918u, ULSCat.msoulscat_WSS_General, ex, "SPHtmlSanitizer::SPHtmlSanitizer : exception occurred. Input html = {0}", inputHtml);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20997919u), ex);
			value = null;
		}
		return value as string;
	}
}
