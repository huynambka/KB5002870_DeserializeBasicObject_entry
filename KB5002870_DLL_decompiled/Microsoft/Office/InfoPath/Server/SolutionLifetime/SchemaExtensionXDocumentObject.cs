using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SchemaExtensionXDocumentObject
{
	private Dictionary<string, ExtensionFunction> _extensionFunctions;

	private Solution _solution;

	internal Dictionary<string, ExtensionFunction> ExtensionFunctions
	{
		get
		{
			if (_extensionFunctions == null)
			{
				_extensionFunctions = CreateExtensionFunctions();
			}
			return _extensionFunctions;
		}
	}

	internal SchemaExtensionXDocumentObject(Solution solution)
	{
		_solution = solution;
	}

	private Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("GetDOM", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 1, 1, XPathResultType.NodeSet, new XPathResultType[1] { XPathResultType.String }, null, GetDom));
		dictionary.Add("get-DOM", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: false, 0, 0, XPathResultType.NodeSet, new XPathResultType[0], null, GetMainDom));
		return dictionary;
	}

	internal XPathNodeIterator GetDom(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		if (args.Length != 1 || !(args[0] is string))
		{
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetDomError);
			throw new ArgumentException(message);
		}
		string text = (string)args[0];
		if (!_solution.DataObjects.TryGetValue(text, out var value))
		{
			if (!SolutionInformation.IsConversionInProgress)
			{
				string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetDomNotFound, InfoPathResourceManager.Conversion.ConvertToManaged);
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { text }));
			}
			_solution.ConverterLog.Add(ConverterLogId.ConverterInvalidDataObject, ConverterLogLocation.NoInformation(), SPHttpUtility.HtmlEncode(text));
		}
		return value.CreateNavigator().Select(".");
	}

	internal XPathNodeIterator GetMainDom(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		if (args.Length != 0)
		{
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetMainDomError);
			throw new ArgumentException(message);
		}
		if (!_solution.DataObjects.TryGetValue("", out var value))
		{
			string message2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetMainDomError);
			throw new ArgumentException(message2);
		}
		return value.CreateNavigator().Select(".");
	}
}
