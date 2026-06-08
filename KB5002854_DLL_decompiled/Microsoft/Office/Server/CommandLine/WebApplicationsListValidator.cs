using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.CommandLine;

internal class WebApplicationsListValidator : ParameterValidator
{
	public override string Validate(Field[] fields)
	{
		string strFailureMessage = base.Validate(fields);
		if (strFailureMessage == null)
		{
			ValidatedValue(fields[0].Value, ref strFailureMessage);
		}
		return strFailureMessage;
	}

	internal override object ValidatedValue(string strIn, ref string strFailureMessage)
	{
		if (string.IsNullOrEmpty(strIn))
		{
			return null;
		}
		Collection<string> collection = new Collection<string>();
		string[] array = strIn.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		List<SPWebApplication> list = new List<SPWebApplication>();
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			Uri uri = null;
			SPWebApplication val = null;
			try
			{
				uri = new Uri(array[i]);
				val = SPWebApplication.Lookup(uri);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913912677u, ULSCat.msoulscat_validators_cs, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Failure to get WebApp from URL '{0}': {1}", new object[2]
				{
					array[i],
					ex.ToString()
				}));
			}
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				collection.Add(array[i]);
			}
			else
			{
				list.Add(val);
			}
		}
		if (collection.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (string item in collection)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				else
				{
					flag = false;
				}
				stringBuilder.Append(item);
			}
			strFailureMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Validator_WebApp_Error_InvalidWebApp"), new object[1] { stringBuilder.ToString() });
			return null;
		}
		if (strFailureMessage == null && list.Count > 0)
		{
			return list.ToArray();
		}
		return null;
	}
}
