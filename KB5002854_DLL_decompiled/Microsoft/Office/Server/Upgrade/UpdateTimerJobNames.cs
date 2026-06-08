using System;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[TargetSchemaVersion("14.0.2.0")]
internal sealed class UpdateTimerJobNames : FarmAction
{
	public override string Description => "Update timer job names";

	public override void Upgrade()
	{
		RenameOfficeServerServiceJob<ApplicationServerAdministrationServiceJob>(string.Empty, "job-application-server-admin-service");
		RenameOfficeServerServiceJob<ApplicationServerJob>(string.Empty, "job-application-server");
		RenameOfficeServerServiceJob<LicensingConversionJob>(string.Empty, "job-licensingconversion");
		RenameOfficeServerServiceJob<LicensingJob>(string.Empty, "job-licensing");
		RenameOfficeServerServiceJob<StaticSqmDataCollectionJob>(string.Empty, "job-static-ceip");
	}

	private void RenameOfficeServerServiceJob<T>(string oldName, string newName) where T : SPJobDefinition
	{
		Type typeFromHandle = typeof(T);
		((SPAction)this).Log.InfoTag(2467490u, "Retrieving the farm level job of type '" + typeFromHandle.Name + "'");
		T val = default(T);
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<OfficeServerService>();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			val = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<T>(oldName);
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
		{
			((SPAction)this).Log.InfoTag(2467491u, "The job of type '" + typeFromHandle.Name + "' does not exist.  Skipping");
			return;
		}
		((SPAction)this).Log.InfoTag(2467520u, "Updating the job of type '" + typeFromHandle.Name + "'");
		((SPPersistedObject)val).Name = newName;
		((SPPersistedObject)val/*cast due to .constrained prefix*/).Update();
		((SPAction)this).Log.InfoTag(2467521u, "Successfully updated the job of type '" + typeFromHandle.Name + "'");
	}
}
