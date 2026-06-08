using System;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[ValidationProperty("Text")]
public class InputFormTextBoxDateTime : InputFormTextBox
{
	public EmptyValue DefaultValueWhenEmpty = EmptyValue.MinValue;

	private InputFormTextBoxDateTime m_BuddyControl;

	public string BuddyControlID;

	public BuddyControlConstraint BuddyControlRelation = BuddyControlConstraint.EqualTo;

	private SiteInfo m_si = SiteInfo.GetSiteInfo();

	public string BuddyControlFriendlyName
	{
		get
		{
			object obj = ViewState["BuddyControlFriendlyName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["BuddyControlFriendlyName"] = value;
		}
	}

	public LocStringId BuddyControlFriendlyNameLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["BuddyControlFriendlyNameLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["BuddyControlFriendlyNameLocId"] = value;
			BuddyControlFriendlyName = StringResourceManager.GetString(value);
		}
	}

	public int BuddyControlFriendlyNameLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)BuddyControlFriendlyNameLocId;
		}
		set
		{
			BuddyControlFriendlyNameLocId = (LocStringId)value;
		}
	}

	public DateTime DateOnly
	{
		get
		{
			if (Text == null || Text.Length == 0)
			{
				return DefaultValueWhenEmpty switch
				{
					EmptyValue.MaxValue => SqlDateTime.MaxValue.Value.Date, 
					EmptyValue.MinValue => SqlDateTime.MinValue.Value.Date, 
					_ => SqlDateTime.MinValue.Value.Date, 
				};
			}
			DateTime date = m_si.ParseDateToSiteTime(Text).Date;
			if (date.CompareTo(SqlDateTime.MinValue.Value) < 0 || date.CompareTo(SqlDateTime.MaxValue.Value) > 0)
			{
				throw new FormatException("Not valid date format");
			}
			return date;
		}
	}

	public InputFormTextBoxDateTime()
	{
		base.ErrorMessage = StringResourceManager.GetString((LocStringId)2741);
		BuddyControlFriendlyName = string.Empty;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (base.ExampleText == null || base.ExampleText.Length <= 0)
		{
			base.ExampleText = StringResourceManager.GetString((LocStringId)1749) + " " + SiteInfo.GetExampleDateFormat();
		}
		base.Render(output);
	}

	public override void Validate()
	{
		base.ErrorMessage = StringResourceManager.GetString((LocStringId)2741);
		if (!Enabled)
		{
			m_fIsValid = true;
			return;
		}
		base.Validate();
		if (!base.IsValid)
		{
			return;
		}
		if (!m_si.IsValidSiteTimeShortDateFormat(Text))
		{
			m_fIsValid = false;
			return;
		}
		DateTime value = SqlDateTime.MinValue.Value;
		try
		{
			value = DateOnly;
		}
		catch (Exception)
		{
			m_fIsValid = false;
			return;
		}
		if (BuddyControlID == null)
		{
			m_fIsValid = true;
			return;
		}
		Control control = Page.FindControl(BuddyControlID);
		if (control == null)
		{
			throw new Exception(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5111), new object[1] { BuddyControlID }));
		}
		m_BuddyControl = control as InputFormTextBoxDateTime;
		if (m_BuddyControl == null)
		{
			throw new Exception(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5112), new object[1] { BuddyControlID }));
		}
		DateTime minValue = DateTime.MinValue;
		try
		{
			minValue = m_BuddyControl.DateOnly;
		}
		catch (Exception)
		{
			base.ErrorMessage = StringResourceManager.GetString((LocStringId)2741) + ": " + BuddyControlFriendlyName;
			m_fIsValid = false;
			return;
		}
		if (value.CompareTo(minValue) == 0 && (BuddyControlRelation == BuddyControlConstraint.EqualTo || BuddyControlRelation == BuddyControlConstraint.LessThanOrEqualTo || BuddyControlRelation == BuddyControlConstraint.GreaterThanOrEqualTo))
		{
			m_fIsValid = true;
			return;
		}
		if (value.CompareTo(minValue) < 0 && (BuddyControlRelation == BuddyControlConstraint.LessThan || BuddyControlRelation == BuddyControlConstraint.LessThanOrEqualTo))
		{
			m_fIsValid = true;
			return;
		}
		if (value.CompareTo(minValue) > 0 && (BuddyControlRelation == BuddyControlConstraint.GreaterThan || BuddyControlRelation == BuddyControlConstraint.GreaterThanOrEqualTo))
		{
			m_fIsValid = true;
			return;
		}
		switch (BuddyControlRelation)
		{
		case BuddyControlConstraint.LessThan:
			base.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5106), new object[1] { BuddyControlFriendlyName });
			break;
		case BuddyControlConstraint.LessThanOrEqualTo:
			base.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5107), new object[1] { BuddyControlFriendlyName });
			break;
		case BuddyControlConstraint.EqualTo:
			base.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5108), new object[1] { BuddyControlFriendlyName });
			break;
		case BuddyControlConstraint.GreaterThanOrEqualTo:
			base.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5109), new object[1] { BuddyControlFriendlyName });
			break;
		case BuddyControlConstraint.GreaterThan:
			base.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5110), new object[1] { BuddyControlFriendlyName });
			break;
		}
		m_fIsValid = false;
	}
}
