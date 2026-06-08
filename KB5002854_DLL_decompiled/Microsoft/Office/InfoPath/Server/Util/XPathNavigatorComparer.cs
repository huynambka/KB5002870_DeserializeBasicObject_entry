using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class XPathNavigatorComparer : IComparer
{
	int IComparer.Compare(object left, object right)
	{
		if (left == null && right == null)
		{
			return 0;
		}
		if (left == null || right == null)
		{
			ULS.SendTraceTag(1831958626u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Invalid XPathNavigator argument.");
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidNavigatorCompareArguments), (left == null) ? "left" : "right");
		}
		XPathNavigator xPathNavigator = left as XPathNavigator;
		XPathNavigator xPathNavigator2 = right as XPathNavigator;
		if (xPathNavigator == null || xPathNavigator2 == null)
		{
			ULS.SendTraceTag(1831958627u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Invalid XPathNavigator argument.");
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidNavigatorCompareArguments), (xPathNavigator == null) ? "leftNavigator" : "rightNavigator");
		}
		switch (xPathNavigator.ComparePosition(xPathNavigator2))
		{
		case XmlNodeOrder.Unknown:
			ULS.SendTraceTag(1831958628u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Cannot compare XPathNavigators from different documents.");
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DifferentDocumentNavigators));
		case XmlNodeOrder.Same:
			return 0;
		case XmlNodeOrder.Before:
			return -1;
		default:
			return 1;
		}
	}
}
