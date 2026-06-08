using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class CommandUserInterface : IHttpHandler
{
	private static int cacheLength = InitializeCacheLength();

	public bool IsReusable => false;

	private static int InitializeCacheLength()
	{
		if (!int.TryParse(WebConfigManager.GetConfigData("CUIDataCacheLength"), out var result))
		{
			return 365;
		}
		return result;
	}

	public void ProcessRequest(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.Response.ContentType = "application/json";
		string s = string.Empty;
		WHCUIDataSource cuiDataSource = GetCuiDataSource();
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			((CUIDataSource)(object)cuiDataSource).WriteResult((TextWriter)stringWriter);
			stringWriter.Flush();
			s = stringBuilder.ToString();
		}
		string text = context.Request.Headers["Accept-Encoding"];
		bool flag = false;
		if (!string.IsNullOrEmpty(text) && text.IndexOf("gzip", StringComparison.OrdinalIgnoreCase) != -1)
		{
			flag = true;
		}
		byte[] array = Encoding.UTF8.GetBytes(s);
		if (flag)
		{
			context.Response.AppendHeader("Content-Encoding", "gzip");
			using MemoryStream memoryStream = new MemoryStream();
			using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
			{
				gZipStream.Write(array, 0, array.Length);
			}
			array = memoryStream.ToArray();
		}
		context.Response.BinaryWrite(array);
		context.Response.Cache.SetExpires(DateTime.Now.AddDays(cacheLength));
		context.Response.Flush();
	}

	private static WHCUIDataSource GetCuiDataSource()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		UIQueryType uIQueryType = UIQueryType.None;
		HttpRequest request = HttpContext.Current.Request;
		uIQueryType = request.QueryString["qt"] switch
		{
			"ribbonvisibletabdeep" => UIQueryType.RibbonVisibleTabDeep, 
			"ribbonshallow" => UIQueryType.RibbonShallow, 
			"ribbontab" => UIQueryType.RibbonTab, 
			"root" => UIQueryType.Root, 
			"all" => UIQueryType.All, 
			_ => UIQueryType.None, 
		};
		string id = HttpContext.Current.Request.QueryString["id"];
		string text = request.QueryString["lcid"];
		uint num = 0u;
		if (text != null)
		{
			num = Convert.ToUInt32(text, CultureInfo.InvariantCulture);
		}
		UIQueryResultFormat resultFormat = UIQueryResultFormat.JSON;
		string text2 = request.QueryString["rf"];
		if (text2 != null && text2 == "xml")
		{
			resultFormat = UIQueryResultFormat.XML;
		}
		Thread.CurrentThread.CurrentUICulture = new CultureInfo((int)num);
		Thread.CurrentThread.CurrentCulture = SPContext.Current.Web.Locale;
		WHCUIDataSource val = new WHCUIDataSource();
		((CUIDataSource)(object)val).RunQuery(new UIQuery(uIQueryType, id, num, resultFormat));
		return val;
	}
}
