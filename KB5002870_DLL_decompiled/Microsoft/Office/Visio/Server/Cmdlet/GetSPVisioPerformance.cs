using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Get", "SPVisioPerformance")]
internal sealed class GetSPVisioPerformance : SPGetCmdletBase<PerformanceInfoWrapper>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	[ValidateNotNullOrEmpty]
	public SPVisioServiceApplicationPipeBind VisioServiceApplication { get; set; }

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	protected override void InternalValidate()
	{
		if ((SPPersistedObject)(object)((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)VisioServiceApplication);
		}
	}

	protected override IEnumerable<PerformanceInfoWrapper> RetrieveDataObjects()
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = ((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read();
		List<PerformanceInfoWrapper> list = new List<PerformanceInfoWrapper>();
		ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)visioGraphicsServiceApplication).Name).ConfigurationManager;
		list.Add(new PerformanceInfoWrapper(configurationManager.ServiceSettings.MaxDiagramSize, configurationManager.ServiceSettings.MinDiagramCacheAge, configurationManager.ServiceSettings.MaxDiagramCacheAge, configurationManager.ServiceSettings.MaxRecalcDuration, configurationManager.ServiceSettings.MaxCacheSize));
		return list;
	}
}
