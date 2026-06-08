using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class DataGraphicRecalc
{
	public struct GeometryNavCache
	{
		public XPathNavigator Node;

		public int SectionIndex;

		public bool UsingModel;

		public void Init()
		{
			Node = null;
			SectionIndex = -1;
			UsingModel = false;
		}

		public bool IsSectionDifferent(int newSectionIndex)
		{
			return newSectionIndex != SectionIndex;
		}

		public void UpdateCache(bool usingModel, int sectionIndex)
		{
			UsingModel = usingModel;
			SectionIndex = sectionIndex;
		}
	}

	private const string NoLineGeom = "NoLineGeom";

	private XPathNavigator shapeInfoNavigator;

	private VGSPage vgsPage;

	private PublishedDiagram publishedDiagram;

	private XAMLUpdater xamlUpdater;

	private GeometryNavCache currentGeometryNavState;

	private Dictionary<string, int> shapeInfoChanged;

	internal XPathNavigator ShapeInfoNavigator => shapeInfoNavigator;

	internal VGSPage VgsPage => vgsPage;

	internal PublishedDiagram PublishedDiagram => publishedDiagram;

	internal XAMLUpdater XamlUpdater
	{
		get
		{
			return xamlUpdater;
		}
		set
		{
			xamlUpdater = value;
		}
	}

	internal Dictionary<string, int> ShapeInfoChanged
	{
		get
		{
			return shapeInfoChanged;
		}
		set
		{
			shapeInfoChanged = value;
		}
	}

	internal DataGraphicRecalc(XPathNavigator infoNav, VGSPage vgsPage1)
	{
		shapeInfoNavigator = infoNav;
		vgsPage = vgsPage1;
		publishedDiagram = vgsPage.PublishedDiagram;
	}

	internal string Recalc(out List<DiagramResource> updatedFonts)
	{
		ULS.SendTraceTag(1647601528u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataGraphicRecalc.Recalc");
		XmlDocument xmlDocument = new XmlDocument();
		VwaUtility.SafeLoadXml(vgsPage.VGSShapeGraphic, xmlDocument);
		XPathNavigator navigator = xmlDocument.CreateNavigator();
		xamlUpdater = new XAMLUpdater(navigator, vgsPage);
		vgsPage.TxtTransformCache.Clear();
		bool flag = RecalcTextBindings();
		bool flag2 = RecalcDataGraphics();
		updatedFonts = xamlUpdater.UpdatedFonts;
		if (flag2 || flag)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			try
			{
				using XmlTextWriter w = new XmlTextWriter(stringWriter);
				stringWriter = null;
				xmlDocument.WriteTo(w);
			}
			finally
			{
				stringWriter?.Dispose();
			}
			return stringBuilder.ToString();
		}
		return vgsPage.VGSShapeGraphic;
	}

	private bool RecalcDataGraphics()
	{
		ULS.SendTraceTag(1647601529u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataGraphicRecalc.RecalcDataGraphics");
		Page page = publishedDiagram.VGSDataGraphic.GetPage(vgsPage.PageName);
		Dictionary<string, IconSetDef> iconSetDefs = publishedDiagram.VGSDataGraphicDefinition.IconSetDefs;
		bool result = false;
		SortedDictionary<string, ShapeDataGraphic> shapeDataGraphics = page.ShapeDataGraphics;
		foreach (KeyValuePair<string, ShapeDataGraphic> item in shapeDataGraphics)
		{
			ShapeDataGraphic value = item.Value;
			if (value == null)
			{
				continue;
			}
			bool flag = false;
			if (value.ShapeDataRefs == null || value.ShapeDataRefs.Length == 0)
			{
				flag = true;
			}
			else
			{
				string[] shapeDataRefs = value.ShapeDataRefs;
				foreach (string key in shapeDataRefs)
				{
					if (ShapeInfoChanged.ContainsKey(key))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			if (!value.DataGraphicDefs.IsEmpty() && RecalcDataGraphicDef(value, iconSetDefs) && xamlUpdater.Updated)
			{
				result = true;
			}
			FormulaReferences formulaRefs = value.FormulaRefs;
			formulaRefs?.Reset();
			RecalcTextWidths(value, formulaRefs);
			foreach (KeyValuePair<string, Formulas> item2 in value.SheetFormulas.SheetFormulaDictionary)
			{
				Formulas value2 = item2.Value;
				if (value2 == null)
				{
					continue;
				}
				if (xamlUpdater.InitSheet(item2.Key))
				{
					List<FormulaElement> formulaElements = value2.FormulaElements;
					foreach (FormulaElement item3 in formulaElements)
					{
						try
						{
							item3.Evaluate(shapeInfoNavigator, formulaRefs, xamlUpdater, reset: true, ref vgsPage);
						}
						catch (Exception)
						{
							ULS.SendTraceTag(909206896u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Ignored an exception while evaluating following formula element. Formula: Shape={0}, Attrib={1}, PTG={2}.", item3.SheetName, item3.Attribute, item3.PTGFormula.RawFormula);
						}
					}
					xamlUpdater.PostUpdate(page);
					if (xamlUpdater.Updated)
					{
						result = true;
					}
				}
				List<Geometry> geometryElements = value2.GeometryElements;
				currentGeometryNavState.Init();
				foreach (Geometry item4 in geometryElements)
				{
					if (RecalcGeometryElement(item4, formulaRefs, page) && xamlUpdater.Updated)
					{
						result = true;
					}
				}
				xamlUpdater.PostUpdateGeometry();
			}
		}
		if (xamlUpdater.FlushRecalcedText())
		{
			result = true;
		}
		return result;
	}

	private void RecalcTextWidths(ShapeDataGraphic shapeDataGraphic, FormulaReferences formulaRefs)
	{
		foreach (KeyValuePair<string, Formulas> item in shapeDataGraphic.SheetFormulas.SheetFormulaDictionary)
		{
			Formulas value = item.Value;
			if (value == null)
			{
				continue;
			}
			FormulaElement formulaElement = value.FormulaElements.Find((FormulaElement f) => string.Compare(f.Attribute, "TextWidth", StringComparison.Ordinal) == 0);
			if (formulaElement != null && xamlUpdater.InitSheet(item.Key))
			{
				try
				{
					formulaElement.Evaluate(shapeInfoNavigator, formulaRefs, xamlUpdater, reset: true, ref vgsPage);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private bool RecalcGeometryElement(Geometry geometryElement, FormulaReferences formulaRefs, Page page)
	{
		bool result = false;
		try
		{
			if (xamlUpdater.InitSheet(geometryElement.Name))
			{
				if (!geometryElement.Evaluate(shapeInfoNavigator, formulaRefs, ref vgsPage, xamlUpdater))
				{
					return false;
				}
				if (geometryElement.IsAttributeOnly())
				{
					result = geometryElement.UpdateAttribute(xamlUpdater);
				}
				else if (geometryElement.Parse())
				{
					if (currentGeometryNavState.IsSectionDifferent(geometryElement.SectionIndex))
					{
						XPathNavigator currentShapeNavigator = xamlUpdater.GetCurrentShapeNavigator(getClone: true);
						string xpathString = XAMLUpdater.XPathExpressionForGeometrySectionModel(geometryElement.IsEllipse ? "Ellipse" : "Path", geometryElement.SectionIndex);
						bool flag = XAMLUpdater.SelectXPathNode(xpathString, currentShapeNavigator, xamlUpdater.NamespaceManager, out currentGeometryNavState.Node);
						if (!flag)
						{
							string xpathString2 = XAMLUpdater.XPathExpressionForGeometrySection("Path", geometryElement.SectionIndex);
							XAMLUpdater.SelectXPathNode(xpathString2, currentShapeNavigator, xamlUpdater.NamespaceManager, out currentGeometryNavState.Node);
						}
						currentGeometryNavState.UpdateCache(flag, geometryElement.SectionIndex);
					}
					result = false;
					if (currentGeometryNavState.Node != null)
					{
						geometryElement.UsingModel = currentGeometryNavState.UsingModel;
						result = geometryElement.Update(currentGeometryNavState.Node, page.ViewTransform, xamlUpdater);
					}
				}
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(909206897u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Ignored an exception while evaluating a data graphic. Geometry: Shape={0}, Index={1}, Attrib={2}, Coords={3}, PTG={4}.", geometryElement.Name, geometryElement.SectionIndex, geometryElement.Attribute, geometryElement.BoundPts, geometryElement.PTGFormula.RawFormula);
			result = false;
		}
		return result;
	}

	private bool RecalcTextBindings()
	{
		ULS.SendTraceTag(1647601530u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataGraphicRecalc.RecalcTextBindings");
		bool result = false;
		SortedDictionary<string, ShapeText> shapeTexts = vgsPage.VGSShapeTextBinding.ShapeTexts;
		foreach (KeyValuePair<string, ShapeText> item in shapeTexts)
		{
			ShapeText value = item.Value;
			if (value == null)
			{
				continue;
			}
			SortedDictionary<string, TextRun> textRuns = value.TextRuns;
			foreach (KeyValuePair<string, TextRun> item2 in textRuns)
			{
				TextRun value2 = item2.Value;
				try
				{
					if (value2.Evaluate(shapeInfoNavigator, publishedDiagram, xamlUpdater, value.Name, ref vgsPage, ShapeInfoChanged) && xamlUpdater.Updated)
					{
						result = true;
					}
				}
				catch (Exception)
				{
					ULS.SendTraceTag(909206898u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Ignored an exception while evaluating a text binding. TextRun: Name={0}, Formula={1}, Format={2}.", value2.TextBlockName, value2.PTGFormula.RawFormula, value2.Format);
				}
			}
		}
		return result;
	}

	private bool RecalcDataGraphicDef(ShapeDataGraphic shapeDataGraphic, Dictionary<string, IconSetDef> iconSetDefs)
	{
		ULS.SendTraceTag(1647601712u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataGraphicRecalc.RecalcDataGraphicDef");
		if (shapeDataGraphic.DataGraphicDefs.IsEmpty())
		{
			return false;
		}
		bool result = true;
		string text = "";
		foreach (DataGraphicDef definition in shapeDataGraphic.DataGraphicDefs.Definitions)
		{
			if (!iconSetDefs.TryGetValue(definition.DefID, out var value))
			{
				continue;
			}
			foreach (IconSetRule iconSetRule in value.IconSetRules)
			{
				PTGFormula pTGFormula = new PTGFormula(iconSetRule.Formula, isRef: false);
				if (pTGFormula == null)
				{
					continue;
				}
				pTGFormula.IconSetDefShapeID = shapeDataGraphic.ShapeName;
				if (pTGFormula.Evaluate(shapeInfoNavigator, null, ref vgsPage, xamlUpdater, allowErrTokenResult: false))
				{
					FormulaToken evaluatedFormula = pTGFormula.EvaluatedFormula;
					if (evaluatedFormula.ToStringVal() != "-1")
					{
						text = iconSetRule.Image;
						break;
					}
				}
			}
			string defShapeID = definition.DefShapeID;
			xamlUpdater.InitSheet(defShapeID);
			FormulaToken newValueAsToken = new FormulaToken(text);
			result = ((text.Length == 0) ? xamlUpdater.UpdateAttribute("Image", -1, null) : xamlUpdater.UpdateAttribute("Image", 0, newValueAsToken));
			text = "";
		}
		return result;
	}
}
