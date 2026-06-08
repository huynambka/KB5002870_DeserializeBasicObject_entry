using System;
using Microsoft.ReportingServices.DataProcessing;

namespace Microsoft.Office.Access.Reports.Local.DataProcessing;

internal class AdsTransaction : IDbTransaction, IDisposable
{
	void IDbTransaction.Commit()
	{
		throw new NotSupportedException();
	}

	void IDbTransaction.Rollback()
	{
		throw new NotSupportedException();
	}

	public void Dispose()
	{
	}
}
