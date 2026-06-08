using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IMethodPositionToNameMap : IXmlDocumentParser
{
	bool TryGetObfuscatedNamesFromPosition(int lineNumber, int column, out IReadOnlyList<string> obfuscatedNames);
}
