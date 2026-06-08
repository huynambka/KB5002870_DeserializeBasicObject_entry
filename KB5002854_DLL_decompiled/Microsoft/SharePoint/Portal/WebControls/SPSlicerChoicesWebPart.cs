using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("87CAA7F0-D8CC-4bd5-918C-A7A2B7D39C7B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SPSlicerChoicesWebPart")]
public sealed class SPSlicerChoicesWebPart : MultiValuedUserInputFilterWebPart
{
	private StaticListFilterValuesPicker picker;

	private FilterValuePairCollection choices = new FilterValuePairCollection();

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	protected override bool AutoPostBack
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return picker.AutoPostBack;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			picker.AutoPostBack = value;
		}
	}

	protected override bool ShouldResolveOnServer => true;

	protected override string UpdateSelectedValuesScript
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return picker.UpdatePickerValuesScriptFunction;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public Collection<FilterValuePair> UserDefinedValues => new Collection<FilterValuePair>(choices);

	[Personalizable(PersonalizationScope.Shared)]
	[TypeConverter(typeof(FilterValuePairCollectionTypeConverter))]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public FilterValuePairCollection StaticValues
	{
		get
		{
			return choices;
		}
		set
		{
			choices = value;
		}
	}

	public override void ClearCachedState()
	{
		((Control)(object)this).EnsureChildControls();
		picker.SelectedItems.Clear();
		base.ClearCachedState();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		picker = new StaticListFilterValuesPicker();
		picker.ID = "ChoicePicker";
		picker.OnValueChangedClientScript = "SetApplyFiltersToActiveIfPresent();";
		base.Controls.Add(picker);
	}

	protected override string[] GetUserSelectedValues()
	{
		((Control)(object)this).EnsureChildControls();
		return FilterValues.PairsToValues(picker.SelectedItems);
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		controlCollection.Add(new StaticValuesEditor());
		ControlCollection controlCollection2 = customEditorPart.EnsureGrouping(StringResourceManager.GetString(LocStringId.Filters_AdvancedFilterOptionsCategoryLabel));
		controlCollection2.Add(new DefaultValueEditor());
		controlCollection2.Add(new ShowEmptyEditor());
		controlCollection2.Add(new AllowMultipleSelectionsEditor());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		picker.Width = base.FilterMainControlWidth;
		StaticListFilterValuesPickerContext configuration = picker.Configuration;
		configuration.ShowEmptyValue = ShowEmptyValue;
		configuration.MultiValue = AllowMultipleSelections;
		foreach (FilterValuePair staticValue in StaticValues)
		{
			configuration.UserDefinedValues.Add(staticValue);
		}
		EnsureDefaultPickerValues(picker.SelectedItems);
		base.OnPreRender(e);
	}

	protected override ResolutionResult GetResolutionValueProvider(out ResolutionValueProvider provider)
	{
		IEnumerator<FilterValuePair> e = UserDefinedValues.GetEnumerator();
		provider = delegate(out string value, out string description)
		{
			if (e.MoveNext())
			{
				value = e.Current.Value;
				description = e.Current.Description;
				return true;
			}
			value = (description = null);
			return false;
		};
		return ResolutionResult.Success;
	}

	protected override string SerializeConfiguration()
	{
		if (UserDefinedValues != null && UserDefinedValues.Count != 0)
		{
			return FilterValues.PairsToString(UserDefinedValues);
		}
		return base.SerializeConfiguration();
	}
}
