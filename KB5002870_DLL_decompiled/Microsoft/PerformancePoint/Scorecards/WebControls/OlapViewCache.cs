using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class OlapViewCache : LayoutsPageBase
{
	private void Page_Load(object sender, EventArgs e)
	{
		string text = ((Page)this).Request.QueryString["cacheID"];
		string s = ((Page)this).Request.QueryString["height"];
		string s2 = ((Page)this).Request.QueryString["width"];
		string text2 = ((Page)this).Request.QueryString["tempfco"];
		string text3 = ((Page)this).Request.QueryString["cs"];
		string text4 = ((Page)this).Request.QueryString["cc"];
		int num;
		int num2;
		try
		{
			num = int.Parse(s, CultureInfo.InvariantCulture);
			num2 = int.Parse(s2, CultureInfo.InvariantCulture);
		}
		catch
		{
			num = 480;
			num2 = 640;
		}
		int num3 = 1;
		int num4 = 100;
		try
		{
			if (text3.Length > 0)
			{
				num3 = Convert.ToInt32(text3, CultureInfo.CurrentCulture);
			}
			if (text4.Length > 0)
			{
				num4 = Convert.ToInt32(text4, CultureInfo.CurrentCulture);
			}
		}
		catch
		{
			num3 = 1;
			num4 = 100;
		}
		string text5 = default(string);
		string s3 = default(string);
		byte[] array = default(byte[]);
		if (BIMonitoringServiceApplicationProxy.Default.GetReportViewImageData(text2, text, num, num2, num3, num4, ref text5, ref s3, ref array))
		{
			if (text5.IndexOf("TEXT", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				((Page)this).Response.ContentType = text5;
				((Page)this).Response.Write(s3);
			}
			else if (array.Length > 0)
			{
				((Page)this).Response.Clear();
				((Page)this).Response.ContentType = text5;
				((Page)this).Response.BinaryWrite(array);
				HttpContext.Current.ApplicationInstance.CompleteRequest();
			}
		}
	}
}
