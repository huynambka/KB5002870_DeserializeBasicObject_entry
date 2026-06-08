using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.BackEnd;

internal class ServerBrowserManager
{
	private Server amoServer;

	internal ServerBrowserManager(Server amo)
	{
		amoServer = amo;
	}

	private DataTable GetDirectories(string path)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "SystemGetSubdirs '{0}'", path);
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.CurrentCulture;
		AdomdDataAdapter val = new AdomdDataAdapter(text, ((Server)amoServer).ConnectionString);
		try
		{
			((DataAdapter)(object)val).Fill(dataSet);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return dataSet.Tables[0];
	}

	internal string GetDatabaseFolderPath(string dataDir, string databaseName)
	{
		DataTable directories = GetDirectories(dataDir);
		DataView dataView = new DataView(directories);
		dataView.RowFilter = string.Format(CultureInfo.InvariantCulture, "Dir like '{0}%'", databaseName);
		dataView.Sort = "Dir DESC";
		if (dataView.Count > 0)
		{
			return dataView[0]["Dir"].ToString();
		}
		return string.Empty;
	}
}
