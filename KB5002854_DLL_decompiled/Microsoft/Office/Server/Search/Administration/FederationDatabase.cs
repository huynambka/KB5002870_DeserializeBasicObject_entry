using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class FederationDatabase
{
	private SearchServiceApplication _SearchApp;

	private SqlSession _SqlSession;

	internal FederationDatabase(SearchServiceApplication searchApp)
	{
		_SearchApp = searchApp;
		_SqlSession = new SqlSession(searchApp.SearchSettingsDatabaseConnectionString);
	}

	internal void PutLocationVisualizationOOB(int id, Visualization visualisation)
	{
		if (_SqlSession == null || visualisation == null)
		{
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_PutLocationVisualisationOOB");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@LocationId", SqlDbType.Int).Value = id;
		sqlCommand.Parameters.Add("@VisualisationName", SqlDbType.NVarChar, 60).Value = visualisation.Name;
		sqlCommand.Parameters.Add("@Xsl", SqlDbType.NText).Value = visualisation.Xsl;
		sqlCommand.Parameters.Add("@Properties", SqlDbType.NText).Value = visualisation.Properties;
		sqlCommand.Parameters.Add("@SampleData", SqlDbType.NText).Value = visualisation.SampleData;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		try
		{
			_SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1683679u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while writing location visualisation to the database: {0}", ex.ToString());
		}
		if (Convert.ToInt32(sqlCommand.Parameters["@ReturnValue"].Value, CultureInfo.InvariantCulture) != 0)
		{
			ULS.SendTraceTag(1683680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while writing location visualisation to the database. Error Code: {0}", sqlCommand.Parameters["@ReturnValue"].Value as string);
		}
	}

	internal void PutLocationVisualization(int id, Visualization visualisation, bool shouldFirstDeleteAllVisualisations)
	{
		LocationConfiguration.ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	internal bool DeleteLocation(int id)
	{
		LocationConfiguration.ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
		return false;
	}

	internal string GetLocationDescription(int id)
	{
		if (_SqlSession == null || id == -1)
		{
			return null;
		}
		string text = null;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetLocationDescription"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@LocationId", SqlDbType.Int).Value = id;
			using SqlDataReader sqlDataReader = _SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				text = sqlDataReader["Xml"] as string;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text;
	}

	internal Dictionary<string, Visualization> GetSharepointLocationVisualizations(int id)
	{
		Dictionary<string, Visualization> dictionary = new Dictionary<string, Visualization>();
		if (_SqlSession == null || id == -1)
		{
			return dictionary;
		}
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSharepointLocationVisualisations");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@LocationId", SqlDbType.Int).Value = id;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		using SqlDataReader sqlDataReader = _SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			dictionary.Add("full", new Visualization(sqlDataReader["VisualisationName"] as string, sqlDataReader["Xsl"] as string, sqlDataReader["Properties"] as string, sqlDataReader["SampleData"] as string));
		}
		sqlDataReader.NextResult();
		while (sqlDataReader.Read())
		{
			dictionary.Add("summary", new Visualization(sqlDataReader["VisualisationName"] as string, sqlDataReader["Xsl"] as string, sqlDataReader["Properties"] as string, sqlDataReader["SampleData"] as string));
		}
		sqlDataReader.NextResult();
		while (sqlDataReader.Read())
		{
			dictionary.Add("topanswer", new Visualization(sqlDataReader["VisualisationName"] as string, sqlDataReader["Xsl"] as string, sqlDataReader["Properties"] as string, sqlDataReader["SampleData"] as string));
		}
		return dictionary;
	}

	internal IDictionary<string, Visualization> GetLocationVisualisations(int id)
	{
		IDictionary<string, Visualization> dictionary = new Dictionary<string, Visualization>();
		if (_SqlSession == null || id == -1)
		{
			return dictionary;
		}
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetLocationVisualisations");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@LocationId", SqlDbType.Int).Value = id;
		sqlCommand.Parameters.Add("@VisualisationName", SqlDbType.NVarChar, 60).Value = Convert.DBNull;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		using SqlDataReader sqlDataReader = _SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			Visualization visualization;
			try
			{
				visualization = new Visualization(sqlDataReader["VisualisationName"] as string, sqlDataReader["Xsl"] as string, sqlDataReader["Properties"] as string, sqlDataReader["SampleData"] as string);
			}
			catch (InvalidCastException ex)
			{
				ULS.SendTraceTag(1684826161u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while reading visualization. Skipping the visualisation: {0}", ex.ToString());
				continue;
			}
			if (dictionary.ContainsKey(visualization.Name))
			{
				ULS.SendTraceTag(1684826162u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping the duplicate visualisation: {0}", visualization.Name);
			}
			else
			{
				dictionary.Add(visualization.Name, visualization);
			}
		}
		return dictionary;
	}

	internal long GetLastLocationConfigurationUpdate(long oldUpdateStamp)
	{
		long num = oldUpdateStamp;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetLastLocationConfigUpdate");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = _SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			long num2 = Convert.ToInt64(sqlDataReader["LastUpdate"]);
			if ((num2 < oldUpdateStamp && num >= oldUpdateStamp) || (num2 < oldUpdateStamp && num2 > num) || (num2 >= num && num >= oldUpdateStamp))
			{
				num = num2;
			}
		}
		return num;
	}

	public LocationConfiguration[] GetLocationConfigurations(out long lastUpdate, out bool useCrawlProxy)
	{
		Dictionary<string, LocationConfiguration> dictionary = new Dictionary<string, LocationConfiguration>();
		lastUpdate = long.MinValue;
		useCrawlProxy = false;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetLocationConfigurations"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = _SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				LocationConfiguration locationConfiguration = new LocationConfiguration(sqlDataReader, _SearchApp);
				dictionary.Add(locationConfiguration.InternalName, locationConfiguration);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				ReadUrlTemplates(sqlDataReader, dictionary);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				lastUpdate = Convert.ToInt64(sqlDataReader["LastUpdate"]);
				useCrawlProxy = Convert.ToBoolean(sqlDataReader["UseCrawlProxy"]);
			}
		}
		if (SearchHelper.IsSearchSKU)
		{
			dictionary.Remove("LocalPeopleSearchIndex");
		}
		if (!FSFederationUtility.IsEnterpriseSKU)
		{
			dictionary.Remove("FASTSearch");
		}
		LocationConfiguration[] array = new LocationConfiguration[dictionary.Values.Count];
		dictionary.Values.CopyTo(array, 0);
		return array;
	}

	private void ReadUrlTemplates(SqlDataReader reader, Dictionary<string, LocationConfiguration> lcs)
	{
		string text = reader["InternalName"] as string;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1684826163u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}", "Error while reading url templates. Location Configuration doesnot have any internal name");
			return;
		}
		UrlTemplateType urlTemplateType = (UrlTemplateType)Convert.ToInt32(reader["TemplateType"]);
		string text2 = reader["UrlTemplate"] as string;
		LocationConfiguration locationConfiguration = lcs[text];
		switch (urlTemplateType)
		{
		case UrlTemplateType.Connection:
			locationConfiguration.SetConnectionUrlTemplateInternal(text2);
			break;
		case UrlTemplateType.More:
			locationConfiguration.SetMoreLinkTemplateInternal(text2);
			break;
		default:
			ULS.SendTraceTag(1684826164u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}", "Error while reading url templates. Found url template with invalid template type");
			return;
		}
		lcs[text] = locationConfiguration;
	}

	public bool UpdateProxy(bool useCrawlProxy)
	{
		LocationConfiguration.ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
		return false;
	}
}
