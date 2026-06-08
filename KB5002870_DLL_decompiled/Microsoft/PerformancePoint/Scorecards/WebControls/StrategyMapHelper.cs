using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.PerformancePoint.Scorecards.Indicators;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.Store;
using Microsoft.PerformancePoint.Scorecards.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

internal class StrategyMapHelper
{
	private static void UpdateShapeProperties(GridViewData viewData, XmlNode shapeNode, XmlNamespaceManager nsmgr, GetCustomProperty getProp, SetCustomProperty setProp, SetCustomFieldProperty setFieldProp)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected O, but got Unknown
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Expected O, but got Unknown
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		if (viewData == null)
		{
			return;
		}
		string text = string.Empty;
		RepositoryLocation val = null;
		string text2 = getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.KPI_ID);
		try
		{
			val = RepositoryLocation.CreateFromUriString(StrategyMapUtils.FormulaStringToString(text2));
		}
		catch (BpmException)
		{
			text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("StrategyMap_InvalidKPI"));
		}
		string text3 = getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.KPI_MEASURE_ID);
		Guid guid = new Guid(StrategyMapUtils.FormulaStringToString(text3));
		int num = -1;
		RepositoryLocation val2 = new RepositoryLocation();
		string text4 = string.Empty;
		string text5 = string.Empty;
		string text6 = string.Empty;
		string text7 = string.Empty;
		string text8 = string.Empty;
		string text9 = string.Empty;
		string text10 = string.Empty;
		string text11 = string.Empty;
		string text12 = string.Empty;
		string text13 = string.Empty;
		string text14 = string.Empty;
		string text15 = string.Empty;
		IndicatorBand val3 = null;
		Kpi val4 = null;
		if (val != null)
		{
			val4 = SPDataStore.GlobalDataStore.GetKpi(val);
		}
		string text16 = StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ROW_HEADER));
		string text17 = StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.COL_HEADER));
		string text18 = StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ROW_TI_FORMULA));
		string text19 = StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.COL_TI_FORMULA));
		bool.TryParse(StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.IS_TI_ROWHEADER)), out var result);
		bool.TryParse(StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.IS_TI_COLHEADER)), out var result2);
		int.TryParse(StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ROW_TI_INDEX)), out var result3);
		int.TryParse(StrategyMapUtils.FormulaStringToString(getProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.COL_TI_INDEX)), out var result4);
		if (result)
		{
			object obj = null;
			if (viewData.PreQueryTransforms.GetItemById("ExpandNamedSets").Parameters.TryGetValue(Constants.TI_MONIKOR_GUID + "_" + text18 + "_" + Constants.TI_MONIKOR_GUID, ref obj))
			{
				MemberCollection val5 = (MemberCollection)obj;
				if (result3 != -1 && val5 != null && ((Collection<Member>)(object)val5).Count > 0 && ((Collection<Member>)(object)val5)[result3] != null)
				{
					string uniqueName = ((Collection<Member>)(object)val5)[result3].UniqueName;
					text16 = text16.Replace(Constants.TI_MONIKOR_GUID + "_" + text18 + "_" + Constants.TI_MONIKOR_GUID, uniqueName);
				}
			}
		}
		if (result2)
		{
			object obj2 = null;
			if (viewData.PreQueryTransforms.GetItemById("ExpandNamedSets").Parameters.TryGetValue(Constants.TI_MONIKOR_GUID + "_" + text19 + "_" + Constants.TI_MONIKOR_GUID, ref obj2))
			{
				MemberCollection val6 = (MemberCollection)obj2;
				if (result4 != -1 && val6 != null && ((Collection<Member>)(object)val6).Count > 0 && ((Collection<Member>)(object)val6)[result4] != null)
				{
					string uniqueName2 = ((Collection<Member>)(object)val6)[result4].UniqueName;
					text17 = text17.Replace(Constants.TI_MONIKOR_GUID + "_" + text19 + "_" + Constants.TI_MONIKOR_GUID, uniqueName2);
				}
			}
		}
		if (text16.IndexOf(Constants.TI_MONIKOR_GUID + "_" + text18 + "_" + Constants.TI_MONIKOR_GUID, StringComparison.OrdinalIgnoreCase) > 0)
		{
			text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("StrategyMap_InvalidRowMember"), new object[2] { text18, result3 });
		}
		if (text17.IndexOf(Constants.TI_MONIKOR_GUID + "_" + text19 + "_" + Constants.TI_MONIKOR_GUID, StringComparison.OrdinalIgnoreCase) > 0)
		{
			text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("StrategyMap_InvalidColumnMember"), new object[2] { text19, result4 });
		}
		List<GridHeaderItem> allHeadersInTree = viewData.RootRowHeader.GetAllHeadersInTree();
		List<GridHeaderItem> allLeafHeadersInTree = viewData.RootColumnHeader.GetAllLeafHeadersInTree();
		GridCell val7 = null;
		GridHeaderItem val8 = null;
		GridHeaderItem val9 = null;
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			string stringPath = ScorecardBeginPointsUpdateUtil.GetStringPath(item);
			if (string.Compare(text16, stringPath, StringComparison.OrdinalIgnoreCase) == 0)
			{
				val8 = item;
				break;
			}
		}
		foreach (GridHeaderItem item2 in allLeafHeadersInTree)
		{
			string stringPath2 = ScorecardBeginPointsUpdateUtil.GetStringPath(item2);
			if (string.Compare(text17, stringPath2, StringComparison.OrdinalIgnoreCase) == 0)
			{
				val9 = item2;
				break;
			}
		}
		if (val8 != null && val9 != null)
		{
			val7 = viewData.Cells[val8, val9];
			text14 = ScorecardBeginPointsUpdateUtil.GetStringPath(val8);
			text15 = ScorecardBeginPointsUpdateUtil.GetStringPath(val9);
		}
		if (val7 != null)
		{
			KpiMeasure val10 = null;
			if (val4 != null)
			{
				val10 = val4.GetMeasure(guid);
			}
			if (val10 != null)
			{
				text4 = ((Element)val10).Name.Text;
				if (val10 is Target)
				{
					foreach (GridDisplayElement displayElement in val7.DisplayElements)
					{
						if (displayElement is GridDisplayElementTarget)
						{
							text13 = displayElement.Text;
							text12 = ((GridDisplayElementNumber)displayElement).Value.ToString(InternalHelper.GetCultureInfo());
							break;
						}
					}
					GridCell actualCell = StrategyMapUtils.GetActualCell(viewData, val8.GetPath(), val9.GetPath(), val10, val4);
					if (actualCell != null)
					{
						foreach (GridDisplayElement displayElement2 in actualCell.DisplayElements)
						{
							if (displayElement2 is GridDisplayElementActual)
							{
								text11 = displayElement2.Text;
								text10 = ((GridDisplayElementNumber)displayElement2).Value.ToString(InternalHelper.GetCultureInfo());
								break;
							}
						}
					}
				}
				else
				{
					foreach (GridDisplayElement displayElement3 in val7.DisplayElements)
					{
						if (displayElement3 is GridDisplayElementNumber)
						{
							text11 = displayElement3.Text;
							text10 = ((GridDisplayElementNumber)displayElement3).Value.ToString(InternalHelper.GetCultureInfo());
							break;
						}
					}
				}
			}
			else
			{
				string text20 = ((val4 == null) ? string.Empty : ((Element)val4).Name.Text);
				text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("StrategyMap_InvalidProperty"), new object[1] { text20 });
			}
			foreach (GridDisplayElement displayElement4 in val7.DisplayElements)
			{
				if (displayElement4 is GridDisplayElementScore)
				{
					text6 = displayElement4.Text;
				}
				else if (displayElement4 is GridDisplayElementVariance)
				{
					text8 = displayElement4.Text;
					text7 = ((GridDisplayElementNumber)(GridDisplayElementVariance)displayElement4).Value.ToString(CultureInfo.CurrentCulture);
				}
				else if (displayElement4 is GridDisplayElementIndicator)
				{
					GridDisplayElementIndicator val11 = (GridDisplayElementIndicator)displayElement4;
					val2 = val11.IndicatorLocation;
					num = val11.IndicatorBand;
				}
			}
			if (!RepositoryLocation.IsNullOrEmpty(val2) && num >= 1)
			{
				Indicator indicator = SPDataStore.GlobalDataStore.GetIndicator(val2);
				if (num >= 1 && num <= ((CollectionBase)(object)indicator.IndicatorBands).Count)
				{
					val3 = indicator.IndicatorBands[num - 1];
				}
			}
		}
		else
		{
			string text21 = ((val4 == null) ? string.Empty : ((Element)val4).Name.Text);
			text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("StrategyMap_InvalidProperty"), new object[1] { text21 });
		}
		if (val3 != null)
		{
			text5 = val3.BackColor;
			text9 = val3.ToolTip;
		}
		if (val4 != null)
		{
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.KPI_NAME, ((Element)val4).Name.Text);
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.KPI_MEASURE_ID, guid.ToString());
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.KPI_MEASURE_NAME, text4);
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.SCORE, text6);
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.VARIANCE, text7);
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.VARIANCE_DISPLAY, text8);
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ACTUAL, text10);
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ACTUALDISPLAY, text11);
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.RESP, ((object)((Element)val4).Owner).ToString());
			setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.DESC, ((Element)val4).Description.Text);
			setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.KPI_NAME, ((Element)val4).Name.Text);
			setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.RESP, ((object)((Element)val4).Owner).ToString());
			setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.KPI_MEASURE_NAME, text4);
			setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.DESC, ((Element)val4).Description.Text);
		}
		setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ROW_HEADER_NAME, text14);
		setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.COL_HEADER_NAME, text15);
		string text22 = StrategyMapUtils.EXCEPTION_HEX;
		if (!string.IsNullOrEmpty(text5))
		{
			text22 = text5;
			if (Color.FromName(text5).IsKnownColor)
			{
				text22 = ColorTranslator.ToHtml(Color.FromName(text5));
			}
		}
		setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.RGB, text22);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.RGB, text22);
		setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.TARGETDISPLAY, text13);
		setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.TARGET, text12);
		setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.STATUS_TEXT, text9);
		setProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.MSG, text);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.TARGET, text12);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.TARGETDISPLAY, text13);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.SCORE, text6);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.VARIANCE, text7);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.VARIANCE_DISPLAY, text8);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ACTUAL, text10);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ACTUALDISPLAY, text11);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.STATUS_TEXT, text9);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.MSG, text);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.ROW_HEADER_NAME, text14);
		setFieldProp.Invoke(shapeNode, nsmgr, StrategyMapUtils.COL_HEADER_NAME, text15);
	}

	public string CreateVsdxFile(StrategyMapViewData strategyMapViewData, GridViewData viewData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if ((int)strategyMapViewData.Format != 1)
		{
			throw new InvalidOperationException("Invalid StrategyMapViewDataFormat");
		}
		string tempFileForCurrentUser = ServerUtils.GetTempFileForCurrentUser();
		try
		{
			StrategyMapUtils.DecodeFromBase64AndDecompressToFile(strategyMapViewData.VDX, tempFileForCurrentUser);
			StrategyMapUtils.UpdateVsdxShapeDataValues(tempFileForCurrentUser, new UpdateShapeData(UpdateVsdxShape), (object)viewData);
			return tempFileForCurrentUser;
		}
		catch
		{
			StrategyMapUtils.DeleteFile(tempFileForCurrentUser);
			throw;
		}
	}

	private static void UpdateVsdxShape(XmlNode shapeNode, XmlNamespaceManager nsm, object arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0033: Expected O, but got Unknown
		//IL_0033: Expected O, but got Unknown
		GridViewData viewData = (GridViewData)arg;
		UpdateShapeProperties(viewData, shapeNode, nsm, new GetCustomProperty(StrategyMapUtils.GetShapeProp15), new SetCustomProperty(StrategyMapUtils.SetShapeProp15), new SetCustomFieldProperty(StrategyMapUtils.SetFieldProp15));
	}

	public string CreateVisioVdxXPath(string strategyMapReportViewCustomData, GridViewData viewData)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_013d: Expected O, but got Unknown
		//IL_013d: Expected O, but got Unknown
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(StrategyMapUtils.DecodefromBase64AndDecompress(strategyMapReportViewCustomData))))
		{
			xmlDocument.Load(reader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("vns", StrategyMapUtils.GetXmlNamespace(xmlDocument));
		ArrayList arrayList = new ArrayList();
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//vns:VisioDocument/vns:Pages/vns:Page/vns:Shapes/vns:Shape/vns:Prop[@NameU='" + StrategyMapUtils.KPI_ID + "']", xmlNamespaceManager);
		if (xmlNodeList != null)
		{
			foreach (XmlNode item in xmlNodeList)
			{
				arrayList.Add(item.ParentNode);
			}
		}
		foreach (object item2 in arrayList)
		{
			XmlNode xmlNode2 = (XmlNode)item2;
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "vns:Field/vns:Value[@F='Prop.{0}']", new object[1] { StrategyMapUtils.RGB }), xmlNamespaceManager);
			if (xmlNode3 == null)
			{
				xmlNode3 = xmlNode2.SelectSingleNode("vns:Fill/vns:FillForegnd", xmlNamespaceManager);
			}
			UpdateShapeProperties(viewData, xmlNode2, xmlNamespaceManager, new GetCustomProperty(StrategyMapUtils.GetShapeProp14), new SetCustomProperty(StrategyMapUtils.SetShapeProp14), new SetCustomFieldProperty(StrategyMapUtils.SetFieldProp14));
		}
		string outerXml = xmlDocument.OuterXml;
		xmlDocument = null;
		return outerXml;
	}
}
