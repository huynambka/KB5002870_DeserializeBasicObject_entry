using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.ServiceModel;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class DataProviderManager
{
	private const string ConnectionsXPath = "//Connections";

	private const string ConnectionXPath = "//Connections/DataConnections/DataConnection";

	private const string RecordsetElementXPath = "//Connections/DataRecordsets/DataRecordset";

	private readonly TimeSpan ConnectionTimeout = new TimeSpan(0, 2, 0);

	private bool disableConfigChecks;

	private bool asynchronousProcessing = true;

	private SortedDictionary<int, DataProvider> dataProviders = new SortedDictionary<int, DataProvider>();

	private string visioFileUrl;

	private int pageNumber;

	internal bool AsynchronousProcessing
	{
		get
		{
			return asynchronousProcessing;
		}
		set
		{
			asynchronousProcessing = value;
		}
	}

	internal SortedDictionary<int, DataProvider> DataProviders => dataProviders;

	internal static DataProviderManager CreateDataProviderManager(XPathNavigator navigator, bool ignoreConfigChecks, string visioFileUrl, int pageNumber)
	{
		ULS.SendTraceTag(1647601762u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.CreateDataProviderManager");
		DataProviderManager dataProviderManager = new DataProviderManager();
		dataProviderManager.disableConfigChecks = ignoreConfigChecks;
		dataProviderManager.visioFileUrl = visioFileUrl;
		dataProviderManager.pageNumber = pageNumber;
		dataProviderManager.Load(navigator);
		return dataProviderManager;
	}

	[Conditional("DEBUG")]
	internal void WriteXml(XmlWriter writer, int connectionId, int queryId)
	{
		ULS.SendTraceTag(1647601763u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.WriteXml");
		DataView data = GetData(connectionId, queryId);
		DataTable dataTable = data.ToTable();
		dataTable.WriteXml(writer);
	}

	internal void ExecuteQueries()
	{
		ULS.SendTraceTag(1647601764u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.ExecuteQueries");
		foreach (DataProvider value in dataProviders.Values)
		{
			ExecuteQueryWithConnectionFallback(value);
		}
	}

	internal void ExecuteAsynchronousQueries()
	{
		ULS.SendTraceTag(1647601765u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.ExecuteAsynchronousQueries");
		Collection<DataProvider> collection = new Collection<DataProvider>();
		Collection<DataProvider> collection2 = new Collection<DataProvider>();
		foreach (DataProvider value in dataProviders.Values)
		{
			if (value.Queries.Count > 0)
			{
				if (asynchronousProcessing && value.SupportAsynchronousQuery())
				{
					collection.Add(value);
				}
				else
				{
					collection2.Add(value);
				}
			}
		}
		checked
		{
			if (collection.Count > 0)
			{
				Collection<IAsyncResult> collection3 = new Collection<IAsyncResult>();
				foreach (DataProvider item in collection)
				{
					try
					{
						collection3.Add(item.BeginQueryWithConnectionFallback());
					}
					catch (DbException ex)
					{
						ULS.SendTraceTag(4015197u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "DataProviderManager.ExecuteAsynchronousQueries Exception={0}", ex);
						ULSEvent.eventVsrvDataProviderConnectionFailed.Send(item.ConnectionSettings.ActiveConnectionSettings.ConnectionString, ex.ToString());
						throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)0));
					}
				}
				int num = 0;
				WaitHandle[] array = new WaitHandle[collection3.Count];
				foreach (IAsyncResult item2 in collection3)
				{
					array[num++] = item2.AsyncWaitHandle;
				}
				if (!WaitHandle.WaitAll(array, ConnectionTimeout, exitContext: false))
				{
					ULSEvent.eventVsrvDataProviderConnectionFailed.Send(collection[0].ConnectionSettings.ActiveConnectionSettings.ConnectionString, "Connection time out");
					ULS.SendTraceTag(909207862u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Verbose, "Connection time out");
					throw new TimeoutException();
				}
				for (int i = 0; i < array.Length; i++)
				{
					DataProvider dataProvider = (DataProvider)collection3[i].AsyncState;
					dataProvider.EndQuery(collection3[i]);
				}
			}
			if (collection2.Count <= 0)
			{
				return;
			}
			foreach (DataProvider item3 in collection2)
			{
				ExecuteQueryWithConnectionFallback(item3);
			}
		}
	}

	internal DataProvider GetDataProvider(int connectionId)
	{
		return dataProviders[connectionId];
	}

	internal DataView GetData(int connectionId, int queryId)
	{
		DataProvider dataProvider = GetDataProvider(connectionId);
		return dataProvider.GetData(queryId);
	}

	private static DataProviderConnectionSettings CreateDataProviderConnectionSettings(XPathNavigator navigator, string visioFileUrl, bool allowServiceAccount)
	{
		ULS.SendTraceTag(1647601766u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.DataProviderConnectionSettings");
		if (!navigator.HasAttributes)
		{
			throw new InvalidOperationException();
		}
		DataProviderConnectionSettings dataProviderConnectionSettings = new DataProviderConnectionSettings(visioFileUrl);
		dataProviderConnectionSettings.Load(navigator, allowServiceAccount);
		return dataProviderConnectionSettings;
	}

	private static DataProvider CreateDataProvider(DataProviderConnectionSettings settings, bool disableConfigChecks, string visioFileUrl)
	{
		return DataProvider.CreateDataProvider(settings, disableConfigChecks, visioFileUrl);
	}

	private void Load(XPathNavigator navigator)
	{
		ULS.SendTraceTag(1647601767u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.Load");
		LoadConnections(navigator);
		LoadQueries(navigator);
	}

	private void LoadConnections(XPathNavigator navigator)
	{
		ULS.SendTraceTag(1647601768u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.LoadConnections");
		XPathExpression expr = navigator.Compile("//Connections/DataConnections/DataConnection");
		XPathNodeIterator xPathNodeIterator = navigator.Select(expr);
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			if (!current.HasAttributes)
			{
				ULS.SendTraceTag(909207905u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Connection settings have no attributes");
				throw new InvalidDataException();
			}
			DataProviderConnectionSettings dataProviderConnectionSettings = CreateDataProviderConnectionSettings(current, visioFileUrl, disableConfigChecks);
			DataProvider dataProvider = CreateDataProvider(dataProviderConnectionSettings, disableConfigChecks, visioFileUrl);
			try
			{
				lock (((ICollection)dataProviders).SyncRoot)
				{
					dataProviders.Add(dataProviderConnectionSettings.ID, dataProvider);
					dataProvider = null;
				}
			}
			finally
			{
				dataProvider?.Dispose();
			}
		}
	}

	private void LoadQueries(XPathNavigator navigator)
	{
		ULS.SendTraceTag(1647601769u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.LoadQueries");
		XPathExpression expr = navigator.Compile("//Connections/DataRecordsets/DataRecordset");
		XPathNodeIterator xPathNodeIterator = navigator.Select(expr);
		while (xPathNodeIterator.MoveNext())
		{
			Query query = new Query();
			query.Load(xPathNodeIterator.Current);
			if (query.IsUsedInPage(pageNumber))
			{
				DataProvider dataProvider = GetDataProvider(query.ConnectionId);
				dataProvider.AddQuery(query);
			}
		}
	}

	private static void ExecuteQueryWithConnectionFallback(DataProvider provider)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		try
		{
			provider.ExecuteQueryWithConnectionFallback();
		}
		catch (DbException ex)
		{
			ULS.SendTraceTag(4015198u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "DataProviderManager.ExecuteQueryWithConnectionFallback Exception={0}", ex);
			ULSEvent.eventVsrvDataProviderConnectionFailed.Send(provider.ConnectionSettings.ActiveConnectionSettings.ConnectionString, ex.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)0));
		}
		catch (FaultException<VisioGraphicsServiceFault> ex2)
		{
			if ((int)ex2.Detail.Error == 118)
			{
				VisioGraphicsServiceFault detail = VisioGraphicsService.GenerateException((FaultCode)107);
				throw new FaultException<VisioGraphicsServiceFault>(detail);
			}
			throw;
		}
	}
}
