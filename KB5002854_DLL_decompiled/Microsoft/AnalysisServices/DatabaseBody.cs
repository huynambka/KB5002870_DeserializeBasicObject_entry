using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

internal class DatabaseBody : DatabaseBody
{
	public string aggregationPrefix;

	public int processingPriority;

	public string masterDataSourceID;

	public DirectQueryMode directQueryMode;

	public ImpersonationInfo dataSourceImpersonationInfo;

	public DimensionCollection dimensions;

	public CubeCollection cubes;

	public MiningStructureCollection miningStructures;

	public AssemblyCollection assemblies;

	public DataSourceCollection dataSources;

	public DataSourceViewCollection dataSourceViews;

	public AccountCollection accounts;

	public RoleCollection roles;

	public DatabasePermissionCollection databasePermissions;

	public DatabaseBody(Database parent)
		: base((Database)(object)parent)
	{
		dimensions = new DimensionCollection(parent);
		cubes = new CubeCollection(parent);
		miningStructures = new MiningStructureCollection(parent);
		assemblies = new AssemblyCollection(parent);
		dataSources = new DataSourceCollection(parent);
		dataSourceViews = new DataSourceViewCollection(parent);
		accounts = new AccountCollection(parent);
		roles = new RoleCollection(parent);
		databasePermissions = new DatabasePermissionCollection(parent);
	}
}
