using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.ApplicationPages.HierarchyTasks;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class HierarchyTasksServiceHandler : IHttpHandler
{
	internal struct ServiceErrorResponse
	{
		public string Error { get; set; }

		public string CorrelationId { get; set; }
	}

	internal class GetGridJsonForListArgs
	{
		public JsGridSerializerArgs GridSerializerArgs { get; set; }

		public Guid ListId { get; set; }

		public Guid ViewId { get; set; }
	}

	private readonly Dictionary<string, Func<HttpRequest, object>> Commands = new Dictionary<string, Func<HttpRequest, object>> { { "GETGRIDJSONFORLIST", GetGridSerializerForListHelper } };

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(303695u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Entering hierarchy tasks service handler.");
		context.Response.ContentType = "application/json";
		HttpRequest request = context.Request;
		object obj = null;
		try
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "PageSecurityValidationFailed", new object[0]));
			}
			string text = request.Params["cmd"].ToUpperInvariant();
			if (Commands.ContainsKey(text))
			{
				obj = Commands[text](request);
			}
			else
			{
				ULS.SendTraceTag(303696u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Unable to resovle the hierarchy service command : {0}.", new object[1] { text });
				obj = new ServiceErrorResponse
				{
					Error = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.InvariantCulture, "InvalidArgumentText", new object[0]), new object[1] { "cmd" }),
					CorrelationId = ULS.CorrelationGetVisibleID().ToString()
				};
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(303697u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "{0}\n{1}", new object[2] { ex.Message, ex.StackTrace });
			obj = new GenericServiceResponse
			{
				Error = SPHttpUtility.HtmlEncode(ex.Message),
				CorrelationId = ULS.CorrelationGetVisibleID().ToString()
			};
		}
		try
		{
			TextWriter output = context.Response.Output;
			output.Write(Serializer.Shared.SerializeToJson(obj));
			context.Response.Flush();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(540894u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "{0}\n{1}", new object[2] { ex2.Message, ex2.StackTrace });
			GenericServiceResponse genericServiceResponse = new GenericServiceResponse
			{
				Error = SPHttpUtility.HtmlEncode(ex2.Message),
				CorrelationId = ULS.CorrelationGetVisibleID().ToString()
			};
			TextWriter output2 = context.Response.Output;
			output2.Write(Serializer.Shared.SerializeToJson((object)genericServiceResponse));
			context.Response.Flush();
		}
		finally
		{
			ULS.SendTraceTag(303698u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Leaving hierarchy tasks service handler.");
		}
	}

	private static GridSerializer GetGridSerializerForListHelper(HttpRequest req)
	{
		ULS.SendTraceTag(540895u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Entering GetGridSerializerForListHelper");
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		GetGridJsonForListArgs getGridJsonForListArgs = javaScriptSerializer.Deserialize<GetGridJsonForListArgs>(req.Params["args"]);
		SPWeb web = SPContext.Current.Web;
		SPUtility.SetThreadCulture(web);
		SPList val = web.Lists[getGridJsonForListArgs.ListId];
		SPView val2 = val.Views[getGridJsonForListArgs.ViewId];
		ULS.SendTraceTag(540896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "GetGridSerializerForListHelper: processing for web: {0}, list: {1} and view: {2}", new object[3] { web.ID, val.ID, val2.ID });
		try
		{
			return HierarchyTasksService.GetGridSerializerForList(web, val, val2, getGridJsonForListArgs.GridSerializerArgs);
		}
		finally
		{
			ULS.SendTraceTag(540897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Leaving GetGridSerializerForListHelper for web: {0}, list: {1} and view: {2}", new object[3] { web.ID, val.ID, val2.ID });
		}
	}
}
