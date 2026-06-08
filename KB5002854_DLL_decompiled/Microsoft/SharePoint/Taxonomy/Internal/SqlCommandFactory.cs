using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SqlCommandFactory
{
	private class EngagementLogInfo
	{
		internal string EngagementName;

		internal Guid SubscriptionId;

		internal string User;
	}

	private enum ObjectType
	{
		None,
		Term,
		TermSet
	}

	private class ObjectContext
	{
		internal ObjectType CurrentObjectType { get; set; }

		internal int ObjectId { get; set; }

		internal ObjectContext()
		{
			ResetContext();
		}

		internal void ResetContext()
		{
			CurrentObjectType = ObjectType.None;
			ObjectId = 0;
		}
	}

	private const int DefaultBatchSize = 32000;

	private const string CommandPrefix = "EXEC @retVal=";

	private const string CommandSuffix = "IF (@@ERROR<>0 OR @retVal<>0)  RETURN";

	private const string BatchPrefix = "DECLARE @retVal int \n";

	private TaxonomyDatabaseAdapterBase databaseAdapter;

	private Guid partitionId = Guid.Empty;

	private StringBuilder commandBuilder;

	private List<SqlParameter> parameters;

	private int batchSize;

	private ObjectContext objectContext;

	private bool addSessionPermissionChangesToLog = true;

	private List<EngagementLogInfo> engagementLogQueue = new List<EngagementLogInfo>();

	internal string CurrentBatch => commandBuilder.ToString();

	internal bool IsBatchFull => commandBuilder.Length >= batchSize;

	private List<SqlParameter> Parameters
	{
		get
		{
			if (parameters == null)
			{
				parameters = new List<SqlParameter>();
			}
			return parameters;
		}
	}

	private int CurrentTermId
	{
		get
		{
			if (objectContext != null && objectContext.CurrentObjectType == ObjectType.Term)
			{
				return objectContext.ObjectId;
			}
			return 0;
		}
	}

	internal SqlCommandFactory(TaxonomyDatabaseAdapterBase databaseAdapter, Guid resolvedPartitionId)
	{
		this.databaseAdapter = databaseAdapter;
		partitionId = resolvedPartitionId;
		commandBuilder = new StringBuilder();
		commandBuilder.AppendLine("DECLARE @retVal int \n");
		batchSize = 32000;
		objectContext = new ObjectContext();
	}

	internal static Guid ParseRawPartitionId(string xmlData)
	{
		using (StringReader input = new StringReader(xmlData))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			using XmlTextReader xmlReader = xmlTextReader;
			using XmlDataReader xmlDataReader = new XmlDataReader(xmlReader);
			while (xmlDataReader.Read())
			{
				if (xmlDataReader.LocalName.Equals("Partition"))
				{
					return xmlDataReader.TryGetGuid("Id", Guid.Empty);
				}
			}
		}
		throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
	}

	internal bool Process(XmlDataReader dataReader, bool isRestrictedWrite, ITaxonomyDatabaseMapperContext databaseMapperContext)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		bool flag = true;
		if (dataReader.LocalName.Equals("T", StringComparison.OrdinalIgnoreCase))
		{
			objectContext.ResetContext();
			ProcessTerm(dataReader, isRestrictedWrite);
		}
		else if (dataReader.LocalName.Equals("TM", StringComparison.OrdinalIgnoreCase))
		{
			ProcessTermSetMembership(dataReader, isRestrictedWrite);
		}
		else if (dataReader.LocalName.Equals("TL", StringComparison.OrdinalIgnoreCase))
		{
			ProcessTermLabel(dataReader, isRestrictedWrite);
		}
		else if (dataReader.LocalName.Equals("TD", StringComparison.OrdinalIgnoreCase))
		{
			ProcessTermDescription(dataReader);
		}
		else if (dataReader.LocalName.Equals("TP", StringComparison.OrdinalIgnoreCase))
		{
			ProcessTermProperty(dataReader);
		}
		else if (dataReader.LocalName.Equals("L", StringComparison.OrdinalIgnoreCase))
		{
			objectContext.ResetContext();
			ProcessLanguage(dataReader);
		}
		else if (dataReader.LocalName.Equals("G", StringComparison.OrdinalIgnoreCase))
		{
			objectContext.ResetContext();
			ProcessGroup(dataReader);
		}
		else if (dataReader.LocalName.Equals("TS", StringComparison.OrdinalIgnoreCase))
		{
			objectContext.ResetContext();
			ProcessTermSet(dataReader);
		}
		else if (dataReader.LocalName.Equals("P"))
		{
			objectContext.ResetContext();
			ProcessPermissions(dataReader);
		}
		else if (dataReader.LocalName.Equals("Partition"))
		{
			objectContext.ResetContext();
			Guid rawPartitionId = dataReader.TryGetGuid("Id", Guid.Empty);
			Guid guid = databaseMapperContext.ResolvePartitionId(rawPartitionId);
			if (partitionId != guid)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
			}
		}
		else
		{
			ULS.SendTraceTag(1868986232u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Non-command node in the XML is skipped: {0}", dataReader.LocalName);
			flag = false;
		}
		if (flag)
		{
			commandBuilder.AppendLine("IF (@@ERROR<>0 OR @retVal<>0)  RETURN");
		}
		return flag;
	}

	internal void ProcessLanguage(XmlDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
			SqlDefinition.AddLanguage.CreateCommand(databaseAdapter, commandBuilder, partitionId, dataReader.GetInt("a59"), dataReader.TryGetBoolean("a58", defaultValue: false));
			break;
		case CommandAction.Edit:
			SqlDefinition.SetDefaultLanguage.CreateCommand(databaseAdapter, commandBuilder, partitionId, dataReader.GetInt("a59"));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteLanguage.CreateCommand(databaseAdapter, commandBuilder, partitionId, dataReader.GetInt("a59"));
			break;
		default:
			ULS.SendTraceTag(1868986467u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid language action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ProcessGroup(XmlDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
			SqlDefinition.CreateGroup.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, dataReader.GetGuid("a9"), dataReader.GetString("a12"), dataReader.TryGetString("a11", null), (GroupType)dataReader.TryGetInt("a15", 0), dataReader.GetInt("a6"));
			AddToEngagementLogQueue("TaxonomyOMCreateGroup", partitionId, null);
			break;
		case CommandAction.Edit:
			SqlDefinition.UpdateGroup.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, dataReader.GetInt("a6"), dataReader.GetString("a12"), dataReader.TryGetString("a11", null), dataReader.TryGetDateTime("a8", SqlDefinition.UpdateGroup.DefaultValue.LastModifiedTime));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteGroup.CreateCommand(databaseAdapter, commandBuilder, partitionId, dataReader.GetInt("a6"), dataReader.TryGetDateTime("a8", SqlDefinition.DeleteGroup.DefaultValue.LastModifiedTime));
			AddToEngagementLogQueue("TaxonomyOMDeleteGroup", partitionId, null);
			break;
		default:
			ULS.SendTraceTag(1868986468u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid group action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ProcessPermissions(XmlDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
			SqlDefinition.CreatePermission.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, dataReader.GetInt("a1"), dataReader.GetString("a2"), dataReader.GetString("a3"), Convert.ToUInt64(dataReader.GetString("a4"), 10), addSessionPermissionChangesToLog);
			break;
		case CommandAction.Edit:
			SqlDefinition.UpdatePermission.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, dataReader.GetInt("a1"), dataReader.GetString("a2"), dataReader.GetString("a3"), Convert.ToUInt64(dataReader.GetString("a4"), 10), addSessionPermissionChangesToLog);
			break;
		case CommandAction.Delete:
			SqlDefinition.DeletePermission.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, dataReader.GetInt("a1"), dataReader.GetString("a2"), addSessionPermissionChangesToLog);
			break;
		default:
			ULS.SendTraceTag(1987077732u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid permission action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
		if (addSessionPermissionChangesToLog)
		{
			addSessionPermissionChangesToLog = false;
		}
	}

	internal void ProcessTermSet(XmlDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		int num = dataReader.GetInt("a6");
		objectContext.ObjectId = num;
		objectContext.CurrentObjectType = ObjectType.TermSet;
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
		case CommandAction.Copy:
		{
			string text = dataReader.GetString("a14");
			SqlDefinition.CreateTermSet.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, dataReader.GetGuid("a9"), dataReader.GetString("a12"), dataReader.TryGetString("a11", null), text, dataReader.TryGetString("a67", null), (TermSetType)dataReader.TryGetInt("a15", 0), dataReader.TryGetBoolean("a16", defaultValue: false), dataReader.TryGetBoolean("a17", defaultValue: false), dataReader.TryGetString("a18", null), dataReader.TryGetString("a68", null), dataReader.GetInt("a1"), dataReader.GetInt("a6"), dataReader.TryGetInt("a10", 0));
			AddToEngagementLogQueue("TaxonomyOMCreateTermSet", partitionId, text);
			break;
		}
		case CommandAction.Edit:
		case CommandAction.Move:
			SqlDefinition.UpdateTermSet.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, num, dataReader.GetString("a12"), dataReader.TryGetString("a11", null), dataReader.GetString("a14"), dataReader.TryGetString("a67", null), dataReader.TryGetBoolean("a16", defaultValue: false), dataReader.TryGetBoolean("a17", defaultValue: false), dataReader.TryGetString("a18", null), dataReader.TryGetString("a68", null), dataReader.TryGetDateTime("a8", SqlDefinition.UpdateTermSet.DefaultValue.LastModifiedTime), dataReader.GetInt("a1"));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteTermSet.CreateCommand(databaseAdapter, commandBuilder, partitionId, num, dataReader.TryGetDateTime("a8", SqlDefinition.DeleteTermSet.DefaultValue.LastModifiedTime));
			AddToEngagementLogQueue("TaxonomyOMDeleteTermSetAndChildren", partitionId, null);
			break;
		default:
			ULS.SendTraceTag(1868986469u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid term set action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ProcessTerm(XmlDataReader dataReader, bool isRestrictedWrite)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		int num = dataReader.GetInt("a6");
		objectContext.ObjectId = num;
		objectContext.CurrentObjectType = ObjectType.Term;
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
		case CommandAction.Copy:
		{
			string text = dataReader.GetString("a14");
			SqlDefinition.CreateTerm.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, dataReader.GetGuid("a9"), text, dataReader.TryGetInt("a20", 0), dataReader.TryGetBoolean("a21", defaultValue: false), num, dataReader.GetInt("a24"), dataReader.TryGetInt("a25", 0), dataReader.GetBoolean("a17"), dataReader.GetString("a67"), dataReader.TryGetInt("a10", 0), isRestrictedWrite, dataReader.TryGetInt("a74", 0), dataReader.TryGetInt("a33", 0), dataReader.TryGetString("a32", null));
			AddToEngagementLogQueue("TaxonomyOMCreateTerm", partitionId, text);
			break;
		}
		case CommandAction.Edit:
			SqlDefinition.UpdateTerm.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, num, dataReader.GetString("a14"), dataReader.TryGetInt("a20", 0), dataReader.TryGetBoolean("a21", defaultValue: false), dataReader.TryGetDateTime("a8", SqlDefinition.UpdateTerm.DefaultValue.LastModifiedTime), dataReader.TryGetBoolean("a27", defaultValue: false), dataReader.TryGetBoolean("a30", defaultValue: true), dataReader.TryGetString("a55", null));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteTerm.CreateCommand(databaseAdapter, commandBuilder, partitionId, dataReader.GetInt("a6"), dataReader.GetInt("a24"));
			AddToEngagementLogQueue("TaxonomyOMDeleteTermAndChildren", partitionId, null);
			break;
		case CommandAction.Merge:
			SqlDefinition.MergeTerm.CreateCommand(databaseAdapter, commandBuilder, partitionId, dataReader.GetInt("a6"), dataReader.GetInt("a28"), dataReader.TryGetDateTime("a8", SqlDefinition.MergeTerm.DefaultValue.NoDefaultTime), dataReader.TryGetDateTime("a29", SqlDefinition.MergeTerm.DefaultValue.NoDefaultTime));
			AddToEngagementLogQueue("TaxonomyOMMergeTerm", partitionId, null);
			break;
		default:
			ULS.SendTraceTag(1868986471u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid term action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ProcessTermSetMembership(XmlDataReader dataReader, bool isRestrictedWrite)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		int currentTermId = CurrentTermId;
		if (currentTermId == 0)
		{
			ULS.SendTraceTag(825505900u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Term was not found for the TermSet membership operation.");
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
			SqlDefinition.AddTermSetMembership.CreateCommand(databaseAdapter, commandBuilder, partitionId, dataReader.GetInt("a24"), currentTermId, dataReader.TryGetInt("a25", 0), dataReader.GetBoolean("a17"), dataReader.GetString("a67"), dataReader.GetBoolean("a26"), isRestrictedWrite, dataReader.TryGetInt("a74", 0));
			break;
		case CommandAction.Edit:
			SqlDefinition.UpdateTermSetMembership.CreateCommand(databaseAdapter, commandBuilder, parameters, partitionId, dataReader.GetInt("a24"), currentTermId, dataReader.TryGetInt("a25", 0), dataReader.GetBoolean("a17"), dataReader.GetString("a67"), dataReader.GetBoolean("a26"), dataReader.TryGetInt("a74", 0));
			break;
		case CommandAction.Move:
			SqlDefinition.MoveTermSetMembership.CreateCommand(databaseAdapter, commandBuilder, parameters, partitionId, dataReader.GetInt("a24"), currentTermId, dataReader.TryGetInt("a25", 0), dataReader.GetBoolean("a17"), dataReader.GetString("a67"), dataReader.GetBoolean("a26"), dataReader.GetInt("a46"), dataReader.TryGetInt("a47", 0));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteTerm.CreateCommand(databaseAdapter, commandBuilder, partitionId, currentTermId, dataReader.GetInt("a24"));
			break;
		default:
			ULS.SendTraceTag(1868986485u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid term membership action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ProcessTermLabel(XmlDataReader dataReader, bool isRestrictedWrite)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		int currentTermId = CurrentTermId;
		if (currentTermId == 0)
		{
			ULS.SendTraceTag(825505901u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Term was not found for the Term label operation.");
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
			SqlDefinition.AddTermLabel.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, currentTermId, dataReader.GetInt("a33"), dataReader.GetString("a32"), dataReader.TryGetBoolean("a31", defaultValue: false), dataReader.TryGetBoolean("a35", defaultValue: false), dataReader.TryGetBoolean("a70", isRestrictedWrite), dataReader.TryGetBoolean("a75", defaultValue: false));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteTermLabel.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, currentTermId, dataReader.GetInt("a33"), dataReader.GetString("a32"));
			break;
		default:
			ULS.SendTraceTag(1868986486u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid term label action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ProcessTermDescription(XmlDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		int currentTermId = CurrentTermId;
		if (currentTermId == 0)
		{
			ULS.SendTraceTag(825505902u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Term was not found for the Term description operation.");
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
			SqlDefinition.AddTermDescription.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, currentTermId, dataReader.GetInt("a33"), dataReader.GetString("a11"));
			AddToEngagementLogQueue("TaxonomyOMCustomizeTermDescription", partitionId, null);
			break;
		case CommandAction.Edit:
			SqlDefinition.UpdateTermDescription.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, currentTermId, dataReader.GetInt("a33"), dataReader.GetString("a11"));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteTermDescription.CreateCommand(databaseAdapter, commandBuilder, partitionId, currentTermId, dataReader.GetInt("a33"));
			break;
		default:
			ULS.SendTraceTag(1868986487u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid term description action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ProcessTermProperty(XmlDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		CommandAction currentAction = GetCurrentAction(dataReader);
		int num = 0;
		int num2 = 0;
		switch (objectContext.CurrentObjectType)
		{
		case ObjectType.Term:
			num = CurrentTermId;
			num2 = dataReader.TryGetInt("a24", 0);
			break;
		case ObjectType.TermSet:
			num2 = objectContext.ObjectId;
			break;
		default:
			ULS.SendTraceTag(82891u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Object type in the TermProperty XML is None");
			break;
		}
		if (num == 0 && num2 == 0)
		{
			ULS.SendTraceTag(862155640u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Neither Term or TermSet was not found for the Custom property operation.");
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
		AppendCommandPrefix();
		switch (currentAction)
		{
		case CommandAction.Add:
			SqlDefinition.AddTermProperty.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, num, num2, dataReader.GetString("a37"), dataReader.GetString("a38"));
			break;
		case CommandAction.Edit:
			SqlDefinition.UpdateTermProperty.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, num, num2, dataReader.GetString("a37"), dataReader.GetString("a38"));
			break;
		case CommandAction.Delete:
			SqlDefinition.DeleteTermProperty.CreateCommand(databaseAdapter, commandBuilder, Parameters, partitionId, num, num2, dataReader.GetString("a37"));
			break;
		default:
			ULS.SendTraceTag(862155641u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid term property action: {0}", currentAction.ToString());
			throw new TermStoreOperationException(Resources.GetString("ErrorInvalidBackendDataXML"));
		}
	}

	internal void ClearBatch()
	{
		commandBuilder.Remove(0, commandBuilder.Length);
		Parameters.Clear();
		commandBuilder.Insert(0, "DECLARE @retVal int \n");
	}

	internal void AddToEngagementLogQueue(string engagementName, Guid subscriptionId, string user)
	{
		EngagementLogInfo engagementLogInfo = new EngagementLogInfo();
		engagementLogInfo.EngagementName = engagementName;
		engagementLogInfo.SubscriptionId = subscriptionId;
		engagementLogInfo.User = user;
		EngagementLogInfo item = engagementLogInfo;
		engagementLogQueue.Add(item);
	}

	internal void FlushEngagementLogQueue()
	{
		foreach (EngagementLogInfo item in engagementLogQueue)
		{
			SPUserEngagement.WriteLog(item.EngagementName, item.User, item.SubscriptionId, (Dictionary<string, object>)null);
		}
		engagementLogQueue.Clear();
	}

	internal void GetCurrentParameters(SqlParameterCollection sqlParameters)
	{
		CommonUtilities.ConfirmNotNull(sqlParameters, "sqlParameters");
		sqlParameters.Clear();
		foreach (SqlParameter parameter in Parameters)
		{
			sqlParameters.Add(parameter);
		}
	}

	private void AppendCommandPrefix()
	{
		commandBuilder.Append("EXEC @retVal=");
	}

	private static CommandAction GetCurrentAction(XmlDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		if (dataReader.Contains("a5"))
		{
			return (CommandAction)dataReader.GetInt("a5");
		}
		return CommandAction.Add;
	}
}
