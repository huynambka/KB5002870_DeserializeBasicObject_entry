using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.DocumentManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocumentManagementFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		ULS.SendTraceTag(845380194u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentManagement FeatureUpgrading: start");
		if (upgradeActionName == "AddTemplateTimerJob")
		{
			ULS.SendTraceTag(1832284267u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentManagement Upgrade AddTemplateTimerJob");
			SPWebApplication webApplication = properties.UserCodeSite.WebApplication;
			DocumentSetTemplateUpdateJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<DocumentSetTemplateUpdateJobDefinition>(DocumentSetTemplateUpdateJobDefinition.DefaultTimerJobName);
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<DocumentSetTemplateUpdateJobDefinition>(DocumentSetTemplateUpdateJobDefinition.DocumentSetTemplateUpdateWorkItemGuid.ToString());
			}
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				try
				{
					DocumentSetTemplateUpdateJobDefinition documentSetTemplateUpdateJobDefinition = new DocumentSetTemplateUpdateJobDefinition(webApplication);
					SPHourlySchedule val = new SPHourlySchedule();
					val.BeginMinute = 0;
					val.EndMinute = 59;
					((SPJobDefinition)documentSetTemplateUpdateJobDefinition).Schedule = (SPSchedule)(object)val;
					((SPPersistedObject)documentSetTemplateUpdateJobDefinition).Update();
					ULS.SendTraceTag(1832284268u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentManagement Upgrade AddTemplateTimerJob Succeeded");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1832284269u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentManagement Upgrade AddTemplateTimerJob Failed: " + ex.Message);
					throw;
				}
			}
		}
		ULS.SendTraceTag(1832284270u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentManagement FeatureUpgrading: stop");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		ULS.SendTraceTag(1832284271u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSetMetadataSync FeatureActivated: start");
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null || val is SPAdministrationWebApplication)
		{
			return;
		}
		try
		{
			SPSchedule schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
			DocumentSetTemplateUpdateJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val.JobDefinitions).GetValue<DocumentSetTemplateUpdateJobDefinition>(DocumentSetTemplateUpdateJobDefinition.DefaultTimerJobName);
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val.JobDefinitions).GetValue<DocumentSetTemplateUpdateJobDefinition>(DocumentSetTemplateUpdateJobDefinition.DocumentSetTemplateUpdateWorkItemGuid.ToString());
			}
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				DocumentSetTemplateUpdateJobDefinition documentSetTemplateUpdateJobDefinition = new DocumentSetTemplateUpdateJobDefinition(val);
				SPHourlySchedule val2 = new SPHourlySchedule();
				val2.BeginMinute = 0;
				val2.EndMinute = 59;
				((SPJobDefinition)documentSetTemplateUpdateJobDefinition).Schedule = (SPSchedule)(object)val2;
				((SPPersistedObject)documentSetTemplateUpdateJobDefinition).Update();
				ULS.SendTraceTag(845380195u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSetTemplateUpdateJobDefinition FeatureActivated: job added.");
			}
			else
			{
				ULS.SendTraceTag(1832284272u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSetTemplateUpdateJobDefinition FeatureActivated: existing job defintion.");
			}
			DocumentSetMetadataSyncJobDefinition value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val.JobDefinitions).GetValue<DocumentSetMetadataSyncJobDefinition>(DocumentSetMetadataSyncJobDefinition.DefaultTimerJobName);
			if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
			{
				value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val.JobDefinitions).GetValue<DocumentSetMetadataSyncJobDefinition>(DocumentSetMetadataSyncJobDefinition.DocumentSetMetadataSyncWorkItemGuid.ToString());
			}
			if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
			{
				DocumentSetMetadataSyncJobDefinition documentSetMetadataSyncJobDefinition = new DocumentSetMetadataSyncJobDefinition(val);
				((SPJobDefinition)documentSetMetadataSyncJobDefinition).Schedule = schedule;
				((SPPersistedObject)documentSetMetadataSyncJobDefinition).Update();
			}
			else
			{
				ULS.SendTraceTag(1832284273u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSetMetadataSync FeatureActivated: existing job defintion.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(845380196u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSetMetadataSync FeatureActivated: throws exception: {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
			throw;
		}
		try
		{
			DocIdWorkItemJobDefinition.Register(val);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(845706297u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSetMetadataSync FeatureActivated/DocId-Workitem: throws exception: {0}. Stacktrace: {1}.", ex2.Message, ex2.StackTrace);
			throw;
		}
		try
		{
			DocIdEnableWorkItemJobDefinition.Register(val);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(926446195u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSetMetadataSync FeatureActivated/DocId-EnableWorkitem: throws exception: {0}. Stacktrace: {1}.", ex3.Message, ex3.StackTrace);
			throw;
		}
		ULS.SendTraceTag(845380197u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSetMetadataSync FeatureActivated: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(845380198u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSetMetadataSync FeatureDeactivating: start");
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null || val is SPAdministrationWebApplication)
		{
			return;
		}
		try
		{
			DocumentSetMetadataSyncJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val.JobDefinitions).GetValue<DocumentSetMetadataSyncJobDefinition>(DocumentSetMetadataSyncJobDefinition.DefaultTimerJobName);
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val.JobDefinitions).GetValue<DocumentSetMetadataSyncJobDefinition>(DocumentSetMetadataSyncJobDefinition.DocumentSetMetadataSyncWorkItemGuid.ToString());
			}
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				((SPPersistedObject)value).Delete();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(845380199u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSetMetadataSync FeatureDeactivating: throws exception: {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
			throw;
		}
		ULS.SendTraceTag(845380200u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSetMetadataSync FeatureDeactivating: end");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
