using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AttachmentsField : BaseFieldControl
{
	public override string DisplayTemplateName => "AttachmentsField";

	protected override string DefaultTemplateName => "AttachmentsField";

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

	protected override bool AllowFirstFocus => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
		}
		else
		{
			if (Field == null || base.List == null)
			{
				return;
			}
			base.CreateChildControls();
			if ((base.ControlMode != SPControlMode.Edit && base.ControlMode != SPControlMode.Display) || base.ItemId == 0)
			{
				return;
			}
			Literal literal = (Literal)TemplateContainer.FindControl("AttachmentsList");
			if (literal == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "AttachementsField"));
			}
			string bstrUrl = base.PageUri.ToString();
			string text = (string.IsNullOrEmpty(base.RecurrenceID) ? Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) : base.RecurrenceID);
			int itemVersion = base.ItemContext.ItemVersion;
			if (itemVersion > 0)
			{
				Web.Request.SetVar(bstrUrl, "VersionNo", Convert.ToString(itemVersion, CultureInfo.InvariantCulture));
			}
			else
			{
				_ = (SPListItem)base.Item;
			}
			SPStringCallback sPStringCallback = new SPStringCallback();
			if (!base.InDesign)
			{
				if (SPUtility.IsExceptionID(text))
				{
					Web.Request.SetVar(bstrUrl, "ForceDisplayAttachments", SPUtility.GetID(text, SPUtility.SPItemIdType.MasterSeriesId));
				}
				else if (ListItem != null && ListItem.IsExceptionId)
				{
					Web.Request.SetVar(bstrUrl, "ForceDisplayAttachments", SPUtility.GetID(ListItem.RecurrenceID, SPUtility.SPItemIdType.MasterSeriesId));
				}
			}
			Web.Request.RenderColumn(bstrUrl, base.List.InternalName, Field.InternalName, DisplaySize, bRenderAsHtml: true, "ID", text, "FreeForm", "TRUE", "DisplayMode", SPUtility.ToString(base.ControlMode), (ISPDataCallback)(object)sPStringCallback);
			literal.Text = sPStringCallback.StringResult;
			if (itemVersion > 0)
			{
				Web.Request.SetVar(bstrUrl, "VersionNo", null);
			}
		}
	}

	public override void UpdateFieldValueInItem()
	{
		if (base.List != null && ListItem != null && base.List.EnableAttachments && base.List.BaseType != SPBaseType.DocumentLibrary)
		{
			HttpFileCollection files = Context.Request.Files;
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "attachmentsToBeRemovedFromServer", SPRequestParameterSource.Form);
			try
			{
				base.ItemContext.FormContext.AttachmentsModified = SPUtility.ProcessAttachmentUpload(base.List, ListItem, files, value);
			}
			catch (InvalidOperationException ex)
			{
				base.ItemContext.FormContext.NonFatalError = ex.Message;
			}
			if (base.ItemContext.FormContext.AttachmentsModified && Parent is FormField)
			{
				((FormField)Parent).OnValueChanged(EventArgs.Empty);
			}
		}
	}
}
