using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentTypeIdField : BaseFieldControl
{
	private GroupedDropDownList selector;

	protected override string DefaultTemplateName => "ContentTypeIdField";

	public override object Value
	{
		get
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			((Control)(object)this).EnsureChildControls();
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(selector.Value.Trim());
			return new ContentTypeIdFieldValue(SPContext.Current.Site.RootWeb.ContentTypes[val]);
		}
		set
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			CommonUtilities.ConfirmNotNull(value, "value");
			((Control)(object)this).EnsureChildControls();
			ContentTypeIdFieldValue contentTypeIdFieldValue = (ContentTypeIdFieldValue)value;
			CommonUtilities.ConfirmNotNull(contentTypeIdFieldValue, "(ContentTypeIdFieldValue)value");
			CommonUtilities.ConfirmNotNull(contentTypeIdFieldValue.Id, "((ContentTypeIdFieldValue)value).Id");
			selector.Value = ((object)contentTypeIdFieldValue.Id/*cast due to .constrained prefix*/).ToString();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		((Control)(object)this).EnsureChildControls();
		((Control)(object)selector).Focus();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		if (((FieldMetadata)this).Field == null)
		{
			return;
		}
		((BaseFieldControl)this).CreateChildControls();
		if ((int)((FormComponent)this).ControlMode == 1)
		{
			return;
		}
		selector = (GroupedDropDownList)((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("selector");
		if (selector == null)
		{
			throw new ArgumentException("Corrupted ContentTypeIdField template - missing selector.");
		}
		if (((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("SelectGroup") is HtmlControl htmlControl)
		{
			htmlControl.Attributes["tabindex"] = ((BaseFieldControl)this).TabIndex.ToString();
		}
		if (((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("SelectCandidate") is HtmlControl htmlControl2)
		{
			htmlControl2.Attributes["tabindex"] = ((BaseFieldControl)this).TabIndex.ToString();
		}
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		SPContentTypeCollection contentTypes = rootWeb.ContentTypes;
		foreach (SPContentType item in (SPBaseCollection)contentTypes)
		{
			SPContentType val = item;
			selector.AddChoice(((object)val.Id/*cast due to .constrained prefix*/).ToString(), val.Name, val.Description, val.Group);
		}
	}
}
