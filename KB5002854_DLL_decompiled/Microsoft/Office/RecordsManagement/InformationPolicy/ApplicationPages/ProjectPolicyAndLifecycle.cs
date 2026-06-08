using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

public class ProjectPolicyAndLifecycle : LayoutsPageBase
{
	private delegate void CodeToRun();

	private const string ResourceNameSpace = "dlcpolicy";

	private const string DisplayStyleNone = "none";

	protected HtmlGenericControl sectionCloseProject;

	protected Button buttonCloseProjectNow;

	protected HtmlGenericControl sectionFutureCloseProject;

	protected Label labelProjectFutureCloseDate;

	protected HtmlGenericControl sectionCloseDisabled;

	protected HtmlGenericControl sectionOpenProject;

	protected Button buttonOpenProject;

	protected Label labelProjectCloseDate;

	protected HtmlGenericControl sectionProjectExpirationDate;

	protected Label labelProjectExpirationDate;

	protected HtmlGenericControl sectionProjectPostponeDate;

	protected Label labelProjectPostponeDate;

	protected Label labelProjectPostpone;

	protected HtmlGenericControl sectionPostponeProject;

	protected Button buttonPostponeProject;

	protected DropDownList dropDownListProjectPolicy;

	protected Label labelProjectPolicydescription;

	private SPList projectPolicyItemList;

	private SPListItem projectPolicyItem;

	private List<ProjectPolicy> projectPolicyList;

	private List<string> projectPolicyDescriptonList;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	public override string PageToRedirectOnCancel => "Settings.aspx";

	protected List<ProjectPolicy> ProjectPolicyList
	{
		get
		{
			if (projectPolicyList == null)
			{
				projectPolicyList = ProjectPolicy.GetProjectPolicyCollection(((UnsecuredLayoutsPageBase)this).Web);
			}
			return projectPolicyList;
		}
	}

	protected List<string> ProjectPolicyDescriptonList
	{
		get
		{
			if (projectPolicyDescriptonList == null)
			{
				projectPolicyDescriptonList = new List<string>(ProjectPolicyList.Count + 1);
				string item = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectpolicy_noprojectpolicydescription");
				projectPolicyDescriptonList.Add(item);
				foreach (ProjectPolicy projectPolicy in ProjectPolicyList)
				{
					projectPolicyDescriptonList.Add(projectPolicy.Description);
				}
			}
			return projectPolicyDescriptonList;
		}
	}

	protected string ProjectPolicyDescriptonListAsString => CommonUtilities.ToJson<List<string>>(ProjectPolicyDescriptonList);

