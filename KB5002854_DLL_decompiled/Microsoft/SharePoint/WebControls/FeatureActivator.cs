using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public abstract class FeatureActivator : UserControl
{
	private bool m_fScopeDetermined;

	private SPFeatureScope m_scope;

	private SPFeatureCollection m_featcoll;

	private SPWebApplication m_webapp;

	private DataTable m_dtblFeatureList;

	protected Literal ltrlNameHeading;

	protected Literal ltrlStatusHeading;

	protected Repeater rptrFeatureList;

	protected Label lblEmptyFeaturesText;

	protected Label lblPageDescription;

	public SPFeatureScope Scope
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!m_fScopeDetermined)
			{
				m_scope = GetFeatureScopeFromQueryString(base.Request);
				m_fScopeDetermined = true;
			}
			return m_scope;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_scope = value;
			m_fScopeDetermined = true;
		}
	}

	public SPWebApplication WebApplication
	{
		get
		{
			return m_webapp;
		}
		set
		{
			m_webapp = value;
		}
	}

	private SPFeatureCollection FeatureCollection
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected I4, but got Unknown
			if (m_featcoll == null)
			{
				SPContext current = SPContext.Current;
				SPFeatureScope scope = Scope;
				switch ((int)scope)
				{
				case 0:
					m_featcoll = SPWebService.ContentService.Features;
					break;
				case 1:
				{
					SPWebApplication webApplication = WebApplication;
					if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null)
					{
						m_featcoll = webApplication.Features;
					}
					break;
				}
				case 2:
					m_featcoll = current.Site.Features;
					break;
				case 3:
					m_featcoll = current.Web.Features;
					break;
				default:
					throw new NotImplementedException();
				}
			}
			return m_featcoll;
		}
	}

	private DataTable FeatureListDataTable
	{
		get
		{
			if (m_dtblFeatureList == null)
			{
				m_dtblFeatureList = BuildFeatureListDataTable();
			}
			return m_dtblFeatureList;
		}
	}

	protected override void OnLoad(EventArgs evtargs)
	{
		base.OnLoad(evtargs);
		if (Visible)
		{
			rptrFeatureList.DataSource = FeatureListDataTable;
			rptrFeatureList.DataBind();
			if (FeatureListDataTable.Rows.Count == 0)
			{
				lblEmptyFeaturesText.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NoFeaturesText", new object[0]));
			}
		}
	}

	internal void ActivateFeature(Guid featid, SPFeatureDefinitionScope featdefScope)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
		ActivateFeature(featid, contextCompatibilityLevel, featdefScope);
	}

	internal void ActivateFeature(Guid featid, int compatibilityLevel, SPFeatureDefinitionScope featdefScope)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		string text = GetManageFeaturesUrl();
		SPFeature val = FeatureCollection[featid];
		if (val == null || val.FeatureDefinitionScope != featdefScope)
		{
			SPSite val2 = ((SPContext.Current != null) ? SPContext.Current.Site : null);
			SPWeb val3 = ((SPContext.Current != null) ? SPContext.Current.Web : null);
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featid, featdefScope, val2, val3, compatibilityLevel);
			bool flag = true;
			if ((SPPersistedObject)null == (SPPersistedObject)(object)definition)
			{
				ULS.SendTraceTag(591556u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_FeaturesInfrastructure, (ULSTraceLevel)10, "Failed to retrieve feature definition in ActivateFeature for Feature Id '{0}' at compatibility level '{1}' with scope '{2}'", new object[3] { featid, compatibilityLevel, featdefScope });
			}
			else
			{
				List<SPRequiredFeature> list = new List<SPRequiredFeature>();
				List<SPFeatureDefinition> list2 = FeatureCollection.CheckFeatureDependencies(definition, false, false, false, false, false, ref list);
				if (list.Count > 0)
				{
					flag = false;
				}
				else
				{
					foreach (SPFeatureDefinition item in list2)
					{
						if (!item.Hidden || item.Scope != definition.Scope)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					FeatureCollection.Add(definition.Id, compatibilityLevel, false, featdefScope);
				}
				else
				{
					text = GetReqFeaturesUrl(featid, featdefScope);
				}
			}
		}
		else
		{
			text = GetDeactivateFeatureUrl(featid, featdefScope);
		}
		SPUtility.Redirect(text, (SPRedirectFlags)1, SPContext.Current.HttpRequestContext);
	}

	private string GetReqFeaturesUrl(Guid featid, SPFeatureDefinitionScope featdefScope)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		string text = web.Url + "/";
		text = (((int)Scope == 0) ? (text + "_admin/ReqFeatures.aspx?") : (((int)Scope != 1) ? (text + SPUtility.ContextLayoutsFolder + "/ReqFeatures.aspx?") : (text + "_admin/ReqFeatures.aspx?WebAppId=" + ((SPPersistedObject)WebApplication).Id.ToString() + "&")));
		text = text + "FeatureId=" + featid.ToString();
		return text + "&FeatureDefinitionScope=" + ((object)featdefScope).ToString();
	}

	private string GetManageFeaturesUrl()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		SPWeb web = SPContext.Current.Web;
		string text = web.Url + "/";
		if ((int)Scope == 0)
		{
			return text + "_admin/ManageFarmFeatures.aspx";
		}
		if ((int)Scope == 1)
		{
			return text + "_admin/ManageWebAppFeatures.aspx";
		}
		if ((int)Scope == 2)
		{
			return text + SPUtility.ContextLayoutsFolder + "/ManageFeatures.aspx?Scope=Site";
		}
		return text + SPUtility.ContextLayoutsFolder + "/ManageFeatures.aspx";
	}

	private string GetDeactivateFeatureUrl(Guid featid, SPFeatureDefinitionScope featdefScope)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		string text = web.Url + "/";
		text = (((int)Scope == 0) ? (text + "_admin/DeactivateFeature.aspx?") : (((int)Scope != 1) ? (text + SPUtility.ContextLayoutsFolder + "/DeactivateFeature.aspx?") : (text + "_admin/DeactivateFeature.aspx?WebAppId=" + ((SPPersistedObject)WebApplication).Id.ToString() + "&")));
		text = text + "FeatureId=" + featid.ToString();
		text = text + "&Scope=" + ((object)Scope).ToString();
		return text + "&FeatureDefinitionScope=" + ((object)featdefScope).ToString();
	}

	internal static Guid GetFeatureIdFromQueryString(HttpRequest req)
	{
		if (!SPRequestParameterUtility.IsNotNull(req))
		{
			throw new ArgumentException("Utility method not intended to be called outside HTTP request.");
		}
		string value = SPRequestParameterUtility.GetValue<string>(req, "FeatureId");
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(SPResource.GetString("FeaturesUIInvalidParameter", new object[1] { "FeatureId" }));
		}
		return new Guid(value);
	}

	internal static SPFeatureDefinitionScope GetFeatureDefinitionScopeFromQueryString(HttpRequest req)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!SPRequestParameterUtility.IsNotNull(req))
		{
			throw new ArgumentException("Utility method not intended to be called outside HTTP request.");
		}
		string value = SPRequestParameterUtility.GetValue<string>(req, "FeatureDefinitionScope");
		if (!string.IsNullOrEmpty(value))
		{
			return (SPFeatureDefinitionScope)Enum.Parse(typeof(SPFeatureDefinitionScope), value);
		}
		return (SPFeatureDefinitionScope)1;
	}

	internal static SPFeatureScope GetFeatureScopeFromQueryString(HttpRequest req)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(req, "Scope");
		if (!string.IsNullOrEmpty(value))
		{
			return SPFeature.StringToScope(value);
		}
		return (SPFeatureScope)3;
	}

	private void AddFeaturesToTable(ref DataTable dtblFeatureList)
	{
		int compatibilityLevel = SPContext.Current.Site.CompatibilityLevel;
		List<SPFeatureDefinition> featureDefintionList = SPFarm.Local.FeatureDefinitions.GetFeatureDefintionList(compatibilityLevel, true);
		SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
		HashSet<SPFeatureDefinition> featurePackFeatureDefinitions = null;
		if (siteSubscription != null)
		{
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
				featurePackFeatureDefinitions = settings.GetFeaturePackFeatureDefinitions();
			}
			catch (InvalidOperationException)
			{
			}
		}
		foreach (SPFeatureDefinition item in featureDefintionList)
		{
			AddFeatureDefinitionToTable(ref dtblFeatureList, item, (SPFeatureDefinitionScope)1, featurePackFeatureDefinitions);
		}
		List<SPFeatureDefinition> featureDefintionList2 = SPContext.Current.Site.FeatureDefinitions.GetFeatureDefintionList(SPContext.Current.Site.CompatibilityLevel, true);
		foreach (SPFeatureDefinition item2 in featureDefintionList2)
		{
			AddFeatureDefinitionToTable(ref dtblFeatureList, item2, (SPFeatureDefinitionScope)2, featurePackFeatureDefinitions);
		}
		List<SPFeatureDefinition> featureDefintionList3 = SPContext.Current.Web.FeatureDefinitions.GetFeatureDefintionList(SPContext.Current.Site.CompatibilityLevel, true);
		foreach (SPFeatureDefinition item3 in featureDefintionList3)
		{
			SPFeatureDefinitionContext sPFeatureDefinitionContext = item3.SPFeatureDefinitionContext;
			SPWebFeatureDefinitionContext val = (SPWebFeatureDefinitionContext)(object)((sPFeatureDefinitionContext is SPWebFeatureDefinitionContext) ? sPFeatureDefinitionContext : null);
			if (((SPFeatureDefinitionContext)val).SolutionWebId.HasValue)
			{
				AddFeatureDefinitionToTable(ref dtblFeatureList, item3, (SPFeatureDefinitionScope)3, featurePackFeatureDefinitions);
			}
		}
	}

	private void AddFeatureDefinitionToTable(ref DataTable dtblFeatureList, SPFeatureDefinition featdef, SPFeatureDefinitionScope featdefScope, HashSet<SPFeatureDefinition> featurePackFeatureDefinitions)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between I4 and Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between I4 and Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SPContext.Current.Site.WebApplication is SPAdministrationWebApplication;
		SPFeatureScope val = (SPFeatureScope)(-1);
		bool flag2 = false;
		bool fActive = false;
		Guid empty = Guid.Empty;
		try
		{
			val = featdef.Scope;
			flag2 = featdef.Hidden;
			empty = featdef.Id;
		}
		catch (SPException)
		{
			return;
		}
		if (val != Scope || flag2 || FeatureCollection == null)
		{
			return;
		}
		CultureInfo languageCulture = SPContext.Current.Web.LanguageCulture;
		if (!featdef.SupportsLanguage(languageCulture) || (!string.IsNullOrEmpty(featdef.VisibilityFlight) && Enum.TryParse<ExpFeatureId>(featdef.VisibilityFlight, out var result) && SPContext.Current.Site != null && !DarkDeploymentUtility.IsFeatureEnabled(result, (SPContext)null, SPContext.Current.Site.SafeSubScriptionId)) || (featurePackFeatureDefinitions != null && (2 == (int)Scope || 3 == (int)Scope) && (int)featdef.FeatureDefinitionScope == 1 && !featurePackFeatureDefinitions.Contains(featdef)) || (!flag && featdef.AutoActivateInCentralAdmin))
		{
			return;
		}
		SPFeature val2 = FeatureCollection[empty];
		if (val2 != null)
		{
			if (val2.FeatureDefinitionScope == featdefScope)
			{
				fActive = true;
			}
			else if ((SPPersistedObject)null == (SPPersistedObject)(object)val2.Definition)
			{
				DataRow row = BuildDataRowFromFeatureDefinition(dtblFeatureList, empty, 0, val2.FeatureDefinitionScope, SPFeatureDefinition.GetImageUrlDefault(), string.Empty, empty.ToString(), string.Empty, fActive: true);
				dtblFeatureList.Rows.Add(row);
			}
		}
		DataRow row2 = BuildDataRowFromFeatureDefinition(dtblFeatureList, featdef, fActive);
		dtblFeatureList.Rows.Add(row2);
	}

	private DataTable BuildFeatureListDataTable()
	{
		string[] array = new string[11]
		{
			"FeatureId", "CompatibilityLevel", "ImageUrl", "ImageAlt", "Title", "Description", "Status", "StatusUI", "ButtonText", "ButtonTitle",
			"FeatureDefinitionScope"
		};
		DataTable dtblFeatureList = new DataTable();
		string[] array2 = array;
		foreach (string columnName in array2)
		{
			DataColumn column = new DataColumn(columnName, typeof(string));
			dtblFeatureList.Columns.Add(column);
		}
		AddFeaturesToTable(ref dtblFeatureList);
		dtblFeatureList.Locale = CultureInfo.CurrentUICulture;
		dtblFeatureList.DefaultView.Sort = "Title ASC";
		return dtblFeatureList;
	}

	private DataRow BuildDataRowFromFeatureDefinition(DataTable dtblFeatures, SPFeatureDefinition featdef, bool fActive)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		CultureInfo cultureInfo = (featdef.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
		return BuildDataRowFromFeatureDefinition(dtblFeatures, featdef.Id, featdef.CompatibilityLevel, featdef.FeatureDefinitionScope, featdef.GetImageUrlWithDefault(cultureInfo), featdef.GetImageAltText(cultureInfo), featdef.GetTitleWithDefault(cultureInfo), featdef.GetDescription(cultureInfo), fActive);
	}

	private DataRow BuildDataRowFromFeatureDefinition(DataTable dtblFeatures, Guid featId, int compatibilityLevel, SPFeatureDefinitionScope featdefScope, string imageUrl, string imageAlt, string title, string description, bool fActive)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = dtblFeatures.NewRow();
		dataRow["FeatureId"] = featId.ToString();
		dataRow["CompatibilityLevel"] = compatibilityLevel.ToString(CultureInfo.InvariantCulture);
		dataRow["FeatureDefinitionScope"] = ((object)featdefScope).ToString();
		dataRow["ImageUrl"] = imageUrl;
		dataRow["ImageAlt"] = imageAlt;
		dataRow["Title"] = title;
		dataRow["Description"] = description;
		string value;
		string value2;
		string value3;
		string value4;
		if (fActive)
		{
			value = "Active";
			value2 = SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureActive", new object[0]);
			value3 = SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureDeactivate", new object[0]);
			value4 = SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureDeactivateTitle", new object[0]);
		}
		else
		{
			value = "Inactive";
			value2 = string.Empty;
			value3 = SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureActivate", new object[0]);
			value4 = SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureActivateTitle", new object[0]);
		}
		dataRow["Status"] = value;
		dataRow["StatusUI"] = value2;
		dataRow["ButtonText"] = value3;
		dataRow["ButtonTitle"] = value4;
		return dataRow;
	}
}
