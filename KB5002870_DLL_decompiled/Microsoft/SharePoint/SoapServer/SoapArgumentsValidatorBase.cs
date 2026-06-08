using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class SoapArgumentsValidatorBase
{
	protected const string listNameArgName = "listName";

	protected const string templateIDArgName = "templateID";

	protected const string viewNameArgName = "viewName";

	protected const string viewFieldsArgName = "viewFields";

	protected const string queryArgName = "query";

	protected const string rowLimitArgName = "rowLimit";

	protected const string typeArgName = "type";

	protected const string pageUrlArgName = "pageUrl";

	protected const string formUrlArgName = "formUrl";

	protected const string webUrlArgName = "webUrl";

	protected const string listItemIDArgName = "listItemID";

	protected const string objectUrlArgName = "objectUrl";

	protected const string fileUrlArgName = "fileUrl";

	protected const string cssFileArgName = "cssFile";

	internal SoapArgumentsValidatorBase()
	{
	}

	internal void ValidateXmlTagName(string xml, string elementName)
	{
		ValidateXmlTagName(xml, elementName, elementName);
	}

	internal void ValidateXmlTagName(string xml, string elementName, string argumentName)
	{
		if (xml == null || xml == "")
		{
			return;
		}
		try
		{
			StringReader input = new StringReader(xml);
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.Name == elementName)
			{
				return;
			}
		}
		catch (Exception)
		{
		}
		ThrowSoapErrors((SoapErrorsEnum)0, new object[2] { elementName, argumentName });
	}

	internal void ValidateNoneNullArgument(string argName, string arg)
	{
		if (arg == null)
		{
			ThrowSoapErrors((SoapErrorsEnum)1, new object[1] { argName });
		}
	}

	internal void ValidateNotEmptyArgument(string argName, string arg)
	{
		if (arg == null || !(arg != ""))
		{
			ThrowSoapErrors((SoapErrorsEnum)1, new object[1] { argName });
		}
	}

	internal void ValidateListNameAsGUID(string strListName)
	{
		if (strListName == null || !SPUtilityInternal.StsCompareStrings(strListName, "UserInfo"))
		{
			ValidateParameterAsGUID(strListName, "listName");
		}
	}

	internal void ValidateViewNameAsGUID(string viewName)
	{
		ValidateParameterAsGUID(viewName, "viewName");
	}

	internal void ValidateParameterAsGUID(string strValue, string argName)
	{
		try
		{
			new Guid(strValue);
		}
		catch (Exception)
		{
			ThrowSoapErrors((SoapErrorsEnum)1, new object[1] { argName });
		}
	}

	internal void ValidateParameterAsUInt32(string strValue, string strParamName)
	{
		try
		{
			Convert.ToUInt32(strValue);
		}
		catch (Exception)
		{
			ThrowSoapErrors((SoapErrorsEnum)2, new object[2] { strParamName, "UInt32" });
		}
	}

	private void ThrowSoapErrors(SoapErrorsEnum error, object[] args)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		ErrorCodeAndString errorInfo = SoapErrors.GetErrorInfo(error);
		string message = string.Format(errorInfo.ErrorString, args);
		throw new COMException(message, errorInfo.ErrorCode);
	}
}
