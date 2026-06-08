namespace Microsoft.Office.Server.UserProfiles;

internal class SynchCollection<T, U>
{
	protected int m_batchSize;

	protected Microsoft.Office.Server.UserProfiles.FlushDelegate<T, U> m_flush;

	protected int m_nAdds;

	protected T[] m_rgObjs;

	protected U m_target;

	internal U Target
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SynchCollection(Microsoft.Office.Server.UserProfiles.FlushDelegate<T, U> flush, U target, int batchSize = 10)
	{
	}

	internal virtual void Add(T objAdd)
	{
	}

	internal virtual void FlushAdds()
	{
	}
}
