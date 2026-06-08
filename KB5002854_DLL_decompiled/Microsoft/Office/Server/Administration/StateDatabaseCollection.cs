using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("967ccd57-b31a-48fa-89ab-29ee5b673bd4")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class StateDatabaseCollection : SPPersistedDependencyCollection<StateDatabase>
{
	internal const int DefaultDatabaseWeight = 1;

	internal StateDatabase[] WeightedDatabases => GenerateWeightedDatabases();

	public StateDatabaseCollection(StateServiceApplication app)
		: base((SPPersistedObject)(object)app)
	{
	}

	internal StateDatabase[] ToArray()
	{
		return new List<StateDatabase>((IEnumerable<StateDatabase>)(object)this).ToArray();
	}

	private StateDatabase[] GenerateWeightedDatabases()
	{
		checked
		{
			List<StateDatabase> list = new List<StateDatabase>(((SPPersistedObjectCollection<StateDatabase>)(object)this).Count * 10);
			foreach (StateDatabase item in (SPPersistedObjectCollection<StateDatabase>)(object)this)
			{
				if (item.AcceptingNewConnections)
				{
					int num = item.Weight;
					if (num < 0 || num > 10)
					{
						ULS.SendTraceTag(1651322977u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabaseCollection.GenerateWeightedDatabases weight of {0} is out of range.", num);
						num = 1;
					}
					for (int i = 0; i < num; i++)
					{
						list.Add(item);
					}
				}
			}
			return list.ToArray();
		}
	}

	internal StateDatabase CreateAndAdd(SPDatabaseParameters databaseParameters)
	{
		ULS.SendTraceTag(946562658u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateDatabaseCollection.CreateAndAdd called.");
		databaseParameters.Validate((SPDatabaseValidation)1);
		databaseParameters.EnsureServiceInstance();
		StateDatabase stateDatabase = new StateDatabase((StateServiceApplication)(object)((SPPersistedObjectCollection<StateDatabase>)(object)this).Parent, databaseParameters, 1);
		((SPPersistedObject)stateDatabase).Provision();
		ULSCat msoulscat_stateservice = ULSCat.msoulscat_stateservice;
		object[] array = new object[3]
		{
			((SPPersistedObject)stateDatabase).Name,
			null,
			null
		};
		_ = ((SPPersistedObject)stateDatabase).Id;
		array[1] = ((SPPersistedObject)stateDatabase).Id.ToString();
		array[2] = ((SPDatabase)stateDatabase).Exists.ToString(CultureInfo.InvariantCulture);
		ULS.SendTraceTag(946562659u, msoulscat_stateservice, ULSTraceLevel.High, "StateDatabaseCollection.CreateAndAdd() Created database {0} ({1}) (Exists={2})", array);
		return stateDatabase;
	}

	internal void Add(StateDatabase database)
	{
		if ((SPPersistedObject)(object)database == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651322978u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabaseCollection.Add null database");
			throw new ArgumentNullException("database");
		}
		database.ServiceApplication = (StateServiceApplication)(object)((SPPersistedObjectCollection<StateDatabase>)(object)this).Parent;
		((SPPersistedObject)database).Update();
	}
}
