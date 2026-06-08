using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Administration;

[Guid("49C3CA1D-4CDE-45cc-827E-468B8B2621D4")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class ContentDeploymentJobDefinition : SPJobDefinition
{
	[Persisted]
	private Guid jobId = Guid.Empty;

	[Persisted]
	private string overrideSettingsXml;

	[Persisted]
	private bool deleteJobOnFailure;

	public override string DisplayName => Resources.GetFormattedString("CDTimerJobTitle", ((SPPersistedObject)this).Name);

	internal Guid JobId
	{
		get
		{
			return jobId;
		}
		set
		{
			jobId = value;
		}
	}

	internal bool DeleteJobOnFailure
	{
		get
		{
			return deleteJobOnFailure;
		}
		set
		{
			deleteJobOnFailure = value;
		}
	}

	public override string Description => Resources.GetString("ContentDeploymentJobDescription");

	public ContentDeploymentJobDefinition()
	{
	}

	internal ContentDeploymentJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
		: base(name, service, server, lockType)
	{
	}//IL_000f: Unknown result type (might be due to invalid IL or missing references)


	internal void SetJobOverrideSettings(ContentDeploymentJobOverrideSettings jobOverrideSettings)
	{
		if (jobOverrideSettings != null)
		{
			string text = CommonUtilities.SerializeObjectToXml(jobOverrideSettings);
			ULS.SendTraceTag(1664692596u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.SetJobOverrideSettings(): JobDefName: {0}, settings = {1}", ((SPPersistedObject)this).Name, text);
			overrideSettingsXml = text;
		}
		else
		{
			ULS.SendTraceTag(1664692597u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.SetJobOverrideSettings(): JobDefName: {0}, settings = NULL", ((SPPersistedObject)this).Name);
			overrideSettingsXml = null;
		}
	}

	internal ContentDeploymentJobOverrideSettings GetJobOverrideSettings()
	{
		if (string.IsNullOrEmpty(overrideSettingsXml))
		{
			ULS.SendTraceTag(1664692598u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.GetJobOverrideSettings(): JobDefName: {0}, settings = NULL", ((SPPersistedObject)this).Name);
			return null;
		}
		ULS.SendTraceTag(1664692599u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.GetJobOverrideSettings(): JobDefName: {0}, settings = {1}", ((SPPersistedObject)this).Name, overrideSettingsXml);
		return CommonUtilities.DeserializeObjectFromXml<ContentDeploymentJobOverrideSettings>(overrideSettingsXml);
	}

	public override void Update()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceWithCallStackTag(1664692600u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.Update(): Begin. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		if ((int)((SPJobDefinition)this).LockType != 0 && (int)((SPJobDefinition)this).LockType != 2)
		{
			ULS.SendTraceWithCallStackTag(896166456u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "ContentDeploymentJobDefinition.Update(): JobDefName: '{0}', Unsupported LockType: '{1}'.", ((SPPersistedObject)this).Name, ((object)((SPJobDefinition)this).LockType).ToString());
			throw new InvalidOperationException();
		}
		((SPJobDefinition)this).Update();
		ULS.SendTraceTag(1664692601u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.Update(): End. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceWithCallStackTag(1664692602u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.Execute(): Begin. JobDefName: '{0}'", ((SPPersistedObject)this).Name);
		ContentDeploymentJob contentDeploymentJob = null;
		try
		{
			contentDeploymentJob = ContentDeploymentJob.GetInstance(JobId);
			contentDeploymentJob.OverrideSettings = GetJobOverrideSettings();
			contentDeploymentJob.InternalRun(runAsynchronously: false, ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id);
		}
		catch (Exception ex)
		{
			ULSEvent.eventCmsCDJobFailed_s.Send(ex.ToString());
			ULS.SendTraceWithCallStackTag(1664692784u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentJobDefinition.Execute(): JobDefName: '{0}' -- caught exception : '{1}'.", ((SPPersistedObject)this).Name, ex.ToString());
			throw;
		}
		finally
		{
			if (contentDeploymentJob != null && contentDeploymentJob.LastStatus != ContentDeploymentJobStatus.Success && contentDeploymentJob.JobType != ContentDeploymentJobType.RemoteImport && DeleteJobOnFailure)
			{
				((SPPersistedObject)this).Delete();
			}
			if (contentDeploymentJob != null)
			{
				if (contentDeploymentJob.Path != null)
				{
					if (contentDeploymentJob.Path.QuickDeployJob != null)
					{
						contentDeploymentJob.Path.QuickDeployJob.Dispose();
					}
					contentDeploymentJob.Path.Dispose();
				}
				if (contentDeploymentJob.LastReport != null)
				{
					contentDeploymentJob.LastReport.Dispose();
				}
				contentDeploymentJob.Dispose();
				contentDeploymentJob = null;
			}
		}
		ULS.SendTraceWithCallStackTag(1664692785u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobDefinition.Execute(): End. JobDefName: '{0}'", ((SPPersistedObject)this).Name);
	}
}
