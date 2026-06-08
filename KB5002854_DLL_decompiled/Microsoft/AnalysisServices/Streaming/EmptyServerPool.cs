using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.AnalysisServices.Streaming;

internal class EmptyServerPool : IBaseServerPool, IDisposable
{
	private class Factory : IDatabaseFactory
	{
		public IDatabase CreateCloningDatabase(Guid imageId, Guid parentImageId, bool isReadOnly, string tenantName, string parentDatabaseUri)
		{
			throw CannotLoadIntoEmptyServerPool;
		}

		public IDatabase CreateDatabase(Guid imageId, bool isReadOnly, string tenantName, string loadedDatabaseUri)
		{
			throw CannotLoadIntoEmptyServerPool;
		}

		public IDatabase CreateLoadingDatabase(Guid imageId, Guid itemId, Stream workbookStream, bool isReadOnly, string tenantName)
		{
			throw CannotLoadIntoEmptyServerPool;
		}
	}

	private static readonly IBaseServerPool instance = new EmptyServerPool();

	private readonly ICollection<string> servers = new string[0];

	public static IBaseServerPool Instance => instance;

	public IDatabaseFactory DatabaseFactory => new Factory();

	public ICollection<string> Servers
	{
		get
		{
			return new string[0];
		}
		set
		{
			throw NoModifyingEmptyServerPool;
		}
	}

	public string ClientCertificateThumbprint { get; set; }

	private static Exception NoModifyingEmptyServerPool => new InvalidOperationException("Can't operate on empty server pool.");

	private static Exception CannotLoadIntoEmptyServerPool => new ServerNotFoundException("There are no servers available or actively being initialized.");

	private EmptyServerPool()
	{
	}

	public void Initialize(Guid serviceId)
	{
		ServerPool.Diagnostics.LogVerbose("Initializing empty serverpool: {0}", serviceId);
	}

	public void Dispose()
	{
	}
}
