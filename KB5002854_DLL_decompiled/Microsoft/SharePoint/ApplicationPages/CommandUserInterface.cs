using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class CommandUserInterface : IHttpHandler, IRequestResources
{
	public bool IsReusable => false;

	public RequestResources RequestResources => (RequestResources)4;

	public Guid RequestViewGuid => Guid.Empty;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		context.Response.ContentType = "application/json";
		SPUIProcessor val = new SPUIProcessor();
		if ("commandhandlers" == SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "qt"))
		{
			val.GetCommandHandlers();
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "rf");
			UIQueryResultFormat uIQueryResultFormat = UIQueryResultFormat.JSON;
			if (value != null && value == "xml")
			{
				uIQueryResultFormat = UIQueryResultFormat.XML;
			}
			val.WriteCommandHandlerResult(uIQueryResultFormat, context.Response.Output);
		}
		else
		{
			((CUIDataSource)(object)val).RunQuery(GetUIQuery());
			((CUIDataSource)(object)val).WriteResult(context.Response.Output);
		}
		context.Response.Cache.SetExpires(DateTime.Now.AddYears(1));
		context.Response.Flush();
	}

	private UIQuery GetUIQuery()
	{
		UIQueryType uIQueryType = UIQueryType.None;
		HttpRequest request = HttpContext.Current.Request;
		uIQueryType = SPRequestParameterUtility.GetValue<string>(request, "qt") switch
		{
			"ribbonvisibletabdeep" => UIQueryType.RibbonVisibleTabDeep, 
			"ribbonshallow" => UIQueryType.RibbonShallow, 
			"ribbontab" => UIQueryType.RibbonTab, 
			"root" => UIQueryType.Root, 
			"all" => UIQueryType.All, 
			_ => UIQueryType.None, 
		};
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "id");
		uint value2 = SPRequestParameterUtility.GetValue<uint>(HttpContext.Current.Request, "lcid");
		UIQueryResultFormat resultFormat = UIQueryResultFormat.JSON;
		string value3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "rf");
		if (value3 != null && value3 == "xml")
		{
			resultFormat = UIQueryResultFormat.XML;
		}
		SPUtility.SetThreadCulture(SPContext.Current.Web.Locale, new CultureInfo((int)value2));
		return new UIQuery(uIQueryType, value, value2, resultFormat);
	}
}
