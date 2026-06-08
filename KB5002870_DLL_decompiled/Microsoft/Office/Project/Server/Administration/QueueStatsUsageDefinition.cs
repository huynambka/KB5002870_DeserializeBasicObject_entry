using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("D65849A9-8515-41df-B566-D4D6203AA29F")]
public sealed class QueueStatsUsageDefinition : SPUsageProvider
{
	public const string PROVIDER_NAME = "ProjectServer_QueueStatsUsage";

	private const string SiteCollectionId = "SiteCollectionId";

	private const string JobId = "JobId";

	private const string JobTypeId = "JobTypeId";

	private const string CreationDate = "CreationDate";

	private const string WaitTime = "WaitTime";

	private const string ProcessingTime = "ProcessingTime";

	private const string TotalTime = "TotalTime";

	private const string CompletionState = "CompletionState";

	private const string QueueCorrelationId = "QueueCorrelationId";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "ProjectServer_QueueStatsUsage";

	public override string Description => PrjAdminResourceManager.GetLocalizedString("queue_stats_usage_description");

	public override Type UsageEntryType => typeof(QueueStatsUsageEntry);

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("SiteCollectionId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("JobTypeId", SqlDbType.Int));
				list.Add(new SPColumnDefinition("JobId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("CreationDate", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("WaitTime", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ProcessingTime", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("TotalTime", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CompletionState", SqlDbType.Int));
				list.Add(new SPColumnDefinition("QueueCorrelationId", SqlDbType.UniqueIdentifier));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public static QueueStatsUsageDefinition Local => SPUsageDefinition.GetLocal<QueueStatsUsageDefinition>();

	public QueueStatsUsageDefinition()
	{
	}

	public QueueStatsUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public static string SiteCollectionIdColName()
	{
		return "SiteCollectionId";
	}

	public static string JobIdColName()
	{
		return "JobId";
	}

	public static string JobTypeIdColName()
	{
		return "JobTypeId";
	}

	public static string CreationDateColName()
	{
		return "CreationDate";
	}

	public static string WaitTimeColName()
	{
		return "WaitTime";
	}

	public static string ProcessingTimeColName()
	{
		return "ProcessingTime";
	}

	public static string TotalTimeColName()
	{
		return "TotalTime";
	}

	public static string CompletionStateColName()
	{
		return "CompletionState";
	}

	public static string QueueCorrelationIdColName()
	{
		return "QueueCorrelationId";
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return (SPUsageEntry)(object)new QueueStatsUsageEntry(value);
	}

	public static bool Register()
	{
		try
		{
			ULS.SendTraceTag(1048917u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Enabling QueueStatsUsageDefinition");
			QueueStatsUsageDefinition local = Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !((SPUsageDefinition)local).Enabled)
			{
				((SPUsageDefinition)local).Enabled = true;
				((SPPersistedObject)local).Update();
				ULS.SendTraceTag(1048918u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "QueueStatsUsageDefinition succesfully enabled");
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1089736u, ULSCat.msoulscat_PS_ProjectOperations, ex, "QueueStatsUsageDefinition Register failed");
		}
		ULS.SendTraceTag(1048919u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Enabling QueueStatsUsageDefinition failed");
		return false;
	}

	public static bool Unregister()
	{
		try
		{
			ULS.SendTraceTag(1048920u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Disabling QueueStatsUsageDefinition");
			QueueStatsUsageDefinition local = Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPUsageDefinition)local).Enabled)
			{
				((SPUsageDefinition)local).Enabled = false;
				((SPPersistedObject)local).Update();
				((SPPersistedObject)local).Delete();
				ULS.SendTraceTag(1048921u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "QueueStatsUsageDefinition succesfully disabled");
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1089737u, ULSCat.msoulscat_PS_ProjectOperations, ex, "QueueStatsUsageDefinition Unregister failed");
		}
		ULS.SendTraceTag(1048922u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Disabling QueueStatsUsageDefinition failed");
		return false;
	}
}
