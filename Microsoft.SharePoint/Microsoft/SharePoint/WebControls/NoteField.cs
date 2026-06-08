using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200229E RID: 8862
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class NoteField : BaseTextField
	{
		// Token: 0x17006772 RID: 26482
		// (get) Token: 0x06015C21 RID: 89121 RVA: 0x00855187 File Offset: 0x00853387
		protected override string DefaultTemplateName
		{
			get
			{
				return "NoteField";
			}
		}

		// Token: 0x17006773 RID: 26483
		// (get) Token: 0x06015C22 RID: 89122 RVA: 0x00855190 File Offset: 0x00853390
		// (set) Token: 0x06015C23 RID: 89123 RVA: 0x008551E2 File Offset: 0x008533E2
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!base.IsFieldValueCached && base.ControlMode == SPControlMode.Display)
				{
					SPFieldMultiLineText spfieldMultiLineText = (SPFieldMultiLineText)this.Field;
					if (spfieldMultiLineText != null && spfieldMultiLineText.AppendOnly && base.List != null && base.List.EnableVersioning)
					{
						return false;
					}
				}
				return base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015C24 RID: 89124 RVA: 0x008551EC File Offset: 0x008533EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			SPFieldMultiLineText spfieldMultiLineText = (SPFieldMultiLineText)this.Field;
			if (spfieldMultiLineText == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			if (!base.HandleTextField)
			{
				return;
			}
			this.textBox.Rows = spfieldMultiLineText.NumberOfLines;
			if (this.DisplaySize > 0)
			{
				this.textBox.CssClass = "ms-input";
				this.textBox.Columns = this.DisplaySize;
			}
			if (!string.IsNullOrEmpty(spfieldMultiLineText.Direction))
			{
				this.textBox.Attributes["dir"] = SPHttpUtility.HtmlEncode(spfieldMultiLineText.Direction);
			}
		}

		// Token: 0x06015C25 RID: 89125 RVA: 0x0085529C File Offset: 0x0085349C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (base.IsFieldValueCached)
			{
				base.OnPreRender(e);
				return;
			}
			SPFieldMultiLineText spfieldMultiLineText = (SPFieldMultiLineText)this.Field;
			if (spfieldMultiLineText == null)
			{
				return;
			}
			base.OnPreRender(e);
			if (!this.Page.IsPostBack && base.ControlMode != SPControlMode.Display && spfieldMultiLineText.AppendOnly && base.List != null && base.List.EnableVersioning)
			{
				this.Text = string.Empty;
			}
		}

		// Token: 0x06015C26 RID: 89126 RVA: 0x00855310 File Offset: 0x00853510
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (this.Field != null && !((SPFieldMultiLineText)this.Field).UnlimitedLengthInDocumentLibrary && SPUtility.InvalidLengthForDocumentLibrary(base.List, this.Text))
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", new object[] { 255L });
				base.IsValid = false;
			}
		}

		// Token: 0x06015C27 RID: 89127 RVA: 0x00855390 File Offset: 0x00853590
		protected override void RenderFieldForDisplay(HtmlTextWriter output)
		{
			SPFieldMultiLineText spfieldMultiLineText = (SPFieldMultiLineText)this.Field;
			if (spfieldMultiLineText != null && spfieldMultiLineText.AppendOnly && base.List != null && base.List.EnableVersioning)
			{
				return;
			}
			base.RenderFieldForDisplay(output);
		}
	}
}
