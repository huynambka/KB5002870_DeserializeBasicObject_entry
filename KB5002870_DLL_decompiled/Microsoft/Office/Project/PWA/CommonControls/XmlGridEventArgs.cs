using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridEventArgs : EventArgs
{
	private XmlNodeList _changes;

	private XmlGridColumn _col;

	private XmlNode _node;

	private bool _cancel;

	private object _finalvalue;

	private XmlDocument _changelistdoc;

	public XmlNodeList Changes => _changes;

	public XmlGridColumn Column => _col;

	public XmlNode ChangeNode => _node;

	public XmlDocument ChangeListDoc => _changelistdoc;

	public bool CancelEvent
	{
		get
		{
			return _cancel;
		}
		set
		{
			_cancel = value;
		}
	}

	public object FinalValue
	{
		get
		{
			return _finalvalue;
		}
		set
		{
			_finalvalue = value;
		}
	}

	public XmlGridEventArgs(XmlDocument changelistdoc)
	{
		_changelistdoc = changelistdoc;
	}

	public XmlGridEventArgs(XmlNodeList changes)
	{
		_changes = changes;
		_finalvalue = null;
	}

	public XmlGridEventArgs(XmlNodeList changes, XmlGridColumn col, XmlNode node)
		: this(changes)
	{
		_col = col;
		_node = node;
	}

	public XmlGridEventArgs(XmlNodeList changes, XmlGridColumn col, XmlNode node, string final)
		: this(changes, col, node)
	{
		_finalvalue = final;
	}
}
