using System;
using System.Collections.Generic;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class WacSqmAdapterBase : SqmAdapterBase, IWacSqmAdapter, ISqmAdapter
{
	public virtual WacHostId WacHostId
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public virtual IDictionary<Sqm.Datapoint, uint> GetCommonDatapoints()
	{
		throw new NotImplementedException();
	}
}
