using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class CalendarServiceHandler : IHttpHandler
{
	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1698128993u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Entering calendar service handler.");
		context.Response.ContentType = "application/json";
		HttpRequest request = context.Request;
		object obj = null;
		try
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
			}
			string text = request.Params["cmd"];
			switch (text)
			{
			case "query":
				obj = ExecuteQuery(request);
				break;
			case "update":
				obj = ExecuteUpdate(request);
				break;
			case "resolve":
				obj = ExecuteResolve(request);
				break;
			default:
				ULS.SendTraceTag(1698128994u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Unable to resovle the calendar service command : {0}.", new object[1] { text });
				obj = new GenericServiceResponse
				{
					Error = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("InvalidArgumentText", new object[0]), new object[1] { "cmd" }),
					CorrelationId = ULS.CorrelationGetVisibleID().ToString()
				};
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698128995u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "{0}\n{1}", new object[2] { ex.Message, ex.StackTrace });
			obj = new GenericServiceResponse
			{
				Error = SPHttpUtility.HtmlEncode(ex.Message),
				CorrelationId = ULS.CorrelationGetVisibleID().ToString()
			};
		}
		try
		{
			TextWriter output = context.Response.Output;
			output.Write("[");
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			output.Write(javaScriptSerializer.Serialize(obj));
			output.Write("]");
			context.Response.Flush();
		}
		finally
		{
			ULS.SendTraceTag(1698128996u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Leaving calendar service handler.");
		}
	}

	private CalendarQueryResponse ExecuteQuery(HttpRequest req)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		SPList val = web.Lists[GetParameterGuid(req, "listName")];
		SPView val2 = val.Views[GetParameterGuid(req, "viewName")];
		return CalendarService.ExecuteQuery(val, val2, GetParameterGuid(req, "dataSourceId"), GetViewType(req), req.Params["selectedDate"], GetParameterInteger(req, "options"), GetEntityParameter(req));
	}

	private GenericServiceResponse ExecuteUpdate(HttpRequest req)
	{
		SPWeb web = SPContext.Current.Web;
		SPList val = web.Lists[GetParameterGuid(req, "listName")];
		SPView val2 = val.Views[GetParameterGuid(req, "viewName")];
		string text = req.Params["id"];
		if (string.IsNullOrEmpty(text))
		{
			throw SPUtility.GetStandardArgumentException("id");
		}
		CalendarService.ExecuteUpdate(val, val2, text, GetParameterInteger(req, "days"), GetParameterInteger(req, "slots"), GetParameterBoolean(req, "delete"));
		return default(GenericServiceResponse);
	}

	private CalendarResolveResponse ExecuteResolve(HttpRequest req)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return CalendarService.ExecuteResolve(GetParameterInteger(req, "id"));
	}

	private Dictionary<string, string> GetEntityParameter(HttpRequest req)
	{
		string text = req.Params["entity"];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["EntityType"] = "0";
		int num = text.IndexOf(";#", StringComparison.Ordinal);
		if (num != -1)
		{
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(num + 2);
			switch (text2)
			{
			case "3":
				dictionary["EntityType"] = "3";
				break;
			case "2":
			{
				if (int.TryParse(text3, out var _))
				{
					dictionary["EntityType"] = "2";
					dictionary["Id"] = text3;
				}
				break;
			}
			case "1":
			{
				int num2 = text3.IndexOf(";", StringComparison.Ordinal);
				if (num2 != -1)
				{
					dictionary["EntityType"] = "1";
					dictionary["AccountName"] = text3.Substring(0, num2);
					dictionary["Email"] = text3.Substring(num2 + 1);
				}
				else
				{
					dictionary["EntityType"] = "1";
					dictionary["AccountName"] = text3;
				}
				break;
			}
			}
		}
		return dictionary;
	}

	private Guid GetParameterGuid(HttpRequest req, string key)
	{
		string text = req.Params[key];
		if (SPUtility.IsGuid(text))
		{
			return new Guid(text);
		}
		throw SPUtility.GetStandardArgumentException(key);
	}

	private int GetParameterInteger(HttpRequest req, string key)
	{
		string s = req.Params[key];
		if (int.TryParse(s, out var result))
		{
			return result;
		}
		throw SPUtility.GetStandardArgumentException(key);
	}

	private bool GetParameterBoolean(HttpRequest req, string key)
	{
		string value = req.Params[key];
		if (bool.TryParse(value, out var result))
		{
			return result;
		}
		return false;
	}

	private string GetViewType(HttpRequest req)
	{
		switch (req.Params["viewType"])
		{
		case "week":
		case "month":
		case "day":
		case "daygroup":
		case "weekgroup":
			return req.Params["viewType"];
		default:
			return "month";
		}
	}
}
