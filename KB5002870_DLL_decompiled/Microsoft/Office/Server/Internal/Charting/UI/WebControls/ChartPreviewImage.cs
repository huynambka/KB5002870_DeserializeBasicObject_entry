using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ChartPreviewImage : ChartAdminPageBase
{
	private const int DEFAULT_WIDTH = 100;

	private const int DEFAULT_HEIGHT = 100;

	private const string ChartWebPartSuffix = "ChartWebPart";

	private const string STORAGE__RENDER_CHART = "RenderChart";

	private const string toolPartSessionKeyName = "sk_toolpart";

	private int maxWidth = 100;

	private int maxHeight = 100;

	private string processKey;

	private string sessionKey;

	private ChartWebPart chartWebPart;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		sessionKey = ((Page)(object)this).Request["sk"];
		if (!string.IsNullOrEmpty(sessionKey))
		{
			renderChartImage();
			return;
		}
		sessionKey = ((Page)(object)this).Request["sk_toolpart"];
		processKey = ((Page)(object)this).Request["pk"];
		try
		{
			maxWidth = Convert.ToInt32(((Page)(object)this).Request["mw"], CultureInfo.InvariantCulture);
		}
		catch
		{
		}
		try
		{
			maxHeight = Convert.ToInt32(((Page)(object)this).Request["mh"], CultureInfo.InvariantCulture);
		}
		catch
		{
		}
		string text = ((Page)(object)this).Request["ok"];
		if (text == null)
		{
			text = "ChartWebPart";
		}
		string text2 = ((Page)(object)this).Request["ot"];
		if (text2 == null)
		{
			text2 = "ChartWebPart";
		}
		checked
		{
			Bitmap bitmap;
			if (!string.IsNullOrEmpty(sessionKey) && text2 == "chart" && text == "RenderChart")
			{
				Microsoft.Office.Server.WebControls.Chart chart = null;
				ChartImageSessionBlock chartImageSessionBlock = loadChartImage();
				if (string.Compare(chartImageSessionBlock.UserIdentity, ChartDataBindingHelper.GetCurrentUserCredentials(), StringComparison.CurrentCulture) != 0)
				{
					HttpContext.Current.Response.StatusCode = 404;
					return;
				}
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(Bitmap));
				bitmap = (Bitmap)converter.ConvertFrom(chartImageSessionBlock.ImageBytes);
			}
			else
			{
				Microsoft.Office.Server.WebControls.Chart chart;
				if (text2 == "chart")
				{
					chart = (Microsoft.Office.Server.WebControls.Chart)FetchFromCurrentWorkingSet(processKey + text);
				}
				else
				{
					chartWebPart = (ChartWebPart)FetchFromCurrentWorkingSet(processKey + "ChartWebPart");
					chart = new Microsoft.Office.Server.WebControls.Chart();
					chartWebPart.PrepareRenderChart(chartWebPart.Chart, chart);
				}
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				int lCIDFromLocaleDisplayName = ChartDataBindingHelper.GetLCIDFromLocaleDisplayName(chart.FormatLocaleOverride);
				if (lCIDFromLocaleDisplayName != 0)
				{
					try
					{
						Thread.CurrentThread.CurrentCulture = new CultureInfo(lCIDFromLocaleDisplayName);
					}
					catch (ArgumentOutOfRangeException)
					{
						Thread.CurrentThread.CurrentCulture = currentCulture;
					}
					catch (ArgumentException)
					{
						Thread.CurrentThread.CurrentCulture = currentCulture;
					}
				}
				try
				{
					MemoryStream memoryStream = new MemoryStream();
					if (SPUtility.IsRightToLeft(SPContext.Current.Web, (uint)CultureInfo.CurrentUICulture.LCID))
					{
						chart.ChartAreas[0].AxisX.IsReversed = !chart.ChartAreas[0].AxisX.IsReversed;
					}
					chart.SaveImage(memoryStream, ChartImageFormat.Bmp);
					bitmap = new Bitmap(memoryStream);
				}
				finally
				{
					Thread.CurrentThread.CurrentCulture = currentCulture;
				}
			}
			double val = (double)maxWidth / (double)bitmap.Width;
			double val2 = (double)maxHeight / (double)bitmap.Height;
			double num = Math.Min(val, val2);
			if (num > 1.0)
			{
				num = 1.0;
			}
			int width = (int)Math.Floor((double)bitmap.Width * num);
			int height = (int)Math.Floor((double)bitmap.Height * num);
			Bitmap bitmap2 = new Bitmap(width, height);
			Graphics graphics = Graphics.FromImage(bitmap2);
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(bitmap, 0, 0, width, height);
			((Page)(object)this).Response.ContentType = "image/png";
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				bitmap2.Save(memoryStream2, ImageFormat.Png);
				memoryStream2.WriteTo(((Page)(object)this).Response.OutputStream);
			}
			finally
			{
				memoryStream2.Close();
			}
		}
	}

	private void renderChartImage()
	{
		HttpResponse response = HttpContext.Current.Response;
		ChartImageSessionBlock chartImageSessionBlock = loadChartImage();
		if (string.Compare(chartImageSessionBlock.UserIdentity, ChartDataBindingHelper.GetCurrentUserCredentials(), StringComparison.CurrentCulture) != 0)
		{
			response.StatusCode = 404;
			return;
		}
		response.ContentType = "image/" + chartImageSessionBlock.ImageType;
		response.OutputStream.Write(chartImageSessionBlock.ImageBytes, 0, chartImageSessionBlock.ImageBytes.Length);
		chartImageSessionBlock.ImageBytes = null;
	}

	private ChartImageSessionBlock loadChartImage()
	{
		byte[] buffer = CustomSessionState.FetchBinaryData(sessionKey);
		ChartImageSessionBlock result = null;
		using (MemoryStream serializationStream = new MemoryStream(buffer))
		{
			IFormatter formatter = new BinaryFormatter();
			ULS.SendTraceTag(540111641u, Microsoft.Office.Server.Diagnostics.ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Using safe serialization binder.");
			formatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<ChartImageSessionBlock>("DeserializeChartImageSessionBlock");
			result = (ChartImageSessionBlock)formatter.Deserialize(serializationStream);
		}
		buffer = null;
		return result;
	}
}
