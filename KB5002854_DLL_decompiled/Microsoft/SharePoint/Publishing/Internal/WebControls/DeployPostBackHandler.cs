using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DeployPostBackHandler : Control, IPostBackEventHandler
{
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal enum Action
	{
		DeletePath,
		DeleteJob,
		EnablePath,
		DisablePath,
		CancelJob,
		ViewJobHistory,
		RunJob,
		TestJob,
		QuickDeploySettings,
		EditJobOrPath,
		CreateJob,
		CheckJobStatus
	}

	public const string Id = "DeployPostBackHandler";

	internal const string PostBackArgumentFormatString = "{0}{1}{2}";

	private const string SCRIPTID = "DeployGridViewJavaScriptID";

	private bool errorMessageScriptRegistered;

	public void RaisePostBackEvent(string eventArgument)
	{
		CommonUtilities.ConfirmNotNull(eventArgument, "eventArgument");
		string attributeListDelimiterEncoded = Menu.AttributeListDelimiterEncoded;
		char attributeListDelimiter = Menu.AttributeListDelimiter;
		string[] array = eventArgument.Replace(attributeListDelimiterEncoded, attributeListDelimiter.ToString()).Split(Menu.AttributeListDelimiter);
		if (array.GetLength(0) < 2)
		{
			throw new ArgumentException(Resources.GetFormattedString("CDManageUIInvalidPostBackAction", eventArgument));
		}
		ContentDeploymentJob contentDeploymentJob = null;
		ContentDeploymentPath contentDeploymentPath = null;
		try
		{
			switch ((Action)Enum.Parse(typeof(Action), array[0]))
			{
			case Action.DeleteJob:
				contentDeploymentJob = ContentDeploymentJob.GetInstance(new Guid(array[1]));
				contentDeploymentJob.Delete();
				break;
			case Action.DeletePath:
				contentDeploymentPath = ContentDeploymentPath.GetInstance(new Guid(array[1]));
				contentDeploymentPath.Delete();
				break;
			case Action.EnablePath:
				contentDeploymentPath = ContentDeploymentPath.GetInstance(new Guid(array[1]));
				contentDeploymentPath.IsPathEnabled = true;
				contentDeploymentPath.Update();
				break;
			case Action.DisablePath:
				contentDeploymentPath = ContentDeploymentPath.GetInstance(new Guid(array[1]));
				contentDeploymentPath.IsPathEnabled = false;
				contentDeploymentPath.Update();
				break;
			case Action.CancelJob:
				contentDeploymentJob = ContentDeploymentJob.GetInstance(new Guid(array[1]));
				if (new Guid(array[2]).Equals(contentDeploymentJob.LastReportId))
				{
					ContentDeploymentJobReport instance = ContentDeploymentJobReport.GetInstance(contentDeploymentJob.LastReportId);
					if (!contentDeploymentJob.IsJobRunningOrPreparing())
					{
						RegisterClientErrorMessage(Resources.GetString("CDJobCannotCancelCompleted"));
					}
					else if (instance.Status == ContentDeploymentJobStatus.ImportInProgress)
					{
						RegisterClientErrorMessage(Resources.GetString("CDJobCannotCancelImporting"));
					}
					else
					{
						contentDeploymentJob.Cancel();
					}
				}
				else
				{
					RegisterClientErrorMessage(Resources.GetString("CDJobCannotCancelCompletedAnotherRunning"));
				}
				break;
			case Action.RunJob:
				contentDeploymentJob = ContentDeploymentJob.GetInstance(new Guid(array[1]));
				if (!contentDeploymentJob.IsJobRunnable())
				{
					RegisterClientErrorMessage(Resources.GetString("CDJobCannotRunRunningJob"));
				}
				else
				{
					contentDeploymentJob.Run(runAsynchronously: true);
				}
				break;
			case Action.TestJob:
				contentDeploymentJob = ContentDeploymentJob.GetInstance(new Guid(array[1]));
				if (!contentDeploymentJob.IsJobRunnable())
				{
					RegisterClientErrorMessage(Resources.GetString("CDJobCannotTestRunningJob"));
				}
				else
				{
					contentDeploymentJob.Test(runAsynchronously: true);
				}
				break;
			case Action.CheckJobStatus:
				contentDeploymentJob = ContentDeploymentJob.GetInstance(new Guid(array[1]));
				contentDeploymentJob.FetchRemoteJobStatus();
				break;
			default:
				throw new ArgumentException(Resources.GetFormattedString("CDManageUIInvalidPostBackAction", eventArgument));
			}
		}
		finally
		{
			if (contentDeploymentJob != null)
			{
				contentDeploymentJob.Dispose();
				contentDeploymentJob = null;
			}
			if (contentDeploymentPath != null)
			{
				contentDeploymentPath.Dispose();
				contentDeploymentPath = null;
			}
		}
		if (!errorMessageScriptRegistered)
		{
			SPUtility.Redirect("/_admin/Deployment.aspx", (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	private void RegisterClientErrorMessage(string message)
	{
		string text = string.Format(CultureInfo.InvariantCulture, DeployUtilities.clientErrorMessageTemplate, new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(message),
			SPHttpUtility.EcmaScriptStringLiteralEncode("/_admin/Deployment.aspx")
		});
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, "DeployGridViewJavaScriptID"))
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "DeployGridViewJavaScriptID", text);
		}
		errorMessageScriptRegistered = true;
	}
}
