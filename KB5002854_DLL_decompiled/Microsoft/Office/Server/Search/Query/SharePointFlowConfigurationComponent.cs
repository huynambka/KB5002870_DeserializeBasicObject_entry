using System;
using System.Collections.Concurrent;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

namespace Microsoft.Office.Server.Search.Query;

public class SharePointFlowConfigurationComponent : AbstractContainerConfigurable, ISharePointFlowConfigurationService
{
	private const int ConfigurationUpdateMonitorPollingInterval = 900;

	private ConcurrentDictionary<Guid, SharepointFlowSsaConfiguration> _ssaConfigurations = new ConcurrentDictionary<Guid, SharepointFlowSsaConfiguration>();

	private AutoResetEvent _eventShutdown;

	private Thread _configurationUpdateMonitor;

	private bool _fShutdown;

	public string NodeName { get; private set; }

	public override Type ConfigurationType => typeof(ISharePointFlowConfigurationComponentConfig);

	[Exposed]
	public ISharePointFlowConfigurationService SharePointFlowConfigurationService => (ISharePointFlowConfigurationService)(object)this;

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (newConfiguration == null)
		{
			return;
		}
		if (newConfiguration is ISharePointFlowConfigurationComponentConfig sharePointFlowConfigurationComponentConfig)
		{
			NodeName = sharePointFlowConfigurationComponentConfig.NodeName;
			if (NodeName == null)
			{
				ULS.SendTraceTag(1955668u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Null node name in configuration of SharePoint flow configuration component");
				NodeName = string.Empty;
			}
			_eventShutdown = new AutoResetEvent(initialState: false);
			_configurationUpdateMonitor = new Thread((ThreadStart)delegate
			{
				while (!_eventShutdown.WaitOne(900000))
				{
					foreach (SharepointFlowSsaConfiguration value in _ssaConfigurations.Values)
					{
						value.CheckResultTypesChanged();
					}
				}
			});
			return;
		}
		throw new ConfigException($"Wrong configuration type recieved. Expected: {typeof(ISharePointFlowConfigurationComponentConfig)} Received: {newConfiguration.GetType()}");
	}

	public bool NameNormalizationEnabled(Guid ssaID)
	{
		if (_fShutdown)
		{
			throw new ApplicationException("SharePointFlowConfigurationComponent:service shutdown");
		}
		SharepointFlowSsaConfiguration orAdd = _ssaConfigurations.GetOrAdd(ssaID, SharepointFlowSsaConfiguration.CreateSsaConfiguration);
		return orAdd.SearchApp.NameNormalizationEnabled;
	}

	public int NameNormalizationPreferredNamePID(Guid ssaID)
	{
		if (_fShutdown)
		{
			throw new ApplicationException("SharePointFlowConfigurationComponent:service shutdown");
		}
		SharepointFlowSsaConfiguration orAdd = _ssaConfigurations.GetOrAdd(ssaID, SharepointFlowSsaConfiguration.CreateSsaConfiguration);
		return orAdd.SearchApp.NameNormalizationPreferredNamePID;
	}

	public bool ComputeResultItemType(Guid ssaId, Guid tenantId, IRecord documentRecord, out long resultItemTypeId)
	{
		if (_fShutdown)
		{
			throw new ApplicationException("SharePointFlowConfigurationComponent:service shutdown");
		}
		SharepointFlowSsaConfiguration orAdd = _ssaConfigurations.GetOrAdd(ssaId, SharepointFlowSsaConfiguration.CreateSsaConfiguration);
		ResultTypeCalculator resultTypeCalculator = null;
		ResultTypeCalculator resultTypeCalculator2 = orAdd.GetResultTypeCalculator(tenantId);
		if (tenantId != Guid.Empty && tenantId != SearchObjectOwner.DefaultTenantId)
		{
			resultTypeCalculator = orAdd.GetResultTypeCalculator(Guid.Empty);
		}
		int num = default(int);
		bool flag = ((ExpressionList<int>)resultTypeCalculator2).Execute(documentRecord, ref num);
		if (!flag && resultTypeCalculator != null)
		{
			flag = ((ExpressionList<int>)resultTypeCalculator).Execute(documentRecord, ref num);
		}
		resultItemTypeId = num;
		return flag;
	}

	public bool AlertsEnabled(Guid ssaID)
	{
		if (_fShutdown)
		{
			throw new ApplicationException("SharePointFlowConfigurationComponent:service shutdown");
		}
		SharepointFlowSsaConfiguration orAdd = _ssaConfigurations.GetOrAdd(ssaID, SharepointFlowSsaConfiguration.CreateSsaConfiguration);
		return orAdd.SearchApp.AlertsEnabled;
	}

	private void Shutdown()
	{
		if (!_fShutdown)
		{
			_fShutdown = true;
			_eventShutdown.Set();
			_configurationUpdateMonitor.Join();
			_ssaConfigurations.Clear();
		}
	}

	public override void ShuttingDown()
	{
		Shutdown();
		((AbstractContainerManaged)this).ShuttingDown();
	}

	public override void Deactivating()
	{
		Shutdown();
		((AbstractContainerManaged)this).Deactivating();
	}

	public override void Activating()
	{
		_configurationUpdateMonitor.Start();
		((AbstractContainerManaged)this).Activating();
	}
}
