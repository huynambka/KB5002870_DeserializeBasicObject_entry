using System.Collections;

namespace Microsoft.Office.Server.UserProfiles;

internal abstract class ProfileTreeBase
{
	protected Hashtable m_htProfileTreeNodes;

	public abstract Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase this[long recordId] { get; }

	public ProfileTreeBase()
	{
	}

	public Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase GetNodeFromTree(long recordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Clear()
	{
	}

	public abstract bool Add(long recordId);
}
