using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileMultiTextBox : MobileControl
{
	private System.Web.UI.WebControls.TextBox m_textBoxControl;

	protected System.Web.UI.WebControls.TextBox MultiTextBoxControl
	{
		get
		{
			if (m_textBoxControl == null)
			{
				m_textBoxControl = new System.Web.UI.WebControls.TextBox();
				m_textBoxControl.TextMode = TextBoxMode.MultiLine;
			}
			return m_textBoxControl;
		}
	}

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return MultiTextBoxControl.ID;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			MultiTextBoxControl.ID = value;
		}
	}

	public string Text
	{
		get
		{
			return MultiTextBoxControl.Text;
		}
		set
		{
			MultiTextBoxControl.Text = value;
		}
	}

	public int Rows
	{
		get
		{
			return MultiTextBoxControl.Rows;
		}
		set
		{
			MultiTextBoxControl.Rows = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		System.Web.UI.MobileControls.Panel panel = new System.Web.UI.MobileControls.Panel();
		panel.BreakAfter = BreakAfter;
		panel.Controls.Add(MultiTextBoxControl);
		Controls.Add(panel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadPrivateViewState(object state)
	{
		MultiTextBoxControl.Text = Convert.ToString(state, CultureInfo.InvariantCulture);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SavePrivateViewState()
	{
		return MultiTextBoxControl.Text;
	}
}
