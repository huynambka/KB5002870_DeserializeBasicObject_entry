using System;
using System.Collections;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class ErrorBoardPublic : FormErrorCollection
{
	private ErrorBoard _errorBoard;

	public override int Count => ((FormErrorCollection)_errorBoard).Count;

	public override FormError this[int index] => ((FormErrorCollection)_errorBoard)[index];

	internal ErrorBoardPublic(ErrorBoard errorBoard)
	{
		_errorBoard = errorBoard;
	}

	public override FormError[] GetErrors(string errorName)
	{
		return ((FormErrorCollection)_errorBoard).GetErrors(errorName);
	}

	public override FormError[] GetErrors(FormErrorType errorType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((FormErrorCollection)_errorBoard).GetErrors(errorType);
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage)
	{
		return ((FormErrorCollection)_errorBoard).Add(xmlNode, name, errorMessage, string.Empty);
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage, string errorMessageDetails)
	{
		return ((FormErrorCollection)_errorBoard).Add(xmlNode, name, errorMessage, errorMessageDetails);
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage, string errorMessageDetails, int errorCode)
	{
		throw new NotImplementedException();
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage, string errorMessageDetails, int errorCode, ErrorMode errorMode)
	{
		throw new NotImplementedException();
	}

	public override void Delete(FormError err)
	{
		((FormErrorCollection)_errorBoard).Delete(err);
	}

	public override void Delete(string name)
	{
		((FormErrorCollection)_errorBoard).Delete(name);
	}

	public override void DeleteAll()
	{
		((FormErrorCollection)_errorBoard).DeleteAll();
	}

	public override IEnumerator GetEnumerator()
	{
		return ((FormErrorCollection)_errorBoard).GetEnumerator();
	}
}
