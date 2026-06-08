using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
[WebServiceBinding(Name = "ExcelServiceSoap", Namespace = "http://schemas.microsoft.com/office/excel/server/webservices")]
[XmlInclude(typeof(TypeExporter))]
[XmlInclude(typeof(object[]))]
public class ExcelService : SoapHttpClientProtocol
{
	private SendOrPostCallback GetApiVersionOperationCompleted;

	private SendOrPostCallback NewWorkbookOperationCompleted;

	private SendOrPostCallback OpenWorkbookForEditingOperationCompleted;

	private SendOrPostCallback OpenWorkbookOperationCompleted;

	private SendOrPostCallback CloseWorkbookOperationCompleted;

	private SendOrPostCallback RefreshOperationCompleted;

	private SendOrPostCallback SaveWorkbookOperationCompleted;

	private SendOrPostCallback SaveWorkbookCopyOperationCompleted;

	private SendOrPostCallback CalculateOperationCompleted;

	private SendOrPostCallback CalculateA1OperationCompleted;

	private SendOrPostCallback GetRangeOperationCompleted;

	private SendOrPostCallback GetRangeA1OperationCompleted;

	private SendOrPostCallback GetCellOperationCompleted;

	private SendOrPostCallback GetCellA1OperationCompleted;

	private SendOrPostCallback GetPublishedItemNamesOperationCompleted;

	private SendOrPostCallback GetSheetNamesOperationCompleted;

	private SendOrPostCallback GetParametersOperationCompleted;

	private SendOrPostCallback SetRangeOperationCompleted;

	private SendOrPostCallback SetRangeA1OperationCompleted;

	private SendOrPostCallback SetCellOperationCompleted;

	private SendOrPostCallback SetCellA1OperationCompleted;

	private SendOrPostCallback CalculateWorkbookOperationCompleted;

	private SendOrPostCallback GetSessionInformationOperationCompleted;

	private SendOrPostCallback CancelRequestOperationCompleted;

	private SendOrPostCallback GetWorkbookOperationCompleted;

	private SendOrPostCallback SetParametersOperationCompleted;

	private SendOrPostCallback SetCalculationOptionsOperationCompleted;

	public event GetApiVersionCompletedEventHandler GetApiVersionCompleted;

	public event NewWorkbookCompletedEventHandler NewWorkbookCompleted;

	public event OpenWorkbookForEditingCompletedEventHandler OpenWorkbookForEditingCompleted;

	public event OpenWorkbookCompletedEventHandler OpenWorkbookCompleted;

	public event CloseWorkbookCompletedEventHandler CloseWorkbookCompleted;

	public event RefreshCompletedEventHandler RefreshCompleted;

	public event SaveWorkbookCompletedEventHandler SaveWorkbookCompleted;

	public event SaveWorkbookCopyCompletedEventHandler SaveWorkbookCopyCompleted;

	public event CalculateCompletedEventHandler CalculateCompleted;

	public event CalculateA1CompletedEventHandler CalculateA1Completed;

	public event GetRangeCompletedEventHandler GetRangeCompleted;

	public event GetRangeA1CompletedEventHandler GetRangeA1Completed;

	public event GetCellCompletedEventHandler GetCellCompleted;

	public event GetCellA1CompletedEventHandler GetCellA1Completed;

	public event GetPublishedItemNamesCompletedEventHandler GetPublishedItemNamesCompleted;

	public event GetSheetNamesCompletedEventHandler GetSheetNamesCompleted;

	public event GetParametersCompletedEventHandler GetParametersCompleted;

	public event SetRangeCompletedEventHandler SetRangeCompleted;

	public event SetRangeA1CompletedEventHandler SetRangeA1Completed;

	public event SetCellCompletedEventHandler SetCellCompleted;

	public event SetCellA1CompletedEventHandler SetCellA1Completed;

	public event CalculateWorkbookCompletedEventHandler CalculateWorkbookCompleted;

	public event GetSessionInformationCompletedEventHandler GetSessionInformationCompleted;

	public event CancelRequestCompletedEventHandler CancelRequestCompleted;

	public event GetWorkbookCompletedEventHandler GetWorkbookCompleted;

	public event SetParametersCompletedEventHandler SetParametersCompleted;

	public event SetCalculationOptionsCompletedEventHandler SetCalculationOptionsCompleted;

