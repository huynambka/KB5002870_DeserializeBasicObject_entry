using System;
using System.Web.UI;

namespace Microsoft.Office.Server.Search.WebControls;

public class ResolveControlEventArgs : EventArgs
{
	private string _controlID;

	private Control _control;

	public string ControlID => _controlID;

	public Control Control
	{
		get
		{
			return _control;
		}
		set
		{
			_control = value;
		}
	}

	public ResolveControlEventArgs(string controlId)
	{
		_controlID = controlId;
	}
}
