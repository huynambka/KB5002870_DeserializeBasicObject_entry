using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DateTimeSRField : DateTimeField
{
	public delegate OuterValidateResult OuterValidate(SPItem current, SPControlMode mode);

	private OuterValidate m_validateDelegate;

	private bool m_defaultDateSet;

	private DateTime m_defaultDateTime;

	public OuterValidate ValidateDelegate
	{
		get
		{
			return m_validateDelegate;
		}
		set
		{
			m_validateDelegate = value;
		}
	}

	public DateTime DefaultDateTime
	{
		get
		{
			return m_defaultDateTime;
		}
		set
		{
			m_defaultDateSet = true;
			m_defaultDateTime = value;
		}
	}

	private bool IsFirstNewItemRender
	{
		get
		{
			if (!Page.IsPostBack)
			{
				return base.ControlMode == SPControlMode.New;
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		base.Validate();
		if (base.ControlMode != SPControlMode.Display && base.IsValid && ValidateDelegate != null)
		{
			OuterValidateResult outerValidateResult = ValidateDelegate(ListItem, base.ControlMode);
			if (!outerValidateResult.IsValid)
			{
				base.IsValid = false;
				base.ErrorMessage = outerValidateResult.ErrorMessage;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (IsFirstNewItemRender && m_defaultDateSet)
		{
			DateTimeControl dateTimeControl = (DateTimeControl)TemplateContainer.FindControl("DateTimeField");
			GroupBoardUtility.Assert(dateTimeControl != null);
			dateTimeControl.SelectedDate = DefaultDateTime;
		}
		base.OnPreRender(e);
	}
}
