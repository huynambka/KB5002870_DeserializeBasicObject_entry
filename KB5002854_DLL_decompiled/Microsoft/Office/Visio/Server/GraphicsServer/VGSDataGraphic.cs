using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class VGSDataGraphic : VGSXmlParser
{
	public const string PageNameField = "PageName";

	public const string ViewTransformField = "ViewTransform";

	public const string ColorTableField = "ColorTable";

	private static string[] dataTypeNames = new string[7] { "DataGraphics", "Page", "Shape", "Sheet", "Geometry", "DataGraphicDef", "FormulaReferences" };

	private static string[] shapeDataGraphicFields = new string[4] { "ID", "ShapeName", "Type", "DataRefs" };

	private static string[] sheetFields = new string[1] { "Name" };

	private static string[] geometryFields = new string[4] { "Index", "BoundPts", "Attribute", "Formula" };

	private static string[] dataGraphicDefFields = new string[2] { "DefID", "DefShapeID" };

	private List<Page> pages = new List<Page>();

	private Page currentPage;

	private ShapeDataGraphic currentShapeDataGraphic;

	private string currentSheetName;

	private Geometry currentGeometry;

	private DataGraphicDef currentDataGraphicDef;

	private string currentComplexDataName;

	private DataGraphicsColorTable colorTable = new DataGraphicsColorTable();

	public static string[] DataTypeNames => dataTypeNames;

	public static string[] ShapeDataGraphicFields => shapeDataGraphicFields;

	public static string[] SheetFields => sheetFields;

	public static string[] GeometryFields => geometryFields;

	public static string[] DataGraphicDefFields => dataGraphicDefFields;

	public List<Page> Pages => pages;

	public DataGraphicsColorTable ColorTable => colorTable;

	public Page GetPage(string pageName)
	{
		foreach (Page page in Pages)
		{
			if (page.PageName == pageName)
			{
				return page;
			}
		}
		return null;
	}

	protected override void SetCurrentComplexDataName(string complexDataName)
	{
		if (complexDataName == DataTypeNames[0])
		{
			currentComplexDataName = complexDataName;
		}
		else if (complexDataName == DataTypeNames[1])
		{
			currentPage = new Page();
			Pages.Add(currentPage);
			currentComplexDataName = complexDataName;
		}
		else if (complexDataName == DataTypeNames[2])
		{
			currentShapeDataGraphic = new ShapeDataGraphic();
			currentComplexDataName = complexDataName;
		}
		else if (complexDataName == DataTypeNames[3])
		{
			currentComplexDataName = complexDataName;
		}
		else if (complexDataName == DataTypeNames[4])
		{
			currentGeometry = new Geometry();
			currentGeometry.Name = currentSheetName;
			currentShapeDataGraphic.SheetFormulas.AddGeometry(currentSheetName, currentGeometry);
			currentComplexDataName = complexDataName;
		}
		else if (complexDataName == DataTypeNames[5])
		{
			currentDataGraphicDef = new DataGraphicDef();
			currentShapeDataGraphic.DataGraphicDefs.Definitions.Add(currentDataGraphicDef);
			currentComplexDataName = complexDataName;
		}
		else if (complexDataName == DataTypeNames[6])
		{
			currentShapeDataGraphic.FormulaRefs = currentShapeDataGraphic.FormulaRefs;
			currentComplexDataName = complexDataName;
		}
	}

	protected override void SetAttributeValue(string attributeName, string attributeValue)
	{
		if (currentComplexDataName == DataTypeNames[0])
		{
			if (attributeName == "ColorTable")
			{
				colorTable.Load(attributeValue);
			}
		}
		else if (currentComplexDataName == DataTypeNames[1])
		{
			if (attributeName == "PageName")
			{
				currentPage.PageName = attributeValue;
			}
			else if (attributeName == "ViewTransform")
			{
				char[] separator = new char[1] { ' ' };
				string[] array = attributeValue.Split(separator);
				if (array.Length == 6)
				{
					float m = Convert.ToSingle(array[0], CultureInfo.InvariantCulture);
					float m2 = Convert.ToSingle(array[1], CultureInfo.InvariantCulture);
					float m3 = Convert.ToSingle(array[2], CultureInfo.InvariantCulture);
					float m4 = Convert.ToSingle(array[3], CultureInfo.InvariantCulture);
					float dx = Convert.ToSingle(array[4], CultureInfo.InvariantCulture);
					float dy = Convert.ToSingle(array[5], CultureInfo.InvariantCulture);
					currentPage.ViewTransform = new Matrix(m, m2, m3, m4, dx, dy);
				}
			}
		}
		else if (currentComplexDataName == DataTypeNames[2])
		{
			if (attributeName == ShapeDataGraphicFields[0])
			{
				currentShapeDataGraphic.ID = attributeValue;
				currentPage.ShapeDataGraphics.Add(currentShapeDataGraphic.ID, currentShapeDataGraphic);
			}
			else if (attributeName == ShapeDataGraphicFields[1])
			{
				currentShapeDataGraphic.ShapeName = attributeValue;
			}
			else if (attributeName == ShapeDataGraphicFields[3])
			{
				currentShapeDataGraphic.ParseShapeDataRefs(attributeValue);
			}
		}
		else if (currentComplexDataName == DataTypeNames[3])
		{
			if (attributeName == SheetFields[0])
			{
				currentSheetName = attributeValue;
			}
			else
			{
				currentShapeDataGraphic.SheetFormulas.AddFormula(currentSheetName, attributeName, attributeValue);
			}
		}
		else if (currentComplexDataName == DataTypeNames[4])
		{
			if (attributeName == GeometryFields[0])
			{
				currentGeometry.SectionIndex = Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture);
			}
			else if (attributeName == GeometryFields[1])
			{
				currentGeometry.BoundPts = attributeValue;
			}
			else if (attributeName == GeometryFields[2])
			{
				currentGeometry.Attribute = attributeValue;
			}
			else if (attributeName == GeometryFields[3])
			{
				currentGeometry.PTGFormula = new PTGFormula(attributeValue, isRef: false);
			}
		}
		else if (currentComplexDataName == DataTypeNames[5])
		{
			if (attributeName == DataGraphicDefFields[0])
			{
				currentDataGraphicDef.DefID = attributeValue;
			}
			else if (attributeName == DataGraphicDefFields[1])
			{
				currentDataGraphicDef.DefShapeID = attributeValue;
			}
		}
		else if (currentComplexDataName == DataTypeNames[6])
		{
			currentShapeDataGraphic.FormulaRefs.Add(attributeName, attributeValue);
		}
	}

	protected override void SetElementValue(string elementName, string elementValue)
	{
	}
}
