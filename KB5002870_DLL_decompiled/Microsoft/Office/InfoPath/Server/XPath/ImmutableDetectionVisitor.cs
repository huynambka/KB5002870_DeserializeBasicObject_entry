using System.Xml;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class ImmutableDetectionVisitor : XPathVisitor
{
	private bool _isImmutable;

	private IXmlNamespaceResolver _namespaceResolver;

	internal bool IsImmutable => _isImmutable;

	internal ImmutableDetectionVisitor(IXmlNamespaceResolver namespaceResolver)
	{
		_isImmutable = true;
		_namespaceResolver = namespaceResolver;
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		if (function.TypeOfFunction == Function.FunctionType.FuncUserDefined)
		{
			string namespaceUri = _namespaceResolver.LookupNamespace(function.Prefix);
			ExtensionFunction extensionFunction = ExtensionObjects.FindExtentionFunction(namespaceUri, function.Name);
			if (extensionFunction == null || !extensionFunction.IsImmutable)
			{
				_isImmutable = false;
				return;
			}
		}
		base.VisitFunction(function, followingContext);
	}
}
