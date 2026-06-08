using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class InfoPathDataSourceView : DataSourceView
{
	private const string _dataFieldPrefix = "dfs";

	private const string _mainDomPrefix = "my";

	private const string _partnerPrefix = "pc";

	private string _dataSourceName;

	private Document _document;

	private Dictionary<string, InfoPathXmlDocument> _xmlDocumentTable;

	private Dictionary<string, string> _bindableErrorBoardEntries;

	private static string _partnerUri = "http://schemas.microsoft.com/office/infopath/2007/PartnerControls";

	private static string _dataFieldUri = "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution";

	private static string _myUri = "http://schemas.microsoft.com/office/infopath/2003/myXSD/2007-06-07T00:16:35";

	private static string _defaultXPath = "/my:myFields/";

	internal Dictionary<string, InfoPathXmlDocument>.KeyCollection ViewNames => _xmlDocumentTable.Keys;

	internal string DataSourceName
	{
		set
		{
			_dataSourceName = value;
		}
	}

	internal Document Document
	{
		get
		{
			return _document;
		}
		set
		{
			_document = value;
		}
	}

	internal bool DoesDocumentHaveValidationErrors
	{
		get
		{
			IEnumerator enumerator = ((FormErrorCollection)_document.ErrorBoard).GetEnumerator();
			_bindableErrorBoardEntries = new Dictionary<string, string>(StringComparer.Ordinal);
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is ErrorBoardEntry { InternalErrorType: InternalErrorType.SystemGeneratedXsf } errorBoardEntry && !_bindableErrorBoardEntries.ContainsKey(errorBoardEntry.SiteNode.Name))
				{
					_bindableErrorBoardEntries.Add(errorBoardEntry.SiteNode.Name, ((FormError)errorBoardEntry).Message);
				}
			}
			if (_bindableErrorBoardEntries.Count > 0)
			{
				return true;
			}
			return false;
		}
	}

	internal Dictionary<string, string> BindableErrorBoardEntries => _bindableErrorBoardEntries;

	internal static string PartnerUri => _partnerUri;

	internal static string MainUri => _myUri;

	internal static string DataFieldsUri => _dataFieldUri;

	internal static string DefaultXPath => _defaultXPath;

	internal InfoPathDataSourceView(IDataSource owner, string viewName)
		: base(owner, viewName)
	{
		_xmlDocumentTable = new Dictionary<string, InfoPathXmlDocument>(StringComparer.Ordinal);
	}

	internal void InitDataSourceView(Document document)
	{
		_document = document;
		if (_document == null || _document.DataObjects == null)
		{
			return;
		}
		IEnumerator enumerator = document.DataObjects.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DataObject dataObject = (DataObject)enumerator.Current;
			if (!_xmlDocumentTable.ContainsKey(dataObject.Name))
			{
				_xmlDocumentTable.Add(dataObject.Name, dataObject.Xml);
			}
		}
		OnDataSourceViewChanged(null);
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		if (string.IsNullOrEmpty(_dataSourceName) && _xmlDocumentTable.TryGetValue("", out var value))
		{
			return value;
		}
		if (_xmlDocumentTable.TryGetValue(_dataSourceName, out value))
		{
			return value;
		}
		return null;
	}

	internal void UpdateDom(Dictionary<string, string> fieldUpdateMap, Dictionary<string, string> xpathMap, bool isMainDom)
	{
		if (_document == null)
		{
			return;
		}
		IEnumerator enumerator = _document.DataObjects.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (!((DataObject)enumerator.Current).Name.Equals(_dataSourceName, StringComparison.Ordinal))
			{
				continue;
			}
			DataObject dataObject = (DataObject)enumerator.Current;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(dataObject.Xml.NameTable);
			xmlNamespaceManager.AddNamespace("pc", _partnerUri);
			xmlNamespaceManager.AddNamespace("my", _myUri);
			XPathNavigator xPathNavigator = dataObject.Xml.CreateNavigator();
			Dictionary<string, string>.Enumerator enumerator2 = fieldUpdateMap.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				if (xpathMap.TryGetValue(enumerator2.Current.Key, out var value))
				{
					string xpath = (isMainDom ? (_defaultXPath + value) : value);
					XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode(xpath, xmlNamespaceManager);
					if (xPathNavigator2 != null && enumerator2.Current.Value != null)
					{
						xPathNavigator2.SetValue(enumerator2.Current.Value);
					}
				}
			}
			break;
		}
		InitDataSourceView(_document);
	}
}
