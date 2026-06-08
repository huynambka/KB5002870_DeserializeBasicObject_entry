using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FlightedContent : WebControl, INamingContainer
{
	private string m_farmPropertyRequiredForFeature;

	private string m_cookieOverriddenFeatures;

	private bool? m_shouldRender = null;

	public string ExpFeature { get; set; }

	public string FarmPropertyRequiredForFeature
	{
		get
		{
			return m_farmPropertyRequiredForFeature;
		}
		set
		{
			m_farmPropertyRequiredForFeature = ("SpoTAConfigPath".Equals(value, StringComparison.Ordinal) ? "TenantXP_ShellEndpointAddress" : value);
		}
	}

	public bool RenderIfInFlight { get; set; }

	public bool UseGlobalSettings { get; set; }

	private string CookieOverriddenFeatures
	{
		get
		{
			if (m_cookieOverriddenFeatures == null)
			{
				m_cookieOverriddenFeatures = "";
				if (SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)) && SPContext.Current.HttpRequestContext.Request.Cookies["cof"] != null)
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

	private bool ShouldRender
	{
		get
		{
			if (!m_shouldRender.HasValue)
			{
				bool flag = false;
				if (string.IsNullOrEmpty(FarmPropertyRequiredForFeature) || SPFarm.Local.InitializationSettings.ContainsKey(FarmPropertyRequiredForFeature))
				{
					if (ExpFeature == null)
					{
						flag = true;
					}
					else
					{
						string[] array = ExpFeature.Split('|');
						string[] array2 = array;
						foreach (string text in array2)
						{
							if (!Enum.TryParse<ExpFeatureId>(text, out var result) || !Enum.IsDefined(typeof(ExpFeatureId), result) || (UseGlobalSettings && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(result)) || (!UseGlobalSettings && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, result)) || CookieOverriddenFeatures.Contains("|" + text.ToUpperInvariant() + "|"))
							{
								flag = true;
								break;
							}
						}
					}
				}
				m_shouldRender = RenderIfInFlight == flag;
			}
			return m_shouldRender.Value;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!base.Visible || !ShouldRender)
			{
				return false;
			}
			return true;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (ShouldRender)
		{
			base.Render(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter output)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter output)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (ShouldRender)
		{
			base.CreateChildControls();
		}
		else
		{
			Controls.Clear();
		}
	}
}
