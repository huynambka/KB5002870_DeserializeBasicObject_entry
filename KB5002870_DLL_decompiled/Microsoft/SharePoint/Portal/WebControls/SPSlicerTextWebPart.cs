using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("F0F4F492-97EA-4433-9B7C-B78721B4397B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SPSlicerTextWebPart")]
public sealed class SPSlicerTextWebPart : UserInputFilterWebPart
{
	private TextBox valueTextControl;

	private int maximumCharacters = 255;

	private bool autoPostBack;

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	protected override bool AutoPostBack
	{
		get
		{
			return autoPostBack;
		}
		set
		{
			autoPostBack = value;
			if (((Control)(object)this).ChildControlsCreated)
			{
				valueTextControl.AutoPostBack = autoPostBack;
			}
		}
	}

	[DefaultValue(0)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int MaximumCharacters
	{
		get
		{
			return maximumCharacters;
		}
		set
		{
			maximumCharacters = value;
			if (((Control)(object)this).ChildControlsCreated)
			{
				valueTextControl.MaxLength = maximumCharacters;
			}
		}
	}

	protected override Unit FilterMainControlDefaultWidth => Unit.Percentage(97.0);

	protected override string[] GetUserSelectedValues()
	{
		((Control)(object)this).EnsureChildControls();
		string text = valueTextControl.Text;
		if (!string.IsNullOrEmpty(text))
		{
			return new string[1] { text };
		}
		return null;
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(StringResourceManager.GetString(LocStringId.Filters_AdvancedFilterOptionsCategoryLabel));
		controlCollection.Add(new MaxCharactersEditor());
		controlCollection.Add(new DefaultValueEditor());
		controlCollection.Add(new RequireSelectionEditor());
		controlCollection.Add(new ControlWidthEditor());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		valueTextControl = new TextBox();
		valueTextControl.ID = "SPTextSlicerValueTextControl";
		valueTextControl.AutoPostBack = autoPostBack;
		valueTextControl.MaxLength = maximumCharacters;
		valueTextControl.Attributes.Add("onchange", "SetApplyFiltersToActiveIfPresent();");
		base.Controls.Add(valueTextControl);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		valueTextControl.Width = base.FilterMainControlWidth;
		if (string.IsNullOrEmpty(valueTextControl.Text) && base.ShouldUseDefaultValues)
		{
			string[] effectiveDefaultValues = GetEffectiveDefaultValues();
			if (effectiveDefaultValues != null && effectiveDefaultValues.Length > 0)
			{
				string text = effectiveDefaultValues[0];
				int maxLength = valueTextControl.MaxLength;
				if (maxLength != 0 && text.Length > maxLength)
				{
					text = text.Substring(0, maxLength);
				}
				valueTextControl.Text = text;
			}
		}
		base.OnPreRender(e);
	}
}
