using System;
using System.Data;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class DbStreamingAdapterObject : IStreamingAdapterObject, IDisposable
{
	private Stream stream;

	private IDataReader dataReader;

	private bool disposed;

	public DbStreamingAdapterObject(Stream stream, IDataReader dataReader)
	{
		this.stream = stream;
		this.dataReader = dataReader;
	}

	~DbStreamingAdapterObject()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public Stream GetStream()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		return stream;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed && disposing)
		{
			if (stream != null)
			{
				stream.Dispose();
			}
			dataReader.Close();
			dataReader.Dispose();
		}
		disposed = true;
	}
}
