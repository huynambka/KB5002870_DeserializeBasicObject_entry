using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.ReportingServices.DataProcessing;

namespace Microsoft.Office.Access.Reports.Local.DataProcessing;

internal class AdsDataParameterCollection : List<AdsDataParameter>, IDataParameterCollection, IEnumerable<AdsDataParameter>, IEnumerable
{
	private const int DefaultParameterCount = 3;

	public AdsDataParameterCollection()
		: base(3)
	{
	}

	int IDataParameterCollection.Add(IDataParameter parameter)
	{
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if (!(parameter is AdsDataParameter item))
		{
			ULS.SendTraceTag(1664579892u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "An unknown IDataParameter type was passed to the IDataParameterCollection.");
			throw new ArgumentException("IDataParameter is of wrong type.", "parameter");
		}
		int count = base.Count;
		Add(item);
		return count;
	}
}
