using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.MobileControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MobileProfilePropertyRichValue : Panel
{
	private string m_strPropName;

	private int m_visibleWeight;

	public override int VisibleWeight
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_visibleWeight == 0)
			{
				return base.VisibleWeight;
			}
			return m_visibleWeight;
		}
	}

	public string PropertyName
	{
		get
		{
			return m_strPropName;
		}
		set
		{
			m_strPropName = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		base.OnLoad(e);
		string valueProperty = MobileProfileProperty.GetValueProperty(Page, m_strPropName);
		if (string.IsNullOrEmpty(valueProperty))
		{
			Visible = false;
			return;
		}
		TextViewRender textViewRender = new TextViewRender();
		textViewRender.Text = valueProperty;
		valueProperty = textViewRender.RenderMarkup(base.MobilePage);
		if (string.IsNullOrEmpty(valueProperty))
		{
			Visible = false;
			return;
		}
		bool flag = false;
		if (valueProperty.Length > 256)
		{
			valueProperty = valueProperty.Substring(0, 256);
			flag = true;
		}
		SPMobileTextView val = new SPMobileTextView();
		((TextView)(object)val).Text = valueProperty;
		Controls.Add((Control)(object)val);
		if (flag)
		{
			SPMobileLabel val2 = new SPMobileLabel();
			((TextControl)(object)val2).Text = SPResource.GetString("MobileEllipsisSymbol", new object[0]);
			Controls.Add((Control)(object)val2);
		}
		m_visibleWeight = valueProperty.Length;
	}
}
