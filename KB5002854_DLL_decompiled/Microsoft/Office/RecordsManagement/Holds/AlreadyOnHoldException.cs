using System;
using Microsoft.Office.RecordsManagement.Internal;

namespace Microsoft.Office.RecordsManagement.Holds;

[Serializable]
public sealed class AlreadyOnHoldException : Exception
{
	public AlreadyOnHoldException()
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemOnHold))
	{
	}
}
