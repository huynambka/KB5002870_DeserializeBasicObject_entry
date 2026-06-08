using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class OdataResultItemCollection<T> : IEnumerable<T>, IEnumerable, IDisposable
{
	private OdataResultItemCollectionEnumerator<T> enumerator;

	private bool disposed;

	protected OdataResultItemCollection(IODataContext context, OdataSqlCommand sqlCommand, IResultItemBuilder builder)
	{
		enumerator = new OdataResultItemCollectionEnumerator<T>(sqlCommand, context, builder);
	}

	public IEnumerator<T> GetEnumerator()
	{
		OdataResultItemCollectionEnumerator<T> odataResultItemCollectionEnumerator = enumerator;
		if (odataResultItemCollectionEnumerator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot enumerate {0} more than once", new object[1] { typeof(OdataResultItemCollection<T>).FullName }));
		}
		enumerator = null;
		return odataResultItemCollectionEnumerator;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		OdataResultItemCollectionEnumerator<T> odataResultItemCollectionEnumerator = enumerator;
		if (odataResultItemCollectionEnumerator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot enumerate {0} more than once", new object[1] { typeof(OdataResultItemCollection<T>).FullName }));
		}
		enumerator = null;
		return odataResultItemCollectionEnumerator;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && enumerator != null)
			{
				enumerator.Dispose();
				enumerator = null;
			}
			disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
