using System;
using System.ComponentModel;
using System.Globalization;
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
public class CirculationEditFormFields : FormComponent
{
	private ListFieldIterator m_fieldIterator;

	private CompositeField m_commentsField;

	protected override string DefaultTemplateName
	{
		get
		{
			if (base.List.BaseTemplate == SPListTemplateType.Circulation)
			{
				return "GroupBoardCirculationEditFormFields";
			}
			return "GroupBoardNonCirculationEditFormFields";
		}
	}

	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (GroupBoardUtility.IsOfficialNotice(ListItem) && base.List.BaseTemplate == SPListTemplateType.Circulation)
		{
			m_commentsField.Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		m_fieldIterator = (ListFieldIterator)TemplateContainer.FindControl("FieldIterator");
		if (m_fieldIterator == null)
		{
			throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "FieldIterator"));
		}
		m_commentsField = (CompositeField)TemplateContainer.FindControl("CommentsField");
		if (m_commentsField == null && base.List.BaseTemplate == SPListTemplateType.Circulation)
		{
			throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "CommentsField"));
		}
		bool flag = true;
		if (!GroupBoardUtility.IsOfficialNotice(ListItem) && ListItem.Fields.ContainsField("AllowEditing"))
		{
			object fieldValue = ListItem.GetFieldValue("AllowEditing");
			if (fieldValue != null)
			{
				flag = (bool)fieldValue;
			}
		}
		if (ListItem["Author"] is string text)
		{
			int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.OrdinalIgnoreCase)), CultureInfo.InvariantCulture);
			int iD = GroupBoardUtility.LogonUser.ID;
			if (!flag && num != iD)
			{
				m_fieldIterator.ControlMode = SPControlMode.Display;
			}
		}
	}
}
