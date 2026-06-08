using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeExecutionTierCollection : SPPersistedChildCollection<SPUserCodeExecutionTier>
{
	internal SPUserCodeExecutionTierCollection(SPPersistedObject parent)
		: base(parent, (Comparison<SPUserCodeExecutionTier>)CompareTiers)
	{
	}

	public SPUserCodeExecutionTier Add(string name)
	{
		SPUserCodeExecutionTier sPUserCodeExecutionTier = new SPUserCodeExecutionTier(name, base.Parent);
		sPUserCodeExecutionTier.Update();
		Add(sPUserCodeExecutionTier);
		return sPUserCodeExecutionTier;
	}

	private static int CompareTiers(SPUserCodeExecutionTier x, SPUserCodeExecutionTier y)
	{
		return x.ResourceMaxValue.CompareTo(y.ResourceMaxValue);
	}
}
