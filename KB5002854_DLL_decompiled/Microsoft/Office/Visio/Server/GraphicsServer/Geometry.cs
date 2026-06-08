using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class Geometry
{
	internal enum GeomCoords
	{
		lineToX,
		lineToY,
		controlPointX,
		controlPointY,
		arcAngle,
		arcRatio,
		centerPtX,
		centerPtY,
		pt1X,
		pt1Y,
		pt2X,
		pt2Y,
		none
	}

	internal enum GeomType
	{
		geometryLine,
		geometryEllipticalArc,
		geometryEllipse
	}

	private string name;

	private int sectionIndex;

	private string boundPts;

	private string attribute;

	private PTGFormula ptgFormula;

	private string pointOffset;

	private GeomCoords geomCoord;

	private bool usingModel;

	private GeomType type;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public int SectionIndex
	{
		get
		{
			return sectionIndex;
		}
		set
		{
			sectionIndex = value;
		}
	}

	public string BoundPts
	{
		get
		{
			return boundPts;
		}
		set
		{
			boundPts = value;
		}
	}

	internal string Attribute
	{
		get
		{
			return attribute;
		}
		set
		{
			attribute = value;
		}
	}

	internal PTGFormula PTGFormula
	{
		get
		{
			return ptgFormula;
		}
		set
		{
			ptgFormula = value;
		}
	}

	internal string PointOffset
	{
		get
		{
			return pointOffset;
		}
		set
		{
			pointOffset = value;
		}
	}

	internal GeomCoords GeomCoord
	{
		get
		{
			return geomCoord;
		}
		set
		{
			geomCoord = value;
		}
	}

	internal GeomType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	internal bool UsingModel
	{
		get
		{
			return usingModel;
		}
		set
		{
			usingModel = value;
		}
	}

	internal bool IsXCoord
	{
		get
		{
			if (geomCoord != GeomCoords.lineToX && geomCoord != GeomCoords.controlPointX && geomCoord != GeomCoords.centerPtX && geomCoord != GeomCoords.pt1X)
			{
				return geomCoord == GeomCoords.pt2X;
			}
			return true;
		}
	}

	internal bool IsYCoord
	{
		get
		{
			if (geomCoord != GeomCoords.lineToY && geomCoord != GeomCoords.controlPointY && geomCoord != GeomCoords.centerPtY && geomCoord != GeomCoords.pt1Y)
			{
				return geomCoord == GeomCoords.pt2Y;
			}
			return true;
		}
	}

	internal bool IsEllipse => Type == GeomType.geometryEllipse;

	internal bool Evaluate(XPathNavigator shapeInfoNavigator, FormulaReferences formulaRefs, ref VGSPage vgsPage, XAMLUpdater xamlUpdater)
	{
		if (ptgFormula == null)
		{
			return false;
		}
		ptgFormula.Reset();
		return ptgFormula.Evaluate(shapeInfoNavigator, formulaRefs, ref vgsPage, xamlUpdater, allowErrTokenResult: false);
	}

	internal bool IsAttributeOnly()
	{
		if (string.Compare(attribute, "NoLineGeom", StringComparison.Ordinal) != 0 && string.Compare(attribute, "NoShowGeom", StringComparison.Ordinal) != 0)
		{
			return string.Compare(attribute, "NoFillGeom", StringComparison.Ordinal) == 0;
		}
		return true;
	}

	internal bool UpdateAttribute(XAMLUpdater xamlUpdater)
	{
		return xamlUpdater.UpdateAttribute(attribute, sectionIndex, ptgFormula.EvaluatedFormula);
	}

	internal bool Parse()
	{
		bool flag = false;
		char[] separator = new char[1] { ',' };
		string[] array = boundPts.Split(separator);
		if (array.Length >= 2)
		{
			type = GeomType.geometryLine;
			pointOffset = array[0];
			geomCoord = (GeomCoords)Convert.ToInt32(array[1], CultureInfo.InvariantCulture);
			if (array.Length == 3)
			{
				type = ((array[2] == "A") ? GeomType.geometryEllipticalArc : GeomType.geometryEllipse);
			}
			return true;
		}
		ULS.SendTraceTag(1714435685u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Failed to parse geometry formula.");
		return false;
	}

	internal bool Update(XPathNavigator geometryPathNode, Matrix worldToViewport, XAMLUpdater xamlUpdater)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = ptgFormula.EvaluatedFormula.ToDouble();
		switch (type)
		{
		case GeomType.geometryLine:
			if (geomCoord == GeomCoords.lineToX)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
			break;
		case GeomType.geometryEllipticalArc:
			if (geomCoord == GeomCoords.lineToX || geomCoord == GeomCoords.controlPointX || geomCoord == GeomCoords.arcAngle || geomCoord == GeomCoords.arcRatio)
			{
				num = num3;
			}
			else if (geomCoord == GeomCoords.lineToY || geomCoord == GeomCoords.controlPointY)
			{
				num2 = num3;
			}
			break;
		case GeomType.geometryEllipse:
			geomCoord = checked(6 + geomCoord);
			if (geomCoord == GeomCoords.centerPtX || geomCoord == GeomCoords.pt1X || geomCoord == GeomCoords.pt2X)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
			break;
		default:
			return false;
		}
		PointF[] array = new PointF[1]
		{
			new PointF((float)num, (float)num2)
		};
		if (geomCoord != GeomCoords.arcRatio && geomCoord != GeomCoords.arcAngle)
		{
			worldToViewport?.TransformPoints(array);
		}
		if (geomCoord == GeomCoords.arcAngle && worldToViewport.Elements[0] * worldToViewport.Elements[3] - worldToViewport.Elements[1] * worldToViewport.Elements[2] < 0f)
		{
			array[0].X *= -1f;
		}
		return xamlUpdater.UpdateGeometry(geometryPathNode, this, array[0]);
	}
}
