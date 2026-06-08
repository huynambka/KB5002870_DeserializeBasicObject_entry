using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Services.Repository;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

public class NlpPropertySet
{
	private const string PropertySetConnectionString = "ContentTransformation/PropertySets";

	private const int MaxRetries = 8;

	private const int TimeoutMilliseconds = 300000;

	private static IPropertySetManagementAgent GetPropertySetManagementAgent(SystemClient client)
	{
		IPropertySetManagementAgent managementAgentClient = ((AbstractSystemClient)client).GetManagementAgentClient<IPropertySetManagementAgent>(((AbstractSystemClient)client).NodeName, "ContentTransformation/PropertySets");
		if (managementAgentClient == null)
		{
			throw new InvalidOperationException("Got a null IPropertySetManagementAgent from the client.");
		}
		((IContextChannel)managementAgentClient).OperationTimeout = TimeSpan.FromMilliseconds(300000.0);
		return managementAgentClient;
	}

	public static IDictionary<string, string> GetProperties(SearchServiceApplication searchApp, string propertyName)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		SystemClient val = null;
		Exception ex = null;
		int num = 0;
		while (++num < 8)
		{
			try
			{
				val = searchApp.AnalyticsTopology.GetSystemClient();
				if (((AbstractSystemClient)val).NodeName == null)
				{
					throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.PowerShell_SetQuerySpellingCorrectionNodeConnectionFailed));
				}
				IPropertySetManagementAgent propertySetManagementAgent = GetPropertySetManagementAgent(val);
				return propertySetManagementAgent.GetPropertySet(propertyName);
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				ex = ex4;
				ULS.SendTraceTag(2168321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetProperties '{0}': Couldn't retrieve property set ({1}), will try again ({2} of {3} attempts)", propertyName, ex4.Message, num, 8);
				Thread.Sleep(num * 1000);
			}
			finally
			{
				if (val != null)
				{
					((AbstractSystemClient)val).Disconnect();
				}
			}
		}
		if (ex != null)
		{
			ULS.SendTraceTag(2168322u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetProperties '{0}': Failed to retrieve property set after {1} retries, returning null. Last exception was: {2}", propertyName, 8, ex);
		}
		return null;
	}

	public static void UpdateProperties(SearchServiceApplication searchApp, IDictionary<string, string> newProperties, string propertyName, string propertyDescription, bool throwOnError = false)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		if (newProperties == null)
		{
			throw new ArgumentNullException("newProperties");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		if (propertyDescription == null)
		{
			throw new ArgumentNullException("propertyDescription");
		}
		Exception ex = null;
		int num = 0;
		while (++num < 8)
		{
			ex = null;
			SystemClient val = null;
			try
			{
				val = searchApp.AnalyticsTopology.GetSystemClient();
				IPropertySetManagementAgent propertySetManagementAgent = GetPropertySetManagementAgent(val);
				propertySetManagementAgent.AddPropertySet(propertyName, propertyDescription, newProperties);
			}
			catch (ThreadAbortException)
			{
				continue;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				ex = ex4;
				ULS.SendTraceTag(2168323u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "UpdateProperties '{0}': Couldn't update property set ({1}), will try again ({2} of {3} attempts)", propertyName, ex4.Message, num, 8);
				Thread.Sleep(num * 1000);
				continue;
			}
			finally
			{
				if (val != null)
				{
					((AbstractSystemClient)val).Disconnect();
				}
			}
			break;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(2168324u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "UpdateProperties '{0}': Failed to update property set after {1} retries. Last exception was: {2}.", propertyName, 8, ex);
			if (throwOnError)
			{
				throw ex;
			}
		}
	}
}
