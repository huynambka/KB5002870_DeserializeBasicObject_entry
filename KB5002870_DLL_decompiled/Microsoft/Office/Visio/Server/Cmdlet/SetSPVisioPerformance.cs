using System;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Set", "SPVisioPerformance")]
internal sealed class SetSPVisioPerformance : SPSetCmdletBase<PerformanceInfoWrapper>
{
	private long maxDiagramSize;

	private int maxDiagramCacheAge;

	private int minDiagramCacheAge;

	private int maxRecalcDuration;

	private long maxCacheSize;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	[ValidateNotNullOrEmpty]
	public SPVisioServiceApplicationPipeBind VisioServiceApplication { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public long MaxDiagramSize
	{
		get
		{
			return maxDiagramSize;
		}
		set
		{
			maxDiagramSize = value;
		}
	}

	[Parameter(Mandatory = true)]
	public int MinDiagramCacheAge
	{
		get
		{
			return minDiagramCacheAge;
		}
		set
		{
			minDiagramCacheAge = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public int MaxDiagramCacheAge
	{
		get
		{
			return maxDiagramCacheAge;
		}
		set
		{
			maxDiagramCacheAge = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public int MaxRecalcDuration
	{
		get
		{
			return maxRecalcDuration;
		}
		set
		{
			maxRecalcDuration = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public long MaxCacheSize
	{
		get
		{
			return maxCacheSize;
		}
		set
		{
			maxCacheSize = value;
		}
	}

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	protected override void InternalValidate()
	{
		if (maxDiagramCacheAge > 34560 || maxDiagramCacheAge < 0 || maxDiagramCacheAge < minDiagramCacheAge)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMaxDiagramCacheAge")), (ErrorCategory)5, (object)MaxDiagramCacheAge);
		}
		if (minDiagramCacheAge > 34560 || minDiagramCacheAge < 0 || minDiagramCacheAge > maxDiagramCacheAge)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMinDiagramCacheAge")), (ErrorCategory)5, (object)MinDiagramCacheAge);
		}
		if (maxDiagramSize > 50 || maxDiagramSize < 1)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMaxDiagramSize")), (ErrorCategory)5, (object)MaxDiagramSize);
		}
		if (maxRecalcDuration > 120 || maxRecalcDuration < 10)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(string.Format(StringResourceManager.GetString("ServiceSettingsInvalidMaxRecalcDuration"), 10, 120)), (ErrorCategory)5, (object)MaxRecalcDuration);
		}
		if (maxCacheSize > 1024000 || maxCacheSize < 100)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMaxCacheSize")), (ErrorCategory)5, (object)MaxCacheSize);
		}
		if ((SPPersistedObject)(object)((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)VisioServiceApplication);
		}
	}

	protected override void UpdateDataObject()
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = ((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read();
		ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)visioGraphicsServiceApplication).Name).ConfigurationManager;
		configurationManager.ServiceSettings.MinDiagramCacheAge = MinDiagramCacheAge;
		configurationManager.ServiceSettings.MaxDiagramCacheAge = MaxDiagramCacheAge;
		configurationManager.ServiceSettings.MaxDiagramSize = checked(MaxDiagramSize * 1048576);
		configurationManager.ServiceSettings.MaxRecalcDuration = MaxRecalcDuration;
		configurationManager.ServiceSettings.MaxCacheSize = MaxCacheSize;
		configurationManager.SaveConfiguration();
	}
}
