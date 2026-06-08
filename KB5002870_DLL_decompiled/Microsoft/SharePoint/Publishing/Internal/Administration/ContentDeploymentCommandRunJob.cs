using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal sealed class ContentDeploymentCommandRunJob : CommandLineOperation
{
	private const string Name = "runcontentdeploymentjob";

	internal override string CommandName => "runcontentdeploymentjob";

	internal override string HelpMessage
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, "  -{0} <name> \r\n", new object[1] { "jobname" });
			text += string.Format(CultureInfo.InvariantCulture, "  \t [-{0} yes|no] \r\n", new object[1] { "wait" });
			text += string.Format(CultureInfo.InvariantCulture, "  \t [-{0} <datetime>] \r\n\r\n", new object[1] { "deploysincetime" });
			return text + string.Format(CultureInfo.InvariantCulture, "  \t {0}", new object[1] { Resources.GetFormattedString("CDRunJobHelpText") });
		}
	}

	internal ContentDeploymentCommandRunJob()
	{
		CreateParameters();
	}

	internal override void CreateParameters()
	{
		base.Parameters.Add(new CommandLineParameter("jobname", isRequired: true));
		base.Parameters.Add(new CommandLineParameter("wait", isRequired: false, "yes"));
		base.Parameters.Add(new CommandLineParameter("deploysincetime", isRequired: false));
	}

	internal override int Run(out string outputString)
	{
		string text = null;
		ContentDeploymentJob contentDeploymentJob = null;
		try
		{
			Validate();
			text = base.Parameters["jobname"].Value;
			CommonUtilities.ConfirmNotNullOrEmpty(text, "jobname");
			ULS.SendTraceTag(896218484u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Run CDJob commandline operation starting for jobName: '{0}", text);
			bool flag = false;
			string value = base.Parameters["wait"].Value;
			if (string.Compare(value, "yes", StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = true;
			}
			string value2 = base.Parameters["deploysincetime"].Value;
			DateTime deploySinceTime = DateTime.MinValue;
			if (!string.IsNullOrEmpty(value2))
			{
				deploySinceTime = DateTime.Parse(value2, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
			}
			contentDeploymentJob = ContentDeploymentJob.GetInstance(text);
			contentDeploymentJob.Run(!flag, deploySinceTime);
			ULS.SendTraceTag(896218485u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Run CDJob commandline operation succeeded for jobName: '{0}", text);
			if (flag)
			{
				outputString = Resources.GetFormattedString("CDRunJobCommandSucceeded", text);
			}
			else
			{
				outputString = Resources.GetFormattedString("CDRunJobCommandStarted", text);
			}
			return 0;
		}
		catch (CommandLineSyntaxException ex)
		{
			outputString = ex.Message;
			return -2;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(943289649u, ULSCat.msoulscat_CMS_ContentPropagation, ex2, "Run CDJob commandline operation failed for jobName: '{0}'. Exception '{1}'", text, ex2.ToString());
			if (contentDeploymentJob != null)
			{
				outputString = Resources.GetFormattedString("CDErrorRunJobFailedWithStatusMessage", text, contentDeploymentJob.LastStatusMessage, ex2.Message);
			}
			else
			{
				outputString = Resources.GetFormattedString("CDErrorRunJobFailed", text, ex2.Message);
			}
			return -1;
		}
		finally
		{
			if (contentDeploymentJob != null)
			{
				contentDeploymentJob.Dispose();
				contentDeploymentJob = null;
			}
		}
	}
}
