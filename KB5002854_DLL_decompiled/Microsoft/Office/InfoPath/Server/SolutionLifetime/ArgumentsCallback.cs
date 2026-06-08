using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal delegate Tuple2<List<SnippetNavigator>, List<string>> ArgumentsCallback(ArrayList argumentList, Dictionary<AstNode, List<ViewPath>> sourceToViewPathMap, XmlNamespaceManager xmlNamespaceManager, ScriptWriter scriptWriter, View view, Solution solution);
