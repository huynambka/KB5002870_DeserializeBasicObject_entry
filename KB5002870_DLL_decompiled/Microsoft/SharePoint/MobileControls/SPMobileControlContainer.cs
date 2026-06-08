using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileControlContainer : Panel
{
	private bool m_WeightLess;

	private SPMobileTextDirection m_Direction;

	public override int VisibleWeight
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			int result = 0;
			if (!Weightless)
			{
				SPContext context = SPContext.GetContext(HttpContext.Current);
				if (context != null)
				{
					string key = "mobile_paginationweight";
					result = SPMobileUtility.GetMobileConfigValueAsInt(context.Web, key);
				}
			}
			return result;
		}
	}

	public bool Weightless
	{
		get
		{
			return m_WeightLess;
		}
		set
		{
			m_WeightLess = value;
		}
	}

	public SPMobileTextDirection Direction
	{
		get
		{
			return m_Direction;
		}
		set
		{
			m_Direction = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
	}
}
