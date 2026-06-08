using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class AspxDepthFirstWalkingVisitor
{
	internal AspxDepthFirstWalkingVisitor()
	{
	}

	internal virtual void VisitControl(AspxControl control)
	{
		switch (control.Type)
		{
		case AspxControlType.Document:
			VisitDocument((AspxDocument)control);
			break;
		case AspxControlType.Text:
			VisitText((AspxText)control);
			break;
		case AspxControlType.Html:
			VisitHtmlControl((AspxHtmlControl)control);
			break;
		case AspxControlType.InfoPath:
			VisitInfoPathControl((AspxInfoPathControl)control);
			break;
		default:
			ULS.ShipAssertTag(1831887160u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected ControlType: " + control.Type);
			throw new ArgumentException(string.Empty, "control");
		case AspxControlType.DoNotRender:
			break;
		}
	}

	internal virtual void VisitDocument(AspxDocument document)
	{
		VisitChildControls(document);
	}

	internal virtual void VisitText(AspxText text)
	{
	}

	internal virtual void VisitHtmlControl(AspxHtmlControl control)
	{
		VisitAttributes(control.Attributes);
		VisitClassReferences(control.CssClasses);
		VisitChildControls(control);
	}

	internal virtual void VisitInfoPathControl(AspxInfoPathControl control)
	{
		VisitAttributes(control.Attributes);
		VisitClassReferences(control.CssClasses);
		VisitChildControls(control);
	}

	internal virtual void VisitAttributes(Dictionary<string, string> attributes)
	{
		bool firstReferrence = true;
		foreach (KeyValuePair<string, string> attribute in attributes)
		{
			VisitAttribute(attribute.Key, attribute.Value, firstReferrence);
			firstReferrence = false;
		}
	}

	internal virtual void VisitAttribute(string name, string value, bool firstReferrence)
	{
	}

	internal virtual void VisitClassReferences(AspxControlCssClasses cssClasses)
	{
		bool firstReferrence = true;
		foreach (RuleSet item in cssClasses.ClassReferences[CssClassType.Normal])
		{
			VisitClassReference(item, firstReferrence);
			firstReferrence = false;
		}
	}

	internal virtual void VisitClassReference(RuleSet classReference, bool firstReferrence)
	{
	}

	internal virtual void VisitChildControls(AspxControl control)
	{
		foreach (AspxControl childControl in control.ChildControls)
		{
			VisitControl(childControl);
		}
	}
}
