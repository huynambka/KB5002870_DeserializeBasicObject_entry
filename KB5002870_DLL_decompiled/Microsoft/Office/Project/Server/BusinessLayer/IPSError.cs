using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IPSError : ITracer
{
	int Count { get; }

	IErrorRouter ErrorRouter { set; }

	bool HasArrayErrors { get; }

	bool HasDataSetErrors { get; }

	bool HasErrors { get; }

	bool HasGeneralErrors { get; }

	PSErrorID LastError { get; }

	Guid AddArrayItemErrorTag(uint ulsID, ULSCat catID, object item, string arrayName, PSErrorID errorNum, params object[] attributeValues);

	Guid AddGeneralErrorTag(uint ulsID, ULSCat catID, string name, PSErrorID errorNum, params object[] attributeValues);

	Guid AddRowErrorTag(uint ulsID, ULSCat catID, DataRow dr, PSErrorID errorNum, params object[] attributeValues);

	Guid AddRowErrorTag(uint ulsID, ULSCat catID, DataRow dr, string columnName, PSErrorID errorNum, params object[] attributeValues);

	void BeginCorrelation();

	void BeginCorrelation(Guid trackingID);

	void ClearAllErrors();

	void ClearAllGeneralErrors();

	void ClearArrayItemError(object item, string arrayName, PSErrorID errorNum);

	void ClearArrayItemError(object item, string arrayName, PSErrorID errorNum, Guid errorUid);

	void ClearGeneralError(string name, PSErrorID errorNum);

	void ClearGeneralError(string name, PSErrorID errorNum, Guid errorUid);

	void ClearGeneralErrors(string name);

	void ClearRowErrors(DataRow dr);

	IPSError Clone();

	void CopyErrorInfo(IPSError source);

	void EndCorrelation();

	object[] ExtractAttributeValues(XmlElement errorElem);

	void FailIfFalseTag(uint ulsID, ULSCat catID, bool testCase, string description);

	void FailIfFalseTag(uint ulsID, ULSCat catID, bool testCase);

	void FailNowTag(uint ulsID, ULSCat catID);

	PSErrorInfo[] GetAllErrors();

	string GetAllErrorsXmlString();

	XmlNode GetAllErrorsXml();

	PSErrorInfo[] GetAllGeneralErrors();

	object[] GetErrorArray(string arrayName, out List<PSErrorInfo[]> errorInfoList);

	PSErrorInfo[] GetArrayItemErrors(string arrayName, object item);

	string[] GetDataSetNames();

	DataSet GetErrorDataSet(string dataSetName);

	DataSet GetErrorDataSet(string dataSetName, out List<PSErrorInfo[]> errInfoList);

	PSErrorInfo[] GetGeneralErrors(string name);

	PSErrorInfo[] GetRowErrors(DataRow dr);

	XmlNode GetRowErrorsXml(DataRow dr);

	XmlNode GetRowErrorsXml(DataTable dt);

	SoapException GetSoapException();

	void HandleTopLevelException(ULSCat catID, Exception exception, string methodName);

	bool HasGeneralError(string name);

	void SendAnalyticsTag(uint ulsID, ULSTraceLevel traceLevel, string message, params AnalyticParameters[] analyticValues);

	void SendEventTag(uint ulsID, ULSCat catID, PSUlsEventID ulsEvent, params object[] attributeValues);

	void SendEventWithExceptionTag(uint ulsID, ULSCat catID, PSUlsEventID ulsEvent, ULSTraceLevel traceLevel, params object[] attributeValues);

	void SendExceptionTag(uint ulsID, ULSCat catID, Exception exception);

	void SendExceptionTag(uint ulsID, ULSCat catID, Exception exception, string message, params object[] args);

	Guid SendTraceAndAddRowErrorTag(uint ulsId, ULSCat catId, ULSTraceLevel traceLevel, PSErrorID errorId, DataRow dataRow, string formatString, params object[] attributeValues);
}
