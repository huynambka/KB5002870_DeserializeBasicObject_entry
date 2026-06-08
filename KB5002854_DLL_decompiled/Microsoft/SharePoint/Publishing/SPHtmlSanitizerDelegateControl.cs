using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing;

internal sealed class SPHtmlSanitizerDelegateControl : Control, IFormDelegateControlSource
{
	private const string InputHtml = "InputHtml";

	private const string OutputHtml = "OutputHtml";

	private static Dictionary<string, Type> expectedArguments = new Dictionary<string, Type>
	{
		{
			"InputHtml",
			typeof(string)
		},
		{
			"OutputHtml",
			typeof(string)
		}
	};

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		if (objOfInterest == null)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPHtmlSanitizerDelegateControl.OnFormSave", TaggingUtilities.ReserveTag(20997907u), TaggingUtilities.ReserveTag(20997908u), TaggingUtilities.ReserveTag(20997909u), (SPLogType)0);
		try
		{
			Dictionary<string, object> dictionary = objOfInterest as Dictionary<string, object>;
			if (!ValidateArguments(dictionary))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20997910u), "SPHtmlSanitizerDelegateControl::OnFormSave : invalid arguments");
				return;
			}
			HtmlValidationContext htmlValidationContext = new HtmlValidationContext();
			SetFieldsForContext(htmlValidationContext);
			string value = SanitizeHtml(htmlValidationContext, dictionary["InputHtml"] as string);
			dictionary["OutputHtml"] = value;
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20997911u, ULSCat.msoulscat_CMS_Publishing, ex, "SPHtmlSanitizerDelegateControl::OnFormSave : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20997912u), ex);
		}
	}

	private string SanitizeHtml(HtmlValidationContext validationContext, string inputHtml)
	{
		bool tagsWereDropped = false;
		bool urlsWereDropped = false;
		if (string.IsNullOrEmpty(inputHtml))
		{
			return string.Empty;
		}
		string result = validationContext.ValidateHtml(inputHtml, out tagsWereDropped, out urlsWereDropped);
		if (tagsWereDropped || urlsWereDropped)
		{
			ULS.SendTraceTag(20997913u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "BuildSafeHtml: Removed tags or urls from post. tagsWereDropped: {0}, urlsWereDropped: {1}", tagsWereDropped, urlsWereDropped);
		}
		return result;
	}

	private void SetFieldsForContext(HtmlValidationContext context)
	{
		context.AllowEmbedding = true;
		context.AllowFonts = true;
		context.AllowHeadings = true;
		context.AllowHyperlinks = true;
		context.AllowIframes = true;
		context.AllowImages = true;
		context.AllowLists = true;
		context.AllowTables = true;
		context.AllowTextMarkup = true;
	}

	private bool ValidateArguments(Dictionary<string, object> arguments)
	{
		if (arguments == null)
		{
			return false;
		}
		foreach (KeyValuePair<string, Type> expectedArgument in expectedArguments)
		{
			if (!arguments.ContainsKey(expectedArgument.Key) || arguments[expectedArgument.Key].GetType() != expectedArguments[expectedArgument.Key])
			{
				return false;
			}
		}
		return true;
	}
}
