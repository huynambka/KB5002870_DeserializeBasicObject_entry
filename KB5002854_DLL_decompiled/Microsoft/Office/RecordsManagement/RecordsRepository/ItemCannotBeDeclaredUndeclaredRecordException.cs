using System;
using Microsoft.Office.RecordsManagement.Internal;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[Serializable]
public sealed class ItemCannotBeDeclaredUndeclaredRecordException : Exception
{
	public ItemCannotBeDeclaredUndeclaredRecordException()
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemCannotBeDeclaredARecord))
	{
	}

	public ItemCannotBeDeclaredUndeclaredRecordException(string message)
		: base(message)
	{
	}
}
