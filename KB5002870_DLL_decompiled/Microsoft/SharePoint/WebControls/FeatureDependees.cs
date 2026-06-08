using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public abstract class FeatureDependees : UserControl
{
	private Guid m_featid;

	private bool m_fFeatureIdDetermined;

	private SPFeatureDefinitionScope m_featdefScope;

	private SPFeatureDefinition m_featdef;

	private SPFeatureCollection m_featcoll;

	private SPWebApplication m_webapp;

	private DataTable m_dtblFeatureDependeeList;

	protected Repeater rptrFeatureDependeeList;

	protected Label lblFeatureAlreadyActivated;

	private Guid FeatureId
	{
		get
		{
			EnsureFeatureDataDetermined();
			return m_featid;
		}
	}

	private SPFeatureDefinitionScope FeatureDefinitionScope
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			EnsureFeatureDataDetermined();
			return m_featdefScope;
		}
	}

	private SPFeatureDefinition FeatureDefinition
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_featdef)
			{
				SPSite val = ((SPContext.Current != null) ? SPContext.Current.Site : null);
				m_featdef = SPFeatureDefinition.GetDefinition(FeatureId, FeatureDefinitionScope, val, (SPWeb)null);
			}
			return m_featdef;
		}
	}

	private SPFeatureCollection FeatureCollection
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected I4, but got Unknown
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
					m_featcoll = webApplication.Features;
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

	private DataTable FeatureDependeeDataTable
	{
		get
		{
			m_dtblFeatureDependeeList = BuildFeatureDependeeDataTable();
			return m_dtblFeatureDependeeList;
		}
	}

	private SPFeatureScope Scope => FeatureDefinition.Scope;

	protected string GoBackToSiteLink
	{
		get
		{
			string empty = string.Empty;
			empty = ((SPContext.Current.Web != null) ? SPContext.Current.Web.Url : ((SPContext.Current.Site == null) ? "/" : SPContext.Current.Site.Url));
			return SPHttpUtility.HtmlEncode(empty);
		}
	}

	internal SPWebApplication WebApplication
	{
		get
		{
			if ((SPPersistedObject)(object)m_webapp == (SPPersistedObject)null)
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "WebAppId");
				if (!value.HasValue)
				{
					throw new ArgumentException(SPResource.GetString("FeaturesUIInvalidParameter", new object[1] { "WebAppId" }));
				}
				m_webapp = ((SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)[value.Value];
			}
			return m_webapp;
		}
	}

	private void EnsureFeatureDataDetermined()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!m_fFeatureIdDetermined)
		{
			m_featid = FeatureActivator.GetFeatureIdFromQueryString(base.Request);
			m_featdefScope = FeatureActivator.GetFeatureDefinitionScopeFromQueryString(base.Request);
			m_fFeatureIdDetermined = true;
		}
	}

	protected override void OnLoad(EventArgs evtargs)
	{
		base.OnLoad(evtargs);
		SPFeature val = FeatureCollection[FeatureId];
		if (val != null)
		{
			string text = SPResource.GetString("FeatureAlreadyActivatedNoScope", new object[2]
			{
				((SPPersistedObject)val.Definition).DisplayName,
				FeatureId
			});
			lblFeatureAlreadyActivated.Text = text;
		}
		else
		{
			rptrFeatureDependeeList.DataSource = FeatureDependeeDataTable;
			rptrFeatureDependeeList.DataBind();
		}
	}

	private void AddInactiveFeatureDependeesToTable(ref DataTable dtblFeatureDependeeList)
	{
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected I4, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Invalid comparison between Unknown and I4
		string errormessage = string.Empty;
		List<SPRequiredFeature> list = new List<SPRequiredFeature>();
		List<SPFeatureDefinition> list2 = FeatureCollection.CheckFeatureDependencies(FeatureDefinition, false, false, false, false, false, ref list);
		foreach (SPFeatureDefinition item in list2)
		{
			if (item.Hidden)
			{
				errormessage = SPResource.GetString("FeatureDependeeHidden", new object[4]
				{
					FeatureDefinition.LocalizedScope,
					item.LocalizedScope,
					item.Name,
					item.Id.ToString()
				});
			}
			else
			{
				CultureInfo cultureInfo = (FeatureDefinition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
				errormessage = SPResource.GetString("FeatureDependeeNotHidden", new object[4]
				{
					item.LocalizedScope,
					item.FeatureId.ToString(),
					FeatureDefinition.LocalizedScope,
					item.GetTitleWithDefault(cultureInfo)
				});
			}
			DataRow row = BuildDataRowFromFeatureDefinition(dtblFeatureDependeeList, item, errormessage);
			dtblFeatureDependeeList.Rows.Add(row);
		}
		string empty = string.Empty;
		foreach (SPRequiredFeature item2 in list)
		{
			FailureReason failureErrorCode = item2.failureErrorCode;
			switch (failureErrorCode - -1)
			{
			case 2:
				errormessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeHiddenHasDependent", new object[0]));
				break;
			case 3:
				errormessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeLowerScope", new object[0]), new object[2]
				{
					((object)FeatureDefinition.Scope).ToString(),
					item2.Scope
				});
				break;
			case 0:
				errormessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeOther", new object[0]));
				break;
			case 1:
			{
				empty = (string.IsNullOrEmpty(item2.FeatureTitle) ? item2.ReqFeatureId.ToString() : item2.FeatureTitle);
				_ = item2.SolutionId;
				SPUserSolution val = SPContext.Current.Site.Solutions[item2.SolutionId];
				errormessage = ((val != null) ? (((int)val.Status != 1) ? string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeSolutionAnotI", new object[0]), new object[2]
				{
					empty,
					item2.SolutionId.ToString()
				}) : string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeSolutionMissing", new object[0]), new object[3]
				{
					empty,
					item2.SolutionId.ToString(),
					item2.ReqFeatureId.ToString()
				})) : ((!string.IsNullOrEmpty(item2.SolutionName) && !string.IsNullOrEmpty(item2.SolutionUrl)) ? string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeUrl", new object[0]), new object[3] { empty, item2.SolutionName, item2.SolutionUrl }) : (string.IsNullOrEmpty(item2.SolutionName) ? (string.IsNullOrEmpty(item2.SolutionUrl) ? (string.IsNullOrEmpty(item2.SolutionTitle) ? string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeSolutionNotInstalledS", new object[0]), new object[2]
				{
					empty,
					item2.SolutionId.ToString()
				}) : string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeSolutionNotInstalled", new object[0]), new object[2] { empty, item2.SolutionTitle })) : string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeSolutionNotAddedUrl", new object[0]), new object[3]
				{
					empty,
					item2.SolutionId.ToString(),
					item2.SolutionUrl
				})) : string.Format(CultureInfo.InvariantCulture, SPResource.GetString("FeatureDependeeSolutionNotAdded", new object[0]), new object[2] { empty, item2.SolutionName }))));
				break;
			}
			}
			DataRow row2 = BuildDataRowForRequiredFeatures(dtblFeatureDependeeList, item2, errormessage);
			dtblFeatureDependeeList.Rows.Add(row2);
		}
		m_dtblFeatureDependeeList = dtblFeatureDependeeList;
	}

	private DataTable BuildFeatureDependeeDataTable()
	{
		string[] array = new string[2] { "Scope", "FailureReason" };
		DataTable dtblFeatureDependeeList = new DataTable();
		string[] array2 = array;
		foreach (string columnName in array2)
		{
			DataColumn column = new DataColumn(columnName, typeof(string));
			dtblFeatureDependeeList.Columns.Add(column);
		}
		AddInactiveFeatureDependeesToTable(ref dtblFeatureDependeeList);
		dtblFeatureDependeeList.Locale = CultureInfo.CurrentUICulture;
		dtblFeatureDependeeList.DefaultView.Sort = "Scope ASC";
		return dtblFeatureDependeeList;
	}

	private DataRow BuildDataRowFromFeatureDefinition(DataTable dtblFeatures, SPFeatureDefinition featdef, string errormessage)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		_ = SPContext.Current.Web.LanguageCulture;
		DataRow dataRow = dtblFeatures.NewRow();
		dataRow["Scope"] = ((object)featdef.Scope).ToString();
		dataRow["FailureReason"] = errormessage;
		return dataRow;
	}

	private DataRow BuildDataRowForRequiredFeatures(DataTable dtblFeatures, SPRequiredFeature featdef, string errormessage)
	{
		_ = SPContext.Current.Web.LanguageCulture;
		DataRow dataRow = dtblFeatures.NewRow();
		dataRow["Scope"] = featdef.Scope.ToString();
		dataRow["FailureReason"] = errormessage;
		return dataRow;
	}
}
