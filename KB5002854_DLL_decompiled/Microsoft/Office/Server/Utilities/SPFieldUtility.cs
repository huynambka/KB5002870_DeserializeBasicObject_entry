using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal sealed class SPFieldUtility
{
	private SPFieldUtility()
	{
	}

	public static SPField GetFieldFromInternalName(SPFieldCollection fields, string internalName)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if (val != null && val.InternalName == internalName)
			{
				return val;
			}
		}
		return null;
	}
}
