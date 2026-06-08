using System;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class BusinessDataListToolPart : BusinessDataToolPart
{
	private DropDownList findersDropDown;

	private CheckBox shouldDisplayStreamDataCheckBox;

	protected override string TitleFormatString => StringResourceManager.GetString((LocStringId)6300);

	protected virtual string CurrentViewName
	{
		get
		{
			string result = string.Empty;
			if (findersDropDown.SelectedIndex > 0)
			{
				result = findersDropDown.SelectedValue;
			}
			return result;
		}
	}

	protected virtual BdcDataSourceMode DataSourceMode => (BdcDataSourceMode)0;

	public BusinessDataListToolPart()
	{
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)6106);
	}

	public override void ApplyChanges()
	{
		BusinessDataListWebPart businessDataListWebPart = (BusinessDataListWebPart)associatedWebPart;
		string finderName = businessDataListWebPart.FinderName;
		bool flag = false;
		base.ApplyChanges();
		ApplyOtherChanges();
		if (!shouldRegenerateView && (!BdcUtility.AreStringsEquivalent(finderName, businessDataListWebPart.FinderName) || businessDataListWebPart.View == null))
		{
			shouldRegenerateView = true;
		}
		flag = businessDataListWebPart.ShouldDisplayStreamData != shouldDisplayStreamDataCheckBox.Checked;
		businessDataListWebPart.ShouldDisplayStreamData = shouldDisplayStreamDataCheckBox.Checked;
		if (shouldRegenerateView)
		{
			businessDataListWebPart.View = businessDataListWebPart.GetDefaultView();
			IView bdcView = businessDataListWebPart.GetBdcView();
			string xsl = null;
			if (bdcView != null)
			{
				xsl = BusinessDataWebPartXsl.GetListXsl(null, null, businessDataListWebPart.View, bdcView);
			}
			((DataFormWebPart)businessDataListWebPart).Xsl = xsl;
		}
		else if (flag)
		{
			View view = businessDataListWebPart.View;
			View view2 = new View();
			string xsl2 = null;
			IView bdcView2 = businessDataListWebPart.GetBdcView();
			if (view == null)
			{
				view = businessDataListWebPart.GetDefaultView();
			}
			view.CopyTo(view2);
			view2.DisplayStreamableFields = businessDataListWebPart.ShouldDisplayStreamData;
			if (bdcView2 != null)
			{
				xsl2 = BusinessDataWebPartXsl.GetListXsl(((DataFormWebPart)businessDataListWebPart).Xsl, view, view2, bdcView2);
			}
			((DataFormWebPart)businessDataListWebPart).Xsl = xsl2;
		}
		AddDataSourceMarkup();
	}

	protected virtual void ApplyOtherChanges()
	{
		BusinessDataListWebPart businessDataListWebPart = (BusinessDataListWebPart)associatedWebPart;
		businessDataListWebPart.FinderName = CurrentViewName;
	}

	protected override void CreateChildControls()
	{
		associatedWebPart = (BusinessDataListWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		base.CreateChildControls();
		AddOtherChildControls();
		AddDisplayStreamableFieldsOption();
		AddDisplayToolBarOption();
		AddDisplayAnimationOption();
	}

	protected override void AddEntityPickerValidators(EntityPicker entityPicker)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		base.AddEntityPickerValidators(entityPicker);
		entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateFinderExistence));
	}

	protected virtual void AddOtherChildControls()
	{
		findersDropDown = new DropDownList();
		findersDropDown.ID = "BdtpFinderDropDown";
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6109), null, true, findersDropDown);
	}

	protected void AddDisplayStreamableFieldsOption()
	{
		shouldDisplayStreamDataCheckBox = new CheckBox();
		shouldDisplayStreamDataCheckBox.Checked = ((BusinessDataWebPart)associatedWebPart).ShouldDisplayStreamData;
		shouldDisplayStreamDataCheckBox.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)6116));
		AddToolPaneControl(null, null, true, shouldDisplayStreamDataCheckBox);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		PopulateOtherControls();
		shouldDisplayStreamDataCheckBox.Visible = DoesEntityHaveStreamableFields();
	}

	protected virtual void PopulateOtherControls()
	{
		PopulateFinderDropDown();
	}

	protected override void SetDataSourceMarkupProperties(BdcDataSource bdcDataSource)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		base.SetDataSourceMarkupProperties(bdcDataSource);
		bdcDataSource.FinderName = ((BusinessDataListWebPart)associatedWebPart).FinderName;
		bdcDataSource.Mode = DataSourceMode;
	}

	private void PopulateFinderDropDown()
	{
		findersDropDown.Items.Clear();
		IEntity entity = GetEntity();
		if (entity == null)
		{
			return;
		}
		string name = ((IMetadataStruct)BdcUtility.GetDefaultMethod(entity, (MethodInstanceType)1)).Name;
		string localizedName = BdcUtility.GetLocalizedName((IMetadataObject)(object)((IDataClass)entity).GetMethodInstance(name, (MethodInstanceType)1));
		BusinessDataListWebPart businessDataListWebPart = (BusinessDataListWebPart)associatedWebPart;
		findersDropDown.Items.Add(new ListItem(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6189), new object[1] { localizedName }), name));
		findersDropDown.SelectedIndex = 0;
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)entity).GetMethodInstances((MethodInstanceType)1)).Values)
		{
			if (!string.Equals(((IMetadataStruct)value).Name, name, StringComparison.Ordinal))
			{
				string localizedName2 = BdcUtility.GetLocalizedName((IMetadataObject)(object)value);
				findersDropDown.Items.Add(new ListItem(localizedName2, ((IMetadataStruct)value).Name));
				if (string.Equals(businessDataListWebPart.FinderName, ((IMetadataStruct)value).Name, StringComparison.Ordinal))
				{
					findersDropDown.SelectedIndex = checked(findersDropDown.Items.Count - 1);
				}
			}
		}
	}
}
