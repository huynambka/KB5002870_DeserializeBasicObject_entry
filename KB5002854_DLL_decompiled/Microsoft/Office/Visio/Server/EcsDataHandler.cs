using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Office.Excel.Server.WebServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server;

internal sealed class EcsDataHandler : AddonDataHandler, IAsyncResult
{
	private const string ExtendedProperties = "Extended Properties";

	private const string SheetName = "SheetName";

	private const string RangeName = "RangeName";

	private const string Hdr = "HDR=";

	private const string No = "NO";

	private const string SemiColon = ";";

	private OleDbConnectionStringBuilder connectionStringBuilder;

	private DbConnectionStringBuilder queryStringBuilder;

	private ExcelService excelService;

	private HttpContext httpContext;

	private object[] rangeResult;

	private object asyncState;

	private bool completed;

	private string sessionId;

	private int startingRow;

	private int startingColumn;

	private int heightOfRange;

	private int widthOfRange;

	WaitHandle IAsyncResult.AsyncWaitHandle => null;

	object IAsyncResult.AsyncState => asyncState;

	bool IAsyncResult.IsCompleted => completed;

	bool IAsyncResult.CompletedSynchronously => false;

	public override IAsyncResult BeginGetData(HttpContext context, AsyncCallback callback, object state)
	{
		asyncState = state;
		httpContext = context;
		ThreadTask(callback);
		return this;
	}

	public override DataSet EndGetData(IAsyncResult result)
	{
		return base.Source.Data;
	}

	public override void Cancel()
	{
		try
		{
			if (excelService != null && !string.IsNullOrEmpty(sessionId))
			{
				Status[] array = null;
				excelService.CancelRequest(sessionId, ref array);
			}
		}
		catch (Exception ex)
		{
			base.Error = ex;
		}
	}

	private static Type DetermineCommonDenominator(Type type1, Type type2)
	{
		if (type1 == type2)
		{
			return type1;
		}
		if (type1 == null)
		{
			return type2;
		}
		if (type2 == null)
		{
			return type1;
		}
		if (type1 == typeof(string) || type2 == typeof(string))
		{
			return typeof(string);
		}
		if (IsNumericType(type1) && IsNumericType(type2))
		{
			return typeof(double);
		}
		return typeof(string);
	}

	private static bool IsNumericType(Type type)
	{
		if (!(type == typeof(byte)) && !(type == typeof(sbyte)) && !(type == typeof(short)) && !(type == typeof(ushort)) && !(type == typeof(int)) && !(type == typeof(uint)) && !(type == typeof(long)) && !(type == typeof(ulong)) && !(type == typeof(float)))
		{
			return type == typeof(double);
		}
		return true;
	}

