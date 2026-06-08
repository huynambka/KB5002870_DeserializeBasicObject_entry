using System;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("C71AE9B5-7FA4-4A48-8A96-3E2A789214B1")]
public sealed class SynchronizeInfo
{
	private string databaseID;

	private string source;

	private SynchronizeSecurity synchronizeSecurity;

	private bool applyCompression;

	public string DatabaseID
	{
		get
		{
			return databaseID;
		}
		set
		{
			value = Utils.Trim(value);
			if (value != null && !Utils.IsSyntacticallyValidID(value, typeof(Database), out var error))
			{
				throw new ArgumentException(error);
			}
			databaseID = value;
		}
	}

	public string Source
	{
		get
		{
			return source;
		}
		set
		{
			source = value;
		}
	}

	public SynchronizeSecurity SynchronizeSecurity
	{
		get
		{
			return synchronizeSecurity;
		}
		set
		{
			synchronizeSecurity = value;
		}
	}

	public bool ApplyCompression
	{
		get
		{
			return applyCompression;
		}
		set
		{
			applyCompression = value;
		}
	}

	public SynchronizeInfo()
		: this(null, null, SynchronizeSecurity.CopyAll, applyCompression: false)
	{
	}

	public SynchronizeInfo(string databaseID, string source)
		: this(databaseID, source, SynchronizeSecurity.CopyAll, applyCompression: false)
	{
	}

	public SynchronizeInfo(string databaseID, string source, SynchronizeSecurity synchronizeSecurity)
		: this(databaseID, source, synchronizeSecurity, applyCompression: false)
	{
	}

	public SynchronizeInfo(string databaseID, string source, bool applyCompression)
		: this(databaseID, source, SynchronizeSecurity.CopyAll, applyCompression)
	{
	}

	public SynchronizeInfo(string databaseID, string source, SynchronizeSecurity synchronizeSecurity, bool applyCompression)
	{
		this.databaseID = databaseID;
		this.source = source;
		this.synchronizeSecurity = synchronizeSecurity;
		this.applyCompression = applyCompression;
	}
}
