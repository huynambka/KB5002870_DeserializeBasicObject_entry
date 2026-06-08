using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.Project;

internal static class Util
{
	public static SPUser GetSPUser(SPListItem item, string strField)
	{
		if (string.IsNullOrEmpty(strField))
		{
			return null;
		}
		SPFieldUser val;
		try
		{
			SPField fieldByInternalName = ((SPItem)item).Fields.GetFieldByInternalName(strField);
			val = (SPFieldUser)(object)((fieldByInternalName is SPFieldUser) ? fieldByInternalName : null);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(137352u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Cannot query the field {0}: {1}", strField, ex.Message);
			return null;
		}
		if (val != null && ((SPItem)item)[strField] != null)
		{
			object fieldValue = ((SPField)val).GetFieldValue(((SPItem)item)[strField].ToString());
			SPFieldUserValue val2 = (SPFieldUserValue)((fieldValue is SPFieldUserValue) ? fieldValue : null);
			if (val2 != null)
			{
				return val2.User;
			}
		}
		return null;
	}
}
