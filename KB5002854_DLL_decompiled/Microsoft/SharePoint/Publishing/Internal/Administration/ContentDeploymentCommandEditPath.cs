using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal sealed class ContentDeploymentCommandEditPath : CommandLineOperation
{
	private const string Name = "editcontentdeploymentpath";

	internal override string CommandName => "editcontentdeploymentpath";

	internal override string HelpMessage
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, "  -{0} <{1}> \r\n", new object[2]
			{
				"pathname",
				Resources.GetFormattedString("CDEditPathHelpPathNameParam")
			});
			text += string.Format(CultureInfo.InvariantCulture, "  \t [-{0} {1}|{2}|{3}] \r\n", "keeptemporaryfiles", TemporaryFilesOption.Never.ToString(), TemporaryFilesOption.Always.ToString(), TemporaryFilesOption.Failure.ToString());
			text += string.Format(CultureInfo.InvariantCulture, "  \t [-{0} {1}|{2}] \r\n", new object[3] { "enableeventreceivers", "yes", "no" });
			return text + string.Format(CultureInfo.InvariantCulture, "  \t [-{0} {1}|{2}] \r\n", new object[3] { "enablecompression", "yes", "no" });
		}
	}

	internal ContentDeploymentCommandEditPath()
	{
		CreateParameters();
	}

	internal override void CreateParameters()
	{
		base.Parameters.Add(new CommandLineParameter("pathname", isRequired: true));
		base.Parameters.Add(new CommandLineParameter("keeptemporaryfiles", isRequired: false, TemporaryFilesOption.Never.ToString(), new KeepTemporaryFilesParameterValidator(), DeploymentCommandsHandler.OutOfRangeHelpMessage("keeptemporaryfiles")));
		base.Parameters.Add(new CommandLineParameter("enableeventreceivers", isRequired: false, "no", new EnableEventReceiversParameterValidator(), DeploymentCommandsHandler.OutOfRangeHelpMessage("enableeventreceivers")));
		base.Parameters.Add(new CommandLineParameter("enablecompression", isRequired: false, "yes", new EnableCompressionParameterValidator(), DeploymentCommandsHandler.OutOfRangeHelpMessage("enablecompression")));
	}

	internal override int Run(out string outputString)
	{
		string text = null;
		ContentDeploymentPath contentDeploymentPath = null;
		try
		{
			Validate();
			text = base.Parameters["pathname"].Value;
			CommonUtilities.ConfirmNotNullOrEmpty(text, "pathname");
			ULS.SendTraceTag(913273976u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "EditContentDeploymentPath commandline operation starting for pathName: '{0}", text);
			contentDeploymentPath = ContentDeploymentPath.GetInstance(text);
			CommonUtilities.ConfirmNotNull(contentDeploymentPath, "path");
			foreach (CommandLineParameter value in base.Parameters.Values)
			{
				if (!value.UserTypedIn)
				{
					continue;
				}
				switch (value.Name)
				{
				case "keeptemporaryfiles":
					contentDeploymentPath.KeepTemporaryFiles = (TemporaryFilesOption)Enum.Parse(typeof(TemporaryFilesOption), value.Value.Trim(), ignoreCase: true);
					break;
				case "enableeventreceivers":
					if (string.Compare(value.Value.Trim(), "yes", StringComparison.OrdinalIgnoreCase) == 0)
					{
						contentDeploymentPath.EnableEventReceivers = true;
					}
					else if (string.Compare(value.Value.Trim(), "no", StringComparison.OrdinalIgnoreCase) == 0)
					{
						contentDeploymentPath.EnableEventReceivers = false;
					}
					break;
				case "enablecompression":
					if (string.Compare(value.Value.Trim(), "yes", StringComparison.OrdinalIgnoreCase) == 0)
					{
						contentDeploymentPath.EnableCompression = true;
					}
					else if (string.Compare(value.Value.Trim(), "no", StringComparison.OrdinalIgnoreCase) == 0)
					{
						contentDeploymentPath.EnableCompression = false;
					}
					break;
				}
			}
			contentDeploymentPath.Update();
			ULS.SendTraceTag(913273977u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "EditContentDeploymentPath commandline operation succeeded for pathName: '{0}", text);
			outputString = Resources.GetFormattedString("CDEditPathSucceeded", text);
			return 0;
		}
		catch (CommandLineSyntaxException ex)
		{
			outputString = ex.Message;
			return -2;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(943289651u, ULSCat.msoulscat_CMS_ContentPropagation, ex2, "EditContentDeploymentPath commandline operation failed for pathName: '{0}'. Exception '{1}'", text, ex2.ToString());
			outputString = Resources.GetFormattedString("CDEditPathFailed", text, ex2.Message);
			return -1;
		}
	}
}
