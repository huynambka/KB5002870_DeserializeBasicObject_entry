using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Data;

internal sealed class DataProviderManager
{
	private const int ErrorCodeAuthenticationFailed = -2147217843;

	private readonly TimeSpan ConnectionTimeout = new TimeSpan(0, 2, 0);

	private bool asynchronousProcessing = true;

	private SortedDictionary<int, DataProvider> dataProviders = new SortedDictionary<int, DataProvider>();

	private bool disableConfigChecks;

	private Microsoft.Office.Visio.Server.Model.Page page;

	private HashSet<DataRecordset> linkedDataRecordsets;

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

	internal static DataProviderManager CreateDataProviderManager(Microsoft.Office.Visio.Server.Model.Page page, bool ignoreConfigChecks)
	{
		ULS.SendTraceTag(263572u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.CreateDataProviderManager");
		DataProviderManager dataProviderManager = new DataProviderManager();
		dataProviderManager.disableConfigChecks = ignoreConfigChecks;
		dataProviderManager.page = page;
		dataProviderManager.Load();
		return dataProviderManager;
	}

	internal void ExecuteQueries()
	{
		ULS.SendTraceTag(263573u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.ExecuteQueries");
		foreach (DataProvider value in dataProviders.Values)
		{
			try
			{
				value.ExecuteQueryWithConnectionFallback();
			}
			catch (DbException dbException)
			{
				ThrowDataSourceFaultException(dbException, value);
			}
			catch (FaultException<VisioGraphicsServiceFault> faultException)
			{
				ThrowDataSourceFaultException(faultException, value);
			}
		}
	}

	internal void ExecuteAsynchronousQueries()
	{
		ULS.SendTraceTag(263574u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.ExecuteAsynchronousQueries");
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
					catch (DbException dbException)
					{
						ThrowDataSourceFaultException(dbException, item);
					}
					catch (FaultException<VisioGraphicsServiceFault> faultException)
					{
						ThrowDataSourceFaultException(faultException, item);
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
					ULS.SendTraceTag(263575u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Verbose, "Connection time out");
					ThrowDataSourceConnectionFaultException(collection[0]);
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
				try
				{
					item3.ExecuteQueryWithConnectionFallback();
				}
				catch (DbException dbException2)
				{
					ThrowDataSourceFaultException(dbException2, item3);
				}
				catch (FaultException<VisioGraphicsServiceFault> faultException2)
				{
					ThrowDataSourceFaultException(faultException2, item3);
				}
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

	private static DataProvider CreateDataProvider(DataProviderConnectionSettings settings, bool disableConfigChecks, string visioFileUrl)
	{
		return DataProvider.CreateDataProvider(settings, disableConfigChecks, visioFileUrl);
	}

	private void Load()
	{
		CalcLinkedDataRecordsets();
		LoadConnections();
		LoadQueries();
	}

	private void CalcLinkedDataRecordsets()
	{
		linkedDataRecordsets = new HashSet<DataRecordset>();
		foreach (DataRecordset dataRecordset in page.OwnerDocument.DataRecordsets)
		{
			if (dataRecordset.DataBindingsExistForPage(page) || dataRecordset.DataBindingsExistForBackGroundPages(page))
			{
				linkedDataRecordsets.Add(dataRecordset);
			}
		}
	}

	private void LoadConnections()
	{
		ULS.SendTraceTag(263576u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.LoadConnections");
		foreach (DataRecordset linkedDataRecordset in linkedDataRecordsets)
		{
			DataConnection connection = linkedDataRecordset.Connection;
			if (dataProviders.ContainsKey(checked((int)connection.ID)))
			{
				continue;
			}
			DataProviderConnectionSettings dataProviderConnectionSettings = new DataProviderConnectionSettings(page.OwnerDocument.Info.Url);
			dataProviderConnectionSettings.Load(page.OwnerDocument, connection.ID, disableConfigChecks);
			DataProvider dataProvider = CreateDataProvider(dataProviderConnectionSettings, disableConfigChecks, page.OwnerDocument.Info.Url);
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

	private void LoadQueries()
	{
		ULS.SendTraceTag(263577u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderManager.LoadQueries");
		foreach (DataRecordset linkedDataRecordset in linkedDataRecordsets)
		{
			Query query = new Query();
			query.Load(linkedDataRecordset);
			DataProvider dataProvider = GetDataProvider(query.ConnectionId);
			dataProvider.AddQuery(query);
		}
	}

	private static void ThrowDataSourceFaultException(FaultException<VisioGraphicsServiceFault> faultException, DataProvider provider)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		FaultCode error = faultException.Detail.Error;
		if ((int)error != 0)
		{
			switch (error - 9)
			{
			case 0:
			case 1:
				ULSEvent.eventVsrvConnectionPermissionDenied.Send(provider.ProviderId, Enum.GetName(typeof(DataProviderType), provider.ProviderType), faultException.Message);
				ThrowDataSourcePermissionFaultException(provider);
				return;
			}
			if ((int)error == 118)
			{
				VisioGraphicsServiceFault val = VisioGraphicsService.GenerateException((FaultCode)108);
				val.Details = provider.GetFirstRecordsetName();
				throw new FaultException<VisioGraphicsServiceFault>(val);
			}
			throw faultException;
		}
		ULSEvent.eventVsrvDataProviderConnectionFailed.Send(provider.ConnectionSettings.ActiveConnectionSettings.ConnectionString, faultException.Message);
		ThrowDataSourceConnectionFaultException(provider);
	}

	private static void ThrowDataSourceFaultException(DbException dbException, DataProvider provider)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (dbException.ErrorCode == -2147217843)
		{
			ULSEvent.eventVsrvConnectionPermissionDenied.Send(provider.ProviderId, Enum.GetName(typeof(DataProviderType), provider.ProviderType), dbException.Message);
			ThrowDataSourcePermissionFaultException(provider);
		}
		else
		{
			ULSEvent.eventVsrvDataProviderConnectionFailed.Send(provider.ConnectionSettings.ActiveConnectionSettings.ConnectionString, dbException.Message);
			ThrowDataSourceConnectionFaultException(provider);
		}
	}

	private static void ThrowDataSourcePermissionFaultException(DataProvider provider)
	{
		VisioGraphicsServiceFault val = VisioGraphicsService.GenerateException((FaultCode)2);
		val.Details = provider.GetFirstRecordsetName();
		throw new FaultException<VisioGraphicsServiceFault>(val);
	}

	private static void ThrowDataSourceConnectionFaultException(DataProvider provider)
	{
		VisioGraphicsServiceFault val = VisioGraphicsService.GenerateException((FaultCode)1);
		val.Details = provider.GetFirstRecordsetName();
		throw new FaultException<VisioGraphicsServiceFault>(val);
	}
}
