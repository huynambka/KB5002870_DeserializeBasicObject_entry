using System;
using System.IO;
using Microsoft.Office.Visio.Server.GraphicsServer;

namespace Microsoft.Office.Visio.Server;

internal abstract class AbstractFile : IDisposable
{
	public enum LockedType
	{
		None,
		Exclusive,
		Shared
	}

	public const string LockId = "29358ec1-e813-4793-8e70-ed0344e7b73c";

	public static readonly TimeSpan LockTimeout = TimeSpan.FromMinutes(1.0);

	public static AbstractFile Implementation = new SharePointFile();

	public abstract Uri Url { get; }

	public abstract Guid UniqueID { get; }

	public abstract string ETag { get; }

	public abstract bool RequiresCheckout { get; }

	public abstract bool ReadOnly { get; }

	public abstract bool ViewOnly { get; }

	public abstract AbstractFile GetFile(Uri fileUrl, object userToken, string fileGuid = null);

	public abstract void AcquireLock(string clientId, string lockId, TimeSpan timeout);

	public abstract void ReleaseLock(string clientId, string lockId);

	public abstract Stream OpenStream();

	public abstract void SaveStream();

	public abstract void Close();

	public abstract string[] CreateBreadcrumbsInfo();

	void IDisposable.Dispose()
	{
		Close();
	}
}
