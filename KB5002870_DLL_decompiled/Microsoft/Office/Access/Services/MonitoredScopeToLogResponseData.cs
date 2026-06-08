using System;
using System.Data.SqlClient;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.Proxy;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class MonitoredScopeToLogResponseData : MonitoredScope
{
	internal const string NoteSeparator = ";";

	internal const string TitleSeparator = ":";

	internal const string EscCharacter = "`";

	internal const string EscCharacterEscaped = "`e";

	internal const string NoteSeparatorEscaped = "`s";

	internal const string TitleSeparatorEscaped = "`c";

	private ResponseTimeUsageData m_usageData;

	private StringBuilder m_notesBuilder;

	private bool m_disposed;

	public ResponseTimeUsageData UsageData
	{
		get
		{
			if (m_usageData == null)
			{
				m_usageData = new ResponseTimeUsageData();
				m_usageData.StartTime = DateTime.Now;
			}
			return m_usageData;
		}
	}

	public StringBuilder NotesBuilder
	{
		get
		{
			if (m_notesBuilder == null)
			{
				m_notesBuilder = new StringBuilder();
			}
			return m_notesBuilder;
		}
	}

	private void InitializeUsageData(AccessServicesSubsystem system, string operation)
	{
		UsageData.StartTime = DateTime.Now;
		UsageData.DatabaseName = string.Empty;
		UsageData.Location = system;
		UsageData.Operation = operation;
	}

	private static string GetDatabaseName()
	{
		string result = string.Empty;
		try
		{
			if (ContextScope.Current != null)
			{
				Application application = ContextScope.Current.Application;
				if (application != null)
				{
					result = ContextScope.Current.Application.DatabaseName;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2372550u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Medium, "Failed to retrieve Database Name for MonitoredScope: Caught an exception: {0}", ex);
		}
		return result;
	}

	public MonitoredScopeToLogResponseData(AccessServicesSubsystem system, string trace)
		: base(trace)
	{
		InitializeUsageData(system, trace);
	}

	public MonitoredScopeToLogResponseData(AccessServicesSubsystem system, string trace, uint executionThreshold)
		: base(trace, executionThreshold)
	{
		InitializeUsageData(system, trace);
	}

	public MonitoredScopeToLogResponseData(AccessServicesSubsystem system, FrontEndWebMethod webMethod)
		: base(webMethod.ToString())
	{
		InitializeUsageData(system, webMethod.ToString());
	}

	public MonitoredScopeToLogResponseData(AccessServicesSubsystem system, FrontEndWebMethod webMethod, uint executionThreshold)
		: base(webMethod.ToString(), executionThreshold)
	{
		InitializeUsageData(system, webMethod.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, WebMethodType webMethod)
		: base(webMethod.ToString())
	{
		InitializeUsageData(system, webMethod.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, WebMethodType webMethod, uint executionThreshold)
		: base(webMethod.ToString(), executionThreshold)
	{
		InitializeUsageData(system, webMethod.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, SqlOperation sqlOperation)
		: base(sqlOperation.ToString())
	{
		InitializeUsageData(system, sqlOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, SqlOperation sqlOperation, uint executionThreshold)
		: base(sqlOperation.ToString(), executionThreshold)
	{
		InitializeUsageData(system, sqlOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, SqlOperation sqlOperation, string trace)
		: base(trace)
	{
		InitializeUsageData(system, sqlOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, SqlOperation sqlOperation, string trace, uint executionThreshold)
		: base(trace, executionThreshold)
	{
		InitializeUsageData(system, sqlOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, DatabaseStorageOperationType storageOperation)
		: base(storageOperation.ToString())
	{
		InitializeUsageData(system, storageOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, DatabaseStorageOperationType storageOperation, uint executionThreshold)
		: base(storageOperation.ToString(), executionThreshold)
	{
		InitializeUsageData(system, storageOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, BlobStorageOperationType storageOperation)
		: base(storageOperation.ToString())
	{
		InitializeUsageData(system, storageOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, BlobStorageOperationType storageOperation, uint executionThreshold)
		: base(storageOperation.ToString(), executionThreshold)
	{
		InitializeUsageData(system, storageOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, SecureStoreOperationType loginOperation)
		: base(loginOperation.ToString())
	{
		InitializeUsageData(system, loginOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, SecureStoreOperationType loginOperation, uint executionThreshold)
		: base(loginOperation.ToString(), executionThreshold)
	{
		InitializeUsageData(system, loginOperation.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, ActionEventOperationType op)
		: base(op.ToString())
	{
		InitializeUsageData(system, op.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, TenantMoveOperationType op)
		: base(op.ToString())
	{
		InitializeUsageData(system, op.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, DatabaseRecoveryOperationType op)
		: base(op.ToString())
	{
		InitializeUsageData(system, op.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, ExportToSharePointListOperationType op)
		: base(op.ToString())
	{
		InitializeUsageData(system, op.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, ExportToSharePointListOperationType op, string trace)
		: base(trace)
	{
		InitializeUsageData(system, op.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, PackageAppOperationType op)
		: base(op.ToString())
	{
		InitializeUsageData(system, op.ToString());
	}

	internal MonitoredScopeToLogResponseData(AccessServicesSubsystem system, PackageAppOperationType op, string trace)
		: base(trace)
	{
		InitializeUsageData(system, op.ToString());
	}

	public override void Dispose()
	{
		try
		{
			if (!m_disposed && m_usageData != null)
			{
				if (m_notesBuilder != null)
				{
					UsageData.Notes = NotesBuilder.ToString();
				}
				if (string.Equals(UsageData.Operation, SqlOperation.ExecuteReader.ToString(), StringComparison.OrdinalIgnoreCase) && !string.Equals(base.Trace, SqlOperation.ExecuteReader.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					UsageData.Operation = base.Trace + ":" + UsageData.Operation;
				}
				if (UsageData.EndTime == DateTime.MinValue)
				{
					UsageData.EndTime = DateTime.Now;
				}
				if (string.IsNullOrWhiteSpace(UsageData.DatabaseName))
				{
					UsageData.DatabaseName = GetDatabaseName();
				}
				ApplicationHost.SessionHost.ResponseTimeUsageProviderInstance.WriteUsageData(UsageData);
				m_disposed = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2888387u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Medium, "MonitoredScopeToLogResponseData.Dispose: Consuming exception: {0}", ex);
		}
		base.Dispose();
	}

	public void ClearError()
	{
		UsageData.ErrorDescription = string.Empty;
		UsageData.ErrorCode = string.Empty;
		UsageData.ErrorType = string.Empty;
	}

	public void SetErrorDetails(Exception ex)
	{
		SetErrorDetails(ex, null);
	}

	public void SetErrorDetails(Exception ex, Exception processedEx)
	{
		Exception ex2 = ex;
		if (ex is InvalidOperationException && ex.InnerException != null)
		{
			ex2 = ex.InnerException;
		}
		UsageData.ErrorDescription = ex2.ToString();
		UsageData.ErrorType = ex2.GetType().Name;
		if (ex2 is SqlException)
		{
			UsageData.ErrorCode = ((SqlException)ex2).Number.ToString(CultureInfo.InvariantCulture);
		}
		else if (ex2 is AccessServerMessageIdException)
		{
			UsageData.ErrorCode = ((AccessServerMessageIdException)ex2).ExceptionMessage.Id.ToString();
		}
		else if (ex2 is AccessServerSessionException)
		{
			UsageData.ErrorCode = ((AccessServerSessionException)ex2).AccessServerMessage.Id.ToString();
		}
		else if (ex2 is ServerSessionException)
		{
			UsageData.ErrorCode = ((ServerSessionException)ex2).AccessServerMessage.Id.ToString();
		}
		else if (ex2 is DatabaseProviderException)
		{
			UsageData.ErrorCode = ((DatabaseProviderException)ex2).Error.ToString();
		}
		else if (ex is ServerSession.RetryException)
		{
			if (ex.InnerException is AccessServerSessionException)
			{
				if (ex.InnerException.InnerException != null)
				{
					UsageData.ErrorCode = ex.InnerException.InnerException.GetType().Name;
				}
				else
				{
					UsageData.ErrorCode = ((AccessServerSessionException)ex.InnerException).AccessServerMessage.Id.ToString();
				}
			}
		}
		else if (processedEx != null)
		{
			if (processedEx is FaultException<AccessServerMessage>)
			{
				UsageData.ErrorCode = ((FaultException<AccessServerMessage>)processedEx).Detail.Id.ToString();
			}
			else if (processedEx is FaultException<DatabaseProviderMessage>)
			{
				UsageData.ErrorCode = ((FaultException<DatabaseProviderMessage>)processedEx).Detail.Error.ToString();
			}
		}
	}

	public void SetErrorDetails(ServiceError e)
	{
		UsageData.ErrorDescription = e.Message;
		UsageData.ErrorType = "ServiceError";
		UsageData.ErrorCode = e.Code;
	}

	public void AppendNote(object obj)
	{
		if (obj != null)
		{
			AppendNote(string.Empty, obj.ToString());
		}
	}

	private static string TranslateString(string str)
	{
		return new StringBuilder(str, str.Length * 2).Replace("`", "`e").Replace(":", "`c").Replace(";", "`s")
			.ToString();
	}

	public void AppendNote(string title, string note)
	{
		string text = TranslateString(title);
		string text2 = TranslateString(note);
		NotesBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", text, ":", text2, ";");
	}

	public void AppendNote(string title, long note)
	{
		AppendNote(title, note.ToString(CultureInfo.InvariantCulture));
	}

	public void AppendNote(SecureSqlCommand command)
	{
		AppendNote("CommandText", command.CommandTextForUsageDB);
	}
}
