using System;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal interface IInfoPathSupport
{
	InfoPathBindDataType GetBindType { get; }

	string GetXPath { get; }

	bool DoesDataNeedValidation { get; }

	bool InsertIntoLocation { get; }

	string GetInsertXPath { get; }

	Type GetBindObjectType { get; }

	string XmlToEdit { get; }

	char[] GroupDelimiters { get; }

	char[] FieldDelimiters { get; }

	bool UpdatesDomDirectly { get; }

	string ScreenTip { get; }

	void Bind(object o);

	void Bind(object o, XmlDocument mainDom);

	void ShowCannotBeBlankError(bool showError, string errorMessage);

	string[] ValidateData(string nameValues);

	XPathNavigator UpdateDom(XPathNavigator editableNode, XmlDocument mainDom, string[] groupsToBind);
}
