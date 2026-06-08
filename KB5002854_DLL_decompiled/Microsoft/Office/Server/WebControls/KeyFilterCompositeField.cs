using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[ParseChildren(true)]
[PersistChildren(false)]
public class KeyFilterCompositeField : FieldMetadata
{
	private HtmlImage imageFilterActive;

	private HtmlImage imageFilterInactive;

	private DropDownList rangeFilterValueOperatorSelector;

	private BaseFieldControl filterFieldControl;

	private bool visible = true;

	protected override string DefaultTemplateName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			if (SimpleItemForm.IsFieldTypeRangeCapable(((FieldMetadata)this).Field.Type))
			{
				return "KeyFiltersCompositeFieldRangeCapable";
			}
			if ((int)((FieldMetadata)this).Field.Type == 20)
			{
				return "KeyFiltersCompositeFieldUser";
			}
			return "KeyFiltersCompositeFieldDefault";
		}
	}

	public override bool Visible
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return visible;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			visible = value;
		}
	}

	protected override void CreateChildControls()
	{
		((TemplateBasedControl)this).CreateChildControls();
		if (((FieldMetadata)this).Field != null)
		{
			imageFilterActive = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("FilterActiveIndicatorIcon") as HtmlImage;
			imageFilterInactive = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("FilterInactiveIndicatorIcon") as HtmlImage;
			rangeFilterValueOperatorSelector = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("FilterValueOperatorControl") as DropDownList;
			ref BaseFieldControl reference = ref filterFieldControl;
			Control control = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("FilterValueControl");
			reference = (BaseFieldControl)(object)((control is BaseFieldControl) ? control : null);
			RegisterRangeOperatorSelector();
		}
	}

	private void RegisterRangeOperatorSelector()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (MetadataNavigationContext.Current != null && MetadataNavigationContext.Current.KeyFiltersControl != null && rangeFilterValueOperatorSelector != null && ((FieldMetadata)this).Field != null && !string.IsNullOrEmpty(((FieldMetadata)this).Field.InternalName))
		{
			MetadataNavigationContext.Current.KeyFiltersControl.RegisterRangeOperatorControl(((FieldMetadata)this).Field.InternalName, ((FieldMetadata)this).Field.Type, rangeFilterValueOperatorSelector);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((FormComponent)this).OnPreRender(e);
		bool filterImageState = filterFieldControl != null && filterFieldControl.Value != null && null != KeyFiltersControl.GetFieldControlValueQueryClause(filterFieldControl);
		SetFilterImageState(filterImageState);
	}

	private void SetFilterImageState(bool filterIsActive)
	{
		if (imageFilterActive != null)
		{
			imageFilterActive.Visible = filterIsActive;
		}
		if (imageFilterInactive != null)
		{
			imageFilterInactive.Visible = !filterIsActive;
		}
	}
}
