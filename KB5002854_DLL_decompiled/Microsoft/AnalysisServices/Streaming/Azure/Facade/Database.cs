using System;
using System.IO;

namespace Microsoft.AnalysisServices.Streaming.Azure.Facade;

internal class Database : IDatabase
{
	private sealed class Cloning : Database
	{
		private readonly Guid m_parentImageId;

		private readonly Uri m_parentDatabaseUri;

		public Cloning(Guid imageId, Guid parentImageId, bool isReadOnly, string tenantName, string parentDatabaseUri)
			: base(imageId, isReadOnly, tenantName)
		{
			m_parentImageId = parentImageId;
			if (!string.IsNullOrWhiteSpace(parentDatabaseUri))
			{
				if (!Uri.IsWellFormedUriString(parentDatabaseUri, UriKind.Absolute))
				{
					throw new ArgumentException("Parent database location must be a valid Uri");
				}
				m_parentDatabaseUri = new Uri(parentDatabaseUri);
			}
		}

		public override IConnection Connect(DatabaseConnectionProperties props)
		{
			return new StreamingServerPoolModule().CloneDatabase(base.ImageId, m_parentImageId, m_parentDatabaseUri, base.Location, this);
		}
	}

	private class DatabaseFactory : IDatabaseFactory
	{
		public IDatabase CreateCloningDatabase(Guid imageId, Guid parentImageId, bool isReadOnly, string tenantName, string parentDatabaseUri)
		{
			return new Cloning(imageId, parentImageId, isReadOnly, tenantName, parentDatabaseUri);
		}

		public IDatabase CreateDatabase(Guid imageId, bool isReadOnly, string tenantName, string loadedDatabaseUri)
		{
			return new Database(imageId, isReadOnly, tenantName, loadedDatabaseUri);
		}

		public IDatabase CreateLoadingDatabase(Guid imageId, Guid itemId, Stream workbookStream, bool isReadOnly, string tenantName)
		{
			return new Loading(imageId, itemId, workbookStream, isReadOnly, tenantName);
		}
	}

	private sealed class Loading : Database
	{
		private readonly Guid m_itemId;

		private readonly Stream m_workbookStream;

		public Loading(Guid imageId, Guid itemId, Stream workbookStream, bool isReadOnly, string tenantName)
			: base(imageId, isReadOnly, tenantName)
		{
			m_itemId = itemId;
			m_workbookStream = workbookStream;
		}

		public override IConnection Connect(DatabaseConnectionProperties props)
		{
			return new StreamingServerPoolModule().LoadDatabase(base.ImageId, m_itemId, m_workbookStream, base.Location, this);
		}
	}

	private static DatabaseFactory factory = new DatabaseFactory();

	public static IDatabaseFactory Factory = factory;

	public Guid ImageId { get; private set; }

	public string TenantName { get; private set; }

	public Uri LoadedDatabaseUri { get; private set; }

	public Microsoft.AnalysisServices.Streaming.Azure.Database InnerDatabase { get; set; }

	public string Location { get; set; }

	public string Name => InnerDatabase.FullyQualifiedDbName;

	public string Server => InnerDatabase.ServerName;

	public int Version { get; set; }

	public bool IsReadOnly { get; private set; }

	public object UsageHandle => null;

	public string LoadedBy { get; set; }

	public string LoadedByUserId { get; set; }

	public bool UnattendedRefresh { get; set; }

	internal Database(Guid imageId, bool readOnly, string tenantName)
		: this(imageId, readOnly, tenantName, string.Empty)
	{
	}

	internal Database(Guid imageId, bool readOnly, string tenantName, string loadedDatabaseUri)
	{
		ImageId = imageId;
		IsReadOnly = readOnly;
		TenantName = tenantName;
		if (!string.IsNullOrWhiteSpace(loadedDatabaseUri))
		{
			if (!Uri.IsWellFormedUriString(loadedDatabaseUri, UriKind.Absolute))
			{
				throw new ArgumentException("Loaded database location must be a valid Uri");
			}
			LoadedDatabaseUri = new Uri(loadedDatabaseUri);
		}
	}

	public virtual IConnection Connect(DatabaseConnectionProperties props)
	{
		return new StreamingServerPoolModule().GetDatabase(ImageId, Location, this);
	}
}
