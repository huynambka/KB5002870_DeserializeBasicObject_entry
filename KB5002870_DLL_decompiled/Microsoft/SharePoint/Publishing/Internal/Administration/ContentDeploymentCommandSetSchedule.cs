using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal sealed class ContentDeploymentCommandSetSchedule : CommandLineOperation
{
	private const string Name = "setcontentdeploymentjobschedule";

	private const string SampleParamEveryFiveMinutes = "every 5 minutes between 0 and 59";

	private const string SampleParamHourly = "hourly between 0 and 59";

	private const string SampleParamDaily = "daily at 15:00:00";

	private const string SampleParamWeekly = "weekly between Fri 22:00:00 and Sun 06:00:00";

	private const string SampleParamMonthly = "monthly at 15 15:00:00";

	private const string SampleParamYearly = "yearly at Jan 1 15:00:00";

	internal override string CommandName => "setcontentdeploymentjobschedule";

	internal override string HelpMessage
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, "  -{0} <name> \r\n", new object[1] { "jobname" });
			text += string.Format(CultureInfo.InvariantCulture, "  \t -{0} <schedule> \r\n\r\n ", new object[1] { "schedule" });
			text += string.Format(CultureInfo.InvariantCulture, "  \t {0}", new object[1] { Resources.GetFormattedString("CDSetScheduleParameterExamples") });
			return text + string.Format(CultureInfo.InvariantCulture, "  \r\n \r\n    \t\t  \"{0}\" \r\n    \t\t  \"{1}\" \r\n    \t\t  \"{2}\" \r\n    \t\t  \"{3}\" \r\n    \t\t  \"{4}\" \r\n    \t\t  \"{5}\" \r\n ", "every 5 minutes between 0 and 59", "hourly between 0 and 59", "daily at 15:00:00", "weekly between Fri 22:00:00 and Sun 06:00:00", "monthly at 15 15:00:00", "yearly at Jan 1 15:00:00");
		}
	}

	internal ContentDeploymentCommandSetSchedule()
	{
		CreateParameters();
	}

	internal override void CreateParameters()
	{
		base.Parameters.Add(new CommandLineParameter("jobname", isRequired: true));
		base.Parameters.Add(new CommandLineParameter("schedule", isRequired: true));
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
			ULS.SendTraceTag(896218487u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "SetSchedule for CDJob commandline operation starting for jobName: '{0}", text);
			string value = base.Parameters["schedule"].Value;
			CommonUtilities.ConfirmNotNullOrEmpty(value, "schedule");
			contentDeploymentJob = ContentDeploymentJob.GetInstance(text);
			contentDeploymentJob.TimerJobDefinition.Schedule = SPSchedule.FromString(value);
			contentDeploymentJob.IsEnabled = true;
			contentDeploymentJob.Update();
			ULS.SendTraceTag(896218488u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Run CDJob commandline operation succeeded for jobName: '{0}", text);
			outputString = Resources.GetFormattedString("CDSetScheduleSucceeded", text);
			return 0;
		}
		catch (CommandLineSyntaxException ex)
		{
			outputString = ex.Message;
			return -2;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(943289650u, ULSCat.msoulscat_CMS_ContentPropagation, ex2, "SetSchedule for CDJob commandline operation for jobName: '{0}'. Exception '{1}'", text, ex2.ToString());
			outputString = Resources.GetFormattedString("CDErrorSetScheduleFailed", text, ex2.Message);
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
