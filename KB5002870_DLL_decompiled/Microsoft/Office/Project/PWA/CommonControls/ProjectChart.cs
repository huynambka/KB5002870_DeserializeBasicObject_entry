using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectChart : Microsoft.Office.Server.WebControls.Chart
{
	public interface IChartTemplate
	{
		void Prepare(System.Web.UI.DataVisualization.Charting.Chart chartInstance, IDictionary<string, DataSeries> series);
	}

	public class DataSeries
	{
		private string name;

		private string label;

		private DataPoint[] data;

		public string Name => name;

		public string Label => label;

		public DataSeries(string name, string label, DataPoint[] data)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw CreateSafeException("You cannot create a DataSeries without giving it a name.");
			}
			this.name = name;
			this.label = label;
			this.data = data;
		}

		public DataPoint[] GetData()
		{
			return data;
		}
	}

	public class DataPoint
	{
		private string label;

		private object xValue;

		private double yValue;

		private double? zValue;

		public string Label => label;

		public object XValue => xValue;

		public double YValue => yValue;

		public double? ZValue => zValue;

		public DataPoint(string label, double xValue, double yValue)
		{
			this.label = label;
			this.xValue = xValue;
			this.yValue = yValue;
		}

		public DataPoint(string label, double xValue, double yValue, double zValue)
			: this(label, xValue, yValue)
		{
			this.zValue = zValue;
		}

		public DataPoint(string label, DateTime xValue, double yValue)
		{
			this.label = label;
			this.xValue = xValue;
			this.yValue = yValue;
		}

		public DataPoint(string label, DateTime xValue, double yValue, double zValue)
			: this(label, xValue, yValue)
		{
			this.zValue = zValue;
		}
	}

	private const int DefaultWidth = 500;

	private const int DefaultHeight = 300;

	private IChartTemplate template;

	private Dictionary<string, DataSeries> series;

	private TextConverter textConverter;

	public IChartTemplate Template
	{
		get
		{
			return template;
		}
		set
		{
			template = value;
		}
	}

	public ProjectChart()
	{
		series = new Dictionary<string, DataSeries>();
		Width = 500;
		Height = 300;
		textConverter = new TextConverter(PJContext.Current);
		textConverter.SetCurrency(PJContext.Current.ServerCurrency);
		textConverter.Cost.MultiplierEnabled = false;
		if (PJContext.Current.IsLanguageCultureRightToLeft)
		{
			base.RightToLeft = RightToLeft.Yes;
		}
	}

	public void AddSeries(string seriesName, string seriesLabel, DataPoint[] seriesData)
	{
		AddSeries(new DataSeries(seriesName, seriesLabel, seriesData));
	}

	public void AddSeries(DataSeries series)
	{
		if (series == null)
		{
			throw CreateSafeException("You cannot add a null series to a ProjectChart.");
		}
		if (this.series.ContainsKey(series.Name))
		{
			throw CreateSafeException(PJUtility.FormatString("The \"{0}\" series has already been added.", series.Name));
		}
		this.series.Add(series.Name, series);
	}

	public void ClearImage()
	{
		base.Series.Clear();
		base.ChartAreas.Clear();
		base.Titles.Clear();
		base.Legends.Clear();
	}

	public void ClearSeries()
	{
		series.Clear();
	}

	public bool ContainsSeries(string seriesName)
	{
		return series.ContainsKey(seriesName);
	}

	public bool RemoveSeries(string seriesName)
	{
		if (series.ContainsKey(seriesName))
		{
			series.Remove(seriesName);
			return true;
		}
		return false;
	}

	public string RenderContents()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		Render(htmlTextWriter);
		htmlTextWriter.Flush();
		stringWriter.Flush();
		string contents = stringWriter.ToString();
		return FixImageMapId(contents);
	}

	public string RenderForJson(int width, int height, string description)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			Width = new Unit(width);
			Height = new Unit(height);
			UpdateImage();
			dictionary.Add("ChartHtml", RenderContents());
		}
		catch (ProjectChartException ex)
		{
			dictionary.Add("FailureMessage", ex.Message);
		}
		catch (Exception ex2)
		{
			PJUtility.SendTraceTag(1714971493u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "ProjectChart: An exception occurred while preparing the {0} Chart: {1}", description, ex2);
			dictionary.Add("FailureMessage", PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"));
		}
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	private static string FixImageMapId(string contents)
	{
		return contents.Replace("ImageMap", "ImageMap-" + PSUtility.NewSequentialUid().ToString());
	}

	public virtual void UpdateImage()
	{
		try
		{
			if (template == null)
			{
				throw new InvalidOperationException("You must set the Template property on the ProjectChart class before it can render.");
			}
			if (base.Width.Type != UnitType.Pixel || base.Height.Type != UnitType.Pixel)
			{
				throw CreateSafeException("You must set the width and height of the ProjectChart control using pixels.");
			}
			template.Prepare(this, series);
		}
		catch (ProjectChartException ex)
		{
			ClearImage();
			PJUtility.SendTraceTag(1651652153u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "An exception occurred while preparing this ProjectChart: {0}", ex);
			throw;
		}
		catch (Exception ex2)
		{
			ClearImage();
			PJUtility.SendTraceTag(879846512u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "{0}", ex2);
			throw new ProjectChartException(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"), ex2);
		}
	}

	protected static ProjectChartException CreateSafeException(string message)
	{
		PJUtility.SendTraceTag(879846513u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, message);
		return new ProjectChartException(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"));
	}

	protected override void OnFormatNumber(object caller, FormatNumberEventArgs eventArgs)
	{
		eventArgs.LocalizedValue = eventArgs.Value.ToString(eventArgs.Format, textConverter.NumberFormat);
	}
}
