using System;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class EnvironmentInitAdapterBase : IEnvironmentInitAdapter
{
	public virtual void Init()
	{
		throw new NotImplementedException();
	}

	public virtual void CheckTimeBomb()
	{
		throw new NotImplementedException();
	}
}
