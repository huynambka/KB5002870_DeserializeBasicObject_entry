using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PropertiesAdvancedPage : ChartAdminPageBase
{
	protected const string StorageProcessKey = "CWP-ProcessKey";

	protected const string StorageChartWebPartUrl = "CWP-Url";

	protected const string StorageSelectedNodeValue = "CWP-SelectedNode";

	protected const string StorageChartWebpartStorageKey = "CWP-StorageKey";

	protected const string StorageChartWebpartDatabindings = "CWP-ChartPart-DataBingings";

	protected const string StorageDesignerChart = "CWP-StorageDesignerChart";

	protected const string StorageChartIncompatibleProperties = "CWP-ChartIncompatibleProperties";

	protected const string SerializeIncompatibleProperties = "Chart.ImageType";

	protected TreeView treeViewChartProperties;

	protected PropertiesAdvanced advancedProperties;

	private string processKey;

	private string chartWebPartUrl;

	private string chartWebPartID;

	private SPLimitedWebPartManager webPartCollection;

	private ChartWebPart chartWebPart;

	private Microsoft.Office.Server.WebControls.Chart chartDesigner;

	public string ChartWebPartUrl => chartWebPartUrl;

	public ChartWebPart ChartWebPart => chartWebPart;

	public Microsoft.Office.Server.WebControls.Chart DesignerChart => chartDesigner;

	private string SelectedNodeValue
	{
		get
		{
			return GetStringProperty("CWP-SelectedNode");
		}
		set
		{
			SetStringProperty("CWP-SelectedNode", value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		LoadModel();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	internal void SaveChart(Microsoft.Office.Server.WebControls.Chart chart)
	{
		MemoryStream memoryStream = new MemoryStream();
		chart.Serializer.SerializableContent = "*.*";
		chart.Serializer.Save(memoryStream);
		SaveInCurrentWorkingSet(processKey + "CWP-StorageDesignerChart", memoryStream);
	}

	internal void LoadChart(Microsoft.Office.Server.WebControls.Chart chart)
	{
		object obj = FetchFromCurrentWorkingSet(processKey + "CWP-StorageDesignerChart");
		if (obj != null)
		{
			lock (obj)
			{
				MemoryStream memoryStream = (MemoryStream)obj;
				memoryStream.Position = 0L;
				chart.Serializer.Load(memoryStream);
			}
		}
	}

	internal void SaveChartDataBindings(ChartDataBindingCollection dataBindingList)
	{
		SaveInCurrentWorkingSet(processKey + "CWP-ChartPart-DataBingings", dataBindingList);
	}

	internal void LoadChartDataBindings(ChartDataBindingCollection dataBindingList)
	{
		object obj = FetchFromCurrentWorkingSet(processKey + "CWP-ChartPart-DataBingings");
		if (obj == null)
		{
			return;
		}
		ChartDataBindingCollection chartDataBindingCollection = (ChartDataBindingCollection)obj;
		dataBindingList.Clear();
		foreach (Microsoft.Office.Server.Internal.Charting.Data.DataBinding item in chartDataBindingCollection)
		{
			dataBindingList.Add(item);
		}
	}

	protected void SaveAndResetIncompatibleProperties(Microsoft.Office.Server.WebControls.Chart chart)
	{
		Verify.ArgumentNotNull(chart, "chart", 0u, ULSCat.msoulscat_mosschart);
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ImageType", chart.ImageType);
		SaveInCurrentWorkingSet(processKey + "CWP-ChartIncompatibleProperties", hashtable);
		chart.Serializer.SerializableContent = "Chart.ImageType";
		chart.Serializer.Reset();
	}

	internal void LoadIncompatibleProperties(Microsoft.Office.Server.WebControls.Chart chart)
	{
		object obj = FetchFromCurrentWorkingSet(processKey + "CWP-ChartIncompatibleProperties");
		if (obj != null)
		{
			Hashtable hashtable = (Hashtable)obj;
			if (hashtable.Contains("ImageType"))
			{
				chart.ImageType = (ChartImageType)hashtable["ImageType"];
			}
		}
	}

	private void LoadModel()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		chartDesigner = new Microsoft.Office.Server.WebControls.Chart();
		if (!((Page)(object)this).IsPostBack)
		{
			chartWebPartUrl = ((Page)(object)this).Request.UrlReferrer.ToString();
			chartWebPartID = ((Page)(object)this).Request["skey"].ToString();
			SPSite val = new SPSite(chartWebPartUrl);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					webPartCollection = val2.GetLimitedWebPartManager(chartWebPartUrl, PersonalizationScope.Shared);
					chartWebPart = (ChartWebPart)webPartCollection.WebParts[chartWebPartID];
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
			processKey = Guid.NewGuid().ToString();
			SaveInCurrentWorkingSet(processKey + "ChartWebPart", chartWebPart);
			SaveInCurrentWorkingSet(processKey + "CWP-Url", chartWebPartUrl);
			SaveInCurrentWorkingSet(processKey + "CWP-StorageKey", chartWebPartID);
			ChartHelper.CopyChartProperties(ChartWebPart.Chart, chartDesigner);
			SaveAndResetIncompatibleProperties(chartDesigner);
			chartDesigner.ImageLocation = ChartWebPart.ImageUrl;
			SaveChart(chartDesigner);
			((Control)(object)this).ViewState.Add("CWP-ProcessKey", processKey);
		}
		else
		{
			string value = string.Empty;
			if (((Control)(object)this).ViewState["CWP-ProcessKey"] != null)
			{
				value = ((Control)(object)this).ViewState["CWP-ProcessKey"].ToString();
			}
			if (!string.IsNullOrEmpty(value))
			{
				processKey = value;
				chartWebPartUrl = FetchFromCurrentWorkingSet(processKey + "CWP-Url").ToString();
				chartWebPartID = FetchFromCurrentWorkingSet(processKey + "CWP-StorageKey").ToString();
				chartWebPart = (ChartWebPart)FetchFromCurrentWorkingSet(processKey + "ChartWebPart");
			}
		}
		LoadChart(chartDesigner);
		if (!((Page)(object)this).IsCallback)
		{
			SelectedNodeValue = treeViewChartProperties.SelectedNode.Value;
		}
		advancedProperties.ProcessKey = processKey;
		advancedProperties.SelectedChartPartPath = SelectedNodeValue;
	}

	private void SaveModel()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		LoadChart(chartDesigner);
		LoadIncompatibleProperties(chartDesigner);
		ChartHelper.CopyChartProperties(chartDesigner, ChartWebPart.Chart);
		SPSite val = new SPSite(chartWebPartUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			webPartCollection = val2.GetLimitedWebPartManager(chartWebPartUrl, PersonalizationScope.Shared);
			ChartWebPart chartWebPart = (ChartWebPart)webPartCollection.WebParts[chartWebPartID];
			chartWebPart.IsCustomized = true;
			chartWebPart.Chart = this.chartWebPart.Chart;
			LoadChartDataBindings(chartWebPart.DataBindings);
			SaveChartDataBindings(null);
			webPartCollection.SaveChanges((WebPart)chartWebPart);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SetStringProperty(string propertyName, string value)
	{
		if (processKey != null)
		{
			SaveInCurrentWorkingSet(processKey + propertyName, value);
		}
	}

	private string GetStringProperty(string propertyName)
	{
		object obj = FetchFromCurrentWorkingSet(processKey + propertyName);
		if (obj != null)
		{
			return obj.ToString();
		}
		return string.Empty;
	}

	protected void buttonOK_Click(object sender, EventArgs e)
	{
		if (((Page)(object)this).IsValid)
		{
			SaveModel();
			((Page)(object)this).Response.Redirect(chartWebPartUrl);
		}
	}

	protected void buttonCancel_Click(object sender, EventArgs e)
	{
		LoadModel();
		((Page)(object)this).Response.Redirect(chartWebPartUrl);
	}
}
