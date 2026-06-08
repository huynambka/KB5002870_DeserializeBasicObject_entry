using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Internal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FlightBasedContent : WebControl, INamingContainer
{
	private ITemplate m_enabledFlightContent;

	private ITemplate m_disabledFlightContent;

	private string m_cookieOverriddenFeatures;

	private bool? m_shouldRender = null;

	[TemplateContainer(typeof(FlightBasedContent))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate FlightEnabledContent
	{
		get
		{
			return m_enabledFlightContent;
		}
		set
		{
			m_enabledFlightContent = value;
		}
	}

	[TemplateContainer(typeof(FlightBasedContent))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate FlightDisabledContent
	{
		get
		{
			return m_disabledFlightContent;
		}
		set
		{
			m_disabledFlightContent = value;
		}
	}

	public string ExpFeature { get; set; }

	public string KillSwitchId { get; set; }

	public string KillSwitchLastModifiedDate { get; set; }

	public string KillSwitchLabel { get; set; }

	public bool UseGlobalSettings { get; set; }

	private string CookieOverriddenFeatures
	{
		get
		{
			if (m_cookieOverriddenFeatures == null)
			{
				m_cookieOverriddenFeatures = "";
				if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)) && SPContext.Current.HttpRequestContext.Request.Cookies["cof"] != null)
				{
					string value = SPContext.Current.HttpRequestContext.Request.Cookies["cof"].Value;
					if (!string.IsNullOrEmpty(value))
					{
						m_cookieOverriddenFeatures = value.ToUpperInvariant();
						if (!m_cookieOverriddenFeatures.StartsWith("|", StringComparison.OrdinalIgnoreCase))
						{
							m_cookieOverriddenFeatures = "|" + m_cookieOverriddenFeatures;
						}
						if (!m_cookieOverriddenFeatures.EndsWith("|", StringComparison.OrdinalIgnoreCase))
						{
							m_cookieOverriddenFeatures += "|";
						}
					}
				}
			}
			return m_cookieOverriddenFeatures;
		}
	}

	private bool ShouldRenderEnabledFlightContent
	{
		get
		{
			if (!m_shouldRender.HasValue)
			{
				m_shouldRender = CheckKillSwitch() && CheckFlight();
			}
			return m_shouldRender.Value;
		}
	}

	public override ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (m_enabledFlightContent != null && ShouldRenderEnabledFlightContent)
		{
			m_enabledFlightContent.InstantiateIn(this);
		}
		if (m_disabledFlightContent != null && !ShouldRenderEnabledFlightContent)
		{
			m_disabledFlightContent.InstantiateIn(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	private bool CheckFlight()
	{
		bool result = false;
		if (ExpFeature == null)
		{
			result = true;
		}
		else
		{
			string[] array = ExpFeature.Split('|');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!Enum.TryParse<ExpFeatureId>(text, out var result2) || !Enum.IsDefined(typeof(ExpFeatureId), result2) || (UseGlobalSettings && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(result2)) || (!UseGlobalSettings && SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, result2)) || CookieOverriddenFeatures.Contains("|" + text.ToUpperInvariant() + "|"))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private bool CheckKillSwitch()
	{
		bool result = false;
		Guid guid = Guid.Empty;
		if (!string.IsNullOrEmpty(KillSwitchId))
		{
			guid = new Guid(KillSwitchId);
		}
		_ = Guid.Empty != guid;
		if (Guid.Empty == guid || !SPKillSwitch.IsActivated(guid, KillSwitchLastModifiedDate, KillSwitchLabel))
		{
			result = true;
		}
		return result;
	}
}
