using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ExcelWebService
{
	private object es;

	private Type esType;

	public ExcelWebService()
	{
		Assembly assembly = null;
		string fullName = Assembly.GetExecutingAssembly().FullName;
		fullName = fullName.Replace("Microsoft.Office.Server.Chart", "Microsoft.Office.Excel.Server.WebServices");
		assembly = Assembly.Load(fullName);
		esType = assembly.GetType("Microsoft.Office.Excel.Server.WebServices.ExcelService");
		es = Activator.CreateInstance(esType);
	}

	public string OpenWorkbook(string workbookPath, string uiCultureName, string dataCultureName)
	{
		string result = "";
		object[] array = null;
		object[] args = new object[4] { workbookPath, uiCultureName, dataCultureName, array };
		if (es != null)
		{
			object obj = esType.InvokeMember("OpenWorkbook", BindingFlags.InvokeMethod, null, es, args, CultureInfo.InvariantCulture);
			result = obj as string;
		}
		return result;
	}

	public void SetCellA1(string sessionId, string sheetName, string rangeName, object cellValue)
	{
		object[] array = null;
		object[] args = new object[5] { sessionId, sheetName, rangeName, cellValue, array };
		if (es != null)
		{
			esType.InvokeMember("SetCellA1", BindingFlags.InvokeMethod, null, es, args, CultureInfo.InvariantCulture);
		}
	}

	public object[] GetRangeA1(string sessionId, string sheetName, string rangeName, bool formatted)
	{
		object[] result = null;
		object[] array = null;
		object[] args = new object[5] { sessionId, sheetName, rangeName, formatted, array };
		if (es != null)
		{
			object obj = esType.InvokeMember("GetRangeA1", BindingFlags.InvokeMethod, null, es, args, CultureInfo.InvariantCulture);
			if (obj != null)
			{
				result = obj as object[];
			}
		}
		return result;
	}

	public void CloseWorkbook(string sessionId)
	{
		object[] array = null;
		object[] args = new object[2] { sessionId, array };
		if (es != null)
		{
			esType.InvokeMember("CloseWorkbook", BindingFlags.InvokeMethod, null, es, args, CultureInfo.InvariantCulture);
		}
	}
}
