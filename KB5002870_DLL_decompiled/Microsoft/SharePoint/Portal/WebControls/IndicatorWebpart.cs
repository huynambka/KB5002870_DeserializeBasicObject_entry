using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:IndicatorWebpart")]
public class IndicatorWebpart : WebPart, IDesignTimeHtmlProvider
{
	private Table KpiTable;

	private Table KpiDetailsTable;

	private Table KpiIconTable;

	private KpiFilterProvider filterProvider = new KpiFilterProvider();

	private string listUrl = string.Empty;

	private int kpiItemID = 1;

	private Kpi kpi;

	private string iconPrefix = "";

	[DefaultValue("")]
	[ManagedLink]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ListURL
	{
		get
		{
			return listUrl;
		}
		set
		{
			listUrl = value;
		}
	}

	[DefaultValue(1)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int KpiItemID
	{
		get
		{
			return kpiItemID;
		}
		set
		{
			kpiItemID = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string IconPrefix
	{
		get
		{
			return iconPrefix;
		}
		set
		{
			iconPrefix = value;
		}
	}

	public bool CanConnectFilter
	{
		get
		{
			if (Kpi != null)
			{
				return Kpi.SupportsFiltering;
			}
			return false;
		}
	}

	private Kpi Kpi
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (kpi == null && !string.IsNullOrEmpty(ListURL))
			{
				SPSite val = new SPSite(KPIHelper.GetAsAbsoluteUrl(listUrl));
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						SPList kpiList = KPIHelper.GetKpiList(val2, ListURL);
						if (kpiList != null)
						{
							try
							{
								SPListItem itemById = kpiList.GetItemById(KpiItemID);
								kpi = KpiFactory.GetKpi(itemById);
							}
							catch (ArgumentException)
							{
								LogMessage(StringResourceManager.GetString((LocStringId)6058));
							}
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return kpi;
		}
	}

	protected internal bool IsDialogMode => SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "IsDlg") != null;

	public IndicatorWebpart()
	{
		((WebPart)this).UseDefaultStyles = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override EditorPartCollection CreateEditorParts()
	{
		IndicatorEditorPart indicatorEditorPart = new IndicatorEditorPart();
		indicatorEditorPart.ID = ((Control)(object)this).ID + "_Editor";
		return new EditorPartCollection(new EditorPart[1] { indicatorEditorPart });
	}

	[LocalizableConnectionConsumer("KpiListWebPart_FilterConnection_Label", "IFilterValues", typeof(KpiListFilterConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void AddFilterProvider(IFilterValues filter)
	{
		if (Kpi != null)
		{
			filterProvider.AddFilterProvider(filter);
			filter.SetConsumerParameters(new ReadOnlyCollection<ConsumerParameter>(new DeferredList<ConsumerParameter>(GetKpiConsumerParameters)));
		}
	}

	[LocalizableConnectionConsumer("ScorecardConnectionLabel", "IScorecardFilterValues", AllowsMultipleConnections = true)]
	public void SetScorecardFilterProvider(IScorecardFilterValues filter)
	{
		if (Kpi is AnalysisServicesKpi)
		{
			filterProvider.AddScorecardFilterProvider(filter);
		}
	}

	private IList<ConsumerParameter> GetKpiConsumerParameters()
	{
		return Kpi.ConsumerParameters;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FilterConsumerInfoBar val = new FilterConsumerInfoBar();
		((Control)(object)val).ID = "KpiFilterConsumerInfoBar_" + ((Control)(object)this).ID;
		val.ConsumerFilterTypes.Add(typeof(IScorecardFilterValues));
		((Control)(object)this).Controls.Add((Control)(object)val);
		Table table = new Table();
		table.ID = "IndicatorListWebPart_";
		((Control)(object)this).Controls.Add(table);
		KpiTable = new Table();
		KpiTable.CellPadding = 0;
		KpiTable.CellSpacing = 0;
		KpiTable.Width = new Unit(100.0, UnitType.Percentage);
		KpiIconTable = new Table();
		KpiIconTable.CellPadding = 0;
		KpiIconTable.CellSpacing = 0;
		KpiIconTable.Width = new Unit(100.0, UnitType.Percentage);
		KpiDetailsTable = new Table();
		KpiDetailsTable.CellPadding = 0;
		KpiDetailsTable.CellSpacing = 0;
		KpiDetailsTable.Width = new Unit(100.0, UnitType.Percentage);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Width = new Unit(33.0, UnitType.Percentage);
		tableCell.Controls.Add(KpiIconTable);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		tableCell.Width = new Unit(67.0, UnitType.Percentage);
		tableCell.Controls.Add(KpiDetailsTable);
		tableRow.Cells.Add(tableCell);
		KpiTable.Rows.Add(tableRow);
		((Control)(object)this).Controls.Add(KpiTable);
		((Control)this).CreateChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (string.IsNullOrEmpty(ListURL) || !KPIHelper.GetIsKpiList(ListURL))
		{
			LogMessage(KPIListWebPart.GetModifyWebPartMessageHtml((WebPart)(object)this), isError: false);
		}
		else if (Kpi == null)
		{
			LogMessage(StringResourceManager.GetString((LocStringId)6057));
		}
		try
		{
			if (Kpi != null)
			{
				HttpRequest httpRequest = null;
				try
				{
					httpRequest = ((Control)(object)this).Page.Request;
				}
				catch (HttpException)
				{
				}
				if (httpRequest != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(httpRequest, "IconPrefix")))
				{
					iconPrefix = SPRequestParameterUtility.GetValue<string>(httpRequest, "IconPrefix");
				}
				fillOutData();
			}
		}
		catch (Exception ex2)
		{
			LogMessage(ex2.Message);
			return;
		}
		if (IsDialogMode)
		{
			CssRegistration.Register("/_layouts/styles/dlgframe.css");
			SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
			if (current != null)
			{
				((Control)(object)current).Visible = false;
				((Ribbon)(object)current).CommandUIVisible = false;
			}
		}
		((WebPart)this).OnPreRender(e);
	}

	private void fillOutData()
	{
		try
		{
			double status;
			bool filtered;
			ArrayList kpiData = getKpiData(Kpi, filterProvider, out status, out filtered);
			((WebPart)(object)this).TitleUrl = kpi.DisplayFormLinkNoParams;
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.VerticalAlign = VerticalAlign.Middle;
			tableCell.HorizontalAlign = HorizontalAlign.Center;
			tableCell.Controls.Add(getIconImage(status));
			tableRow.Cells.Add(tableCell);
			KpiIconTable.Rows.Add(tableRow);
			for (int i = 0; i < kpiData.Count; i = checked(i + 1))
			{
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.CssClass = "ms-vb2";
				tableCell.Width = new Unit(50.0, UnitType.Percentage);
				Control[] array = (Control[])kpiData[i];
				tableCell.Controls.Add(array[0]);
				tableCell.Controls.Add(new LiteralControl(" "));
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.CssClass = "ms-vb2 ms-alternating";
				tableCell.Width = new Unit(50.0, UnitType.Percentage);
				tableCell.Controls.Add(array[1]);
				if (i == 0 && filtered)
				{
					Image image = new Image();
					image.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "filter.gif");
					image.AlternateText = StringResourceManager.GetString((LocStringId)6073);
					tableCell.Controls.Add(image);
				}
				tableCell.Controls.Add(new LiteralControl(" "));
				tableRow.Cells.Add(tableCell);
				KpiDetailsTable.Rows.Add(tableRow);
			}
		}
		catch (ArgumentException ex)
		{
			string text = ex.Message;
			Exception innerException = ex.InnerException;
			SecureStoreCredentialsNotFoundException ex2 = (SecureStoreCredentialsNotFoundException)(object)((innerException is SecureStoreCredentialsNotFoundException) ? innerException : null);
			if (ex2 != null && ex2.CredentialManagementUrl != null)
			{
				text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2410), new object[1] { ex2.CredentialManagementUrl }));
			}
			TableRow tableRow2 = new TableRow();
			TableCell tableCell2 = new TableCell();
			tableCell2.VerticalAlign = VerticalAlign.Middle;
			tableCell2.CssClass = "ms-vb2 ms-alternating";
			tableCell2.HorizontalAlign = HorizontalAlign.Center;
			tableCell2.Controls.Add(new LiteralControl(text));
			tableRow2.Cells.Add(tableCell2);
			KpiIconTable.Rows.Add(tableRow2);
		}
	}

	private static ArrayList getKpiData(Kpi kpi, KpiFilterProvider filterProvider, out double status, out bool filtered)
	{
		ArrayList arrayList = null;
		filtered = false;
		if (kpi is AnalysisServicesKpi analysisServicesKpi)
		{
			return GetKpiRenderingControls(analysisServicesKpi, filterProvider, out status, out filtered);
		}
		if (kpi is ExcelKpi excelKpi)
		{
			return GetKpiRenderingControls(excelKpi, filterProvider, out status, out filtered);
		}
		if (kpi is SharePointKpi sharePointKpi)
		{
			return GetKpiRenderingControls(sharePointKpi, filterProvider, out status, out filtered);
		}
		if (kpi is StaticKpi staticKpi)
		{
			return GetKpiRenderingControls(staticKpi, filterProvider, out status, out filtered);
		}
		ULS.SendTraceTag(930115893u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Attempted to rendered an unrecognized KPI. KPI content type is {0}", (string)((SPItem)kpi.ListItem)["ContentType"]);
		throw new InvalidOperationException();
	}

	private static void getCommonKpiData(Kpi kpi, KPIConsts.KPIData kpiData, ArrayList dataArrayList)
	{
		dataArrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6059)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.Name))
		});
		dataArrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6060)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.Description))
		});
		dataArrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6061)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpi.Comments))
		});
		dataArrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6062)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.FormattedValue))
		});
		dataArrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6063)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.FormattedGoal))
		});
	}

	private static ArrayList GetKpiRenderingControls(StaticKpi kpi, KpiFilterProvider filterProvider, out double status, out bool filtered)
	{
		filtered = false;
		ArrayList arrayList = new ArrayList();
		KPIConsts.KPIData kpiData = kpi.GetKpiData(filterProvider);
		status = kpiData.StatusIcon;
		getCommonKpiData(kpi, kpiData, arrayList);
		arrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6064)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.FormattedWarning))
		});
		return arrayList;
	}

	private static ArrayList GetKpiRenderingControls(SharePointKpi kpi, KpiFilterProvider filterProvider, out double status, out bool filtered)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		ArrayList arrayList = new ArrayList();
		KPIConsts.KPIData kpiData = kpi.GetKpiData(filterProvider);
		status = kpiData.StatusIcon;
		getCommonKpiData(kpi, kpiData, arrayList);
		arrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6064)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.FormattedWarning))
		});
		Control[] array = new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6065)),
			null
		};
		HyperLink hyperLink = new HyperLink();
		SPList val = null;
		SPView val2 = null;
		SPSite val3 = new SPSite(kpi.DataSource);
		try
		{
			SPWeb val4 = val3.OpenWeb();
			try
			{
				val = KPIHelper.GetListByCachedUrl(val4, kpi.DataSource);
				try
				{
					val2 = val.Views[kpi.ListViewGuid];
				}
				catch (ArgumentException)
				{
					val2 = val.Views[kpi.ListViewName];
				}
				hyperLink.Text = SPHttpUtility.HtmlEncode(val.Title);
				hyperLink.NavigateUrl = KPIHelper.GetAsAbsoluteUrl(val2.ServerRelativeUrl);
				arrayList.Add(array);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		array[1] = hyperLink;
		arrayList.Add(array);
		bool isParentFolder;
		SPFolder folderFromURL = KPIHelper.GetFolderFromURL(kpi.DataSource, out isParentFolder);
		if (folderFromURL != null && !isParentFolder)
		{
			array = new Control[2]
			{
				new LiteralControl(StringResourceManager.GetString((LocStringId)6066)),
				null
			};
			hyperLink = new HyperLink();
			hyperLink.Text = SPHttpUtility.HtmlEncode(folderFromURL.Name);
			hyperLink.NavigateUrl = KPIHelper.GetAsAbsoluteUrl(folderFromURL.ServerRelativeUrl);
			array[1] = hyperLink;
			arrayList.Add(array);
		}
		filtered = kpiData.Filtered;
		return arrayList;
	}

	private static ArrayList GetKpiRenderingControls(ExcelKpi kpi, KpiFilterProvider filterProvider, out double status, out bool filtered)
	{
		filtered = false;
		ArrayList arrayList = new ArrayList();
		KPIConsts.KPIData kpiData = kpi.GetKpiData(filterProvider);
		status = kpiData.StatusIcon;
		getCommonKpiData(kpi, kpiData, arrayList);
		arrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6064)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.FormattedWarning))
		});
		Control[] array = new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6067)),
			null
		};
		HyperLink hyperLink = new HyperLink();
		string dataSource = kpi.DataSource;
		int val = dataSource.LastIndexOf('/');
		int val2 = dataSource.LastIndexOf('\\');
		dataSource = dataSource.Substring(checked(Math.Max(val, val2) + 1));
		hyperLink.Text = KPIHelper.GetHTMLEncodedUrl(dataSource);
		hyperLink.NavigateUrl = kpi.DataSource;
		array[1] = hyperLink;
		arrayList.Add(array);
		arrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6068)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpi.ValueCell))
		});
		return arrayList;
	}

	private static ArrayList GetKpiRenderingControls(AnalysisServicesKpi kpi, KpiFilterProvider filterProvider, out double status, out bool filtered)
	{
		ArrayList arrayList = new ArrayList();
		KPIConsts.KPIData kpiData = kpi.GetKpiData(filterProvider);
		status = kpiData.StatusIcon;
		getCommonKpiData(kpi, kpiData, arrayList);
		arrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6069)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(KPIHelper.GetODCData(kpi.DataSource).Cube))
		});
		Control[] array = new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6070)),
			null
		};
		HyperLink hyperLink = new HyperLink();
		hyperLink.NavigateUrl = kpi.DataSource;
		hyperLink.Text = SPHttpUtility.HtmlEncode(hyperLink.NavigateUrl);
		array[1] = hyperLink;
		arrayList.Add(array);
		arrayList.Add(new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6071)),
			new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpi.KpiName))
		});
		array = new Control[2]
		{
			new LiteralControl(StringResourceManager.GetString((LocStringId)6072)),
			null
		};
		Image image = new Image();
		image.ImageUrl = KPIHelper.getTrendIconLink(kpiData.TrendIcon, "KPITrend");
		image.AlternateText = KPIHelper.getTrendIconAltText(kpiData.TrendIcon);
		array[1] = image;
		arrayList.Add(array);
		filtered = kpiData.Filtered;
		return arrayList;
	}

	private string getGoodIcon()
	{
		return ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, getIconPrefix() + "-0.GIF");
	}

	private string getWarningIcon()
	{
		return ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, getIconPrefix() + "-1.GIF");
	}

	private string getAlertIcon()
	{
		return ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, getIconPrefix() + "-2.GIF");
	}

	private Image getIconImage(double status)
	{
		Image image = new Image();
		if (status == -1.0)
		{
			image.ImageUrl = getAlertIcon();
			image.AlternateText = StringResourceManager.GetString((LocStringId)5992);
		}
		else if (status == 0.0)
		{
			image.ImageUrl = getWarningIcon();
			image.AlternateText = StringResourceManager.GetString((LocStringId)5993);
		}
		else if (status == 1.0)
		{
			image.ImageUrl = getGoodIcon();
			image.AlternateText = StringResourceManager.GetString((LocStringId)5999);
		}
		return image;
	}

	private string getIconPrefix()
	{
		return IconPrefix switch
		{
			"KpiIconDefault" => "KPIDefaultLarge", 
			"KpiIconNormal" => "KPINormalLarge", 
			"KpiIconPeppers" => "KPIPeppersLarge", 
			"KpiIconPepperAlarm" => "KPIPepperAlarmLarge", 
			_ => "KPIDefaultLarge", 
		};
	}

	private void LogMessage(string message)
	{
		LogMessage(message, isError: true);
	}

	private void LogMessage(string message, bool isError)
	{
		ULS.SendTraceTag(930115894u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Indicator webpart has an error:  {0}", message);
		if (KpiTable != null)
		{
			KpiTable.Rows.Clear();
		}
		else
		{
			KpiTable = new Table();
			((Control)(object)this).Controls.Add(KpiTable);
		}
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		MessageKind kind = (isError ? MessageKind.Error : MessageKind.Informative);
		MessagePanel messagePanel = new MessagePanel();
		messagePanel.SuppressNonErrorMessagesInViewMode = false;
		messagePanel.AddMessage(kind, htmlEncode: false, message);
		tableCell.Controls.Add(messagePanel);
		tableRow.Cells.Add(tableCell);
		KpiTable.Rows.Add(tableRow);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return GetDesignTimeHtml();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual string GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		((Control)(object)this).OnInit(e);
		((Control)(object)this).OnLoad(e);
		((Control)(object)this).EnsureChildControls();
		((Control)(object)this).OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((WebPart)this).RenderWebPart(htmlTextWriter);
		return stringWriter.ToString();
	}
}
