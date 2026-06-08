using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200356E RID: 13678
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CirculationEditFormFields : FormComponent
	{
		// Token: 0x1700A375 RID: 41845
		// (get) Token: 0x0601FD37 RID: 130359 RVA: 0x00B07F63 File Offset: 0x00B06163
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

		// Token: 0x1700A376 RID: 41846
		// (get) Token: 0x0601FD38 RID: 130360 RVA: 0x00B07F82 File Offset: 0x00B06182
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601FD39 RID: 130361 RVA: 0x00B07F85 File Offset: 0x00B06185
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (GroupBoardUtility.IsOfficialNotice(this.ListItem) && base.List.BaseTemplate == SPListTemplateType.Circulation)
			{
				this.m_commentsField.Visible = false;
			}
		}

		// Token: 0x0601FD3A RID: 130362 RVA: 0x00B07FBC File Offset: 0x00B061BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.m_fieldIterator = (ListFieldIterator)this.TemplateContainer.FindControl("FieldIterator");
			if (this.m_fieldIterator == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "FieldIterator" }));
			}
			this.m_commentsField = (CompositeField)this.TemplateContainer.FindControl("CommentsField");
			if (this.m_commentsField == null && base.List.BaseTemplate == SPListTemplateType.Circulation)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "CommentsField" }));
			}
			bool flag = true;
			if (!GroupBoardUtility.IsOfficialNotice(this.ListItem) && this.ListItem.Fields.ContainsField("AllowEditing"))
			{
				object fieldValue = this.ListItem.GetFieldValue("AllowEditing");
				if (fieldValue != null)
				{
					flag = (bool)fieldValue;
				}
			}
			string text = this.ListItem["Author"] as string;
			if (text == null)
			{
				return;
			}
			int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.OrdinalIgnoreCase)), CultureInfo.InvariantCulture);
			int id = GroupBoardUtility.LogonUser.ID;
			if (!flag && num != id)
			{
				this.m_fieldIterator.ControlMode = SPControlMode.Display;
			}
		}

		// Token: 0x04019FB6 RID: 106422
		private ListFieldIterator m_fieldIterator;

		// Token: 0x04019FB7 RID: 106423
		private CompositeField m_commentsField;
	}
}
