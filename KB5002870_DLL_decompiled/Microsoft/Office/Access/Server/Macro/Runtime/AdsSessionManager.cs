using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Xml.Linq;
using Microsoft.Office.Access.Server.Application;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

internal class AdsSessionManager : IDisposable
{
	private const string AxlNamespaceName = "axl";

	private const string LocationOfRestrictionElement = "/axl:Query/axl:Restriction";

	private const string MonikerNameFormat = "MacroResultSet_{0}_{1}";

	private bool m_disposed;

	private AccessServicesDataSource m_dataSource;

	private string m_moniker;

	private string m_selectCommand;

	private IMSysAso m_sysAso;

	internal string Moniker => m_moniker;

	internal string SelectCommand => m_selectCommand;

	internal AdsSessionManager(WorkflowContext context, string activityId)
	{
		m_dataSource = new AccessServicesDataSource(context.Web);
		m_sysAso = new MSysAso(context.Web);
		m_moniker = GetMonikerName(context.WorkflowInstanceId, activityId);
	}

	internal AdsSessionManager(SPWeb web, string moniker)
	{
		m_dataSource = new AccessServicesDataSource(web);
		m_sysAso = new MSysAso(web);
		m_moniker = moniker;
	}

	~AdsSessionManager()
	{
		Dispose(disposing: false);
	}

