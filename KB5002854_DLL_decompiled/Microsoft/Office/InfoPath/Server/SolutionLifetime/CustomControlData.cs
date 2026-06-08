using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class CustomControlData
{
	private CustomControlManifest _manifest;

	private ParsedXPath _absoluteXPath;

	private SnippetElement _snippetElement;

	internal CustomControlManifest Manifest => _manifest;

	internal SnippetElement Snippet => _snippetElement;

	internal ParsedXPath AbsoluteXPath => _absoluteXPath;

	private CustomControlData()
	{
	}

	internal CustomControlData(CustomControlManifest manifest, SnippetElement snippetElement, ParsedXPath absoluteXPath)
	{
		_manifest = manifest;
		_snippetElement = snippetElement;
		_absoluteXPath = absoluteXPath;
	}
}
