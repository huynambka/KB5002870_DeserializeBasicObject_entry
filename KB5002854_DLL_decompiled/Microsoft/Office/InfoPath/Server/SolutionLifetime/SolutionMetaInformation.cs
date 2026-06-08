using System;
using System.IO;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class SolutionMetaInformation
{
	private string _name;

	private SolutionIdentity _solutionId;

	private string _fileTag;

	private ClientVersion _minimalClientToOpen;

	private ClrVersion _clrVersion;

	private bool _isWorkflow;

	internal string Name => _name;

	internal SolutionIdentity SolutionId => _solutionId;

	internal string FileTag => _fileTag;

	internal virtual SolutionDeploymentModel DeploymentModel => SolutionDeploymentModel.None;

	internal virtual bool GloballyAvailable => false;

	internal ClientVersion MinimalClientToOpen => _minimalClientToOpen;

	internal ClrVersion ClrVersion => _clrVersion;

	internal bool IsWorkflow => _isWorkflow;

	internal SolutionMetaInformation(SPFile file, SolutionIdentity solutionId)
		: this(file)
	{
		_solutionId = solutionId;
	}

	protected SolutionMetaInformation(SPFile file)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		SolutionMetaInformation solutionMetaInformation = this;
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			CodeToRunElevated val = null;
			_solutionId = SolutionIdentity.CreateIWDeployed(file);
			_fileTag = NonAdminSolution.GetFileTag(file);
			Stream stream = null;
			bool runWithElevatedPrivileges = false;
			try
			{
				stream = file.OpenBinaryStream();
			}
			catch (FileNotFoundException)
			{
				Monitoring.LogEventTag(1831954489u, MonitoringEvent.IpfsMissingAdminForm, UrlUtils.GetAbsoluteUrl(file.Web.Site.Url, file.ServerRelativeUrl));
			}
			catch (SPException)
			{
			}
			catch (UnauthorizedAccessException)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_001a: Unknown result type (might be due to invalid IL or missing references)
						//IL_0020: Expected O, but got Unknown
						SPSite val2 = new SPSite(file.ParentFolder.ParentWeb.Url);
						try
						{
							SPWeb val3 = val2.OpenWeb();
							try
							{
								SPFile file2 = val3.GetFile(file.ServerRelativeUrl);
								solutionMetaInformation.InitFromSolutionStream(file2.OpenBinaryStream(), file.Name);
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
							runWithElevatedPrivileges = true;
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			if (!runWithElevatedPrivileges && stream != null)
			{
				InitFromSolutionStream(stream, file.Name);
			}
		}
	}

	protected void InitFromSolutionStream(Stream solutionStream, string fileName)
	{
		try
		{
			SolutionInformation solutionInformation = null;
			using (solutionStream)
			{
				SolutionCabinet solutionCabinet = new SolutionCabinet(solutionStream);
				solutionInformation = FormTemplate.AnalyzeXsnForInformation(solutionCabinet, fileName);
			}
			_name = solutionInformation.Name.ToString();
			_clrVersion = solutionInformation.ClrVersion;
			_minimalClientToOpen = solutionInformation.MinimalClientToOpen;
			_isWorkflow = solutionInformation.IsWorkflowForm;
		}
		catch (InfoPathException)
		{
			_name = null;
			_minimalClientToOpen = ClientVersion.InfoPathCurrent;
			_clrVersion = ClrVersion.None;
		}
	}

	protected SolutionMetaInformation(FormTemplate formTemplate)
	{
		FormTemplate.TemplateInformation latestVersion = formTemplate.GetLatestVersion();
		_name = formTemplate.FormId;
		_solutionId = SolutionIdentity.CreateAdminDeployed(formTemplate, latestVersion.Version);
		if (uint.TryParse(formTemplate.GetProperty("ClrVersion"), out var result) && result < 4)
		{
			_clrVersion = (ClrVersion)result;
		}
		_minimalClientToOpen = ClientVersion.InfoPathCurrent;
		_isWorkflow = formTemplate.WorkflowEnabled;
	}
}
