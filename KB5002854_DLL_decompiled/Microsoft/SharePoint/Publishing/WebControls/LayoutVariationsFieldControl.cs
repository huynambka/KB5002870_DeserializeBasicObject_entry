using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LayoutVariationsFieldControl : BaseFieldControl
{
	private GroupedItemPicker layoutVarLabelsPicker;

	private bool initialSelectionPopulated;

	public override object Value
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			StringBuilder stringBuilder = new StringBuilder(255);
			foreach (string selectedId in layoutVarLabelsPicker.SelectedIds)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(selectedId);
			}
			return stringBuilder.ToString();
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			((Control)(object)this).EnsureChildControls();
			if (!initialSelectionPopulated)
			{
				string[] array = ((string)value).Split(',');
				string[] array2 = array;
				foreach (string text in array2)
				{
					string text2 = text.Trim();
					layoutVarLabelsPicker.AddInitialSelection(text2, text2);
				}
				initialSelectionPopulated = true;
			}
		}
	}

	protected override string DefaultTemplateName => "LayoutVariationsField";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (((FieldMetadata)this).Field == null)
		{
			return;
		}
		((BaseFieldControl)this).CreateChildControls();
		if ((int)((FormComponent)this).ControlMode == 1)
		{
			return;
		}
		layoutVarLabelsPicker = (GroupedItemPicker)((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("layoutVarLabelsPicker");
		if (layoutVarLabelsPicker == null)
		{
			return;
		}
		ReadOnlyCollection<VariationLabel> labels = null;
		Guid siteID = SPContext.Current.Site.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val);
				labels = variationSettings.Labels;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (labels == null)
		{
			return;
		}
		foreach (VariationLabel item in labels)
		{
			layoutVarLabelsPicker.AddChoice(item.Title, item.Title, item.Title, Resources.GetString("GroupItemPickerGroupAll"));
		}
	}
}