	public ProjectPolicyAndLifecycle()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		EnsureProjectPolicyListAndItemInElevatedMode();
		if (projectPolicyItem == null && ((StringDictionary)(object)((UnsecuredLayoutsPageBase)this).Web.Properties).ContainsKey("ProjectPolicyId"))
		{
			string text = ((StringDictionary)(object)((UnsecuredLayoutsPageBase)this).Web.Properties)["ProjectPolicyId"];
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(text);
			SPContentType val2 = ((UnsecuredLayoutsPageBase)this).Site.RootWeb.ContentTypes[val];
			if (val2 != null)
			{
				AddProjectPolicyItem(val2);
			}
		}
		PopulateProjectClosureSection();
		PopulateProjectExpirationSection(isPostpone: false);
		PopulateProjectPolicySection();
	}

	private void AddProjectPolicyItem(SPContentType policyCT)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			SPSite val = new SPSite(((UnsecuredLayoutsPageBase)this).Site.ID);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				SPList currentProjectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(val);
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, (CodeToRun)delegate
				{
					projectPolicyItem = ProjectPolicyItemListUtility.AddProjectPolicyItem(currentProjectPolicyItemList, ((UnsecuredLayoutsPageBase)this).Web, policyCT);
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private void PopulateProjectClosureSection()
	{
		if (projectPolicyItem == null)
		{
			sectionCloseProject.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			buttonCloseProjectNow.Enabled = false;
			sectionCloseDisabled.Style.Add(HtmlTextWriterStyle.Display, "none");
			sectionFutureCloseProject.Style.Add(HtmlTextWriterStyle.Display, "none");
			sectionOpenProject.Style.Add(HtmlTextWriterStyle.Display, "none");
			return;
		}
		bool projectIsClosedProperty = ProjectPolicyItemListUtility.GetProjectIsClosedProperty(projectPolicyItem);
		DateTime? projectCloseDateProperty = ProjectPolicyItemListUtility.GetProjectCloseDateProperty(projectPolicyItem);
		DateTime dateTime = (projectCloseDateProperty.HasValue ? projectCloseDateProperty.Value : DateTime.MinValue);
		if (projectIsClosedProperty)
		{
			sectionCloseProject.Style.Add(HtmlTextWriterStyle.Display, "none");
			sectionFutureCloseProject.Style.Add(HtmlTextWriterStyle.Display, "none");
			sectionOpenProject.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			labelProjectCloseDate.Text = SPHttpUtility.HtmlEncode(GetDateTimeAsString(dateTime));
			return;
		}
		sectionCloseProject.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
		if (projectCloseDateProperty.HasValue)
		{
			sectionFutureCloseProject.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			labelProjectFutureCloseDate.Text = SPHttpUtility.HtmlEncode(GetDateTimeAsString(dateTime));
		}
		else
		{
			sectionFutureCloseProject.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
		SPContentType contentType = projectPolicyItem.ContentType;
		ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(contentType);
		if (!((Page)this).IsPostBack && projectPolicy.CloseToReadOnly && ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && !((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin)
		{
			buttonCloseProjectNow.Enabled = false;
			sectionCloseDisabled.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
		}
		else
		{
			buttonCloseProjectNow.Enabled = true;
			sectionCloseDisabled.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
		sectionOpenProject.Style.Add(HtmlTextWriterStyle.Display, "none");
	}

	private void PopulateProjectExpirationSection(bool isPostpone)
	{
		if (projectPolicyItem == null)
		{
			labelProjectExpirationDate.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectexpiration_never"));
			sectionProjectExpirationDate.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			sectionProjectPostponeDate.Style.Add(HtmlTextWriterStyle.Display, "none");
			sectionPostponeProject.Style.Add(HtmlTextWriterStyle.Display, "none");
			return;
		}
		SPContentType contentType = projectPolicyItem.ContentType;
		ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(contentType);
		if (projectPolicy.CloseDeleteOption != ProjectClosureDeletionOption.NoCloseDelete)
		{
			DateTime? projectExpirationDateProperty = ProjectPolicyItemListUtility.GetProjectExpirationDateProperty(projectPolicyItem);
			if (!projectExpirationDateProperty.HasValue)
			{
				string localStringExpiration = GetLocalStringExpiration(projectPolicy.FieldNameOnDelete);
				string text = projectPolicy.NumberOfTimePeriodOnDelete.ToString(NumberFormatInfo.InvariantInfo);
				string localStringTimePeriod = GetLocalStringTimePeriod(projectPolicy.TimePeriodOnDelete, projectPolicy.NumberOfTimePeriodOnDelete);
				labelProjectExpirationDate.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, localStringExpiration, new object[2] { text, localStringTimePeriod }));
				sectionProjectExpirationDate.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
				sectionProjectPostponeDate.Style.Add(HtmlTextWriterStyle.Display, "none");
				sectionPostponeProject.Style.Add(HtmlTextWriterStyle.Display, "none");
				return;
			}
			DateTime value = projectExpirationDateProperty.Value;
			labelProjectExpirationDate.Text = SPHttpUtility.HtmlEncode(GetDateTimeAsString(value));
			if (projectPolicy.AllowPostpone)
			{
				bool flag = true;
				flag = !isPostpone && GetAllowPostpone();
				sectionPostponeProject.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
				string format = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectexpiration_postponeproject");
				string text2 = projectPolicy.NumberOfTimePeriodOnPostpone.ToString(NumberFormatInfo.InvariantInfo);
				string localStringTimePeriod2 = GetLocalStringTimePeriod(projectPolicy.TimePeriodOnPostpone, projectPolicy.NumberOfTimePeriodOnPostpone);
				buttonPostponeProject.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[2] { text2, localStringTimePeriod2 }));
				if (flag)
				{
					sectionProjectExpirationDate.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
					sectionProjectPostponeDate.Style.Add(HtmlTextWriterStyle.Display, "none");
					buttonPostponeProject.Enabled = true;
					return;
				}
				labelProjectPostponeDate.Text = SPHttpUtility.HtmlEncode(projectExpirationDateProperty.ToString());
				string format2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectexpiration_projectpostponedate");
				labelProjectPostpone.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format2, new object[2] { text2, localStringTimePeriod2 }));
				sectionProjectExpirationDate.Style.Add(HtmlTextWriterStyle.Display, "none");
				sectionProjectPostponeDate.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
				buttonPostponeProject.Enabled = false;
			}
			else
			{
				sectionProjectExpirationDate.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
				sectionProjectPostponeDate.Style.Add(HtmlTextWriterStyle.Display, "none");
				sectionPostponeProject.Style.Add(HtmlTextWriterStyle.Display, "none");
			}
		}
		else
		{
			labelProjectExpirationDate.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectexpiration_never"));
			sectionProjectExpirationDate.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			sectionProjectPostponeDate.Style.Add(HtmlTextWriterStyle.Display, "none");
			sectionPostponeProject.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
	}

	private void PopulateProjectPolicySection()
	{
		PopulateProjectPolicyDropDownList();
	}

	private unsafe void PopulateProjectPolicyDropDownList()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		dropDownListProjectPolicy.Items.Clear();
		string text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectpolicy_noprojectpolicy");
		string text2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectpolicy_noprojectpolicydescription");
		dropDownListProjectPolicy.Items.Add(new ListItem(text, string.Empty));
		SPContentTypeId val = SPContentTypeId.Empty;
		if (projectPolicyItem != null)
		{
			val = projectPolicyItem.ContentTypeId;
			if (ProjectPolicyItemListUtility.GetProjectIsClosedProperty(projectPolicyItem))
			{
				dropDownListProjectPolicy.Enabled = false;
			}
			else
			{
				dropDownListProjectPolicy.Enabled = true;
			}
		}
		else
		{
			labelProjectPolicydescription.Text = SPHttpUtility.HtmlEncode(text2);
			dropDownListProjectPolicy.SelectedIndex = 0;
		}
		int num = 1;
		foreach (ProjectPolicy projectPolicy in ProjectPolicyList)
		{
			string name = projectPolicy.Name;
			SPContentTypeId contentTypeId = projectPolicy.ContentTypeId;
			dropDownListProjectPolicy.Items.Add(new ListItem(name, ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString()));
			object obj = SPContentTypeId.Empty;
			if (!((object)(*(SPContentTypeId*)(&val))/*cast due to .constrained prefix*/).Equals(obj) && ((SPContentTypeId)(ref val)).IsChildOf(contentTypeId))
			{
				dropDownListProjectPolicy.SelectedIndex = num;
				labelProjectPolicydescription.Text = SPHttpUtility.HtmlEncode(projectPolicy.Description);
			}
			num++;
		}
	}

	protected void OnCloseProjectNowButtonClick(object o, EventArgs e)
	{
		RunWithElevatedPrivilegesAndAllowUnsafeUpdates(delegate
		{
			ProjectPolicyItemListUtility.CloseProject(((UnsecuredLayoutsPageBase)this).Web, projectPolicyItem);
		});
		RefreshPage(isPostpone: false);
	}

	protected void OnOpenProjectButtonClick(object o, EventArgs e)
	{
		RunWithElevatedPrivilegesAndAllowUnsafeUpdates(delegate
		{
			ProjectPolicyItemListUtility.OpenProject(((UnsecuredLayoutsPageBase)this).Web, projectPolicyItem);
		});
		RefreshPage(isPostpone: false);
	}

	protected void OnPostponeProjectButtonClick(object o, EventArgs e)
	{
		if (GetAllowPostpone())
		{
			RunWithElevatedPrivilegesAndAllowUnsafeUpdates(delegate
			{
				ProjectPolicyItemListUtility.PostponeProject(((UnsecuredLayoutsPageBase)this).Web, projectPolicyItem);
			});
		}
		RefreshPage(isPostpone: true);
	}

	private void EnsureProjectPolicyListAndItemInElevatedMode()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(((UnsecuredLayoutsPageBase)this).Site.ID);
			try
			{
				EnsureProjectPolicyListAndItem(val);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private void EnsureProjectPolicyListAndItem(SPSite site)
	{
		projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(site);
		projectPolicyItem = ProjectPolicyItemListUtility.GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, ((UnsecuredLayoutsPageBase)this).Web.ID);
	}

	private void RunWithElevatedPrivilegesAndAllowUnsafeUpdates(CodeToRun codeToRun)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			CodeToRun val = null;
			SPSite val2 = new SPSite(((UnsecuredLayoutsPageBase)this).Site.ID);
			try
			{
				SPWeb rootWeb = val2.RootWeb;
				EnsureProjectPolicyListAndItem(val2);
				if (val == null)
				{
					val = (CodeToRun)delegate
					{
						codeToRun();
					};
				}
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		});
	}

	private void RefreshPage(bool isPostpone)
	{
		EnsureProjectPolicyListAndItemInElevatedMode();
		PopulateProjectClosureSection();
		PopulateProjectExpirationSection(isPostpone);
		PopulateProjectPolicySection();
	}

	protected void BtnOK_Click(object o, EventArgs e)
	{
		if (!((Page)this).IsValid)
		{
			return;
		}
		string strCTId = dropDownListProjectPolicy.SelectedValue;
		RunWithElevatedPrivilegesAndAllowUnsafeUpdates(delegate
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			if (!string.IsNullOrEmpty(strCTId))
			{
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(strCTId);
				SPContentType val2 = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes[val];
				SPContentType val3 = projectPolicyItemList.ContentTypes[val2.Name];
				if (val3 == null)
				{
					bool flag = false;
					foreach (SPContentType item in (SPBaseCollection)projectPolicyItemList.ContentTypes)
					{
						SPContentType val4 = item;
						SPContentTypeId id = val4.Id;
						if (((SPContentTypeId)(ref id)).IsChildOf(val))
						{
							flag = true;
							val4.Name = val2.Name;
							val4.Update();
							break;
						}
					}
					if (!flag)
					{
						projectPolicyItemList.ContentTypes.Add(val2);
						projectPolicyItemList.Update();
					}
				}
				if (projectPolicyItem == null)
				{
					projectPolicyItem = ProjectPolicyItemListUtility.AddProjectPolicyItem(projectPolicyItemList, ((UnsecuredLayoutsPageBase)this).Web, val2);
				}
				SPContentTypeId contentTypeId = projectPolicyItem.ContentTypeId;
				if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(val))
				{
					projectPolicyItem[SPBuiltInFieldId.ContentType] = val2.Name;
					((SPItem)projectPolicyItem).Update();
					ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(val2);
					ProjectPolicyItemListUtility.UpdateProjectPolicyItemOnProjectPolicyChange(((UnsecuredLayoutsPageBase)this).Web, projectPolicyItem, projectPolicy);
				}
			}
			else if (projectPolicyItem != null)
			{
				((SPItem)projectPolicyItem).Delete();
				ProjectPolicy.RemoveWebProperties(((UnsecuredLayoutsPageBase)this).Web);
			}
		});
		SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).PageToRedirectOnCancel, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private bool GetAllowPostpone()
	{
		DateTime? projectExpirationDateProperty = ProjectPolicyItemListUtility.GetProjectExpirationDateProperty(projectPolicyItem);
		int projectNumberOfPostpone = ProjectPolicyItemListUtility.GetProjectNumberOfPostpone(projectPolicyItem);
		SPContentType contentType = projectPolicyItem.ContentType;
		ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(contentType);
		bool result = true;
		if (projectNumberOfPostpone > 0)
		{
			DateTime t = ProjectPolicy.ComputeNextDate(projectExpirationDateProperty.Value, -1 * projectPolicy.NumberOfTimePeriodOnPostpone, projectPolicy.TimePeriodOnPostpone).AddMinutes(10.0);
			result = DateTime.Compare(t, DateTime.Now) <= 0;
		}
		return result;
	}

	private string GetLocalStringExpiration(string fieldName)
	{
		string empty = string.Empty;
		if (fieldName == ProjectPolicyFieldNames.ProjectCreateDate)
		{
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectexpiration_aftercreation");
		}
		return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyandlifecycle_projectexpiration_afterclosure");
	}

	private string GetDateTimeAsString(DateTime dateTime)
	{
		return SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime), (SPDateFormat)0);
	}

	private string GetLocalStringTimePeriod(string timePeriod, int numberOfTimePeriod)
	{
		string result = string.Empty;
		switch (timePeriod)
		{
		case "days":
			result = SPLocUtility.GetLocalizedCountValue((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_timeunit_day"), (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_numberoftimeunit_intervals"), numberOfTimePeriod);
			break;
		case "months":
			result = SPLocUtility.GetLocalizedCountValue((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_timeunit_month"), (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_numberoftimeunit_intervals"), numberOfTimePeriod);
			break;
		case "years":
			result = SPLocUtility.GetLocalizedCountValue((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_timeunit_year"), (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_numberoftimeunit_intervals"), numberOfTimePeriod);
			break;
		}
		return result;
	}
}
