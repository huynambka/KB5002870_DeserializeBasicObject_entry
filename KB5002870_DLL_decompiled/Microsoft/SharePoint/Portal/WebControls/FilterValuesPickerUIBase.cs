using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal abstract class FilterValuesPickerUIBase : WebControl
{
	private Exception populateUIException;

	public abstract List<FilterValuePair> PreSelectedItems { get; }

	public new FilterValuesPickerDialog Page => base.Page as FilterValuesPickerDialog;

	public abstract string GetSelectionScriptReference();

	public abstract void DeserializeConfiguration(string configXml);

	protected void PopulateUIWithExceptionHandling()
	{
		try
		{
			PopulateUI();
		}
		catch (NullReferenceException)
		{
			Page.OkButton.Enabled = false;
			throw;
		}
		catch (SEHException)
		{
			Page.OkButton.Enabled = false;
			throw;
		}
		catch (Exception ex3)
		{
			Page.OkButton.Enabled = false;
			populateUIException = ex3;
		}
	}

	protected abstract void PopulateUI();

	protected override void Render(HtmlTextWriter writer)
	{
		if (populateUIException == null)
		{
			base.Render(writer);
		}
		else
		{
			HandlePopulateUIExceptionDuringRender(writer, populateUIException);
		}
	}

	protected virtual bool HandlePopulateUIExceptionDuringRender(HtmlTextWriter writer, Exception populateUIException)
	{
		string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Filter_ErrorWhilePopulatingPicker), new object[1] { this.populateUIException.Message });
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-error");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(SPHttpUtility.HtmlEncode(text));
		writer.RenderEndTag();
		return true;
	}
}
