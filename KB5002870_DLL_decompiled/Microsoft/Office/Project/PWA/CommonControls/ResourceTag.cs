using System;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ResourceTag : WebControl
{
	private string _resname;

	private string _resemail;

	private string _datanamefield;

	private string _dataemailfield;

	private object _datasrc;

	private string _iconurl;

	public string DataNameField
	{
		get
		{
			return _datanamefield;
		}
		set
		{
			_datanamefield = value;
		}
	}

	public object DataSource
	{
		get
		{
			return _datasrc;
		}
		set
		{
			_datasrc = value;
		}
	}

	public string DataEmailField
	{
		get
		{
			return _dataemailfield;
		}
		set
		{
			_dataemailfield = value;
		}
	}

	public string IconURL
	{
		get
		{
			return _iconurl;
		}
		set
		{
			_iconurl = value;
		}
	}

	public ResourceTag()
		: base(HtmlTextWriterTag.Span)
	{
		_resname = string.Empty;
		_resemail = string.Empty;
		_datanamefield = string.Empty;
		_dataemailfield = string.Empty;
	}

	public override void DataBind()
	{
		if (_datasrc == null)
		{
			base.DataBind();
			return;
		}
		try
		{
			_resname = DataBinder.GetPropertyValue(_datasrc, _datanamefield, null);
			_resemail = DataBinder.GetPropertyValue(_datasrc, _dataemailfield, null);
		}
		catch (TargetInvocationException)
		{
		}
		base.DataBind();
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (_datasrc == null)
		{
			_resemail = _dataemailfield;
			_resname = _datanamefield;
		}
		if (_iconurl != null && _iconurl != string.Empty)
		{
			Image image = new Image();
			image.ImageUrl = PJUtility.WSSImagePath("PPL_16.GIF");
			Controls.Add(image);
			Controls.Add(new LiteralControl("&nbsp;"));
		}
		Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(_resname)));
	}
}
