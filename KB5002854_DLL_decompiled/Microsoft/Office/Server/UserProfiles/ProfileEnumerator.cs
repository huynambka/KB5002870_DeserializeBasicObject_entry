using System.Collections;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileEnumerator<T> : IEnumerator where T : ProfileManagerBase
{
	public object Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileEnumerator(T profileManager, bool listAllNonDeleted, bool? deltaImport)
	{
	}

	public ProfileEnumerator(T profileManager)
	{
	}

	internal ProfileEnumerator(T profileManager, long recordId, int pageSize)
	{
	}

	public bool MoveNext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Reset()
	{
	}
}
