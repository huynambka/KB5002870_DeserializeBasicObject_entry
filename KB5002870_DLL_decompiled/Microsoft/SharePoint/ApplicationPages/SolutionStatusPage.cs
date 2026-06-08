using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SolutionStatusPage : SolutionPageBase
{
	protected ToolBarButton LinkDeploySolution;

	protected ToolBarButton LinkRetractSolution;

	protected ToolBarButton LinkRemoveSolution;

	protected ToolBarButton LinkCancelDeployment;

	protected bool ShowDeployLink
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (SPSolutionDeploymentJobDefinition.Exists(base.CurrentSolution.Name, base.CurrentLangPack.SolutionId, base.CurrentLangPack.LocaleId, local))
			{
				return false;
			}
			if (!base.CurrentLangPack.Deployed)
			{
				return true;
			}
			if (base.CurrentLangPack.ContainsWebApplicationResource)
			{
				SPWebService contentService = SPWebService.ContentService;
				foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
				{
					if (!base.CurrentLangPack.IsDeployedToWebApplication(((SPPersistedObject)item).Id))
					{
						return true;
					}
				}
				contentService = SPWebService.AdministrationService;
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
				{
					if (!base.CurrentLangPack.IsDeployedToWebApplication(((SPPersistedObject)item2).Id))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}
	}

	protected bool ShowRetractLink
	{
		get
		{
			if (SPSolutionDeploymentJobDefinition.Exists(base.CurrentSolution.Name, base.CurrentLangPack.SolutionId, base.CurrentLangPack.LocaleId, SPFarm.Local))
			{
				return false;
			}
			if (base.CurrentLangPack.Deployed)
			{
				return true;
			}
			return false;
		}
	}

	protected bool ShowRemoveLink
	{
		get
		{
			if (SPSolutionDeploymentJobDefinition.Exists(base.CurrentSolution.Name, base.CurrentLangPack.SolutionId, base.CurrentLangPack.LocaleId, SPFarm.Local))
			{
				return false;
			}
			if (base.CurrentLangPack.Deployed)
			{
				return false;
			}
			return true;
		}
	}

	protected string DeploymentStatus
	{
		get
		{
			SolutionPageBase.GetDeploymentStatus(base.CurrentLangPack, base.Web, out var displayStatus);
			return displayStatus;
		}
	}

	protected string GACDeployment
	{
		get
		{
			if (base.CurrentLangPack.IsWebPartPackage)
			{
				foreach (DeploymentConfig item in (SPPersistedObjectCollection<DeploymentConfig>)(object)base.CurrentLangPack.DeploymentConfigs)
				{
					if (item.GlobalInstall)
					{
						return SPResource.GetString("Yes", new object[0]);
					}
				}
				return SPResource.GetString("No", new object[0]);
			}
			if (base.CurrentLangPack.ContainsGlobalAssembly)
			{
				return SPResource.GetString("Yes", new object[0]);
			}
			return SPResource.GetString("No", new object[0]);
		}
	}

	protected string ContainsWebApplicationResource
	{
		get
		{
			if (base.CurrentLangPack.ContainsWebApplicationResource)
			{
				return SPResource.GetString("Yes", new object[0]);
			}
			return SPResource.GetString("No", new object[0]);
		}
	}

	protected string ContainsGlobalAssembly
	{
		get
		{
			if (base.CurrentLangPack.ContainsGlobalAssembly)
			{
				return SPResource.GetString("Yes", new object[0]);
			}
			return SPResource.GetString("No", new object[0]);
		}
	}

	protected string ContainsCasPolicy
	{
		get
		{
			if (base.CurrentLangPack.ContainsCasPolicy)
			{
				return SPResource.GetString("Yes", new object[0]);
			}
			return SPResource.GetString("No", new object[0]);
		}
	}

	protected string DeploymentServerType
	{
		get
		{
			if (base.CurrentLangPack.ApplicationServerDeployment)
			{
				return SPResource.GetString("ApplicationServer", new object[0]);
			}
			return SPResource.GetString("WebFrontEnd", new object[0]);
		}
	}

	protected string CancelDeploymentLinkText(out SPSolutionDeploymentJobType jobType)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		jobType = (SPSolutionDeploymentJobType)0;
		SPSolutionDeploymentJobDefinition val = SPSolutionDeploymentJobDefinition.RetrieveJob(base.CurrentSolution.Name, base.CurrentLangPack.SolutionId, base.CurrentLangPack.LocaleId, SPFarm.Local);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			return null;
		}
		SPRunningJobStatus jobStatus = val.JobStatus;
		if ((int)jobStatus == 0)
		{
			if ((int)val.DeploymentType == 0 || (int)val.DeploymentType == 2)
			{
				return GetResource("solution_CancelDeploymentTitle");
			}
			if ((int)val.DeploymentType == 1)
			{
				jobType = (SPSolutionDeploymentJobType)1;
				return GetResource("solution_CancelRetractionTitle");
			}
		}
		return null;
	}

	private string UrlDeploySolutionPage(bool deploy)
	{
		string text = base.CurrentLangPack.LocaleId.ToString(NumberFormatInfo.InvariantInfo);
		string text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(deploy ? "/_admin/DeploySolution.aspx" : "/_admin/RetractSolution.aspx", "ItemName", base.CurrentSolution.Name);
		return SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "Lcid", text);
	}

	private string OperationResultDescription(SPSolutionOperationResult result)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		string result2 = SPResource.GetString("SolutionNoOperation", new object[0]);
		switch (result - 1)
		{
		case 0:
			result2 = SPResource.GetString("SolutionRetractionSucceeded", new object[0]);
			break;
		case 1:
			result2 = SPResource.GetString("SolutionDeploymentSucceeded", new object[0]);
			break;
		case 2:
			result2 = SPResource.GetString("SolutionRetractionWarningsOccurred", new object[0]);
			break;
		case 3:
			result2 = SPResource.GetString("SolutionDeploymentWarningsOccurred", new object[0]);
			break;
		case 4:
			result2 = SPResource.GetString("SolutionCabExtractionFailed", new object[0]);
			break;
		case 5:
			result2 = SPResource.GetString("SolutionValidationFailed", new object[0]);
			break;
		case 6:
			result2 = SPResource.GetString("SolutionDeploymentFailedFileCopy", new object[0]);
			break;
		case 7:
			result2 = SPResource.GetString("SolutionDeploymentFailedFeatureInstall", new object[0]);
			break;
		case 10:
			result2 = SPResource.GetString("SolutionDeploymentFailedCallout", new object[0]);
			break;
		case 8:
			result2 = SPResource.GetString("SolutionRetractionFailedCouldNotRemoveFile", new object[0]);
			break;
		case 9:
			result2 = SPResource.GetString("SolutionRetractionFailedCouldNotRemoveFeature", new object[0]);
			break;
		}
		return result2;
	}

	protected void GetLastOperationDetails(out string result, out string details, out string time)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		result = string.Empty;
		details = string.Empty;
		time = string.Empty;
		SPSolutionDeploymentJobDefinition val = SPSolutionDeploymentJobDefinition.RetrieveJob(((SPPersistedObject)base.CurrentLangPack).Parent.Name, base.CurrentLangPack.SolutionId, base.CurrentLangPack.LocaleId, SPFarm.Local);
		_ = base.CurrentLangPack.LastOperationResult;
		SPRunningJobStatus val2 = (SPRunningJobStatus)1;
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			val2 = val.JobStatus;
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null && (int)val2 != 0)
		{
			if (SPSolution.IsOperationResultError(base.CurrentLangPack.LastOperationResult))
			{
				result = OperationResultDescription(base.CurrentLangPack.LastOperationResult);
				details = base.CurrentLangPack.LastOperationDetails;
				time = SPUtility.FormatDate(base.Web, base.CurrentLangPack.LastOperationEndTime.ToUniversalTime(), (SPDateFormat)0);
			}
		}
		else if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
		{
			result = OperationResultDescription(base.CurrentLangPack.LastOperationResult);
			if ((int)base.CurrentLangPack.LastOperationResult != 0)
			{
				details = base.CurrentLangPack.LastOperationDetails;
				time = SPUtility.FormatDate(base.Web, base.CurrentLangPack.LastOperationEndTime.ToUniversalTime(), (SPDateFormat)0);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Invalid comparison between Unknown and I4
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		LinkDeploySolution.NavigateUrl = SPHttpUtility.NoEncode(UrlDeploySolutionPage(deploy: true));
		LinkRetractSolution.NavigateUrl = SPHttpUtility.NoEncode(UrlDeploySolutionPage(deploy: false));
		((Control)(object)LinkDeploySolution).Visible = ShowDeployLink;
		((Control)(object)LinkRetractSolution).Visible = ShowRetractLink;
		if (ShowRemoveLink)
		{
			string text = base.CurrentSolution.Name;
			if (base.CurrentLangPack.LocaleId != 0)
			{
				text = text + "(" + base.CurrentLangPack.LocaleId.ToString(NumberFormatInfo.InvariantInfo) + ")";
			}
			((Control)(object)LinkRemoveSolution).Visible = true;
			LinkRemoveSolution.OnClientClick = "return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("SolutionUIConfirmRemoveSolution", new object[1] { text })) + "')";
		}
		else
		{
			((Control)(object)LinkRemoveSolution).Visible = false;
		}
		SPSolutionDeploymentJobType jobType;
		string text2 = CancelDeploymentLinkText(out jobType);
		if (text2 == null)
		{
			((Control)(object)LinkCancelDeployment).Visible = false;
			return;
		}
		string text3 = base.CurrentSolution.Name;
		if (base.CurrentLangPack.LocaleId != 0)
		{
			text3 = text3 + "(" + base.CurrentLangPack.LocaleId.ToString(NumberFormatInfo.InvariantInfo) + ")";
		}
		LinkCancelDeployment.Text = SPHttpUtility.NoEncode(text2);
		LinkCancelDeployment.ToolTip = SPHttpUtility.NoEncode(text2);
		LinkCancelDeployment.OnClientClick = "return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString(((int)jobType == 1) ? "SolutionUIConfirmCancelRetraction" : "SolutionUIConfirmCancelDeployment", new object[1] { text3 })) + "')";
	}

	protected void RemoveSolution(object sender, EventArgs e)
	{
		if (base.CurrentLangPack.Deployed)
		{
			string empty = string.Empty;
			empty = ((base.CurrentLangPack.LocaleId != 0) ? SPResource.GetString("SolutionRemovalLangPackDeployed", new object[2]
			{
				base.CurrentSolution.Name,
				base.CurrentLangPack.LocaleId
			}) : SPResource.GetString("SolutionRemovalDeployed", new object[1] { base.CurrentSolution.Name }));
			throw new InvalidOperationException(empty);
		}
		SPFarm.Local.Solutions.Remove(base.CurrentSolution.Name, base.CurrentLangPack.LocaleId);
		SPUtility.Redirect("/_admin/Solutions.aspx", (SPRedirectFlags)1, Context);
	}

	protected void CancelDeployment(object sender, EventArgs e)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		SPSolutionDeploymentJobDefinition val = SPSolutionDeploymentJobDefinition.RetrieveJob(base.CurrentSolution.Name, base.CurrentLangPack.SolutionId, base.CurrentLangPack.LocaleId, SPFarm.Local);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new SPException(GetResource("SolutionDeploymentJobNotFound"));
		}
		if ((int)val.JobStatus == 1)
		{
			throw new SPException(SPResource.GetString("DeploymentCancelRunningJob", new object[1] { ((SPPersistedObject)val).Id.ToString() }));
		}
		((SPPersistedObject)val).Delete();
		SPUtility.Redirect("/_admin/Solutions.aspx", (SPRedirectFlags)1, Context);
	}
}
