using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

internal sealed class WorkManagementServiceIdentityAdapter : IServiceIdentityWithAccessToDatabase
{
	internal const string ServiceGuid = "96404701-72EF-47db-9386-D07A3708D0B0";

	public string Name { get; private set; }

	public Guid Id { get; private set; }

	public string NewUsername { get; private set; }

	public SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn => new SqlDatabaseRole[1] { ContentDatabaseRole.SPDataAccessRole };

	internal static IEnumerable<WorkManagementServiceIdentityAdapter> GetServiceApplicationsIdentities()
	{
		List<WorkManagementServiceIdentityAdapter> list = new List<WorkManagementServiceIdentityAdapter>();
		SPIisWebService val = (from service in ((IEnumerable)SPFarm.Local.Services).OfType<SPIisWebService>()
			where ((object)service).GetType().GUID.Equals(new Guid("96404701-72EF-47db-9386-D07A3708D0B0"))
			select service).FirstOrDefault();
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			foreach (SPIisWebServiceApplication item in ((IEnumerable)((SPService)val).Applications).OfType<SPIisWebServiceApplication>())
			{
				SecurityIdentifier securityIdentifier = item.ApplicationPool.GetSecurityIdentifier();
				string empty = string.Empty;
				try
				{
					empty = securityIdentifier.Translate(typeof(NTAccount)).Value;
				}
				catch (IdentityNotMappedException ex)
				{
					ULS.SendTraceTag(2360206u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "Could not map identity for Work Management Service Application = '{0}'. Exception: {1}.", ((SPPersistedObject)item).Name, ex);
					continue;
				}
				list.Add(new WorkManagementServiceIdentityAdapter
				{
					Name = ((SPPersistedObject)item).Name,
					Id = ((SPPersistedObject)item).Id,
					NewUsername = empty
				});
			}
		}
		return list;
	}
}
