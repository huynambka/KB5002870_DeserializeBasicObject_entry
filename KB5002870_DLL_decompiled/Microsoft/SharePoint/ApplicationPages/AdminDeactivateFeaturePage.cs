using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdminDeactivateFeaturePage : GlobalAdminPageBase
{
	private Guid m_featid;

	private bool m_fFeatureIdDetermined;

	protected Literal ltrlAboutToDeactivate;

	protected Literal ltrlWarning;

	protected LinkButton lnkbtnDeactivate;

	private SPFeatureCollection FeatureCollection
	{
		get
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Invalid comparison between Unknown and I4
			SPFeatureCollection val = null;
			if ((int)Scope == 1)
			{
				SPWebApplication webApplication = WebApplication;
				return webApplication.Features;
			}
			return SPWebService.ContentService.Features;
		}
	}

	private SPFeatureDefinition FeatureDefinition => SPFarm.Local.FeatureDefinitions[FeatureId];

	private Guid FeatureId
	{
		get
		{
			if (!m_fFeatureIdDetermined)
			{
				m_featid = FeatureActivator.GetFeatureIdFromQueryString(base.Request);
				m_fFeatureIdDetermined = true;
			}
			return m_featid;
		}
	}

	private SPFeatureScope Scope => FeatureDefinition.Scope;

	private SPWebApplication WebApplication
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			if ((int)Scope == 0)
			{
				return null;
			}
			SPWebApplication val = null;
			Guid value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "WebAppId").Value;
			return (SPWebApplication)SPFarm.Local.GetObject(value);
		}
	}

	private string ManageFeaturesUrl
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			string text = base.Web.Url + "/";
			if ((int)Scope == 0)
			{
				return text + "_admin/ManageFarmFeatures.aspx";
			}
			return text + "_admin/ManageWebAppFeatures.aspx";
		}
	}

	protected override void OnLoad(EventArgs evtargs)
	{
		base.OnLoad(evtargs);
		if (!Page.IsPostBack)
		{
			CultureInfo languageCulture = base.Web.LanguageCulture;
			SPFarm local = SPFarm.Local;
			SPFeatureDefinition val = local.FeatureDefinitions[FeatureId];
			if (FeatureCollection[FeatureId] == null)
			{
				ltrlAboutToDeactivate.Text = SPResource.GetString("FeaturesUIFeatureNotActive", new object[1] { val.GetTitle(languageCulture) });
				return;
			}
			if (FeatureDefinition.Hidden)
			{
				ltrlAboutToDeactivate.Text = SPResource.GetString("FeaturesUIFeatureIsHiddenCantDeactivate", new object[0]);
				return;
			}
			ltrlAboutToDeactivate.Text = SPResource.GetString("FeaturesUIAboutToDeactivate", new object[1] { val.GetTitle(languageCulture) });
			ltrlWarning.Text = SPResource.GetVersionedString15("FeaturesUIDeactivateWarning", new object[0]);
			lnkbtnDeactivate.Text = SPResource.GetString("FeaturesUIDeactivateFeature", new object[1] { val.GetTitle(languageCulture) });
		}
	}

	protected void LnkbtnDeactivateFeature_Click(object objSender, EventArgs evtargs)
	{
		FeatureCollection.Remove(FeatureId);
		string manageFeaturesUrl = ManageFeaturesUrl;
		SPUtility.Redirect(manageFeaturesUrl, (SPRedirectFlags)1, Context);
	}
}
