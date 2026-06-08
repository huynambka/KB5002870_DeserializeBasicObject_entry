using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022B1 RID: 8881
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AttachmentsField : BaseFieldControl
	{
		// Token: 0x170067BD RID: 26557
		// (get) Token: 0x06015CE7 RID: 89319 RVA: 0x0085B0A3 File Offset: 0x008592A3
		public override string DisplayTemplateName
		{
			get
			{
				return "AttachmentsField";
			}
		}

		// Token: 0x170067BE RID: 26558
		// (get) Token: 0x06015CE8 RID: 89320 RVA: 0x0085B0AA File Offset: 0x008592AA
		protected override string DefaultTemplateName
		{
			get
			{
				return "AttachmentsField";
			}
		}

		// Token: 0x170067BF RID: 26559
		// (get) Token: 0x06015CE9 RID: 89321 RVA: 0x0085B0B1 File Offset: 0x008592B1
		// (set) Token: 0x06015CEA RID: 89322 RVA: 0x0085B0B4 File Offset: 0x008592B4
		public override object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170067C0 RID: 26560
		// (get) Token: 0x06015CEB RID: 89323 RVA: 0x0085B0B6 File Offset: 0x008592B6
		protected override bool AllowFirstFocus
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015CEC RID: 89324 RVA: 0x0085B0BC File Offset: 0x008592BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if (this.Field == null || base.List == null)
			{
				return;
			}
			base.CreateChildControls();
			if ((base.ControlMode == SPControlMode.Edit || base.ControlMode == SPControlMode.Display) && base.ItemId != 0)
			{
				Literal literal = (Literal)this.TemplateContainer.FindControl("AttachmentsList");
				if (literal == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "AttachementsField" }));
				}
				string text = base.PageUri.ToString();
				string text2 = (string.IsNullOrEmpty(base.RecurrenceID) ? Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) : base.RecurrenceID);
				int itemVersion = base.ItemContext.ItemVersion;
				if (itemVersion > 0)
				{
					this.Web.Request.SetVar(text, "VersionNo", Convert.ToString(itemVersion, CultureInfo.InvariantCulture));
				}
				else
				{
					SPListItem splistItem = (SPListItem)base.Item;
				}
				SPStringCallback spstringCallback = new SPStringCallback();
				if (!base.InDesign)
				{
					if (SPUtility.IsExceptionID(text2))
					{
						this.Web.Request.SetVar(text, "ForceDisplayAttachments", SPUtility.GetID(text2, SPUtility.SPItemIdType.MasterSeriesId));
					}
					else if (this.ListItem != null && this.ListItem.IsExceptionId)
					{
						this.Web.Request.SetVar(text, "ForceDisplayAttachments", SPUtility.GetID(this.ListItem.RecurrenceID, SPUtility.SPItemIdType.MasterSeriesId));
					}
				}
				this.Web.Request.RenderColumn(text, base.List.InternalName, this.Field.InternalName, this.DisplaySize, true, "ID", text2, "FreeForm", "TRUE", "DisplayMode", SPUtility.ToString(base.ControlMode), spstringCallback);
				literal.Text = spstringCallback.StringResult;
				if (itemVersion > 0)
				{
					this.Web.Request.SetVar(text, "VersionNo", null);
				}
			}
		}

		// Token: 0x06015CED RID: 89325 RVA: 0x0085B2A8 File Offset: 0x008594A8
		public override void UpdateFieldValueInItem()
		{
			if (base.List == null || this.ListItem == null || !base.List.EnableAttachments || base.List.BaseType == SPBaseType.DocumentLibrary)
			{
				return;
			}
			HttpFileCollection files = this.Context.Request.Files;
			string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "attachmentsToBeRemovedFromServer", SPRequestParameterSource.Form);
			try
			{
				base.ItemContext.FormContext.AttachmentsModified = SPUtility.ProcessAttachmentUpload(base.List, this.ListItem, files, value);
			}
			catch (InvalidOperationException ex)
			{
				base.ItemContext.FormContext.NonFatalError = ex.Message;
			}
			if (base.ItemContext.FormContext.AttachmentsModified && this.Parent is FormField)
			{
				((FormField)this.Parent).OnValueChanged(EventArgs.Empty);
			}
		}
	}
}
