using System;
using System.IO;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal static class RebalancerUtil
{
	public static int GetPropertyWriteDefaultIfNotFound(SearchServiceApplication ssa, string propertyName, int defaultValue)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("SearchServiceApplication 'ssa' is null.");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentException("String 'propertyName' is null or empty.");
		}
		int result = defaultValue;
		int num = 3;
		for (int i = 0; i < num; i++)
		{
			try
			{
				object property = ssa.GetProperty(propertyName);
				if (property != null)
				{
					int result2 = 0;
					if (int.TryParse(property.ToString(), out result2))
					{
						result = result2;
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				if (ex is FileNotFoundException || (ex is FaultException<ExceptionDetail> && ((FaultException<ExceptionDetail>)ex).Detail.Type.Contains(typeof(FileNotFoundException).Name)))
				{
					ULS.SendTraceTag(1955725u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Property {0} does not exist.  Will create property with default value '{1}'.  Exception: '{2}'", propertyName, defaultValue, ex.ToString());
					try
					{
						ssa.SetProperty(propertyName, defaultValue);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1955726u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SetProperty for property {0} failed with exception '{1}'", propertyName, ex2.ToString());
					}
					return result;
				}
				ULS.SendTraceTag(1955727u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetProperty {0} failed at retry {1} with exception '{2}',", propertyName, i, ex.ToString());
				if (i == num - 1)
				{
					ULS.SendTraceTag(16868948u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetProperty {0} failed with exception '{1}'. Reached max retries, exception is thrown.", propertyName, ex.Message);
					throw ex;
				}
				ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
			}
		}
		return result;
	}
}