	private static Exception ProcessException(Exception exception, string sheetname)
	{
		if (!(exception is SoapException ex))
		{
			return exception;
		}
		if (ex.SubCode == null || ex.SubCode.Code == null)
		{
			return ex;
		}
		string name = ex.SubCode.Code.Name;
		if (string.IsNullOrEmpty(name))
		{
			return ex;
		}
		string text = null;
		switch (name)
		{
		case "InternalError":
			text = StringResourceManager.GetString("ExcelServicesInternalError");
			break;
		case "ExternalDataRefreshFailed":
			text = StringResourceManager.GetString("ExternalDataRefreshFailed");
			break;
		case "FileOpenNotFound":
			text = StringResourceManager.GetString("ExcelFileOpenNotFound");
			break;
		case "OpenWorkbookAccessDenied":
			text = ((SPUtility.ContextCompatibilityLevel != 14) ? string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("FaultDataSourcePermissionError"), new object[1] { sheetname }) : ex.Message);
			break;
		case "ApiInvalidArgument":
		case "ApiInvalidCoordinate":
		case "DimensionAndArrayMismatch":
		case "DiscontiguousRangeNotSupported":
		case "FormulaEditingNotEnabled":
		case "InvalidOrTimedOutSession":
		case "MultipleRequestsOnSession":
		case "ObjectTypeNotSupported":
		case "OperationCanceled":
		case "RangeParseError":
		case "RetryError":
		case "SaveFailed":
		case "SetRangeFailure":
		case "SheetRangeMismatch":
		case "SpecifiedRangeNotFound":
			text = StringResourceManager.GetString("ExcelServicesFailed");
			break;
		default:
			text = ex.Message;
			break;
		}
		return new AddonDataHandlerException(text, ex);
	}

	private void ThreadTask(object state)
	{
		AsyncCallback asyncCallback = (AsyncCallback)state;
		try
		{
			HttpContext.Current = httpContext;
			InternalThreadTask();
		}
		catch (Exception ex)
		{
			try
			{
				base.Error = ProcessException(ex, GetSheetName());
			}
			catch
			{
				base.Error = null;
			}
			if (base.Error == null)
			{
				base.Error = ex;
			}
			ULSEvent.eventVsrvDataProviderConnectionFailed.Send(connectionStringBuilder.ToString(), ex.ToString());
		}
		finally
		{
			sessionId = null;
			excelService = null;
		}
		completed = true;
		asyncCallback(this);
	}

	private void InternalThreadTask()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006e: Expected O, but got Unknown
		connectionStringBuilder = new OleDbConnectionStringBuilder(base.ConnectionString);
		queryStringBuilder = new DbConnectionStringBuilder(useOdbcRules: true);
		queryStringBuilder.ConnectionString = base.QueryString;
		string sheetName = GetSheetName();
		string rangeName = GetRangeName();
		string dataSource = connectionStringBuilder.DataSource;
		if (!ServiceWrapper.CheckDomainCompatability(dataSource))
		{
			throw new AddonDataHandlerException(StringResourceManager.GetString("IncompatibleDomainForExcelFile"));
		}
		ExcelService val = new ExcelService();
		ExcelService val2 = val;
		excelService = val;
		ExcelService val3 = val2;
		try
		{
			sessionId = null;
			Status[] array = null;
			bool flag = false;
			try
			{
				sessionId = excelService.OpenWorkbook(dataSource, string.Empty, string.Empty, ref array);
				excelService.Refresh(sessionId, (string)null, ref array);
				rangeResult = excelService.GetRangeA1(sessionId, sheetName, rangeName, false, ref array);
				flag = true;
			}
			catch (Exception)
			{
				if (string.IsNullOrEmpty(sessionId))
				{
					throw;
				}
			}
			finally
			{
				if (!string.IsNullOrEmpty(sessionId))
				{
					try
					{
						excelService.CloseWorkbook(sessionId, ref array);
					}
					catch
					{
						if (flag)
						{
							throw;
						}
					}
				}
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		ConstructDataSet();
	}

	private string GetSheetName()
	{
		string result = string.Empty;
		if (queryStringBuilder.ContainsKey("SheetName"))
		{
			queryStringBuilder.TryGetValue("SheetName", out var value);
			result = (string)value;
		}
		return result;
	}

	private string GetRangeName()
	{
		string result = string.Empty;
		if (queryStringBuilder.ContainsKey("RangeName"))
		{
			queryStringBuilder.TryGetValue("RangeName", out var value);
			result = (string)value;
		}
		return result;
	}

	private bool IsFirstRowHeader()
	{
		checked
		{
			if (connectionStringBuilder.ContainsKey("Extended Properties"))
			{
				connectionStringBuilder.TryGetValue("Extended Properties", out var value);
				string text = (string)value;
				int num = text.IndexOf("HDR=", StringComparison.Ordinal);
				if (num < 0)
				{
					return true;
				}
				num += "HDR=".Length;
				int num2 = text.IndexOf(";", num, StringComparison.Ordinal);
				if (num2 < 0 || num > num2)
				{
					return true;
				}
				if (string.Compare(text.Substring(num, num2 - num), "NO", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return false;
				}
			}
			return true;
		}
	}

	private void FindRowEdges()
	{
		startingRow = 1;
		int num = rangeResult.Length;
		int num2 = ((object[])rangeResult[0]).Length;
		int num3 = 0;
		bool[] array = new bool[num];
		object[] array2 = rangeResult;
		checked
		{
			for (int i = 0; i < array2.Length; i = unchecked(i + 1))
			{
				object[] array3 = (object[])array2[i];
				int num4 = 0;
				object[] array4 = array3;
				foreach (object obj in array4)
				{
					if (obj == null)
					{
						num4++;
					}
				}
				if (num4 == num2)
				{
					array[num3] = true;
				}
				else
				{
					array[num3] = false;
				}
				num3++;
			}
			bool[] array5 = array;
			for (int k = 0; k < array5.Length && array5[k]; k = unchecked(k + 1))
			{
				startingRow++;
			}
			if (startingRow <= num)
			{
				int num5 = num;
				while (num5 > 0 && array[num5 - 1])
				{
					num--;
					num5--;
				}
				heightOfRange = num - startingRow + 1;
			}
		}
	}

	private void FindColumnEdges()
	{
		startingColumn = 1;
		int num = ((object[])rangeResult[0]).Length;
		int num2 = rangeResult.Length;
		bool[] array = new bool[num];
		checked
		{
			for (int i = 0; i < num; i++)
			{
				int num3 = 0;
				for (int j = 0; j < num2; j++)
				{
					object obj = ((object[])rangeResult[j])[i];
					if (obj == null)
					{
						num3++;
					}
				}
				if (num3 == num2)
				{
					array[i] = true;
				}
				else
				{
					array[i] = false;
				}
			}
			bool[] array2 = array;
			for (int k = 0; k < array2.Length && array2[k]; k = unchecked(k + 1))
			{
				startingColumn++;
			}
			if (startingColumn <= num)
			{
				int num4 = num;
				while (num4 > 0 && array[num4 - 1])
				{
					num--;
					num4--;
				}
				widthOfRange = num - startingColumn + 1;
			}
		}
	}

	private void RemoveDeletedColumns()
	{
		int count = base.Source.Data.Tables[0].Columns.Count;
		if (widthOfRange >= count)
		{
			return;
		}
		checked
		{
			int num = startingColumn + widthOfRange - 1;
			ArrayList arrayList = new ArrayList();
			for (int i = 1; i <= count; i++)
			{
				if (i < startingColumn || i > num)
				{
					arrayList.Add(base.Source.Data.Tables[0].Columns[i - 1].ColumnName);
				}
			}
			foreach (string item in arrayList)
			{
				base.Source.Data.Tables[0].Columns.Remove(item);
			}
		}
	}

	private void DetermineColumnNames(bool isFirstRowHeader)
	{
		int count = base.Source.Data.Tables[0].Columns.Count;
		checked
		{
			int num = startingColumn + widthOfRange;
			if (isFirstRowHeader || widthOfRange > count)
			{
				DataTable dataTable = base.Source.Data.Tables[0];
				CultureInfo locale = dataTable.Locale;
				base.Source.Data.Tables.Remove(dataTable);
				dataTable = new DataTable();
				base.Source.Data.Tables.Add(dataTable);
				dataTable.Locale = locale;
				for (int i = startingColumn; i < num; i++)
				{
					object obj = (isFirstRowHeader ? ((object[])rangeResult[startingRow - 1])[i - 1] : null);
					string text;
					if (obj == null)
					{
						text = string.Format(CultureInfo.InvariantCulture, "F{0}", new object[1] { i - startingColumn + 1 });
						while (base.Source.Data.Tables[0].Columns.IndexOf(text) != -1)
						{
							text += "1";
						}
					}
					else
					{
						text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { obj });
						int num2 = 0;
						string text2 = text;
						while (base.Source.Data.Tables[0].Columns.IndexOf(text2) != -1)
						{
							num2++;
							text2 = text + num2;
						}
						text = text2;
					}
					text = MakeValidColumnName(text);
					DataColumn column = new DataColumn(text);
					base.Source.Data.Tables[0].Columns.Add(column);
				}
			}
			else if (widthOfRange < count)
			{
				RemoveDeletedColumns();
			}
		}
	}

	private static string MakeValidColumnName(string nameID)
	{
		string text = ((nameID.Length > 64) ? nameID.Substring(0, 64) : nameID);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in text)
		{
			switch (c)
			{
			case '.':
				stringBuilder.Append('#');
				continue;
			case '[':
				stringBuilder.Append('(');
				continue;
			case ']':
				stringBuilder.Append(')');
				continue;
			case '!':
			case '`':
				stringBuilder.Append('_');
				continue;
			}
			if (c < ' ')
			{
				stringBuilder.Append('_');
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private void DetermineColumnTypes(bool isFirstRowHeader)
	{
		int num = -1;
		if (isFirstRowHeader)
		{
			if (rangeResult.Length > 1)
			{
				num = 1;
			}
		}
		else if (rangeResult.Length > 0)
		{
			num = 0;
		}
		if (num < 0)
		{
			return;
		}
		Type type = null;
		for (int i = 0; i < widthOfRange; i = checked(i + 1))
		{
			type = DetermineColumnType(i, num);
			if (type != null)
			{
				base.Source.Data.Tables[0].Columns[i].DataType = type;
			}
		}
	}

	private Type DetermineColumnType(int colIndex, int rowIndexStart)
	{
		Type type = null;
		if (rangeResult == null || rangeResult.Length == 0 || rowIndexStart >= rangeResult.Length)
		{
			return null;
		}
		int num = Math.Min(rangeResult.Length, 8);
		int i = rowIndexStart;
		object[] array = null;
		object obj = null;
		for (; i < num; i = checked(i + 1))
		{
			if (!(type != typeof(string)))
			{
				break;
			}
			if (rangeResult[i] is object[] array2 && colIndex < array2.Length)
			{
				obj = array2[colIndex];
				if (obj != null)
				{
					type = DetermineCommonDenominator(type, obj.GetType());
				}
			}
		}
		if (type == null)
		{
			type = typeof(string);
		}
		return type;
	}

	private void ConstructDataSet()
	{
		FindRowEdges();
		FindColumnEdges();
		if (heightOfRange < 1 || widthOfRange < 1)
		{
			base.Source.Data.Tables.Remove(base.Source.Data.Tables[0]);
			return;
		}
		bool flag = IsFirstRowHeader();
		DetermineColumnNames(flag);
		DetermineColumnTypes(flag);
		checked
		{
			for (int i = 0; i < heightOfRange; i++)
			{
				if (flag && i == 0)
				{
					continue;
				}
				DataRow dataRow = base.Source.Data.Tables[0].NewRow();
				for (int j = 0; j < widthOfRange; j++)
				{
					object obj = ((object[])rangeResult[i + startingRow - 1])[j + startingColumn - 1];
					if (obj != null)
					{
						dataRow[j] = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { obj });
					}
					else
					{
						dataRow[j] = DBNull.Value;
					}
				}
				base.Source.Data.Tables[0].Rows.Add(dataRow);
			}
		}
	}
}
