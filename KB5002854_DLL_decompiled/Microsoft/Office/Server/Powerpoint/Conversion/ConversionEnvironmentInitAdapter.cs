using System;
using System.Collections.Generic;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal sealed class ConversionEnvironmentInitAdapter : IEnvironmentInitAdapter, IServiceKnownTypes
{
	public void Init()
	{
	}

	public void CheckTimeBomb()
	{
	}

	IEnumerable<Type> IServiceKnownTypes.GetKnownTypes()
	{
		return ConversionMessageList.GetKnownTypes();
	}
}
