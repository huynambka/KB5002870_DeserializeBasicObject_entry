using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal abstract class InfoPathSupportImpl : WebControl, IInfoPathSupport
{
	private WebControl _partnerControl;

	private List<string> _extendedXPathList;

	protected Document _document;

	protected XPathNavigator _errorBoardNav;

	private Dictionary<string, string> _objectTagDictionary;

	public virtual bool InsertIntoLocation => false;

	public virtual string GetInsertXPath => string.Empty;

	public virtual string GetXPath => string.Empty;

	public virtual bool DoesDataNeedValidation => true;

	public virtual string XmlToEdit => string.Empty;

	public virtual InfoPathBindDataType GetBindType => InfoPathBindDataType.BindAsXmlDocument;

	public virtual Type GetBindObjectType => GetType();

	public virtual char[] GroupDelimiters
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual char[] FieldDelimiters
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool UpdatesDomDirectly => false;

	public Dictionary<string, string> ControlProperties
	{
		get
		{
			return _objectTagDictionary;
		}
		set
		{
			_objectTagDictionary = value;
		}
	}

	protected WebControl PartnerControl => _partnerControl;

	public virtual string ScreenTip
	{
		get
		{
			string value = string.Empty;
			ControlProperties.TryGetValue("title", out value);
			return value;
		}
	}

	internal List<string> ExtendedXPathList
	{
		get
		{
			return _extendedXPathList;
		}
		set
		{
			_extendedXPathList = value;
		}
	}

	internal InfoPathSupportImpl()
	{
	}

	internal void SetDocumentAndNode(Document document, XPathNavigator nav)
	{
		_document = document;
		_errorBoardNav = nav;
	}

	internal virtual void OnUpdate(XPathNavigator nav)
	{
	}

	internal InfoPathSupportImpl(WebControl partnerControl)
		: this()
	{
		if (partnerControl != null)
		{
			_partnerControl = partnerControl;
			Controls.Add(_partnerControl);
		}
	}

	internal static StringBuilder CompressXml(XPathNodeIterator nodeIterator, char groupDelimiter)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (nodeIterator != null && nodeIterator.Count > 1)
		{
			while (nodeIterator.MoveNext())
			{
				XPathNodeIterator xPathNodeIterator = nodeIterator.Current.SelectChildren(XPathNodeType.Element);
				if (xPathNodeIterator.MoveNext() && !string.IsNullOrEmpty(xPathNodeIterator.Current.Value))
				{
					stringBuilder.Append(xPathNodeIterator.Current.Value);
				}
				if (nodeIterator.CurrentPosition < nodeIterator.Count)
				{
					stringBuilder.Append(groupDelimiter);
				}
			}
		}
		return stringBuilder;
	}

	public abstract void Bind(object o);

	public virtual void Bind(object o, XmlDocument mainDom)
	{
	}

	public virtual void ShowCannotBeBlankError(bool showError, string errorMessage)
	{
	}

	public abstract string[] ValidateData(string nameValues);

	public virtual XPathNavigator UpdateDom(XPathNavigator editableNode, XmlDocument mainDom, string[] groupsToBind)
	{
		return null;
	}

	public void SetErrorBoard(string name, string errorDescription)
	{
		((FormErrorCollection)_document.ErrorBoard).Add(_errorBoardNav, name, errorDescription);
	}

	public void RemoveErrorBoardEntry(params string[] errorNames)
	{
		foreach (string text in errorNames)
		{
			FormError[] errors = ((FormErrorCollection)_document.ErrorBoard).GetErrors(text);
			FormError[] array = errors;
			foreach (FormError val in array)
			{
				if (val.Site.ComparePosition(_errorBoardNav) == XmlNodeOrder.Same)
				{
					((FormErrorCollection)_document.ErrorBoard).Delete(val);
				}
			}
		}
	}
}
