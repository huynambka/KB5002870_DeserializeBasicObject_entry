using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseRichField : RichTextField
{
	private string mylclDefaultAssetLocation = "";

	private HtmlValidationContext validationContext = new HtmlValidationContext();

	public override string V4RTEClientId => null;

	[Browsable(true)]
	public string DefaultAssetLocation
	{
		get
		{
			return mylclDefaultAssetLocation;
		}
		set
		{
			mylclDefaultAssetLocation = value;
		}
	}

	protected abstract Type ExpectedSPFieldClassType { get; }

	protected abstract Type ExpectedEditControlClassType { get; }

	internal virtual string AriaLabel => ((FieldMetadata)this).Field.Title;

	internal string tracingIdentifier => "[" + ((object)this).GetType().Name + " \"" + ((FieldMetadata)this).FieldName + "\"]";

	internal HtmlValidationContext ValidationContext => validationContext;

	protected BaseRichField()
	{
		((BaseTextField)this).HandleTextField = false;
		((RichTextField)this).HideWikiLabel = true;
	}

	protected abstract void PopulateEditControlFields(object editControl);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		if (!((BaseFieldControl)this).IsFieldValueCached)
		{
			if (((FieldMetadata)this).Field == null)
			{
				((Control)(object)this).Visible = false;
				return;
			}
			if (!((object)((FieldMetadata)this).Field).GetType().Equals(ExpectedSPFieldClassType))
			{
				ULS.SendTraceTag(926248761u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "{0} The SPField for FieldName[{1}] was of ClassType[{2}].  ExpectedType[{3}].", tracingIdentifier, ((FieldMetadata)this).FieldName, ((object)((FieldMetadata)this).Field).GetType().FullName, ExpectedSPFieldClassType.FullName);
				((Control)(object)this).Visible = false;
				return;
			}
		}
		((RichTextField)this).CreateChildControls();
		if ((int)((FormComponent)this).ControlMode != 1)
		{
			Control control = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl(((TemplateBasedControl)this).TemplateName);
			if (control == null || !control.GetType().Equals(ExpectedEditControlClassType))
			{
				throwExceptionEditControlMissing();
			}
			PopulateEditControlFields(control);
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		((Control)(object)this).EnsureChildControls();
		output.Write("<div id=\"" + ((Control)(object)this).ClientID + "_label\" style='display:none'>");
		if (((FieldMetadata)this).Field != null)
		{
			output.Write(SPHttpUtility.HtmlEncode(AriaLabel));
		}
		else
		{
			output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("RTELabel", new object[0])));
		}
		output.Write("</div>");
		output.Write("<div id=\"" + ((Control)(object)this).ClientID + "__ControlWrapper_" + ((object)this).GetType().Name + "\" class=\"ms-rtestate-field\" style=\"display:inline\" aria-labelledby=\"" + ((Control)(object)this).ClientID + "_label\">");
		((BaseFieldControl)this).Render(output);
		output.Write("</div>");
	}

	internal void throwExceptionEditControlMissing()
	{
		string format = Resources.GetString("FieldControlsErrorCouldNotFindEditControl");
		ArgumentException ex = new ArgumentException(string.Format(CultureInfo.CurrentUICulture, format, new object[2]
		{
			tracingIdentifier,
			((TemplateBasedControl)this).TemplateName
		}));
		ULS.SendTraceTag(926248801u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "{0} Corrupted control template. Please check RenderingTemplate of {1} in the control template ascx file.", tracingIdentifier, ((TemplateBasedControl)this).TemplateName);
		throw ex;
	}

	internal static Guid DefaultValidSiteId(SPSite site)
	{
		return site.ID;
	}
}
