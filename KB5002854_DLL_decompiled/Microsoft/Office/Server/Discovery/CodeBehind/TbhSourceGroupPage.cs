using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Discovery.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class TbhSourceGroupPage : SourceGroupPage
{
	protected ComplianceTimeBasedHoldControl tbhSettings;

	protected override bool Preserved
	{
		get
		{
			return tbhSettings.HoldSource != HoldPeriodSourceType.Disabled;
		}
		set
		{
			if (!value)
			{
				tbhSettings.HoldSource = HoldPeriodSourceType.Disabled;
			}
		}
	}

	protected override int ItemHoldPeriod
	{
		get
		{
			return tbhSettings.TimePeriod;
		}
		set
		{
			tbhSettings.TimePeriod = value;
		}
	}

	protected override HoldPeriodType ItemHoldPeriodType
	{
		get
		{
			return tbhSettings.ItemHoldPeriodType;
		}
		set
		{
			tbhSettings.ItemHoldPeriodType = value;
		}
	}

	protected override HoldPeriodSourceColumn ItemHoldPeriodUseCreated
	{
		get
		{
			return tbhSettings.HoldSource switch
			{
				HoldPeriodSourceType.Created => HoldPeriodSourceColumn.Created, 
				HoldPeriodSourceType.Disabled => HoldPeriodSourceColumn.Created, 
				HoldPeriodSourceType.Modified => HoldPeriodSourceColumn.Modified, 
				_ => HoldPeriodSourceColumn.Created, 
			};
		}
		set
		{
			switch (value)
			{
			case HoldPeriodSourceColumn.Created:
				tbhSettings.HoldSource = HoldPeriodSourceType.Created;
				break;
			case HoldPeriodSourceColumn.Modified:
				tbhSettings.HoldSource = HoldPeriodSourceType.Modified;
				break;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.SourceGroupFromRequest == null)
		{
			HeaderTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,ComplianceSourceGroupPageTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			PageTitleLiteral.Text = SPHttpUtility.HtmlEncode(HeaderTitleLiteral.Text);
		}
	}

	protected override void DisablePreservation()
	{
		tbhSettings.Enabled = false;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (base.SourceGroupFromRequest != null)
		{
			if (base.SourceGroupFromRequest.Preserve)
			{
				switch (base.SourceGroupFromRequest.ItemHoldPeriodUseCreated)
				{
				case HoldPeriodSourceColumn.Created:
					tbhSettings.HoldSource = HoldPeriodSourceType.Created;
					break;
				case HoldPeriodSourceColumn.Modified:
					tbhSettings.HoldSource = HoldPeriodSourceType.Modified;
					break;
				}
			}
			else
			{
				tbhSettings.HoldSource = HoldPeriodSourceType.Disabled;
			}
			if (base.SourceGroupFromRequest.ItemHoldPeriod != 0)
			{
				tbhSettings.TimePeriod = base.SourceGroupFromRequest.ItemHoldPeriod;
				tbhSettings.ItemHoldPeriodType = base.SourceGroupFromRequest.ItemHoldPeriodType;
			}
		}
		else
		{
			tbhSettings.HoldSource = HoldPeriodSourceType.Disabled;
		}
	}
}
