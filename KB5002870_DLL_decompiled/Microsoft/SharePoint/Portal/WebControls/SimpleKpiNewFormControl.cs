using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SimpleKpiNewFormControl : KpiFormControlBase
{
	protected InputFormTextBox TextBoxName;

	protected InputFormTextBox TextBoxDescription;

	protected InputFormTextBox TextBoxComments;

	protected InputFormTextBox TextBoxValue;

	protected KpiDetailsLinkControl DetailsLinkControl;

	protected InputFormKPIStatusRule KPIStatusRule;

	protected InputFormRequiredFieldValidator TextBoxNameValidator;

	protected InputFormRequiredFieldValidator IndicatorValueRequireValidator;

	protected override void OnLoad(EventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Control)(object)TextBoxName).Focus();
		if (!Page.IsPostBack)
		{
			SetLimits();
		}
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (!((BaseValidator)(object)TextBoxNameValidator).IsValid)
		{
			((Control)(object)TextBoxName).Focus();
		}
		else if (!((BaseValidator)(object)IndicatorValueRequireValidator).IsValid)
		{
			((Control)(object)TextBoxValue).Focus();
		}
		base.OnPreRender(e);
	}

	protected override bool ApplyChanges()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPListItem val = base.ParentList.AddItem();
			((SPItem)val)["ContentTypeId"] = (object)new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088401");
			return UpdateKPI(val, base.ParentList);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(930116206u, ULSCat.msoulscat_SPS_BusinessData, ex, "Exception thrown trying to create new SharePoint List Indicator {0}.", ((TextBox)(object)TextBoxName).Text);
			throw;
		}
	}

	protected bool UpdateKPI(SPListItem kpiItem, SPList kpiList)
	{
		if (kpiItem == null)
		{
			throw new ArgumentNullException("kpiItem");
		}
		if (kpiList == null)
		{
			throw new ArgumentNullException("kpiList");
		}
		try
		{
			((SPItem)kpiItem)["Title"] = ((TextBox)(object)TextBoxName).Text;
			kpiItem[new Guid("249A1C1A-5A3E-4173-ABAD-779B01892510")] = ((TextBox)(object)TextBoxDescription).Text;
			kpiItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] = KPIStatusRule.GoalValue;
			kpiItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] = KPIStatusRule.WarningValue;
			kpiItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")] = KPIStatusRule.LowerValuesAreBetter;
			kpiItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = double.Parse(((TextBox)(object)TextBoxValue).Text, CultureInfo.CurrentCulture);
			if (!string.IsNullOrEmpty(((TextBox)(object)TextBoxComments).Text))
			{
				kpiItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")] = ((TextBox)(object)TextBoxComments).Text;
			}
			string text = ((!string.IsNullOrEmpty(DetailsLinkControl.DetailsLinkUrl)) ? KPIHelper.CreateWSSUrlProperty(DetailsLinkControl.DetailsLinkUrl) : null);
			kpiItem[new Guid("9730102C-9470-4515-960E-6DFB2D89A68B")] = text;
			kpiItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] = true;
			((SPItem)kpiItem).Update();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(930116207u, ULSCat.msoulscat_SPS_BusinessData, ex, "Exception thrown trying to create new Simple Indicator {0}.", ((TextBox)(object)TextBoxName).Text);
			throw;
		}
		return true;
	}

	protected void ValidateStatusRule(object source, ServerValidateEventArgs args)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = KPIStatusRule.IsValid;
		((BaseValidator)(InputFormCustomValidator)source).ErrorMessage = KPIStatusRule.ErrorMessage;
	}

	protected void ValidateIndicatorValue(object source, ServerValidateEventArgs args)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		double result;
		if (string.IsNullOrEmpty(((TextBox)(object)TextBoxValue).Text))
		{
			args.IsValid = true;
		}
		else if (!double.TryParse(((TextBox)(object)TextBoxValue).Text, NumberStyles.Number, CultureInfo.CurrentCulture, out result))
		{
			args.IsValid = false;
			((BaseValidator)(InputFormCustomValidator)source).ErrorMessage = StringResourceManager.GetString((LocStringId)2377);
			((Control)(object)TextBoxValue).Focus();
		}
		else
		{
			args.IsValid = true;
		}
	}

	private void SetLimits()
	{
		((TextBox)(object)TextBoxName).MaxLength = 255;
		((TextBox)(object)TextBoxDescription).MaxLength = 2048;
		((TextBox)(object)TextBoxComments).MaxLength = 2048;
	}
}
