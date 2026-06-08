using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.ReportingServices.DataProcessing;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Reports.Local.DataProcessing;

internal class AdsCommand : IDbCommand, IDisposable
{
	private string m_text;

	private int m_timeout;

	private CommandType m_type;

	private AdsConnection m_connection;

	private AdsDataParameterCollection m_dataParameterCollection;

	string IDbCommand.CommandText
	{
		get
		{
			return m_text;
		}
		set
		{
			ULS.SendTraceTag(963802218u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsCommand.set_CommandText: {0}", value);
			m_text = value;
		}
	}

	int IDbCommand.CommandTimeout
	{
		get
		{
			return m_timeout;
		}
		set
		{
			m_timeout = value;
		}
	}

	CommandType IDbCommand.CommandType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_type;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_type = value;
		}
	}

	IDataParameterCollection IDbCommand.Parameters => (IDataParameterCollection)(object)m_dataParameterCollection;

	IDbTransaction IDbCommand.Transaction
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public AdsCommand(AdsConnection connection)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (connection == null)
		{
			ULS.ShipAssertTag(963802217u, ULSCat.msoulscat_ACCSRV14_Data, connection != null, "AdsCommand.AdsCommand: null AdsConnection passed to constructor");
			throw new ArgumentNullException("connection");
		}
		m_connection = connection;
		m_type = (CommandType)1;
		m_dataParameterCollection = new AdsDataParameterCollection();
	}

	void IDbCommand.Cancel()
	{
	}

	IDataParameter IDbCommand.CreateParameter()
	{
		return (IDataParameter)(object)new AdsDataParameter();
	}

	IDataReader IDbCommand.ExecuteReader(CommandBehavior behavior)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		Guid guid = Guid.Empty;
		Guid guid2 = Guid.Empty;
		SPUrlZone val = (SPUrlZone)0;
		ULS.SendTraceTag(963802219u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsCommand.ExecuteReader: Executing query.");
		string restriction = null;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (AdsDataParameter item in m_dataParameterCollection)
		{
			if ("AccSrv_Where".Equals(item.ParameterName, StringComparison.OrdinalIgnoreCase))
			{
				restriction = ConvertParameterToString(item, required: false);
			}
			else if ("AccSrv_SiteId".Equals(item.ParameterName, StringComparison.OrdinalIgnoreCase))
			{
				guid = ConvertParameterToGuid(item);
			}
			else if ("AccSrv_SiteZone".Equals(item.ParameterName, StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					val = (SPUrlZone)Enum.Parse(typeof(SPUrlZone), ConvertParameterToString(item, required: true));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1735157048u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsCommand.ExecuteReader: failed to parse siteZone parameter. Default zone is used. {{{0}}}", ex);
				}
			}
			else if ("AccSrv_WebId".Equals(item.ParameterName, StringComparison.OrdinalIgnoreCase))
			{
				guid2 = ConvertParameterToGuid(item);
			}
			else
			{
				dictionary.Add(item.ParameterName, item.Value);
			}
		}
		if (guid == Guid.Empty)
		{
			throw new ArgumentException("Missing parameter.", "AccSrv_SiteId");
		}
		if (guid2 == Guid.Empty)
		{
			throw new ArgumentException("Missing parameter.", "AccSrv_WebId");
		}
		try
		{
			SPSite val2 = new SPSite(guid, val, m_connection.UserToken);
			try
			{
				SPWeb val3 = val2.OpenWeb(guid2);
				try
				{
					IDataProvider dataProvider = new QueryProcessor(val3);
					DataTable data = dataProvider.GetData(m_text, null, restriction, dictionary);
					return (IDataReader)(object)new AdsDataReader(data);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1630697587u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Monitorable, string.Format(CultureInfo.InvariantCulture, "Exception thrown while executing a query called on the data extension: {0}.", new object[1] { ex2.Message }));
			throw;
		}
	}

	public void Dispose()
	{
	}

	private static string ConvertParameterToString(AdsDataParameter dataParameter, bool required)
	{
		if (dataParameter.Value is DBNull)
		{
			if (required)
			{
				ULS.SendTraceTag(1731749487u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "Report parameter '{0}' cannot be null.", dataParameter.ParameterName);
				throw new ArgumentNullException(dataParameter.ParameterName);
			}
			return null;
		}
		if (!(dataParameter.Value is string result))
		{
			ULS.SendTraceTag(1664579891u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsCommand.ConvertParameterToString: Could not convert parameter '{0}' to a string.", dataParameter.ParameterName);
			throw new ArgumentException("Parameter is not a string.", dataParameter.ParameterName);
		}
		return result;
	}

	private static Guid ConvertParameterToGuid(AdsDataParameter dataParameter)
	{
		string g = ConvertParameterToString(dataParameter, required: true);
		try
		{
			return new Guid(g);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731749488u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AdsCommand.ConvertParameterToGuid: Could not create Guid from parameter '{0}'. Ex: {{{1}}}", dataParameter.ParameterName, ex);
			throw new ArgumentException("Could not create Guid from parameter.", dataParameter.ParameterName, ex);
		}
	}
}
