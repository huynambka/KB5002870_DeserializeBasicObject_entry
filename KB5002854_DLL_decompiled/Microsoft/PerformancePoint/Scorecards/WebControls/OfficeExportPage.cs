using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class OfficeExportPage : LayoutsPageBase
{
	private static Exception CreateNewException(string exceptionMessageResourceId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		string text = ClientResources.GetString(exceptionMessageResourceId);
		return (Exception)new BpmServerExportException(text, text);
	}

	internal static Exception CreateNewException(string exceptionMessageResourceId, string argument)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		string text = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString(exceptionMessageResourceId), new object[1] { argument });
		return (Exception)new BpmServerExportException(text, text);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_01f4: Expected O, but got Unknown
		//IL_023c: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected I4, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		ServerUtils.SetThreadCultures();
		((LayoutsPageBase)this).OnLoad(e);
		try
		{
			NameValueCollection nameValueCollection = ((Control)(object)this).Page.Request.Params;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(new JavaScriptConverter[1] { (JavaScriptConverter)new ExportSettingsConverter() });
			ExportSettings val = javaScriptSerializer.Deserialize<ExportSettings>(SPHttpUtility.UrlKeyValueDecode(nameValueCollection[ScriptConstants.ExportSettings]));
			AjaxRenderRequestRecord record = javaScriptSerializer.Deserialize<AjaxRenderRequestRecord>(SPHttpUtility.UrlKeyValueDecode(nameValueCollection[ScriptConstants.RenderRequestRecord]));
			AjaxRenderRequest ajaxRenderRequest = new AjaxRenderRequest(record);
			IClientConnectable val2 = ajaxRenderRequest.CreateConsumer();
			Type type = ((object)val2).GetType();
			if (!typeof(IOfficeExportWebControl).IsAssignableFrom(type))
			{
				throw CreateNewException("ErrorCode_ExportDisabled", type.ToString());
			}
			IOfficeExportWebControl val3 = (IOfficeExportWebControl)(object)((val2 is IOfficeExportWebControl) ? val2 : null);
			if (!val3.SupportsExportFormat(val.ExportFormat))
			{
				throw CreateNewException("ErrorCode_ControlTypeDoesntSupportFormat");
			}
			OfficeExportInfo val4 = val3.ExportOfficeDocument(val);
			if (val4 == null)
			{
				throw CreateNewException("ErrorCode_IOfficeExportWebControlReturnedNull");
			}
			if (val4.ExportUri != null)
			{
				SPUtility.Redirect(val4.ExportUri, (SPRedirectFlags)2, ((Control)(object)this).Context);
				return;
			}
			if (val4.GetExportData() == null || val4.GetExportData().GetLength(0) == 0)
			{
				throw CreateNewException("ErrorCode_IOfficeExportWebControlReturnedNull");
			}
			string downloadFileName = val4.DownloadFileName;
			if (string.IsNullOrEmpty(downloadFileName))
			{
				throw new BpmDevException("DownloadFileName cannot be null");
			}
			downloadFileName = SPHttpUtility.UrlPathEncode(downloadFileName, false, true).Replace("+", "_");
			string contentType = "application/octet-stream";
			ExportFormat exportFormat = val.ExportFormat;
			switch ((int)exportFormat)
			{
			case 0:
				downloadFileName += ".xlsx";
				contentType = "application/vnd.excel";
				break;
			case 1:
				downloadFileName += ".pptx";
				contentType = "application/vnd.powerpoint";
				break;
			}
			((Page)this).Response.AddHeader("Content-disposition", "attachment; filename=\"" + downloadFileName + "\"");
			((Page)this).Response.ContentType = contentType;
			((Page)this).Response.BinaryWrite(val4.GetExportData());
		}
		catch (BpmServerExportException ex)
		{
			BpmServerExportException ex2 = ex;
			Logger.Warn((object)((object)ex2).ToString(), (ErrorCode)20400);
			string text = ex2.PublicErrorText;
			if (((Exception)(object)ex2).InnerException != null)
			{
				text = text + "\r\n" + ((Exception)(object)ex2).InnerException.Message;
			}
			SPUtility.TransferToErrorPage(text);
		}
		catch (BpmException ex3)
		{
			BpmException ex4 = ex3;
			Logger.Warn((object)((object)ex4).ToString(), (ErrorCode)20402);
			SPUtility.TransferToErrorPage(((Exception)(object)ex4).Message);
		}
		catch (Exception ex5)
		{
			Logger.Error((object)ex5.ToString(), (ErrorCode)20400);
			SPUtility.TransferToErrorPage(ServerCommonResources.GetString("ExportErrorMessage"));
		}
	}
}
