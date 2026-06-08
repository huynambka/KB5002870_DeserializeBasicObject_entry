using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Excel.WebUI;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ExcelServicesPage : Page, IFormDigestValidator
{
	private class FilterValue : IFilterValues
	{
		private string parameterName;

		private List<string> parameterValues;

		private ReadOnlyCollection<ConsumerParameter> parameters;

		public ReadOnlyCollection<ConsumerParameter> Parameters => parameters;

		public string ParameterName => parameterName;

		public ReadOnlyCollection<string> ParameterValues => new ReadOnlyCollection<string>(parameterValues);

		public FilterValue()
		{
		}

		public FilterValue(string name, List<string> value)
		{
			parameterName = name;
			parameterValues = value;
		}

		public void SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters)
		{
			this.parameters = parameters;
		}
	}

	private class WebPartField : IWebPartField
	{
		private string value;

		public PropertyDescriptor Schema => null;

		public WebPartField()
		{
		}

		public WebPartField(string value)
		{
			this.value = value;
		}

		public void GetFieldValue(FieldCallback callback)
		{
			callback(value);
		}
	}

	private const string ItemNameEndPoint = "ItemName";

	protected ExcelWebRenderer excelWebRenderer;

	private ExcelServicesData excelServicesData;

	private List<FilterValue> filterValues;

	private string errorText;

	private Uri workbookUri;

	private string controlHeight = string.Empty;

	private string controlWidth = string.Empty;

	private string customData;

	public bool ValidateFormDigest()
	{
		return true;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		ServerUtils.SetThreadCultures();
		if (base.Request.Params == null || base.Request.Params.Count <= 0)
		{
			return;
		}
		filterValues = new List<FilterValue>();
		foreach (string key in base.Request.Params.Keys)
		{
			switch (key)
			{
			case "height":
				controlHeight = base.Request.Params[key];
				break;
			case "width":
				controlWidth = base.Request.Params[key];
				break;
			case "reportview":
				customData = base.Request.Params[key];
				if (customData != null)
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ExcelServicesData));
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
					xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
					xmlReaderSettings.IgnoreComments = true;
					xmlReaderSettings.IgnoreWhitespace = true;
					xmlReaderSettings.IgnoreProcessingInstructions = true;
					using XmlReader xmlReader = XmlReader.Create(new StringReader(customData), xmlReaderSettings);
					ref ExcelServicesData reference = ref excelServicesData;
					object obj = xmlSerializer.Deserialize(xmlReader);
					reference = (ExcelServicesData)((obj is ExcelServicesData) ? obj : null);
				}
				else
				{
					errorText = InternalHelper.GetString("ReportViewControl.ErrorCode.ReportNotFound");
				}
				break;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (excelServicesData != null && excelWebRenderer != null)
		{
			SetExcelRendererProperties();
			SetParameterValues();
		}
	}

	protected override void CreateChildControls()
	{
		//IL_00ab: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		ServerUtils.SetThreadCultures();
		base.CreateChildControls();
		Control control = FindControl("mainBody");
		if (control == null)
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(errorText))
			{
				throw new BpmException(errorText);
			}
			if (excelServicesData != null)
			{
				excelWebRenderer = new ExcelWebRenderer();
				((Part)(object)excelWebRenderer).ChromeType = PartChromeType.None;
				if (!string.IsNullOrEmpty(controlHeight))
				{
					((WebPart)excelWebRenderer).Height = controlHeight;
				}
				if (!string.IsNullOrEmpty(controlWidth))
				{
					((WebPart)excelWebRenderer).Width = controlWidth;
				}
				SetParameterValues();
				control.Controls.Add((Control)(object)excelWebRenderer);
			}
		}
		catch (BpmException ex)
		{
			BpmException ex2 = ex;
			Label label = new Label();
			label.Text = SPHttpUtility.HtmlEncode(((object)ex2).ToString());
			((Control)(object)excelWebRenderer).Controls.AddAt(0, label);
		}
		catch
		{
			Label label2 = new Label();
			label2.Text = SPHttpUtility.HtmlEncode(InternalHelper.GetString("WebControlExceptionUserMessage"));
			((Control)(object)excelWebRenderer).Controls.AddAt(0, label2);
		}
	}

	private void SetExcelRendererProperties()
	{
		if (excelServicesData != null)
		{
			Uri uri = new Uri(excelServicesData.SharePointSite);
			if (string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase))
			{
				int startIndex = excelServicesData.SharePointSite.IndexOf("localhost", StringComparison.OrdinalIgnoreCase);
				string oldValue = excelServicesData.SharePointSite.Substring(startIndex, "localhost".Length);
				string uriString = excelServicesData.SharePointSite.Replace(oldValue, Environment.MachineName);
				uri = new Uri(uriString);
			}
			workbookUri = new Uri(uri, excelServicesData.FolderFileName);
		}
		excelWebRenderer.WorkbookUri = workbookUri.ToString();
		if (!string.IsNullOrEmpty(excelServicesData.ItemName))
		{
			excelWebRenderer.VisibleItem = excelServicesData.ItemName;
		}
		SetExcelRendererToolbarProperties();
		SetExcelRendererViewProperties();
	}

	private void SetExcelRendererToolbarProperties()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected I4, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		if ((int)excelServicesData.ToolbarType == 0)
		{
			excelWebRenderer.ToolbarStyle = (ToolbarVisibilityStyle)3;
			return;
		}
		((WebPart)(object)excelWebRenderer).AllowEdit = false;
		excelWebRenderer.AutoGenerateTitle = false;
		excelWebRenderer.AutoGenerateDetailLink = false;
		excelWebRenderer.AllowManualDataRefresh = false;
		excelWebRenderer.AllowPivotSpecificOperations = false;
		excelWebRenderer.AllowInExcelOperations = false;
		excelWebRenderer.AllowRecalculation = false;
		excelWebRenderer.ShowVisibleItemButton = false;
		ExcelServicesToolbarType toolbarType = excelServicesData.ToolbarType;
		switch (toolbarType - 2)
		{
		case 0:
			excelWebRenderer.ToolbarStyle = (ToolbarVisibilityStyle)1;
			break;
		case 1:
			excelWebRenderer.ToolbarStyle = (ToolbarVisibilityStyle)2;
			break;
		default:
			excelWebRenderer.ToolbarStyle = (ToolbarVisibilityStyle)0;
			break;
		}
		if ((excelServicesData.ToolbarOptions & 1) > 0)
		{
			excelWebRenderer.AllowInExcelOperations = true;
		}
		if ((excelServicesData.ToolbarOptions & 4) > 0)
		{
			excelWebRenderer.AllowRecalculation = true;
		}
		if ((excelServicesData.ToolbarOptions & 2) > 0)
		{
			excelWebRenderer.AllowManualDataRefresh = true;
		}
		if ((excelServicesData.ToolbarOptions & 8) > 0)
		{
			excelWebRenderer.ShowVisibleItemButton = true;
		}
	}

	private void SetExcelRendererViewProperties()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Invalid comparison between Unknown and I4
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Invalid comparison between Unknown and I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Invalid comparison between Unknown and I4
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		excelWebRenderer.AllowFiltering = false;
		excelWebRenderer.AllowHyperlinks = false;
		excelWebRenderer.AllowInteractivity = false;
		excelWebRenderer.AllowParameterModification = false;
		excelWebRenderer.AllowPeriodicDataRefresh = false;
		excelWebRenderer.AllowPivotSpecificOperations = false;
		excelWebRenderer.AllowSorting = false;
		excelWebRenderer.ShowWorkbookParameters = false;
		excelWebRenderer.ShowPivotFieldList = false;
		if ((excelServicesData.ViewOptions & 0x10) > 0)
		{
			excelWebRenderer.AllowFiltering = true;
		}
		if ((excelServicesData.ViewOptions & 0x20) > 0)
		{
			excelWebRenderer.AllowHyperlinks = true;
		}
		if ((excelServicesData.ViewOptions & 1) > 0)
		{
			excelWebRenderer.AllowInteractivity = true;
		}
		if ((excelServicesData.ViewOptions & 2) > 0)
		{
			excelWebRenderer.AllowParameterModification = true;
		}
		if ((excelServicesData.ViewOptions & 0x80) > 0)
		{
			excelWebRenderer.AllowPeriodicDataRefresh = true;
		}
		if ((excelServicesData.ViewOptions & 0x40) > 0)
		{
			excelWebRenderer.AllowPivotSpecificOperations = true;
		}
		if ((excelServicesData.ViewOptions & 8) > 0)
		{
			excelWebRenderer.AllowSorting = true;
		}
		if ((excelServicesData.ViewOptions & 0x100) > 0)
		{
			excelWebRenderer.CloseWorkbookSessions = true;
		}
		if ((excelServicesData.ViewOptions & 4) > 0)
		{
			excelWebRenderer.ShowWorkbookParameters = true;
		}
		if ((excelServicesData.ViewOptions & 0x400) > 0)
		{
			excelWebRenderer.ShowPivotFieldList = true;
		}
	}

	private void SetParameterValues()
	{
		if (excelServicesData == null || excelServicesData.WorkbookParameters == null)
		{
			return;
		}
		object obj = default(object);
		foreach (string key in excelServicesData.WorkbookParameters.Keys)
		{
			if (excelServicesData.WorkbookParameters.TryGetValue(key, ref obj) && obj is List<string> list)
			{
				if (key == "ItemName")
				{
					excelWebRenderer.SetNamedObjectConnection((IWebPartField)new WebPartField(list[0]));
				}
				else if (list.Count > 0)
				{
					excelWebRenderer.SetFilterProvider((IFilterValues)(object)new FilterValue(key, list));
				}
			}
		}
	}
}
