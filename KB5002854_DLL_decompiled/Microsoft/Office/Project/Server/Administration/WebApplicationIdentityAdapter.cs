using System;
using Microsoft.Office.Project.Server.Data;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

internal class WebApplicationIdentityAdapter : IServiceIdentityWithAccessToDatabase
{
	public string Name { get; private set; }

	public Guid Id { get; private set; }

	public SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn => new SqlDatabaseRole[1] { ContentDatabaseRole.SPDataAccessRole };

	public string NewUsername { get; private set; }

	public static IServiceIdentityWithAccessToDatabase GetInstance(SPWebApplication webApp)
	{
		WebApplicationIdentityAdapter webApplicationIdentityAdapter = new WebApplicationIdentityAdapter();
		webApplicationIdentityAdapter.Name = ((SPPersistedObject)webApp).Name;
		webApplicationIdentityAdapter.Id = ((SPPersistedObject)webApp).Id;
		webApplicationIdentityAdapter.NewUsername = ((SPProcessIdentity)webApp.ApplicationPool).Username;
		return webApplicationIdentityAdapter;
	}
}
