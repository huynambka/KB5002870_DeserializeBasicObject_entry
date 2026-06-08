using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardWhereaboutListNotComingLabel : SPMobileComponent
{
	private Label m_Label;

	private bool GoFromHomeFldValue
	{
		get
		{
			string fieldName = "GoFromHome";
			return SPMobileUtility.GetBooleanFieldValue(Item, fieldName);
		}
	}

	protected virtual Label LabelControl
	{
		get
		{
			if (m_Label == null)
			{
				m_Label = new Label();
				m_Label.BreakAfter = BreakAfter;
			}
			return m_Label;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (GoFromHomeFldValue)
		{
			Controls.Clear();
			LabelControl.Text = SPResource.GetString("MobileWANotComingLabelText");
			Controls.Add(LabelControl);
		}
	}
}
