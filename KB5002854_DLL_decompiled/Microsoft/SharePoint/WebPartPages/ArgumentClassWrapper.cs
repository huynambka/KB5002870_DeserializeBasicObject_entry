using System.Security.Permissions;
using System.Xml.Xsl;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ArgumentClassWrapper
{
	private XsltArgumentList _xmlArguments;

	private XsltArgumentList _xslArguments;

	private bool _xmlMode;

	internal XsltArgumentList XmlArguments => _xmlArguments;

	internal XsltArgumentList XslArguments => _xslArguments;

	public void SetXmlMode()
	{
		_xmlMode = true;
		_xmlArguments = new XsltArgumentList();
	}

	public void SetXslMode()
	{
		_xslArguments = new XsltArgumentList();
	}

	private void AddParam(XsltArgumentList argumentList, string name, string namespaceUri, object parameter)
	{
		if (argumentList.GetParam(name, namespaceUri) != null)
		{
			argumentList.RemoveParam(name, namespaceUri);
		}
		argumentList.AddParam(name, namespaceUri, parameter);
	}

	public XsltArgumentList GetXmlArguments()
	{
		if (_xmlMode)
		{
			return _xmlArguments;
		}
		return null;
	}

	public XsltArgumentList GetXsltArguments()
	{
		if (!_xmlMode)
		{
			return _xslArguments;
		}
		return null;
	}

	public void AddExtensionObject(string namespaceURI, object value)
	{
		if (_xmlArguments != null)
		{
			_xmlArguments.AddExtensionObject(namespaceURI, value);
		}
		if (_xslArguments != null)
		{
			_xslArguments.AddExtensionObject(namespaceURI, value);
		}
	}

	public void AddParameter(string localName, string namespaceURI, object value)
	{
		if (_xmlArguments != null)
		{
			AddParam(_xmlArguments, localName, namespaceURI, value);
		}
		if (_xslArguments != null)
		{
			AddParam(_xslArguments, localName, namespaceURI, value);
		}
	}

	public void ClearExtensionObjects()
	{
		if (_xmlArguments != null)
		{
			_xmlArguments.Clear();
		}
		if (_xslArguments != null)
		{
			_xslArguments.Clear();
		}
	}

	public void ClearParameters()
	{
		if (_xmlArguments != null)
		{
			_xmlArguments.Clear();
		}
		if (_xslArguments != null)
		{
			_xslArguments.Clear();
		}
	}

	public object GetExtensionObject(string namespaceURI)
	{
		if (_xmlArguments != null)
		{
			return _xmlArguments.GetExtensionObject(namespaceURI);
		}
		if (_xslArguments != null)
		{
			return _xslArguments.GetExtensionObject(namespaceURI);
		}
		return null;
	}

	public object GetParameter(string localName, string namespaceURI)
	{
		if (_xmlArguments != null)
		{
			return _xmlArguments.GetParam(localName, namespaceURI);
		}
		if (_xslArguments != null)
		{
			return _xslArguments.GetParam(localName, namespaceURI);
		}
		return null;
	}

	public void RemoveExtensionObject(string namespaceURI)
	{
		if (_xmlArguments != null)
		{
			_xmlArguments.RemoveExtensionObject(namespaceURI);
		}
		if (_xslArguments != null)
		{
			_xslArguments.RemoveExtensionObject(namespaceURI);
		}
	}

	public void RemoveParameter(string localName, string namespaceURI)
	{
		if (_xmlArguments != null)
		{
			_xmlArguments.RemoveParam(localName, namespaceURI);
		}
		if (_xslArguments != null)
		{
			_xslArguments.RemoveParam(localName, namespaceURI);
		}
	}

	public void SetExtensionObject(string namespaceURI, object value)
	{
		if (_xmlArguments != null)
		{
			_xmlArguments.RemoveExtensionObject(namespaceURI);
			_xmlArguments.AddExtensionObject(namespaceURI, value);
		}
		if (_xslArguments != null)
		{
			_xslArguments.RemoveExtensionObject(namespaceURI);
			_xslArguments.AddExtensionObject(namespaceURI, value);
		}
	}

	public void SetParameter(string localName, string namespaceURI, object value)
	{
		if (_xmlArguments != null)
		{
			_xmlArguments.AddParam(localName, namespaceURI, value);
		}
		if (_xslArguments != null)
		{
			_xslArguments.AddParam(localName, namespaceURI, value);
		}
	}
}
