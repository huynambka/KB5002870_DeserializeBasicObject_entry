namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class ShapeDataGraphic
{
	private string id;

	private string shapeName;

	private DataGraphicDefs dataGraphicDefs;

	private SheetFormulas sheetFormulas;

	private FormulaReferences formulaRefs;

	private string[] shapeDataRefs;

	internal string ID
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	internal string ShapeName
	{
		get
		{
			return shapeName;
		}
		set
		{
			shapeName = value;
		}
	}

	internal DataGraphicDefs DataGraphicDefs
	{
		get
		{
			return dataGraphicDefs;
		}
		set
		{
			dataGraphicDefs = value;
		}
	}

	internal SheetFormulas SheetFormulas
	{
		get
		{
			return sheetFormulas;
		}
		set
		{
			sheetFormulas = value;
		}
	}

	internal FormulaReferences FormulaRefs
	{
		get
		{
			return formulaRefs;
		}
		set
		{
			formulaRefs = value;
		}
	}

	internal string[] ShapeDataRefs => shapeDataRefs;

	internal ShapeDataGraphic()
	{
		sheetFormulas = new SheetFormulas();
		formulaRefs = new FormulaReferences();
		dataGraphicDefs = new DataGraphicDefs();
	}

	internal void ParseShapeDataRefs(string allDataRefs)
	{
		char[] separator = new char[1] { ';' };
		shapeDataRefs = allDataRefs.Split(separator);
	}
}
