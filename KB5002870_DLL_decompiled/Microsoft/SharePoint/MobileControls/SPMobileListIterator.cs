using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("Do not use this class since it is deprecated. Use SPMobileGenericListIterator instead")]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListIterator : SPMobileComponent
{
	private Collection<string> m_BaseTypes;

	private Collection<string> m_TemplateTypes;

	public override string DefaultTemplateName => "MobileListIterator";

	internal Collection<string> BaseTypes
	{
		get
		{
			if (m_BaseTypes == null)
			{
				m_BaseTypes = new Collection<string>();
			}
			return m_BaseTypes;
		}
	}

	internal Collection<string> TemplateTypes
	{
		get
		{
			if (m_TemplateTypes == null)
			{
				m_TemplateTypes = new Collection<string>();
			}
			return m_TemplateTypes;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Controls == null || Controls.Count == 0)
		{
			return;
		}
		foreach (Control control in Controls)
		{
			if (control is SPMobileList sPMobileList)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string value = SPBaseType.UnspecifiedBaseType.ToString();
				string value2 = Convert.ToString(-1, invariantCulture);
				string baseType = sPMobileList.BaseType;
				if (!baseType.Equals(value) && !baseType.Equals(value2))
				{
					BaseTypes.Add(baseType);
				}
				string value3 = SPListTemplateType.InvalidType.ToString();
				string value4 = Convert.ToString(-1, invariantCulture);
				string templateType = sPMobileList.TemplateType;
				if (!templateType.Equals(value3) && !templateType.Equals(value4))
				{
					TemplateTypes.Add(templateType);
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		foreach (SPList item in MobileContext.CachedListCollection)
		{
			if (!string.IsNullOrEmpty(item.MobileDefaultViewUrl) && !IsListExcluded(item))
			{
				SPMobileTemplateContainer sPMobileTemplateContainer = new SPMobileTemplateContainer();
				sPMobileTemplateContainer.List = item;
				Template.InstantiateIn(sPMobileTemplateContainer);
				Controls.Add(sPMobileTemplateContainer);
				if (SPMobileUtility.SupportsTouchUserInterface(Context))
				{
					Controls.Add(new SPMobileLabel());
				}
			}
		}
	}

	private bool IsListExcluded(SPList list)
	{
		if (list == null || list.Hidden)
		{
			return true;
		}
		if ((list.Flags & 0x10) != 0)
		{
			return true;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		bool flag = false;
		if (TemplateTypes != null && TemplateTypes.Count > 0)
		{
			string item = list.BaseTemplate.ToString();
			string item2 = Convert.ToString((int)list.BaseTemplate, invariantCulture);
			flag = TemplateTypes.Contains(item) || TemplateTypes.Contains(item2);
		}
		bool flag2 = false;
		if (BaseTypes != null && BaseTypes.Count > 0)
		{
			string item3 = list.BaseType.ToString();
			string item4 = Convert.ToString((int)list.BaseType, invariantCulture);
			flag2 = BaseTypes.Contains(item3) || BaseTypes.Contains(item4);
		}
		if (!flag)
		{
			return !flag2;
		}
		return false;
	}
}