	public DataTable ExecuteQuery(string query, string whereCondition, string alias, string parameters, SPWeb web, MacroExecutionContext executionContext)
	{
		string restriction = null;
		KeyValuePair[] array = null;
		ULS.SendTraceTag(1718105909u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsSessionManager.ExecuteQuery: Executing query '{0}'.", query);
		m_selectCommand = query;
		array = (string.IsNullOrEmpty(parameters) ? new KeyValuePair[0] : EvaluateParameters(web, executionContext, parameters));
		if (!string.IsNullOrEmpty(whereCondition))
		{
			restriction = MacroExecutionHelper.ResolveVariablesInExpression(web, executionContext, whereCondition.Trim(), alias);
		}
		return ExecuteQuery(restriction, array);
	}

	public void ExecuteDelete(DataTable table, int row, Dictionary<string, object> oldValues)
	{
		Dictionary<int, int> dictionary = CreateKeyDictionary(table.Rows[row]);
		if (DataMacrosHelper.DeleteDataDelegate == null)
		{
			ULS.SendTraceTag(1718105910u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsSessionManager.ExecuteDelete: Calling out to ADS to execute the delete (failover scenario).");
			AccessServicesDataSourceView accessServicesDataSourceView = ((IDataSource)m_dataSource).GetView((string)null) as AccessServicesDataSourceView;
			accessServicesDataSourceView.ExecuteDeleteInternal(dictionary, oldValues);
			return;
		}
		MacroStartSettings macroStartSettings = MacroStartSettings.TryGetMacroSettingsFromContext(HttpContext.Current);
		try
		{
			ULS.SendTraceTag(1731228214u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Deleting data with select command '{0}' in session '{1}'", m_selectCommand, (macroStartSettings == null) ? "<StartSettings are absent>" : macroStartSettings.AdsSessionId);
			DataMacrosHelper.DeleteDataDelegate(macroStartSettings.AdsSessionId, m_moniker, m_selectCommand, AccessServerSession.CreateArrayFromDictionary(dictionary), AccessServerSession.CreateArrayFromDictionary(oldValues), m_sysAso);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1731229303u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsSessionManager.ExecuteDelete: No permissions.");
			throw MacroExecutionException.CreateMacroExecutionException(-1809, AccessServerMessageId.WriteRecordsPermissionsFailure);
		}
		catch (AccessServerMessageIdException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(1731228215u, ULSCat.msoulscat_ACCSRV14_Data, ex3, "Unexpected exception trying to delete the data with select command '{0}' in session '{1}'", m_selectCommand, (macroStartSettings == null) ? "<StartSettings are absent>" : macroStartSettings.AdsSessionId);
			throw;
		}
	}

	public void ExecuteUpdate(DataTable table, int row, Dictionary<string, object> oldValues, Dictionary<string, object> newValues)
	{
		Dictionary<int, int> dictionary = CreateKeyDictionary(table.Rows[row]);
		if (DataMacrosHelper.UpdateDataDelegate == null)
		{
			ULS.SendTraceTag(1718105911u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsSessionManager.ExecuteUpdate: Calling out to ADS to execute the update (failover scenario).");
			AccessServicesDataSourceView accessServicesDataSourceView = ((IDataSource)m_dataSource).GetView((string)null) as AccessServicesDataSourceView;
			accessServicesDataSourceView.ExecuteUpdateInternal(dictionary, newValues, oldValues);
			return;
		}
		MacroStartSettings macroStartSettings = MacroStartSettings.TryGetMacroSettingsFromContext(HttpContext.Current);
		try
		{
			ULS.SendTraceTag(1731228216u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Updating data with select command '{0}' in session '{1}'", m_selectCommand, (macroStartSettings == null) ? "<StartSettings are absent>" : macroStartSettings.AdsSessionId);
			DataMacrosHelper.UpdateDataDelegate(macroStartSettings.AdsSessionId, m_moniker, m_selectCommand, AccessServerSession.CreateArrayFromDictionary(dictionary), AccessServerSession.CreateArrayFromDictionary(newValues), AccessServerSession.CreateArrayFromDictionary(oldValues), m_sysAso);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1731229304u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsSessionManager.ExecuteUpdate: No Permissons.");
			throw MacroExecutionException.CreateMacroExecutionException(-1809, AccessServerMessageId.WriteRecordsPermissionsFailure);
		}
		catch (AccessServerMessageIdException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(1731228217u, ULSCat.msoulscat_ACCSRV14_Data, ex3, "Unexpected exception trying to update data with select command '{0}' in session '{1}'", m_selectCommand, (macroStartSettings == null) ? "<StartSettings are absent>" : macroStartSettings.AdsSessionId);
			throw;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public DataRow ResyncRow(int rowIndex)
	{
		MacroStartSettings macroStartSettings = MacroStartSettings.TryGetMacroSettingsFromContext(HttpContext.Current);
		return DataMacrosHelper.ResyncRowDelegate(macroStartSettings.AdsSessionId, m_moniker, m_sysAso, rowIndex);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!m_disposed && disposing && m_dataSource != null)
		{
			m_dataSource.Dispose();
			m_dataSource = null;
		}
		m_disposed = true;
	}

	private static Dictionary<int, int> CreateKeyDictionary(DataRow row)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>(1);
		string columnName = row.Table.PrimaryKey[0].ColumnName;
		int num = (int)row[columnName];
		dictionary.Add(num, num);
		return dictionary;
	}

	private static string GetMonikerName(Guid workflowInstanceId, string activityId)
	{
		return string.Format(CultureInfo.InvariantCulture, "MacroResultSet_{0}_{1}", new object[2]
		{
			workflowInstanceId.ToString(),
			activityId
		});
	}

	private static KeyValuePair[] EvaluateParameters(SPWeb web, MacroExecutionContext executionContext, string parameters)
	{
		XElement xElementFromXml = MacroExecutionHelper.GetXElementFromXml(parameters);
		XNamespace xNamespace = "http://schemas.microsoft.com/office/accessservices/2009/11/application";
		List<KeyValuePair> list = new List<KeyValuePair>();
		foreach (XElement item in xElementFromXml.Descendants(xNamespace + "Parameter"))
		{
			object value = MacroExecutionContext.EvaluateExpression(new ExpressionContext(web, executionContext), item.Attribute("Value").Value.Trim());
			list.Add(new KeyValuePair
			{
				Key = item.Attribute("Name").Value,
				Value = value
			});
		}
		return list.ToArray();
	}

	private DataTable ExecuteQuery(string restriction, KeyValuePair[] parameterValues)
	{
		DataTable table = null;
		if (DataMacrosHelper.OpenResultSetDelegate == null)
		{
			ULS.SendTraceTag(1718105912u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsSessionManager.ExecuteQuery: Calling out to ADS to execute the query (failover scenario).");
			m_dataSource.SelectCommand = m_selectCommand;
			if (!string.IsNullOrEmpty(restriction))
			{
				m_dataSource.Restriction = restriction;
			}
			if (parameterValues != null && parameterValues.Length > 0)
			{
				for (int i = 0; i < parameterValues.Length; i++)
				{
					KeyValuePair keyValuePair = parameterValues[i];
					TypeCode typeCode = TypeCode.String;
					string empty = string.Empty;
					if (keyValuePair.Value == null)
					{
						typeCode = TypeCode.Empty;
						empty = null;
					}
					else
					{
						typeCode = Type.GetTypeCode(keyValuePair.Value.GetType());
						empty = Convert.ToString(keyValuePair.Value, CultureInfo.InvariantCulture);
					}
					m_dataSource.SelectParameters.Add((string)keyValuePair.Key, typeCode, empty);
				}
			}
			AccessServicesDataSourceView accessServicesDataSourceView = ((IDataSource)m_dataSource).GetView((string)null) as AccessServicesDataSourceView;
			accessServicesDataSourceView.AutoResync = false;
			accessServicesDataSourceView.Moniker = m_moniker;
			IEnumerable enumerable = accessServicesDataSourceView.ExecuteSelectInternal(new DataSourceSelectArguments());
			DataView dataView = enumerable as DataView;
			table = dataView.Table;
		}
		else
		{
			MacroStartSettings macroStartSettings = MacroStartSettings.TryGetMacroSettingsFromContext(HttpContext.Current);
			ULS.SendTraceTag(1731228257u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Selecting data with select command '{0}' in session '{1}'", m_selectCommand, (macroStartSettings == null) ? "<StartSettings are absent>" : macroStartSettings.AdsSessionId);
			try
			{
				DataMacrosHelper.OpenResultSetDelegate(macroStartSettings.AdsSessionId, m_selectCommand, restriction, parameterValues, null, m_moniker, out table);
			}
			catch (AccessServerMessageIdException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(1731228258u, ULSCat.msoulscat_ACCSRV14_Data, ex2, "Unexpected exception trying to Select the data with select command '{0}' in session '{1}'", m_selectCommand, (macroStartSettings == null) ? "<StartSettings are absent>" : macroStartSettings.AdsSessionId);
				throw;
			}
		}
		ULS.SendTraceTag(1718105953u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsSessionManager.ExecuteQuery: About to return a table with {0} rows.", table.Rows.Count);
		return table;
	}
}
