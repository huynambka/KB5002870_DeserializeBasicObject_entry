using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal delegate object ExtensionFunctionInvocation(XsltContext context, object[] args, XPathNavigator docContext);
