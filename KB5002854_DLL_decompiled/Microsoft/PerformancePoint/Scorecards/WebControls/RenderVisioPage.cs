using System;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class RenderVisioPage : LayoutsPageBase
{
	private XmlSerializer smViewDataSerializer = new XmlSerializer(typeof(StrategyMapViewData));

	private void Page_Load(object sender, EventArgs e)
	{
		ServerUtils.SetThreadCultures();
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		string text = ((Control)(object)this).Page.Request.Params["reportViewLocation"];
		string text2 = ((Control)(object)this).Page.Request.Params["pageFilters"];
		MemberCollection val = null;
		RepositoryLocation val2 = RepositoryLocation.CreateFromUriString(text);
		ReportView strategyMapReportView = BIMonitoringServiceApplicationProxy.Default.GetStrategyMapReportView(val2);
		StrategyMapViewData val3 = StrategyMapViewData.Create(strategyMapReportView.CustomData);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(MemberCollection));
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		if (string.IsNullOrEmpty(text2))
		{
			if (!string.IsNullOrEmpty(val3.Parameters))
			{
				using XmlReader xmlReader = XmlReader.Create(new StringReader(val3.Parameters), xmlReaderSettings);
				val = (MemberCollection)xmlSerializer.Deserialize(xmlReader);
			}
		}
		else if (!string.IsNullOrEmpty(text2) && text2.Length > 0)
		{
			using XmlReader xmlReader2 = XmlReader.Create(new StringReader(text2), xmlReaderSettings);
			val = (MemberCollection)xmlSerializer.Deserialize(xmlReader2);
		}
		xmlSerializer = null;
		GridViewData viewData = BIMonitoringServiceApplicationProxy.Default.GenerateView(strategyMapReportView.ScorecardLocation, val, new DictionaryWrapper<string, PropertyBag>());
		if ((int)val3.Format == 1)
		{
			RenderVsdx(val3, viewData);
		}
		else
		{
			RenderVsd(val3, viewData);
		}
	}

	private void RenderVsdx(StrategyMapViewData smReportData, GridViewData viewData)
	{
		StrategyMapHelper strategyMapHelper = new StrategyMapHelper();
		string text = strategyMapHelper.CreateVsdxFile(smReportData, viewData);
		try
		{
			((Page)this).Response.ContentType = "application/vnd.visio";
			((Page)this).Response.AddHeader("Content-Disposition", "attachment; filename=strategymap.vsdx");
			((Page)this).Response.AddHeader("Expires", "0");
			using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
			{
				fileStream.CopyTo(((Page)this).Response.OutputStream);
			}
			((Page)this).Response.Flush();
		}
		finally
		{
			StrategyMapUtils.DeleteFile(text);
		}
	}

	private void RenderVsd(StrategyMapViewData smReportData, GridViewData viewData)
	{
		StrategyMapHelper strategyMapHelper = new StrategyMapHelper();
		string s = strategyMapHelper.CreateVisioVdxXPath(smReportData.VDX, viewData);
		((Page)this).Response.ContentType = "application/vnd.visio";
		((Page)this).Response.ContentEncoding = Encoding.UTF8;
		((Page)this).Response.AddHeader("content-disposition", "attachment; filename=\"strategymap.vdx\"");
		((Page)this).Response.AddHeader("Expires", "0");
		((Page)this).Response.Write(s);
		((Page)this).Response.Flush();
	}

	private void InitializeComponent()
	{
		((Control)this).Load += Page_Load;
	}
}
