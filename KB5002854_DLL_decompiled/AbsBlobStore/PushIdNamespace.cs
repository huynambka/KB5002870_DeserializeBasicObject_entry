using System;

namespace AbsBlobStore;

public class PushIdNamespace : ThreadLocalStack<PushIdNamespace>
{
	private readonly IdNamespace _idNamespace;

	public static IdNamespace Current
	{
		get
		{
			PushIdNamespace pushIdNamespace = (PushIdNamespace)ThreadLocalStack<PushIdNamespace>.CurrentInstance;
			if (pushIdNamespace == null)
			{
				throw new InvalidOperationException("No IdNamespace exists");
			}
			return pushIdNamespace._idNamespace;
		}
	}

	public PushIdNamespace(IdNamespace idNamespace)
	{
		_idNamespace = idNamespace;
	}
}
