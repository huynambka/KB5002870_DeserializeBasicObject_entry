using System;
using System.Collections.Concurrent;
using System.ServiceModel;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal static class PolicySyncUtils
{
	public class ServiceProxyPoolErrorData
	{
		public string PeriodicKey { get; set; }

		public string DebugMessage { get; set; }

		public int NumberOfRetries { get; set; }

		public ServiceProxyPoolErrorData()
		{
		}

		public ServiceProxyPoolErrorData(string periodicKey, string debugMessage, int numberOfRetries)
		{
			PeriodicKey = periodicKey;
			DebugMessage = debugMessage;
			NumberOfRetries = numberOfRetries;
		}

		public static ServiceProxyPoolErrorData GetFromString(string data)
		{
			string[] array = data.Split(';');
			ServiceProxyPoolErrorData serviceProxyPoolErrorData = new ServiceProxyPoolErrorData();
			serviceProxyPoolErrorData.PeriodicKey = array[0].Trim().Split(':')[1].Trim();
			serviceProxyPoolErrorData.DebugMessage = array[1].Trim().Split(':')[1].Trim();
			serviceProxyPoolErrorData.NumberOfRetries = int.Parse(array[2].Trim().Split(':')[1].Trim());
			return serviceProxyPoolErrorData;
		}

		public override string ToString()
		{
			return $"PeriodicKey: {PeriodicKey}; DebugMessage: {DebugMessage}; NumberOfRetries: {NumberOfRetries}";
		}
	}

	private static readonly string clientComponentName = "UnifiedPolicySyncAgent";

	public static void DisposeWcfClientGracefully(ICommunicationObject client, ExecutionLog logProvider, bool skipDispose = false)
	{
		try
		{
			GrayException.MapAndReportGrayExceptions(delegate
			{
				if (client == null)
				{
					return;
				}
				bool flag = false;
				try
				{
					if (client.State != CommunicationState.Faulted)
					{
						client.Close();
						flag = true;
					}
				}
				catch (FaultException<PolicySyncTransientFault> ex2)
				{
					logProvider.LogOneEntry(clientComponentName, null, ExecutionLog.EventType.Warning, "Transient Exception: " + ex2.InnerException.ToString(), null);
				}
				catch (FaultException<PolicySyncPermanentFault> ex3)
				{
					logProvider.LogOneEntry(clientComponentName, null, ExecutionLog.EventType.Warning, "Permanent Exception: " + ex3.InnerException.ToString(), null);
				}
				finally
				{
					if (!flag)
					{
						client.Abort();
					}
					if (!skipDispose)
					{
						((IDisposable)client).Dispose();
					}
				}
			});
		}
		catch (GrayException ex)
		{
			logProvider.LogOneEntry(clientComponentName, null, ExecutionLog.EventType.Warning, "Grey Exception:" + ex.ToString(), null);
		}
	}

	public static bool Implies(bool a, bool b)
	{
		if (!a || !b)
		{
			return !a;
		}
		return true;
	}

	public static V GetOrAddSafe<T, V>(this ConcurrentDictionary<T, Lazy<V>> dictionary, T key, Func<T, V> valueFactory)
	{
		Lazy<V> orAdd = dictionary.GetOrAdd(key, new Lazy<V>(() => valueFactory(key), LazyThreadSafetyMode.PublicationOnly));
		return orAdd.Value;
	}
}
