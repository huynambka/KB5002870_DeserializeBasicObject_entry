using System;
using Microsoft.AnalysisServices.Streaming.Internal;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

internal sealed class Connection : IConnection, IDisposable, ICloneable
{
	private const int BufferSize = 4096;

	private TrackedObjectReference<Allocation> allocationReference;

	private Database database;

	private string userName;

	private object usageHandle;

	string IConnection.UserName
	{
		get
		{
			return userName;
		}
		set
		{
			userName = value;
		}
	}

	object IConnection.UsageHandle
	{
		get
		{
			return usageHandle;
		}
		set
		{
			usageHandle = value;
		}
	}

	public Database Database => database;

	IDatabase IConnection.Database => Database;

	internal Connection(TrackedObjectReference<Allocation> allocationReference)
	{
		this.allocationReference = allocationReference;
		this.allocationReference.Value.EnsureLoaded();
		database = allocationReference.Value.Database;
	}

	public IConnection Clone()
	{
		return new Connection(allocationReference.Clone());
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public void Close()
	{
		if (allocationReference != null)
		{
			allocationReference.Release();
			allocationReference = null;
		}
	}

	void IDisposable.Dispose()
	{
		Close();
	}

	string IConnection.GetAccessToken(string userId, BIServiceType serviceType, DatabaseAccess access)
	{
		return string.Empty;
	}

	public bool IsLicenseRequired(uint algorithmId, byte[] algorithmParams, out byte[] additionalDecisionData)
	{
		additionalDecisionData = null;
		return false;
	}
}
