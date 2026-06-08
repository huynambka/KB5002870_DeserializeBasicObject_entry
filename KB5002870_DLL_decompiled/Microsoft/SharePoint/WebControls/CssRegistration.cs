using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CssRegistration : SPControl
{
	private CssRegistrationRecord m_cssRef;

	public string Name
	{
		get
		{
			return m_cssRef.CssReference;
		}
		set
		{
			m_cssRef.CssReference = value;
		}
	}

	public string ConditionalExpression
	{
		get
		{
			return m_cssRef.ConditionalExpression;
		}
		set
		{
			m_cssRef.ConditionalExpression = value;
		}
	}

	public bool RevealToNonIE
	{
		get
		{
			return m_cssRef.RevealToNonIE;
		}
		set
		{
			m_cssRef.RevealToNonIE = value;
		}
	}

	public bool? EnableCssTheming
	{
		get
		{
			return m_cssRef.EnableTheming;
		}
		set
		{
			m_cssRef.EnableTheming = value;
		}
	}

	public string After
	{
		get
		{
			if (m_cssRef.After == null || m_cssRef.After.Length <= 0)
			{
				return null;
			}
			return m_cssRef.After[0];
		}
		set
		{
			m_cssRef.After = new string[1] { value };
		}
	}

	public CssRegistration()
	{
		m_cssRef = new CssRegistrationRecord(this, null);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		m_cssRef.Id = ID;
		Register(m_cssRef);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("CSSRegistration Control Render"))
		{
			if (SPContext.Current != null && SPContext.Current.IsDesignTime && !string.IsNullOrEmpty(m_cssRef.CssReference))
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					CssRegistrationRecord.UpdateThemableReferences(SPContext.Current.Web, new CssRegistrationRecord[1] { m_cssRef });
					CssLink.RenderSingleCssLinkFromCssRef(output, web, m_cssRef.ThemedCssReference, bInDesign: true, ID);
				}
			}
		}
	}

	public static void RegisterCore()
	{
	}

	public static void Register(string cssRef)
	{
		Register(cssRef, null);
	}

	public static void Register(string cssRef, bool enableTheming)
	{
		Register(cssRef, enableTheming, null);
	}

	public static void Register(string cssRef, string conditionalExpression, bool revealToNonIE)
	{
		Register(cssRef, conditionalExpression, revealToNonIE, null);
	}

	public static void Register(string cssRef, string uiVersion)
	{
		Register(null, new CssRegistrationRecord(null, cssRef), uiVersion);
	}

	public static void Register(string cssRef, bool enableTheming, string uiVersion)
	{
		Register(null, new CssRegistrationRecord(null, cssRef, enableTheming), uiVersion);
	}

	public static void Register(string cssRef, string conditionalExpression, bool revealToNonIE, string uiVersion)
	{
		Register(null, new CssRegistrationRecord(null, cssRef, conditionalExpression, revealToNonIE), uiVersion);
	}

	public static void Register(string cssRef, string conditionalExpression, bool revealToNonIE, string uiVersion, string[] after)
	{
		Register(null, new CssRegistrationRecord(null, cssRef, conditionalExpression, revealToNonIE, after), uiVersion);
	}

	public static void Register(Control control, string cssRef)
	{
		Register(control, cssRef, null);
	}

	public static void Register(Control control, string cssRef, string uiVersion)
	{
		Register(control, new CssRegistrationRecord(control, cssRef), uiVersion);
	}

	public static void Register(Control control, string cssRef, bool enableTheming, string uiVersion)
	{
		Register(control, new CssRegistrationRecord(control, cssRef, enableTheming), uiVersion);
	}

	public static void Register(Control control, string cssRef, string conditionalExpression, bool revealToNonIE, string uiVersion)
	{
		Register(control, new CssRegistrationRecord(control, cssRef, conditionalExpression, revealToNonIE), uiVersion);
	}

	internal static void Register(CssRegistrationRecord cssRegistrationRecord)
	{
		Register(null, cssRegistrationRecord, null);
	}

	internal static void Register(Control control, string cssRef, bool enableTheming, bool bDelayLoad)
	{
		Register(control, new CssRegistrationRecord(null, cssRef, enableTheming, bDelayLoad), null);
	}

	internal static void Register(Control control, CssRegistrationRecord cssRegistrationRecord, string uiVersion)
	{
		SPContext current = SPContext.Current;
		if (current != null && current.Web != null && !SPUtility.UIVersionsAreCompatible(current.Web.UIVersion, uiVersion))
		{
			return;
		}
		if (string.IsNullOrEmpty(cssRegistrationRecord.CssReference))
		{
			if (current == null || !current.IsDesignTime)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidCssReference"));
			}
		}
		else if (current != null && cssRegistrationRecord != null)
		{
			current.RegisterCssReference(control, cssRegistrationRecord);
		}
	}
}