	public ExcelService()
	{
		base.Url = "http://jboleyvm-t5/_vti_bin/excelservice.asmx";
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetApiVersion", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetApiVersion(out Status[] status)
	{
		object[] array = Invoke("GetApiVersion", new object[0]);
		status = (Status[])array[1];
		return (string)array[0];
	}

	public IAsyncResult BeginGetApiVersion(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetApiVersion", new object[0], callback, asyncState);
	}

	public string EndGetApiVersion(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (string)array[0];
	}

	public void GetApiVersionAsync()
	{
		GetApiVersionAsync(null);
	}

	public void GetApiVersionAsync(object userState)
	{
		if (GetApiVersionOperationCompleted == null)
		{
			GetApiVersionOperationCompleted = OnGetApiVersionOperationCompleted;
		}
		InvokeAsync("GetApiVersion", new object[0], GetApiVersionOperationCompleted, userState);
	}

	private void OnGetApiVersionOperationCompleted(object arg)
	{
		if (this.GetApiVersionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetApiVersionCompleted(this, new GetApiVersionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/NewWorkbook", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string NewWorkbook(string path, string uiCultureName, string dataCultureName, out Status[] status)
	{
		object[] array = Invoke("NewWorkbook", new object[3] { path, uiCultureName, dataCultureName });
		status = (Status[])array[1];
		return (string)array[0];
	}

	public IAsyncResult BeginNewWorkbook(string path, string uiCultureName, string dataCultureName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("NewWorkbook", new object[3] { path, uiCultureName, dataCultureName }, callback, asyncState);
	}

	public string EndNewWorkbook(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (string)array[0];
	}

	public void NewWorkbookAsync(string path, string uiCultureName, string dataCultureName)
	{
		NewWorkbookAsync(path, uiCultureName, dataCultureName, null);
	}

	public void NewWorkbookAsync(string path, string uiCultureName, string dataCultureName, object userState)
	{
		if (NewWorkbookOperationCompleted == null)
		{
			NewWorkbookOperationCompleted = OnNewWorkbookOperationCompleted;
		}
		InvokeAsync("NewWorkbook", new object[3] { path, uiCultureName, dataCultureName }, NewWorkbookOperationCompleted, userState);
	}

	private void OnNewWorkbookOperationCompleted(object arg)
	{
		if (this.NewWorkbookCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.NewWorkbookCompleted(this, new NewWorkbookCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/OpenWorkbookForEditing", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string OpenWorkbookForEditing(string workbookPath, string uiCultureName, string dataCultureName, out Status[] status)
	{
		object[] array = Invoke("OpenWorkbookForEditing", new object[3] { workbookPath, uiCultureName, dataCultureName });
		status = (Status[])array[1];
		return (string)array[0];
	}

	public IAsyncResult BeginOpenWorkbookForEditing(string workbookPath, string uiCultureName, string dataCultureName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("OpenWorkbookForEditing", new object[3] { workbookPath, uiCultureName, dataCultureName }, callback, asyncState);
	}

	public string EndOpenWorkbookForEditing(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (string)array[0];
	}

	public void OpenWorkbookForEditingAsync(string workbookPath, string uiCultureName, string dataCultureName)
	{
		OpenWorkbookForEditingAsync(workbookPath, uiCultureName, dataCultureName, null);
	}

	public void OpenWorkbookForEditingAsync(string workbookPath, string uiCultureName, string dataCultureName, object userState)
	{
		if (OpenWorkbookForEditingOperationCompleted == null)
		{
			OpenWorkbookForEditingOperationCompleted = OnOpenWorkbookForEditingOperationCompleted;
		}
		InvokeAsync("OpenWorkbookForEditing", new object[3] { workbookPath, uiCultureName, dataCultureName }, OpenWorkbookForEditingOperationCompleted, userState);
	}

	private void OnOpenWorkbookForEditingOperationCompleted(object arg)
	{
		if (this.OpenWorkbookForEditingCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.OpenWorkbookForEditingCompleted(this, new OpenWorkbookForEditingCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/OpenWorkbook", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string OpenWorkbook(string workbookPath, string uiCultureName, string dataCultureName, out Status[] status)
	{
		object[] array = Invoke("OpenWorkbook", new object[3] { workbookPath, uiCultureName, dataCultureName });
		status = (Status[])array[1];
		return (string)array[0];
	}

	public IAsyncResult BeginOpenWorkbook(string workbookPath, string uiCultureName, string dataCultureName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("OpenWorkbook", new object[3] { workbookPath, uiCultureName, dataCultureName }, callback, asyncState);
	}

	public string EndOpenWorkbook(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (string)array[0];
	}

	public void OpenWorkbookAsync(string workbookPath, string uiCultureName, string dataCultureName)
	{
		OpenWorkbookAsync(workbookPath, uiCultureName, dataCultureName, null);
	}

	public void OpenWorkbookAsync(string workbookPath, string uiCultureName, string dataCultureName, object userState)
	{
		if (OpenWorkbookOperationCompleted == null)
		{
			OpenWorkbookOperationCompleted = OnOpenWorkbookOperationCompleted;
		}
		InvokeAsync("OpenWorkbook", new object[3] { workbookPath, uiCultureName, dataCultureName }, OpenWorkbookOperationCompleted, userState);
	}

	private void OnOpenWorkbookOperationCompleted(object arg)
	{
		if (this.OpenWorkbookCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.OpenWorkbookCompleted(this, new OpenWorkbookCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/CloseWorkbook", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] CloseWorkbook(string sessionId)
	{
		object[] array = Invoke("CloseWorkbook", new object[1] { sessionId });
		return (Status[])array[0];
	}

	public IAsyncResult BeginCloseWorkbook(string sessionId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CloseWorkbook", new object[1] { sessionId }, callback, asyncState);
	}

	public Status[] EndCloseWorkbook(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void CloseWorkbookAsync(string sessionId)
	{
		CloseWorkbookAsync(sessionId, null);
	}

	public void CloseWorkbookAsync(string sessionId, object userState)
	{
		if (CloseWorkbookOperationCompleted == null)
		{
			CloseWorkbookOperationCompleted = OnCloseWorkbookOperationCompleted;
		}
		InvokeAsync("CloseWorkbook", new object[1] { sessionId }, CloseWorkbookOperationCompleted, userState);
	}

	private void OnCloseWorkbookOperationCompleted(object arg)
	{
		if (this.CloseWorkbookCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CloseWorkbookCompleted(this, new CloseWorkbookCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/Refresh", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] Refresh(string sessionId, string connectionName)
	{
		object[] array = Invoke("Refresh", new object[2] { sessionId, connectionName });
		return (Status[])array[0];
	}

	public IAsyncResult BeginRefresh(string sessionId, string connectionName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Refresh", new object[2] { sessionId, connectionName }, callback, asyncState);
	}

	public Status[] EndRefresh(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void RefreshAsync(string sessionId, string connectionName)
	{
		RefreshAsync(sessionId, connectionName, null);
	}

	public void RefreshAsync(string sessionId, string connectionName, object userState)
	{
		if (RefreshOperationCompleted == null)
		{
			RefreshOperationCompleted = OnRefreshOperationCompleted;
		}
		InvokeAsync("Refresh", new object[2] { sessionId, connectionName }, RefreshOperationCompleted, userState);
	}

	private void OnRefreshOperationCompleted(object arg)
	{
		if (this.RefreshCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.RefreshCompleted(this, new RefreshCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SaveWorkbook", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SaveWorkbook(string sessionId)
	{
		object[] array = Invoke("SaveWorkbook", new object[1] { sessionId });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSaveWorkbook(string sessionId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SaveWorkbook", new object[1] { sessionId }, callback, asyncState);
	}

	public Status[] EndSaveWorkbook(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SaveWorkbookAsync(string sessionId)
	{
		SaveWorkbookAsync(sessionId, null);
	}

	public void SaveWorkbookAsync(string sessionId, object userState)
	{
		if (SaveWorkbookOperationCompleted == null)
		{
			SaveWorkbookOperationCompleted = OnSaveWorkbookOperationCompleted;
		}
		InvokeAsync("SaveWorkbook", new object[1] { sessionId }, SaveWorkbookOperationCompleted, userState);
	}

	private void OnSaveWorkbookOperationCompleted(object arg)
	{
		if (this.SaveWorkbookCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SaveWorkbookCompleted(this, new SaveWorkbookCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SaveWorkbookCopy", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SaveWorkbookCopy(string sessionId, string workbookPath, WorkbookType workbookType, SaveOptions saveOptions)
	{
		object[] array = Invoke("SaveWorkbookCopy", new object[4] { sessionId, workbookPath, workbookType, saveOptions });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSaveWorkbookCopy(string sessionId, string workbookPath, WorkbookType workbookType, SaveOptions saveOptions, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SaveWorkbookCopy", new object[4] { sessionId, workbookPath, workbookType, saveOptions }, callback, asyncState);
	}

	public Status[] EndSaveWorkbookCopy(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SaveWorkbookCopyAsync(string sessionId, string workbookPath, WorkbookType workbookType, SaveOptions saveOptions)
	{
		SaveWorkbookCopyAsync(sessionId, workbookPath, workbookType, saveOptions, null);
	}

	public void SaveWorkbookCopyAsync(string sessionId, string workbookPath, WorkbookType workbookType, SaveOptions saveOptions, object userState)
	{
		if (SaveWorkbookCopyOperationCompleted == null)
		{
			SaveWorkbookCopyOperationCompleted = OnSaveWorkbookCopyOperationCompleted;
		}
		InvokeAsync("SaveWorkbookCopy", new object[4] { sessionId, workbookPath, workbookType, saveOptions }, SaveWorkbookCopyOperationCompleted, userState);
	}

	private void OnSaveWorkbookCopyOperationCompleted(object arg)
	{
		if (this.SaveWorkbookCopyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SaveWorkbookCopyCompleted(this, new SaveWorkbookCopyCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/Calculate", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] Calculate(string sessionId, string sheetName, RangeCoordinates rangeCoordinates)
	{
		object[] array = Invoke("Calculate", new object[3] { sessionId, sheetName, rangeCoordinates });
		return (Status[])array[0];
	}

	public IAsyncResult BeginCalculate(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Calculate", new object[3] { sessionId, sheetName, rangeCoordinates }, callback, asyncState);
	}

	public Status[] EndCalculate(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void CalculateAsync(string sessionId, string sheetName, RangeCoordinates rangeCoordinates)
	{
		CalculateAsync(sessionId, sheetName, rangeCoordinates, null);
	}

	public void CalculateAsync(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, object userState)
	{
		if (CalculateOperationCompleted == null)
		{
			CalculateOperationCompleted = OnCalculateOperationCompleted;
		}
		InvokeAsync("Calculate", new object[3] { sessionId, sheetName, rangeCoordinates }, CalculateOperationCompleted, userState);
	}

	private void OnCalculateOperationCompleted(object arg)
	{
		if (this.CalculateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CalculateCompleted(this, new CalculateCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/CalculateA1", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] CalculateA1(string sessionId, string sheetName, string rangeName)
	{
		object[] array = Invoke("CalculateA1", new object[3] { sessionId, sheetName, rangeName });
		return (Status[])array[0];
	}

	public IAsyncResult BeginCalculateA1(string sessionId, string sheetName, string rangeName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CalculateA1", new object[3] { sessionId, sheetName, rangeName }, callback, asyncState);
	}

	public Status[] EndCalculateA1(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void CalculateA1Async(string sessionId, string sheetName, string rangeName)
	{
		CalculateA1Async(sessionId, sheetName, rangeName, null);
	}

	public void CalculateA1Async(string sessionId, string sheetName, string rangeName, object userState)
	{
		if (CalculateA1OperationCompleted == null)
		{
			CalculateA1OperationCompleted = OnCalculateA1OperationCompleted;
		}
		InvokeAsync("CalculateA1", new object[3] { sessionId, sheetName, rangeName }, CalculateA1OperationCompleted, userState);
	}

	private void OnCalculateA1OperationCompleted(object arg)
	{
		if (this.CalculateA1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CalculateA1Completed(this, new CalculateA1CompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetRange", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public object[] GetRange(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, bool formatted, out Status[] status)
	{
		object[] array = Invoke("GetRange", new object[4] { sessionId, sheetName, rangeCoordinates, formatted });
		status = (Status[])array[1];
		return (object[])array[0];
	}

	public IAsyncResult BeginGetRange(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, bool formatted, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetRange", new object[4] { sessionId, sheetName, rangeCoordinates, formatted }, callback, asyncState);
	}

	public object[] EndGetRange(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (object[])array[0];
	}

	public void GetRangeAsync(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, bool formatted)
	{
		GetRangeAsync(sessionId, sheetName, rangeCoordinates, formatted, null);
	}

	public void GetRangeAsync(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, bool formatted, object userState)
	{
		if (GetRangeOperationCompleted == null)
		{
			GetRangeOperationCompleted = OnGetRangeOperationCompleted;
		}
		InvokeAsync("GetRange", new object[4] { sessionId, sheetName, rangeCoordinates, formatted }, GetRangeOperationCompleted, userState);
	}

	private void OnGetRangeOperationCompleted(object arg)
	{
		if (this.GetRangeCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetRangeCompleted(this, new GetRangeCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetRangeA1", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public object[] GetRangeA1(string sessionId, string sheetName, string rangeName, bool formatted, out Status[] status)
	{
		object[] array = Invoke("GetRangeA1", new object[4] { sessionId, sheetName, rangeName, formatted });
		status = (Status[])array[1];
		return (object[])array[0];
	}

	public IAsyncResult BeginGetRangeA1(string sessionId, string sheetName, string rangeName, bool formatted, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetRangeA1", new object[4] { sessionId, sheetName, rangeName, formatted }, callback, asyncState);
	}

	public object[] EndGetRangeA1(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (object[])array[0];
	}

	public void GetRangeA1Async(string sessionId, string sheetName, string rangeName, bool formatted)
	{
		GetRangeA1Async(sessionId, sheetName, rangeName, formatted, null);
	}

	public void GetRangeA1Async(string sessionId, string sheetName, string rangeName, bool formatted, object userState)
	{
		if (GetRangeA1OperationCompleted == null)
		{
			GetRangeA1OperationCompleted = OnGetRangeA1OperationCompleted;
		}
		InvokeAsync("GetRangeA1", new object[4] { sessionId, sheetName, rangeName, formatted }, GetRangeA1OperationCompleted, userState);
	}

	private void OnGetRangeA1OperationCompleted(object arg)
	{
		if (this.GetRangeA1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetRangeA1Completed(this, new GetRangeA1CompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetCell", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public object GetCell(string sessionId, string sheetName, int row, int column, bool formatted, out Status[] status)
	{
		object[] array = Invoke("GetCell", new object[5] { sessionId, sheetName, row, column, formatted });
		status = (Status[])array[1];
		return array[0];
	}

	public IAsyncResult BeginGetCell(string sessionId, string sheetName, int row, int column, bool formatted, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCell", new object[5] { sessionId, sheetName, row, column, formatted }, callback, asyncState);
	}

	public object EndGetCell(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return array[0];
	}

	public void GetCellAsync(string sessionId, string sheetName, int row, int column, bool formatted)
	{
		GetCellAsync(sessionId, sheetName, row, column, formatted, null);
	}

	public void GetCellAsync(string sessionId, string sheetName, int row, int column, bool formatted, object userState)
	{
		if (GetCellOperationCompleted == null)
		{
			GetCellOperationCompleted = OnGetCellOperationCompleted;
		}
		InvokeAsync("GetCell", new object[5] { sessionId, sheetName, row, column, formatted }, GetCellOperationCompleted, userState);
	}

	private void OnGetCellOperationCompleted(object arg)
	{
		if (this.GetCellCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetCellCompleted(this, new GetCellCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetCellA1", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public object GetCellA1(string sessionId, string sheetName, string rangeName, bool formatted, out Status[] status)
	{
		object[] array = Invoke("GetCellA1", new object[4] { sessionId, sheetName, rangeName, formatted });
		status = (Status[])array[1];
		return array[0];
	}

	public IAsyncResult BeginGetCellA1(string sessionId, string sheetName, string rangeName, bool formatted, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCellA1", new object[4] { sessionId, sheetName, rangeName, formatted }, callback, asyncState);
	}

	public object EndGetCellA1(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return array[0];
	}

	public void GetCellA1Async(string sessionId, string sheetName, string rangeName, bool formatted)
	{
		GetCellA1Async(sessionId, sheetName, rangeName, formatted, null);
	}

	public void GetCellA1Async(string sessionId, string sheetName, string rangeName, bool formatted, object userState)
	{
		if (GetCellA1OperationCompleted == null)
		{
			GetCellA1OperationCompleted = OnGetCellA1OperationCompleted;
		}
		InvokeAsync("GetCellA1", new object[4] { sessionId, sheetName, rangeName, formatted }, GetCellA1OperationCompleted, userState);
	}

	private void OnGetCellA1OperationCompleted(object arg)
	{
		if (this.GetCellA1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetCellA1Completed(this, new GetCellA1CompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetPublishedItemNames", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public WorkbookItem[] GetPublishedItemNames(string sessionId, out Status[] status)
	{
		object[] array = Invoke("GetPublishedItemNames", new object[1] { sessionId });
		status = (Status[])array[1];
		return (WorkbookItem[])array[0];
	}

	public IAsyncResult BeginGetPublishedItemNames(string sessionId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetPublishedItemNames", new object[1] { sessionId }, callback, asyncState);
	}

	public WorkbookItem[] EndGetPublishedItemNames(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (WorkbookItem[])array[0];
	}

	public void GetPublishedItemNamesAsync(string sessionId)
	{
		GetPublishedItemNamesAsync(sessionId, null);
	}

	public void GetPublishedItemNamesAsync(string sessionId, object userState)
	{
		if (GetPublishedItemNamesOperationCompleted == null)
		{
			GetPublishedItemNamesOperationCompleted = OnGetPublishedItemNamesOperationCompleted;
		}
		InvokeAsync("GetPublishedItemNames", new object[1] { sessionId }, GetPublishedItemNamesOperationCompleted, userState);
	}

	private void OnGetPublishedItemNamesOperationCompleted(object arg)
	{
		if (this.GetPublishedItemNamesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetPublishedItemNamesCompleted(this, new GetPublishedItemNamesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetSheetNames", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public SheetInfo[] GetSheetNames(string sessionId, out Status[] status)
	{
		object[] array = Invoke("GetSheetNames", new object[1] { sessionId });
		status = (Status[])array[1];
		return (SheetInfo[])array[0];
	}

	public IAsyncResult BeginGetSheetNames(string sessionId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetSheetNames", new object[1] { sessionId }, callback, asyncState);
	}

	public SheetInfo[] EndGetSheetNames(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (SheetInfo[])array[0];
	}

	public void GetSheetNamesAsync(string sessionId)
	{
		GetSheetNamesAsync(sessionId, null);
	}

	public void GetSheetNamesAsync(string sessionId, object userState)
	{
		if (GetSheetNamesOperationCompleted == null)
		{
			GetSheetNamesOperationCompleted = OnGetSheetNamesOperationCompleted;
		}
		InvokeAsync("GetSheetNames", new object[1] { sessionId }, GetSheetNamesOperationCompleted, userState);
	}

	private void OnGetSheetNamesOperationCompleted(object arg)
	{
		if (this.GetSheetNamesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetSheetNamesCompleted(this, new GetSheetNamesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetParameters", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public ParameterInfo[] GetParameters(string sessionId, out Status[] status)
	{
		object[] array = Invoke("GetParameters", new object[1] { sessionId });
		status = (Status[])array[1];
		return (ParameterInfo[])array[0];
	}

	public IAsyncResult BeginGetParameters(string sessionId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetParameters", new object[1] { sessionId }, callback, asyncState);
	}

	public ParameterInfo[] EndGetParameters(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (ParameterInfo[])array[0];
	}

	public void GetParametersAsync(string sessionId)
	{
		GetParametersAsync(sessionId, null);
	}

	public void GetParametersAsync(string sessionId, object userState)
	{
		if (GetParametersOperationCompleted == null)
		{
			GetParametersOperationCompleted = OnGetParametersOperationCompleted;
		}
		InvokeAsync("GetParameters", new object[1] { sessionId }, GetParametersOperationCompleted, userState);
	}

	private void OnGetParametersOperationCompleted(object arg)
	{
		if (this.GetParametersCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetParametersCompleted(this, new GetParametersCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SetRange", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SetRange(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, object[] rangeValues)
	{
		object[] array = Invoke("SetRange", new object[4] { sessionId, sheetName, rangeCoordinates, rangeValues });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSetRange(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, object[] rangeValues, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SetRange", new object[4] { sessionId, sheetName, rangeCoordinates, rangeValues }, callback, asyncState);
	}

	public Status[] EndSetRange(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SetRangeAsync(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, object[] rangeValues)
	{
		SetRangeAsync(sessionId, sheetName, rangeCoordinates, rangeValues, null);
	}

	public void SetRangeAsync(string sessionId, string sheetName, RangeCoordinates rangeCoordinates, object[] rangeValues, object userState)
	{
		if (SetRangeOperationCompleted == null)
		{
			SetRangeOperationCompleted = OnSetRangeOperationCompleted;
		}
		InvokeAsync("SetRange", new object[4] { sessionId, sheetName, rangeCoordinates, rangeValues }, SetRangeOperationCompleted, userState);
	}

	private void OnSetRangeOperationCompleted(object arg)
	{
		if (this.SetRangeCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SetRangeCompleted(this, new SetRangeCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SetRangeA1", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SetRangeA1(string sessionId, string sheetName, string rangeName, object[] rangeValues)
	{
		object[] array = Invoke("SetRangeA1", new object[4] { sessionId, sheetName, rangeName, rangeValues });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSetRangeA1(string sessionId, string sheetName, string rangeName, object[] rangeValues, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SetRangeA1", new object[4] { sessionId, sheetName, rangeName, rangeValues }, callback, asyncState);
	}

	public Status[] EndSetRangeA1(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SetRangeA1Async(string sessionId, string sheetName, string rangeName, object[] rangeValues)
	{
		SetRangeA1Async(sessionId, sheetName, rangeName, rangeValues, null);
	}

	public void SetRangeA1Async(string sessionId, string sheetName, string rangeName, object[] rangeValues, object userState)
	{
		if (SetRangeA1OperationCompleted == null)
		{
			SetRangeA1OperationCompleted = OnSetRangeA1OperationCompleted;
		}
		InvokeAsync("SetRangeA1", new object[4] { sessionId, sheetName, rangeName, rangeValues }, SetRangeA1OperationCompleted, userState);
	}

	private void OnSetRangeA1OperationCompleted(object arg)
	{
		if (this.SetRangeA1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SetRangeA1Completed(this, new SetRangeA1CompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SetCell", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SetCell(string sessionId, string sheetName, int row, int column, object cellValue)
	{
		object[] array = Invoke("SetCell", new object[5] { sessionId, sheetName, row, column, cellValue });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSetCell(string sessionId, string sheetName, int row, int column, object cellValue, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SetCell", new object[5] { sessionId, sheetName, row, column, cellValue }, callback, asyncState);
	}

	public Status[] EndSetCell(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SetCellAsync(string sessionId, string sheetName, int row, int column, object cellValue)
	{
		SetCellAsync(sessionId, sheetName, row, column, cellValue, null);
	}

	public void SetCellAsync(string sessionId, string sheetName, int row, int column, object cellValue, object userState)
	{
		if (SetCellOperationCompleted == null)
		{
			SetCellOperationCompleted = OnSetCellOperationCompleted;
		}
		InvokeAsync("SetCell", new object[5] { sessionId, sheetName, row, column, cellValue }, SetCellOperationCompleted, userState);
	}

	private void OnSetCellOperationCompleted(object arg)
	{
		if (this.SetCellCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SetCellCompleted(this, new SetCellCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SetCellA1", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SetCellA1(string sessionId, string sheetName, string rangeName, object cellValue)
	{
		object[] array = Invoke("SetCellA1", new object[4] { sessionId, sheetName, rangeName, cellValue });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSetCellA1(string sessionId, string sheetName, string rangeName, object cellValue, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SetCellA1", new object[4] { sessionId, sheetName, rangeName, cellValue }, callback, asyncState);
	}

	public Status[] EndSetCellA1(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SetCellA1Async(string sessionId, string sheetName, string rangeName, object cellValue)
	{
		SetCellA1Async(sessionId, sheetName, rangeName, cellValue, null);
	}

	public void SetCellA1Async(string sessionId, string sheetName, string rangeName, object cellValue, object userState)
	{
		if (SetCellA1OperationCompleted == null)
		{
			SetCellA1OperationCompleted = OnSetCellA1OperationCompleted;
		}
		InvokeAsync("SetCellA1", new object[4] { sessionId, sheetName, rangeName, cellValue }, SetCellA1OperationCompleted, userState);
	}

	private void OnSetCellA1OperationCompleted(object arg)
	{
		if (this.SetCellA1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SetCellA1Completed(this, new SetCellA1CompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/CalculateWorkbook", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] CalculateWorkbook(string sessionId, CalculateType calculateType)
	{
		object[] array = Invoke("CalculateWorkbook", new object[2] { sessionId, calculateType });
		return (Status[])array[0];
	}

	public IAsyncResult BeginCalculateWorkbook(string sessionId, CalculateType calculateType, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CalculateWorkbook", new object[2] { sessionId, calculateType }, callback, asyncState);
	}

	public Status[] EndCalculateWorkbook(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void CalculateWorkbookAsync(string sessionId, CalculateType calculateType)
	{
		CalculateWorkbookAsync(sessionId, calculateType, null);
	}

	public void CalculateWorkbookAsync(string sessionId, CalculateType calculateType, object userState)
	{
		if (CalculateWorkbookOperationCompleted == null)
		{
			CalculateWorkbookOperationCompleted = OnCalculateWorkbookOperationCompleted;
		}
		InvokeAsync("CalculateWorkbook", new object[2] { sessionId, calculateType }, CalculateWorkbookOperationCompleted, userState);
	}

	private void OnCalculateWorkbookOperationCompleted(object arg)
	{
		if (this.CalculateWorkbookCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CalculateWorkbookCompleted(this, new CalculateWorkbookCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetSessionInformation", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement("serverVersion")]
	public string GetSessionInformation(string sessionId, out string uiCultureNameUsed, out string dataCultureNameUsed, out Status[] status)
	{
		object[] array = Invoke("GetSessionInformation", new object[1] { sessionId });
		uiCultureNameUsed = (string)array[1];
		dataCultureNameUsed = (string)array[2];
		status = (Status[])array[3];
		return (string)array[0];
	}

	public IAsyncResult BeginGetSessionInformation(string sessionId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetSessionInformation", new object[1] { sessionId }, callback, asyncState);
	}

	public string EndGetSessionInformation(IAsyncResult asyncResult, out string uiCultureNameUsed, out string dataCultureNameUsed, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		uiCultureNameUsed = (string)array[1];
		dataCultureNameUsed = (string)array[2];
		status = (Status[])array[3];
		return (string)array[0];
	}

	public void GetSessionInformationAsync(string sessionId)
	{
		GetSessionInformationAsync(sessionId, null);
	}

	public void GetSessionInformationAsync(string sessionId, object userState)
	{
		if (GetSessionInformationOperationCompleted == null)
		{
			GetSessionInformationOperationCompleted = OnGetSessionInformationOperationCompleted;
		}
		InvokeAsync("GetSessionInformation", new object[1] { sessionId }, GetSessionInformationOperationCompleted, userState);
	}

	private void OnGetSessionInformationOperationCompleted(object arg)
	{
		if (this.GetSessionInformationCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetSessionInformationCompleted(this, new GetSessionInformationCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/CancelRequest", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] CancelRequest(string sessionId)
	{
		object[] array = Invoke("CancelRequest", new object[1] { sessionId });
		return (Status[])array[0];
	}

	public IAsyncResult BeginCancelRequest(string sessionId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CancelRequest", new object[1] { sessionId }, callback, asyncState);
	}

	public Status[] EndCancelRequest(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void CancelRequestAsync(string sessionId)
	{
		CancelRequestAsync(sessionId, null);
	}

	public void CancelRequestAsync(string sessionId, object userState)
	{
		if (CancelRequestOperationCompleted == null)
		{
			CancelRequestOperationCompleted = OnCancelRequestOperationCompleted;
		}
		InvokeAsync("CancelRequest", new object[1] { sessionId }, CancelRequestOperationCompleted, userState);
	}

	private void OnCancelRequestOperationCompleted(object arg)
	{
		if (this.CancelRequestCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CancelRequestCompleted(this, new CancelRequestCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/GetWorkbook", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(DataType = "base64Binary")]
	public byte[] GetWorkbook(string sessionId, WorkbookType workbookType, out Status[] status)
	{
		object[] array = Invoke("GetWorkbook", new object[2] { sessionId, workbookType });
		status = (Status[])array[1];
		return (byte[])array[0];
	}

	public IAsyncResult BeginGetWorkbook(string sessionId, WorkbookType workbookType, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetWorkbook", new object[2] { sessionId, workbookType }, callback, asyncState);
	}

	public byte[] EndGetWorkbook(IAsyncResult asyncResult, out Status[] status)
	{
		object[] array = EndInvoke(asyncResult);
		status = (Status[])array[1];
		return (byte[])array[0];
	}

	public void GetWorkbookAsync(string sessionId, WorkbookType workbookType)
	{
		GetWorkbookAsync(sessionId, workbookType, null);
	}

	public void GetWorkbookAsync(string sessionId, WorkbookType workbookType, object userState)
	{
		if (GetWorkbookOperationCompleted == null)
		{
			GetWorkbookOperationCompleted = OnGetWorkbookOperationCompleted;
		}
		InvokeAsync("GetWorkbook", new object[2] { sessionId, workbookType }, GetWorkbookOperationCompleted, userState);
	}

	private void OnGetWorkbookOperationCompleted(object arg)
	{
		if (this.GetWorkbookCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetWorkbookCompleted(this, new GetWorkbookCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SetParameters", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SetParameters(string sessionId, ParameterInfo[] parameters)
	{
		object[] array = Invoke("SetParameters", new object[2] { sessionId, parameters });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSetParameters(string sessionId, ParameterInfo[] parameters, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SetParameters", new object[2] { sessionId, parameters }, callback, asyncState);
	}

	public Status[] EndSetParameters(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SetParametersAsync(string sessionId, ParameterInfo[] parameters)
	{
		SetParametersAsync(sessionId, parameters, null);
	}

	public void SetParametersAsync(string sessionId, ParameterInfo[] parameters, object userState)
	{
		if (SetParametersOperationCompleted == null)
		{
			SetParametersOperationCompleted = OnSetParametersOperationCompleted;
		}
		InvokeAsync("SetParameters", new object[2] { sessionId, parameters }, SetParametersOperationCompleted, userState);
	}

	private void OnSetParametersOperationCompleted(object arg)
	{
		if (this.SetParametersCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SetParametersCompleted(this, new SetParametersCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/excel/server/webservices/SetCalculationOptions", RequestNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", ResponseNamespace = "http://schemas.microsoft.com/office/excel/server/webservices", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray("status")]
	public Status[] SetCalculationOptions(string sessionId, WorkbookCalculation calcType)
	{
		object[] array = Invoke("SetCalculationOptions", new object[2] { sessionId, calcType });
		return (Status[])array[0];
	}

	public IAsyncResult BeginSetCalculationOptions(string sessionId, WorkbookCalculation calcType, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SetCalculationOptions", new object[2] { sessionId, calcType }, callback, asyncState);
	}

	public Status[] EndSetCalculationOptions(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Status[])array[0];
	}

	public void SetCalculationOptionsAsync(string sessionId, WorkbookCalculation calcType)
	{
		SetCalculationOptionsAsync(sessionId, calcType, null);
	}

	public void SetCalculationOptionsAsync(string sessionId, WorkbookCalculation calcType, object userState)
	{
		if (SetCalculationOptionsOperationCompleted == null)
		{
			SetCalculationOptionsOperationCompleted = OnSetCalculationOptionsOperationCompleted;
		}
		InvokeAsync("SetCalculationOptions", new object[2] { sessionId, calcType }, SetCalculationOptionsOperationCompleted, userState);
	}

	private void OnSetCalculationOptionsOperationCompleted(object arg)
	{
		if (this.SetCalculationOptionsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SetCalculationOptionsCompleted(this, new SetCalculationOptionsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
