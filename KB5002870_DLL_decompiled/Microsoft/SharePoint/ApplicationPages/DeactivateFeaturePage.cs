using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeactivateFeaturePage : WebAdminPageBase
{
	private Guid m_featid;

	private bool m_fFeatureIdDetermined;

	private SPFeatureDefinitionScope m_featdefScope;

	private SPFeatureScope m_featScope;

	private SPFeatureDefinition m_featdef;

	protected Literal ltrlAboutToDeactivate;

	protected Literal ltrlWarning;

	protected LinkButton lnkbtnDeactivate;

	protected SPFeatureCollection FeatureCollection
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)Scope == 3)
			{
				return ((UnsecuredLayoutsPageBase)this).Web.Features;
			}
			return ((UnsecuredLayoutsPageBase)this).Site.Features;
		}
	}

	protected SPFeatureDefinition FeatureDefinition
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_featdef)
			{
				m_featdef = SPFeatureDefinition.GetDefinition(FeatureId, FeatureDefinitionScope, ((UnsecuredLayoutsPageBase)this).Site, (SPWeb)null);
			}
			return m_featdef;
		}
	}

	protected Guid FeatureId
	{
		get
		{
			EnsureFeatureDataDetermined();
			return m_featid;
		}
	}

	protected SPFeatureDefinitionScope FeatureDefinitionScope
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			EnsureFeatureDataDetermined();
			return m_featdefScope;
		}
	}

	protected SPFeatureScope Scope
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			EnsureFeatureDataDetermined();
			return m_featScope;
		}
	}

	protected override bool RequireSiteAdministrator
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)Scope == 2)
			{
				return true;
			}
			return false;
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			SPBasePermissions val = ((LayoutsPageBase)this).RightsRequired;
			if ((int)Scope == 3)
			{
				val = (SPBasePermissions)(val | 0x40000000);
			}
			return val;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)(object)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs evtargs)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(evtargs);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		CultureInfo languageCulture = ((UnsecuredLayoutsPageBase)this).Web.LanguageCulture;
		SPFeatureDefinition featureDefinition = FeatureDefinition;
		SPFeature val = FeatureCollection[FeatureId];
		if (val == null)
		{
			ltrlAboutToDeactivate.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("FeaturesUIFeatureNotActive", new object[1] { featureDefinition.GetTitle(languageCulture) }));
		}
		else if (FeatureDefinitionScope == val.FeatureDefinitionScope)
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)featureDefinition && featureDefinition.Hidden)
			{
				ltrlAboutToDeactivate.Text = SPResource.GetString("FeaturesUIFeatureIsHiddenCantDeactivate", new object[0]);
				return;
			}
			string text = (((SPPersistedObject)null != (SPPersistedObject)(object)featureDefinition) ? featureDefinition.GetTitle(languageCulture) : FeatureId.ToString());
			ltrlAboutToDeactivate.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("FeaturesUIAboutToDeactivate", new object[1] { text }));
			ltrlWarning.Text = SPResource.GetVersionedString15("FeaturesUIDeactivateWarning", new object[0]);
			lnkbtnDeactivate.Text = SPResource.GetString("FeaturesUIDeactivateFeature", new object[1] { text });
		}
	}

	protected void LnkbtnDeactivateFeature_Click(object objSender, EventArgs evtargs)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I8
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		bool flag = false;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)FeatureDefinition)
		{
			flag = true;
		}
		if ((long)(SPContext.Current.Site.DenyPermissionsMask & 0x40000) == 262144)
		{
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				FeatureCollection.Remove(FeatureId, flag);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			FeatureCollection.Remove(FeatureId, flag);
		}
		string text = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "ManageFeatures.aspx";
		if ((int)Scope == 2)
		{
			text += "?Scope=Site";
		}
		SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private void EnsureFeatureDataDetermined()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!m_fFeatureIdDetermined)
		{
			m_featid = FeatureActivator.GetFeatureIdFromQueryString(((Page)(object)this).Request);
			m_featdefScope = FeatureActivator.GetFeatureDefinitionScopeFromQueryString(((Page)(object)this).Request);
			m_featScope = FeatureActivator.GetFeatureScopeFromQueryString(((Page)(object)this).Request);
			m_fFeatureIdDetermined = true;
		}
	}
}
