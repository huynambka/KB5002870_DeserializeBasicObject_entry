using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.IndexStorage.Import;
using Microsoft.Ceres.SearchCore.Services.IndexStorage;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;

namespace Microsoft.Ceres.SearchCore.IndexStorage;

public sealed class IndexStorageComponent : AbstractContainerConfigurable, IIndexSystemComponent
{
	private readonly Func<IIndexStorageConfig, IStorage, IIndexStorageServiceInternal> serviceFactory;

	private IIndexStorageServiceInternal service;

	private IIndexStorageConfig config;

	public override Type ConfigurationType => typeof(IIndexStorageConfig);

	[Injected]
	public IStorage Storage { get; set; }

	public string IndexSystem { get; private set; }

	public string IndexCell { get; private set; }

	public IndexStorageComponent()
		: this((IIndexStorageConfig config, IStorage storage) => new IndexStorageService(config, new IndexImportService(config.IndexSystem, config.IndexCell, storage, config.ImportIndex), storage, (ISleeper)new Sleeper()))
	{
	}

	internal IndexStorageComponent(Func<IIndexStorageConfig, IStorage, IIndexStorageServiceInternal> serviceFactory)
	{
		this.serviceFactory = serviceFactory;
	}

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		IIndexStorageConfig val = (IIndexStorageConfig)((newConfiguration is IIndexStorageConfig) ? newConfiguration : null);
		if (val != null)
		{
			IndexSystem = val.IndexSystem;
			IndexCell = val.IndexCell;
			config = val;
		}
	}

	public override void Readying()
	{
		service = serviceFactory(config, Storage);
		service.PrepareStorage();
	}

	[Exposed(External = false)]
	public IIndexStorageService GetIndexStorage(IServiceProperties properties)
	{
		IndexSystemFilter.AddProperties((IIndexSystemComponent)(object)this, (IDictionary<string, object>)properties);
		return (IIndexStorageService)service;
	}
}
