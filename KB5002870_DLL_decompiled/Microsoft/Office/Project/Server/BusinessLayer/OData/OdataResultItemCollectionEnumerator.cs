using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class OdataResultItemCollectionEnumerator<T> : IEnumerator<T>, IEnumerator, IDisposable
{
	private IProjectServerDataReader reader;

	private IResultItemBuilder builder;

	private bool firstRead = true;

	private bool endOfCollectionNotReached = true;

	private SPMonitoredScope dataReadingMonitoredScope;

	private bool disposed;

	public T Current => (T)builder.ResultItem;

	object IEnumerator.Current => builder.ResultItem;

	internal OdataResultItemCollectionEnumerator(OdataSqlCommand sqlCommand, IODataContext context, IResultItemBuilder builder)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		reader = context.GetCollectionData(sqlCommand);
		dataReadingMonitoredScope = new SPMonitoredScope("Building ODATA resultset. Context ID: " + context.TrackingId.ToString(string.Empty, CultureInfo.InvariantCulture));
		this.builder = builder;
	}

	public bool MoveNext()
	{
		if (!endOfCollectionNotReached)
		{
			return false;
		}
		if (firstRead)
		{
			firstRead = false;
			if (!reader.Read())
			{
				return false;
			}
		}
		builder.InitializeResultItem(reader);
		for (endOfCollectionNotReached = reader.Read(); endOfCollectionNotReached && builder.IsSameItem(reader); endOfCollectionNotReached = reader.Read())
		{
			builder.AppendToResultItem(reader);
		}
		return true;
	}

	public void Reset()
	{
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Reset method is not supported for '{0}'", new object[1] { typeof(OdataResultItemCollectionEnumerator<T>).FullName }));
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			if (reader != null)
			{
				reader.Dispose();
				reader = null;
			}
			if (dataReadingMonitoredScope != null)
			{
				dataReadingMonitoredScope.Dispose();
				dataReadingMonitoredScope = null;
			}
		}
		disposed = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
