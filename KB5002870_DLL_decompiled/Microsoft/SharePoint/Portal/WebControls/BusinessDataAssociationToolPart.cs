using System;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class BusinessDataAssociationToolPart : BusinessDataListToolPart
{
	protected DropDownList associationDropDown;

	protected override string CurrentViewName
	{
		get
		{
			string result = string.Empty;
			if (associationDropDown.SelectedIndex > 0)
			{
				result = associationDropDown.SelectedValue;
			}
			return result;
		}
	}

	protected override BdcDataSourceMode DataSourceMode => (BdcDataSourceMode)2;

	public BusinessDataAssociationToolPart()
	{
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)6107);
	}

	public override void ApplyChanges()
	{
		BusinessDataAssociationWebPart businessDataAssociationWebPart = (BusinessDataAssociationWebPart)associatedWebPart;
		string text = businessDataAssociationWebPart.AssociationName;
		if (associationDropDown.Items.Count > 0 && text == associationDropDown.Items[0].Value)
		{
			text = string.Empty;
		}
		businessDataAssociationWebPart.AssociationName = CurrentViewName;
		shouldRegenerateView = !BdcUtility.AreStringsEquivalent(text, businessDataAssociationWebPart.AssociationName);
		base.ApplyChanges();
		if (!BdcUtility.AreStringsEquivalent(text, CurrentViewName))
		{
			RemoveConnections();
		}
	}

	protected override void ApplyOtherChanges()
	{
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		associatedWebPart = (BusinessDataAssociationWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
	}

	protected override void AddOtherChildControls()
	{
		associationDropDown = new DropDownList();
		associationDropDown.ID = "BdtpAssociationDropDown";
		AddToolPaneControl(WCUtil.Text((LocStringId)6108), null, true, associationDropDown);
	}

	protected override void AddEntityPickerValidators(EntityPicker entityPicker)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateEntitySecurity));
		base.entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateDestinationAssociationExistence));
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		PopulateOtherControls();
	}

	protected override void PopulateOtherControls()
	{
		PopulateAssociationBox();
	}

	protected override void SetDataSourceMarkupProperties(BdcDataSource bdcDataSource)
	{
		base.SetDataSourceMarkupProperties(bdcDataSource);
		bdcDataSource.AssociationName = ((BusinessDataAssociationWebPart)associatedWebPart).AssociationName;
	}

	private void PopulateAssociationBox()
	{
		associationDropDown.Items.Clear();
		IEntity entity = GetEntity();
		if (entity == null)
		{
			return;
		}
		BusinessDataAssociationWebPart businessDataAssociationWebPart = (BusinessDataAssociationWebPart)associatedWebPart;
		string text = string.Empty;
		IMethodInstance defaultMethod = BdcUtility.GetDefaultMethod(entity, (MethodInstanceType)13);
		IAssociation val = (IAssociation)(object)((defaultMethod is IAssociation) ? defaultMethod : null);
		if (val != null)
		{
			text = ((IMetadataStruct)val).Name;
			string localizedName = BdcUtility.GetLocalizedName((IMetadataObject)(object)val);
			associationDropDown.Items.Add(new ListItem(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6190), new object[1] { localizedName }), text));
		}
		INamedAssociationDictionary destinationAssociations = entity.GetDestinationAssociations();
		foreach (IAssociation value in ((IReadOnlyDictionary<string, IAssociation>)(object)destinationAssociations).Values)
		{
			if (!string.Equals(((IMetadataStruct)value).Name, text, StringComparison.Ordinal))
			{
				string localizedName2 = BdcUtility.GetLocalizedName((IMetadataObject)(object)value);
				associationDropDown.Items.Add(new ListItem(localizedName2, ((IMetadataStruct)value).Name));
				if (string.Equals(businessDataAssociationWebPart.AssociationName, ((IMetadataStruct)value).Name, StringComparison.Ordinal))
				{
					associationDropDown.SelectedIndex = checked(associationDropDown.Items.Count - 1);
				}
			}
		}
	}
}
