using System;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingPath : RObject
{
	internal const byte UseReferredMaster = 254;

	private const int BuiltinLineEndOutlineLevels = 4;

	private const int FillSpaceLevelSameLevel = 0;

	private const int HighGeometryDensityThreshhold = 15;

	private PathUsageType pathUsageType;

	private GroupShapeBuilder pathGsb;

	private Path fillPath;

	private Path outlinePath;

	private FigureShapeBuilder fillFsb;

	private FigureShapeBuilder outlineFsb;

	private Rect boundsNoEffects;

	private Figure currentFillFigure;

	private Figure currentOutlineFigure;

	private FillLineType currentFillLineType;

	private Point2D beginCoordinates;

	private bool lineOnlyNoEndPath;

	private Point2D currentCoordinates;

	private bool isCurrentGeomEllipse;

	private bool mustClose;

	private Shape currentShape;

	private double shapeWidth;

	private double shapeHeight;

	private float pageWidth;

	private float pageHeight;

	private bool containBeginArrowMaster;

	private bool containEndArrowMaster;

	private bool containBuiltinBeginArrow;

	private bool containBuiltinEndArrow;

	private bool containLineEnd;

	private NurbsHelper nurbsHelper;

	private CornerRoundingHelper cornerRoundingHelper;

	private LineEndHelper lineEndHelper;

	private SketchEffectHelper sketchEffectHelper;

	private DrawCmdList renderDrawCmds;

	private bool isFirstMoveCmdWithinAGeometry;

	private bool createdSketchHelper;

	private bool isHighGeometryDensity;

	private DrawCmdList cmdsFromLineEnd;

	private RenderingContext context;

	internal Path OutlinePath => outlinePath;

	internal Path FillPath => fillPath;

	internal Rect BoundsNoEffects => boundsNoEffects;

	internal FigureShapeBuilder FillFsb => fillFsb;

	internal GroupShapeBuilder PathGsb => pathGsb;

	internal bool LineOnlyNoEndPath => lineOnlyNoEndPath;

	internal bool IsHighGeometryDensity => isHighGeometryDensity;

	internal RenderingPath(RenderingContext context)
	{
		Init();
		pathUsageType = PathUsageType.Regular;
		this.context = context;
	}

	internal RenderingPath(PathUsageType pathUsageType, RenderingContext context, DrawCmdList cmdsFromLineEnd)
	{
		Init();
		this.pathUsageType = pathUsageType;
		this.cmdsFromLineEnd = cmdsFromLineEnd;
		sketchEffectHelper = context.SketchEffectHelper;
		this.context = context;
	}

	internal void Init()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		fillPath = new Path();
		outlinePath = new Path();
		currentFillFigure = new Figure();
		currentOutlineFigure = new Figure();
		pathGsb = new GroupShapeBuilder();
		nurbsHelper = null;
		cornerRoundingHelper = null;
		sketchEffectHelper = null;
		lineEndHelper = null;
		context = null;
		lineOnlyNoEndPath = true;
		isFirstMoveCmdWithinAGeometry = true;
		currentFillLineType = FillLineType.None;
	}

	internal void CleanupGeo()
	{
		if (nurbsHelper != null)
		{
			nurbsHelper.Dispose();
			nurbsHelper = null;
		}
		if (cornerRoundingHelper != null)
		{
			cornerRoundingHelper.Dispose();
			cornerRoundingHelper = null;
		}
		if (sketchEffectHelper != null && createdSketchHelper)
		{
			sketchEffectHelper.Dispose();
			sketchEffectHelper = null;
		}
		if (lineEndHelper != null)
		{
			lineEndHelper.Dispose();
			lineEndHelper = null;
		}
		renderDrawCmds = null;
		cmdsFromLineEnd = null;
	}

	private NurbsHelper EnforceNurbsHelper()
	{
		if (nurbsHelper == null)
		{
			nurbsHelper = new NurbsHelper(shapeWidth, shapeHeight);
		}
		return nurbsHelper;
	}

	private CornerRoundingHelper EnforceCornerRoundingHelper()
	{
		if (cornerRoundingHelper == null)
		{
			cornerRoundingHelper = new CornerRoundingHelper(shapeWidth, shapeHeight);
		}
		return cornerRoundingHelper;
	}

	private SketchEffectHelper EnforceSketchEffectHelper()
	{
		if (sketchEffectHelper == null)
		{
			sketchEffectHelper = new SketchEffectHelper(shapeWidth, shapeHeight);
			createdSketchHelper = true;
		}
		return sketchEffectHelper;
	}

	private LineEndHelper EnforceLineEndHelper()
	{
		if (lineEndHelper == null)
		{
			lineEndHelper = new LineEndHelper(shapeWidth, shapeHeight);
		}
		return lineEndHelper;
	}

	internal void Translate(Shape shape)
	{
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		currentShape = shape;
		PageProperties properties = shape.Page.Properties;
		pageWidth = (float)properties.Width;
		pageHeight = (float)properties.Height;
		shapeWidth = currentShape.XForm.Width;
		shapeHeight = currentShape.XForm.Height;
		GeometryList geometries = shape.Geometries;
		LineFormat lineFormat = shape.LineFormat;
		bool flag = RenderingShape.HasAnyFill(shape);
		bool flag2 = RenderingShape.HasAnyLine(shape);
		if (!flag && !flag2)
		{
			pathGsb = null;
			return;
		}
		if (pathUsageType == PathUsageType.Regular)
		{
			SetLineEndFlags(shape);
		}
		bool flag3 = false;
		GroupShapeBuilder builtinLineEndOutlineGSB = null;
		GroupShapeBuilder builtinLineEndFillGSB = null;
		containLineEnd = ContainLineEnd();
		if (geometries.Count > 15)
		{
			isHighGeometryDensity = true;
		}
		for (int i = 0; i < geometries.Count; i = checked(i + 1))
		{
			Geometry geometry = geometries[i];
			FillLineType fillLineType = GetFillLineType(geometry);
			if (fillLineType == FillLineType.None)
			{
				continue;
			}
			isCurrentGeomEllipse = false;
			DrawCmdList commands = geometry.Commands;
			Simplify(commands);
			if (renderDrawCmds == null)
			{
				continue;
			}
			if (lineFormat.Rounding > 0.0)
			{
				EnforceCornerRoundingHelper().Clear();
				renderDrawCmds = EnforceCornerRoundingHelper().ApplyCornerRounding(renderDrawCmds, lineFormat.Rounding);
			}
			flag3 = true;
			bool flag4 = pathUsageType == PathUsageType.Regular && containLineEnd && flag2 && fillLineType == FillLineType.LineOnly;
			if (context.SketchEffectEnabled)
			{
				TranslateWithSketchEffect(renderDrawCmds, fillLineType, flag4, ref builtinLineEndOutlineGSB, ref builtinLineEndFillGSB);
				continue;
			}
			if (flag4)
			{
				TranslateLineEndAndTrimCmds(shape, ref builtinLineEndOutlineGSB, ref builtinLineEndFillGSB);
			}
			Translate(renderDrawCmds, fillLineType);
		}
		if (flag3)
		{
			CreateFillAndLineShapeBuilder(flag, flag2, lineFormat);
		}
		if (builtinLineEndOutlineGSB != null && builtinLineEndOutlineGSB.ShapeCount > 0)
		{
			pathGsb.Add((ShapeBuilder)(object)builtinLineEndOutlineGSB);
			lineOnlyNoEndPath = false;
		}
		else if (builtinLineEndOutlineGSB != null)
		{
			builtinLineEndOutlineGSB = null;
		}
		if (builtinLineEndFillGSB != null && builtinLineEndFillGSB.ShapeCount > 0)
		{
			pathGsb.Add((ShapeBuilder)(object)builtinLineEndFillGSB);
			lineOnlyNoEndPath = false;
		}
		else if (builtinLineEndFillGSB != null)
		{
			builtinLineEndFillGSB = null;
		}
		if (pathGsb.ShapeCount > 0)
		{
			bool flag5 = currentShape.Gradient.LineGradientEnabled && currentShape.LineGradientStops != null && currentShape.LineGradientStops.Count > 0 && ((builtinLineEndOutlineGSB != null && builtinLineEndOutlineGSB.ShapeCount > 0) || (builtinLineEndFillGSB != null && builtinLineEndFillGSB.ShapeCount > 0));
			if (currentShape.Gradient.FillGradientEnabled || context.NeedReflectionBounds || flag5)
			{
				boundsNoEffects = ((ShapeBuilder)pathGsb).Bounds;
				if (flag5)
				{
					UpdateOutlineBoundsOverride(boundsNoEffects, ref outlineFsb, ref builtinLineEndOutlineGSB, ref builtinLineEndFillGSB);
				}
			}
			SetEffects(shape, pathGsb);
			bounds = ((ShapeBuilder)pathGsb).Bounds;
		}
		else
		{
			pathGsb = null;
		}
	}

	internal void CreateFillAndLineShapeBuilder(bool hasFill, bool hasLine, LineFormat lineFormat)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Matrix9A layoutTransformMatrix = GetLayoutTransformMatrix();
		FigureStyle val = null;
		if (hasFill && !fillPath.IsEmpty)
		{
			FillFormat fillFormat = currentShape.FillFormat;
			val = FillPattern.Translate(fillFormat, currentShape.Gradient, currentShape.FillGradientStops, context.FormatLayer, context);
			if (val != null)
			{
				if (pathUsageType == PathUsageType.Regular && ContainFillMaster(currentShape))
				{
					Rect val2 = fillPath.Bounds;
					Point2D controllingPoint = default(Point2D);
					((Point2D)(ref controllingPoint))._002Ector(((Rect)(ref val2)).Width / 2f, ((Rect)(ref val2)).Height / 2f);
					TranslateFillMaster(currentShape, PathUsageType.MasterFill, controllingPoint, val);
				}
				fillFsb = CreateFigureShapeBuilder(fillPath, val, layoutTransformMatrix);
				pathGsb.Add((ShapeBuilder)(object)fillFsb);
				lineOnlyNoEndPath = false;
			}
		}
		FigureStyle val3 = null;
		if (!hasLine || outlinePath.IsEmpty)
		{
			return;
		}
		double num = lineFormat.Weight;
		if (context.SketchEffectEnabled)
		{
			num += currentShape.Effects.SketchLineWeight;
		}
		val3 = LinePattern.Translate(lineFormat, currentShape.Gradient, currentShape.LineGradientStops, context, RenderUtility.NormalizeLineWeight(num), supportIndexedFormats: true);
		if (pathUsageType == PathUsageType.Regular && ContainOutlineMaster(currentShape))
		{
			TranslateOutlineMaster(currentShape, lineFormat, val3);
		}
		if (val3 != null)
		{
			outlineFsb = CreateFigureShapeBuilder(outlinePath, val3, layoutTransformMatrix);
			if (outlineFsb != null)
			{
				pathGsb.Add((ShapeBuilder)(object)outlineFsb);
			}
		}
		else
		{
			Logger.Current.LogMessageTag(1446744u, LogCategory.RDM, LogTraceLevel.Medium, "The shape could not create an outline figure style during rendering. Something might be wrong with the shape in the file.");
		}
	}

	internal void TranslateLineEndAndTrimCmds(Shape shape, ref GroupShapeBuilder builtinLineEndOutlineGSB, ref GroupShapeBuilder builtinLineEndFillGSB)
	{
		LineFormat lineFormat = shape.LineFormat;
		DrawCmdList cmdsFromBeginArrow = null;
		Matrix transformFromBeginArrow = null;
		DrawCmdList cmdsFromEndArrow = null;
		Matrix transformFromEndArrow = null;
		if (containBuiltinBeginArrow)
		{
			cmdsFromBeginArrow = new DrawCmdList();
			transformFromBeginArrow = new Matrix();
		}
		if (containBuiltinEndArrow)
		{
			cmdsFromEndArrow = new DrawCmdList();
			transformFromEndArrow = new Matrix();
		}
		if (containBuiltinBeginArrow || containBeginArrowMaster)
		{
			ValidateFirstCmd();
		}
		if (containBuiltinEndArrow || containEndArrowMaster)
		{
			ValidateLastCmd();
		}
		TranslateLineEnd(shape, lineFormat, ref cmdsFromBeginArrow, ref transformFromBeginArrow, ref cmdsFromEndArrow, ref transformFromEndArrow, ref builtinLineEndOutlineGSB, ref builtinLineEndFillGSB);
		if (!isCurrentGeomEllipse)
		{
			if (containBuiltinBeginArrow)
			{
				UpdateDrawCmdsByBeginArrow(cmdsFromBeginArrow, transformFromBeginArrow);
			}
			if (containBuiltinEndArrow)
			{
				UpdateDrawCmdsByEndArrow(cmdsFromEndArrow, transformFromEndArrow);
			}
		}
	}

	internal void UpdateOutlineBoundsOverride(Rect boundsOverride, ref FigureShapeBuilder outlineFigureShapeBuilder, ref GroupShapeBuilder builtinLineEndOutlineGsb, ref GroupShapeBuilder builtinLineEndFillGsb)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (((Rect)(ref boundsOverride)).IsEmpty)
		{
			return;
		}
		if (outlineFsb != null)
		{
			outlineFsb.FillBoundsOverride = boundsOverride;
			outlineFsb.FillSpaceLevel = 0;
		}
		checked
		{
			if (builtinLineEndOutlineGsb != null && builtinLineEndOutlineGsb.ShapeCount > 0)
			{
				for (int i = 0; i < builtinLineEndOutlineGsb.ShapeCount; i++)
				{
					ShapeBuilder shape = builtinLineEndOutlineGsb.GetShape(i);
					FigureShapeBuilder val = (FigureShapeBuilder)(object)((shape is FigureShapeBuilder) ? shape : null);
					if (val != null)
					{
						val.FillBoundsOverride = boundsOverride;
						val.FillSpaceLevel = 4;
					}
				}
			}
			if (builtinLineEndFillGsb == null || builtinLineEndFillGsb.ShapeCount <= 0)
			{
				return;
			}
			for (int j = 0; j < builtinLineEndFillGsb.ShapeCount; j++)
			{
				ShapeBuilder shape2 = builtinLineEndFillGsb.GetShape(j);
				FigureShapeBuilder val2 = (FigureShapeBuilder)(object)((shape2 is FigureShapeBuilder) ? shape2 : null);
				if (val2 != null)
				{
					val2.FillBoundsOverride = boundsOverride;
					val2.FillSpaceLevel = 0;
				}
			}
		}
	}

	internal Path GetGeometryPath(Shape shape, Geometry geom)
	{
		currentShape = shape;
		XForm xForm = currentShape.XForm;
		shapeWidth = xForm.Width;
		shapeHeight = xForm.Height;
		DrawCmdList commands = geom.Commands;
		Simplify(commands);
		if (renderDrawCmds == null)
		{
			return null;
		}
		LineFormat lineFormat = shape.LineFormat;
		if (lineFormat.Rounding > 0.0)
		{
			EnforceCornerRoundingHelper().Clear();
			renderDrawCmds = EnforceCornerRoundingHelper().ApplyCornerRounding(renderDrawCmds, lineFormat.Rounding);
		}
		Translate(renderDrawCmds, FillLineType.FillOnly);
		if (FillPath == null || FillPath.IsEmpty)
		{
			return null;
		}
		return FillPath;
	}

	internal void UpdateDrawCmdsByBeginArrow(DrawCmdList cmdsFromBeginArrow, Matrix transformFromBeginArrow)
	{
		if (cmdsFromBeginArrow != null && transformFromBeginArrow != null && renderDrawCmds.Count >= 2)
		{
			LineEndHelper lineEndHelper = EnforceLineEndHelper();
			DrawCmd cmd = renderDrawCmds[0];
			DrawCmd cmd2 = renderDrawCmds[1];
			lineEndHelper.Clear();
			lineEndHelper.SetTransform(transformFromBeginArrow.M11, transformFromBeginArrow.M12, transformFromBeginArrow.M21, transformFromBeginArrow.M22, transformFromBeginArrow.OffsetX, transformFromBeginArrow.OffsetY);
			lineEndHelper.ApplyCmdTrimByLineEnd(ref cmd, ref cmd2, isBegin: true, cmdsFromBeginArrow);
		}
	}

	internal void UpdateDrawCmdsByEndArrow(DrawCmdList cmdsFromEndArrow, Matrix transformFromEndArrow)
	{
		checked
		{
			if (cmdsFromEndArrow != null && transformFromEndArrow != null && renderDrawCmds.Count >= 2)
			{
				LineEndHelper lineEndHelper = EnforceLineEndHelper();
				DrawCmd cmd = renderDrawCmds[renderDrawCmds.Count - 2];
				DrawCmd cmd2 = renderDrawCmds[renderDrawCmds.Count - 1];
				lineEndHelper.Clear();
				lineEndHelper.SetTransform(transformFromEndArrow.M11, transformFromEndArrow.M12, transformFromEndArrow.M21, transformFromEndArrow.M22, transformFromEndArrow.OffsetX, transformFromEndArrow.OffsetY);
				lineEndHelper.ApplyCmdTrimByLineEnd(ref cmd, ref cmd2, isBegin: false, cmdsFromEndArrow);
			}
		}
	}

	internal void ValidateFirstCmd()
	{
		int count = renderDrawCmds.Count;
		if (count <= 1)
		{
			return;
		}
		DrawCmd drawCmd = renderDrawCmds[0];
		DrawCmd drawCmd2 = renderDrawCmds[1];
		DrawCmd.TypeCode typeCode = drawCmd2.GetTypeCode();
		if ((typeCode != DrawCmd.TypeCode.Line && typeCode != DrawCmd.TypeCode.Arc) || !GeometryUtility.FEqual(drawCmd.X, drawCmd2.X, 9.999999974752427E-07) || !GeometryUtility.FEqual(drawCmd.Y, drawCmd2.Y, 9.999999974752427E-07))
		{
			return;
		}
		DrawCmdList drawCmdList = new DrawCmdList();
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (i != 1)
			{
				drawCmdList.Add(renderDrawCmds[i]);
			}
		}
		renderDrawCmds = drawCmdList;
	}

	internal void ValidateLastCmd()
	{
		int count = renderDrawCmds.Count;
		if (count <= 1)
		{
			return;
		}
		checked
		{
			DrawCmd drawCmd = renderDrawCmds[count - 1];
			DrawCmd.TypeCode typeCode = drawCmd.GetTypeCode();
			DrawCmd drawCmd2 = renderDrawCmds[count - 2];
			if ((typeCode == DrawCmd.TypeCode.Line || typeCode == DrawCmd.TypeCode.Arc) && GeometryUtility.FEqual(drawCmd2.X, drawCmd.X, 9.999999974752427E-07) && GeometryUtility.FEqual(drawCmd2.Y, drawCmd.Y, 9.999999974752427E-07))
			{
				DrawCmdList drawCmdList = new DrawCmdList();
				for (int i = 0; i < count - 1; i++)
				{
					drawCmdList.Add(renderDrawCmds[i]);
				}
				renderDrawCmds = drawCmdList;
			}
		}
	}

	internal static Matrix9A GetLayoutTransformMatrix()
	{
		return RenderUtility.GetVisioToSBMatrix();
	}

	internal void SetLineEndFlags(Shape shape)
	{
		if (ContainBeginArrowMaster(shape))
		{
			containBeginArrowMaster = true;
		}
		if (ContainBuiltinBeginArrow(shape))
		{
			containBuiltinBeginArrow = true;
		}
		if (ContainEndArrowMaster(shape))
		{
			containEndArrowMaster = true;
		}
		if (ContainBuiltinEndArrow(shape))
		{
			containBuiltinEndArrow = true;
		}
	}

	internal bool ContainLineEnd()
	{
		if (!containBeginArrowMaster && !containBuiltinBeginArrow && !containEndArrowMaster)
		{
			return containBuiltinEndArrow;
		}
		return true;
	}

	internal void TranslateLineEnd(Shape shape, LineFormat lineFormat, ref DrawCmdList cmdsFromBeginArrow, ref Matrix transformFromBeginArrow, ref DrawCmdList cmdsFromEndArrow, ref Matrix transformFromEndArrow, ref GroupShapeBuilder builtinLineEndOutlineGSB, ref GroupShapeBuilder builtinLineEndFillGSB)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		Color lineColor = LinePattern.TranslateLineColor(lineFormat, ref context);
		if (context.SketchEffectEnabled)
		{
			EnforceSketchEffectHelper().Clear();
			Effects effects = shape.Effects;
			EnforceSketchEffectHelper().SetSketchParams(shape.ID, effects.SketchSeed, effects.SketchAmount, effects.SketchLineChange, effects.SketchFillChange, effects.SketchLineWeight, bConn: true);
			context.SketchEffectHelper = EnforceSketchEffectHelper();
		}
		if (containBeginArrowMaster)
		{
			Point2D point = CalcControllingPoint(PathUsageType.MasterBeginArrow);
			TranslateArrowMaster(shape, PathUsageType.MasterBeginArrow, point, CalcControllingAngle(PathUsageType.MasterBeginArrow), ref pathGsb);
		}
		if (containEndArrowMaster)
		{
			Point2D point = CalcControllingPoint(PathUsageType.MasterEndArrow);
			TranslateArrowMaster(shape, PathUsageType.MasterEndArrow, point, CalcControllingAngle(PathUsageType.MasterEndArrow), ref pathGsb);
		}
		if (containBuiltinBeginArrow)
		{
			byte b = lineFormat.BeginArrowSize;
			if (context.SketchEffectEnabled)
			{
				b = EnforceSketchEffectHelper().ConvertMarkerSize(b);
			}
			Point2D point = CalcControllingPoint(PathUsageType.BuiltinBeginArrow);
			TranslateBuiltinArrow(lineFormat.BeginArrow, b, PathUsageType.BuiltinBeginArrow, lineFormat, point, CalcControllingAngle(PathUsageType.BuiltinBeginArrow), lineColor, ref cmdsFromBeginArrow, ref transformFromBeginArrow, ref builtinLineEndOutlineGSB, ref builtinLineEndFillGSB);
		}
		if (containBuiltinEndArrow)
		{
			byte b2 = lineFormat.EndArrowSize;
			if (context.SketchEffectEnabled)
			{
				b2 = EnforceSketchEffectHelper().ConvertMarkerSize(b2);
			}
			Point2D point = CalcControllingPoint(PathUsageType.BuiltinEndArrow);
			TranslateBuiltinArrow(lineFormat.EndArrow, b2, PathUsageType.BuiltinEndArrow, lineFormat, point, CalcControllingAngle(PathUsageType.BuiltinEndArrow), lineColor, ref cmdsFromEndArrow, ref transformFromEndArrow, ref builtinLineEndOutlineGSB, ref builtinLineEndFillGSB);
		}
	}

	internal static FigureShapeBuilder CreateFigureShapeBuilder(Path path, FigureStyle style, Matrix9A layoutMatrix)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (path.IsEmpty)
		{
			return null;
		}
		PathPrimitive val = new PathPrimitive(path);
		((FigurePrimitive)val).LayoutTransform = layoutMatrix;
		return new FigureShapeBuilder((FigurePrimitive)(object)val, style);
	}

	private void TranslateWithSketchEffect(DrawCmdList cmds, FillLineType fillLineType, bool needHandleLineEnd, ref GroupShapeBuilder builtinLineEndOutlineGsb, ref GroupShapeBuilder builtinLineEndFillGsb)
	{
		EnforceSketchEffectHelper().Clear();
		if (pathUsageType == PathUsageType.MasterBeginArrow)
		{
			EnforceSketchEffectHelper().ApplySketchEffectLineEnd(cmds, bLineEndBegin: true);
		}
		else if (pathUsageType == PathUsageType.MasterEndArrow)
		{
			EnforceSketchEffectHelper().ApplySketchEffectLineEnd(cmds, bLineEndBegin: false);
		}
		else
		{
			Effects effects = currentShape.Effects;
			EnforceSketchEffectHelper().ApplySketchEffect(cmds, currentShape.ID, effects.SketchSeed, effects.SketchAmount, effects.SketchLineChange, effects.SketchFillChange, effects.SketchLineWeight, containLineEnd);
		}
		if (fillLineType == FillLineType.FillOnly || fillLineType == FillLineType.Both)
		{
			DrawCmdList fillCmds = EnforceSketchEffectHelper().GetFillCmds();
			if (fillCmds != null)
			{
				Translate(fillCmds, FillLineType.FillOnly);
			}
		}
		DrawCmdList drawCmdList = null;
		if (fillLineType == FillLineType.LineOnly || fillLineType == FillLineType.Both)
		{
			int numLineCmds = EnforceSketchEffectHelper().GetNumLineCmds();
			if (numLineCmds > 0)
			{
				drawCmdList = renderDrawCmds;
			}
			for (int i = 0; i < numLineCmds; i = checked(i + 1))
			{
				DrawCmdList lineCmds = EnforceSketchEffectHelper().GetLineCmds(i);
				if (lineCmds != null)
				{
					renderDrawCmds = lineCmds;
					if (needHandleLineEnd)
					{
						TranslateLineEndAndTrimCmds(currentShape, ref builtinLineEndOutlineGsb, ref builtinLineEndFillGsb);
					}
					Translate(renderDrawCmds, FillLineType.LineOnly);
				}
			}
		}
		if (drawCmdList != null)
		{
			renderDrawCmds = drawCmdList;
		}
	}

	private DrawCmdList Simplify(DrawCmdList cmds)
	{
		if (cmds == null || IsSimpleSinglePoint(cmds))
		{
			renderDrawCmds = null;
			return renderDrawCmds;
		}
		renderDrawCmds = new DrawCmdList();
		currentCoordinates.X = 0f;
		currentCoordinates.Y = 0f;
		int count = cmds.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			DrawCmd drawCmd = cmds[i];
			if (drawCmd == null)
			{
				continue;
			}
			switch (drawCmd.GetTypeCode())
			{
			case DrawCmd.TypeCode.InfiniteLine:
			{
				InfiniteLineCmd infiniteLineCmd = (InfiniteLineCmd)drawCmd;
				Simplify(infiniteLineCmd);
				break;
			}
			case DrawCmd.TypeCode.PolyLine:
			{
				PolyLineCmd polyLineCmd = (PolyLineCmd)drawCmd;
				Simplify(polyLineCmd);
				break;
			}
			case DrawCmd.TypeCode.Nurbs:
			{
				if (context.SketchEffectEnabled)
				{
					renderDrawCmds.Add(GeoHelper.Clone(drawCmd));
					break;
				}
				NurbsCmd nurbsCmd = (NurbsCmd)drawCmd;
				Simplify(nurbsCmd);
				break;
			}
			case DrawCmd.TypeCode.SplineStart:
				if (context.SketchEffectEnabled)
				{
					renderDrawCmds.Add(GeoHelper.Clone(drawCmd));
					break;
				}
				EnforceNurbsHelper().Clear();
				EnforceNurbsHelper().Add((SplineStartCmd)drawCmd);
				break;
			case DrawCmd.TypeCode.SplineKnot:
				if (context.SketchEffectEnabled)
				{
					renderDrawCmds.Add(GeoHelper.Clone(drawCmd));
					break;
				}
				EnforceNurbsHelper().Add((SplineKnotCmd)drawCmd);
				if (IsLastSplineKnot(cmds, i))
				{
					SimplifySpline();
				}
				break;
			case DrawCmd.TypeCode.RelativeMove:
			{
				RelativeMoveCmd relativeMoveCmd = (RelativeMoveCmd)drawCmd;
				Simplify(relativeMoveCmd);
				break;
			}
			case DrawCmd.TypeCode.RelativeLine:
			{
				RelativeLineCmd relativeLineCmd = (RelativeLineCmd)drawCmd;
				Simplify(relativeLineCmd);
				break;
			}
			case DrawCmd.TypeCode.RelativeEllipticalArc:
			{
				RelativeEllipticalArcCmd relativeEllipticalArcCmd = (RelativeEllipticalArcCmd)drawCmd;
				Simplify(relativeEllipticalArcCmd);
				break;
			}
			case DrawCmd.TypeCode.RelativeQuadraticBezier:
			{
				RelativeQuadraticBezierCmd relativeQuadraticBezierCmd = (RelativeQuadraticBezierCmd)drawCmd;
				Simplify(relativeQuadraticBezierCmd);
				break;
			}
			case DrawCmd.TypeCode.RelativeCubicBezier:
			{
				RelativeCubicBezierCmd relativeCubicBezierCmd = (RelativeCubicBezierCmd)drawCmd;
				Simplify(relativeCubicBezierCmd);
				break;
			}
			case DrawCmd.TypeCode.Move:
			case DrawCmd.TypeCode.Line:
			case DrawCmd.TypeCode.Arc:
			case DrawCmd.TypeCode.Ellipse:
			case DrawCmd.TypeCode.EllipticalArc:
				renderDrawCmds.Add(GeoHelper.Clone(drawCmd));
				SetCurrentCoordinates((float)drawCmd.X, (float)drawCmd.Y);
				break;
			default:
				Logger.Current.LogMessageTag(1450831u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered an invalid DrawCmd type. {0}. Is throwing an exception now.", drawCmd.GetTypeCode());
				throw new InvalidOperationException();
			}
		}
		return renderDrawCmds;
	}

	private bool IsSimpleSinglePoint(DrawCmdList cmds)
	{
		if (cmds == null)
		{
			return true;
		}
		int count = cmds.Count;
		bool flag = false;
		float a = 0f;
		float a2 = 0f;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			DrawCmd drawCmd = cmds[i];
			if (drawCmd == null)
			{
				continue;
			}
			DrawCmd.TypeCode typeCode = drawCmd.GetTypeCode();
			switch (typeCode)
			{
			case DrawCmd.TypeCode.Move:
			case DrawCmd.TypeCode.Line:
			case DrawCmd.TypeCode.Arc:
			case DrawCmd.TypeCode.RelativeMove:
			case DrawCmd.TypeCode.RelativeLine:
			{
				float num;
				float num2;
				if (typeCode == DrawCmd.TypeCode.RelativeLine || typeCode == DrawCmd.TypeCode.RelativeMove)
				{
					num = (float)(drawCmd.X * shapeWidth);
					num2 = (float)(drawCmd.Y * shapeHeight);
				}
				else
				{
					num = (float)drawCmd.X;
					num2 = (float)drawCmd.Y;
				}
				if (flag)
				{
					if (!GeometryUtility.FEqual(a, num, 1E-06f) || !GeometryUtility.FEqual(a2, num2, 1E-06f))
					{
						return false;
					}
				}
				else
				{
					flag = true;
					a = num;
					a2 = num2;
				}
				break;
			}
			default:
				return false;
			}
		}
		Logger.Current.LogMessageTag(2203677u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered a simple single-point shape with ID {0}.", currentShape.ID);
		return true;
	}

	private void Translate(DrawCmdList renderCmds, FillLineType fillLineType)
	{
		currentFillLineType = fillLineType;
		currentFillFigure.Empty();
		currentOutlineFigure.Empty();
		SetBeginCoordinates(0f, 0f);
		SetCurrentCoordinates(0f, 0f);
		mustClose = false;
		isFirstMoveCmdWithinAGeometry = true;
		int count = renderCmds.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			DrawCmd drawCmd = renderCmds[i];
			if (drawCmd != null)
			{
				switch (drawCmd.GetTypeCode())
				{
				case DrawCmd.TypeCode.Move:
				{
					MoveCmd moveCmd = (MoveCmd)drawCmd;
					Translate(moveCmd);
					break;
				}
				case DrawCmd.TypeCode.Line:
				{
					LineCmd lineCmd = (LineCmd)drawCmd;
					Translate(lineCmd);
					break;
				}
				case DrawCmd.TypeCode.EllipticalArc:
				{
					EllipticalArcCmd ellipticalArcCmd = (EllipticalArcCmd)drawCmd;
					Translate(ellipticalArcCmd);
					break;
				}
				case DrawCmd.TypeCode.Arc:
				{
					ArcCmd arcCmd = (ArcCmd)drawCmd;
					Translate(arcCmd);
					break;
				}
				case DrawCmd.TypeCode.Ellipse:
				{
					EllipseCmd ellipseCmd = (EllipseCmd)drawCmd;
					Translate(ellipseCmd);
					mustClose = true;
					break;
				}
				case DrawCmd.TypeCode.RelativeCubicBezier:
				{
					RelativeCubicBezierCmd relativeCubicBezierCmd = (RelativeCubicBezierCmd)drawCmd;
					Translate(relativeCubicBezierCmd);
					break;
				}
				case DrawCmd.TypeCode.RelativeQuadraticBezier:
				{
					RelativeQuadraticBezierCmd relativeQuadraticBezierCmd = (RelativeQuadraticBezierCmd)drawCmd;
					Translate(relativeQuadraticBezierCmd);
					break;
				}
				default:
					Logger.Current.LogMessageTag(1446750u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered an invalid DrawCmd type. {0}. Is throwing an exception now.", drawCmd.GetTypeCode());
					throw new InvalidOperationException();
				}
			}
		}
		AddToPath(currentFillLineType);
	}

	private static bool IsLastSplineKnot(DrawCmdList cmds, int index)
	{
		checked
		{
			if (index >= cmds.Count - 1)
			{
				return true;
			}
			DrawCmd drawCmd = cmds[index + 1];
			if (drawCmd != null && drawCmd.GetTypeCode() == DrawCmd.TypeCode.SplineKnot)
			{
				return false;
			}
			return true;
		}
	}

	private void Translate(MoveCmd moveCmd)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)moveCmd.X;
		float num2 = (float)moveCmd.Y;
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector(num, num2);
		if (isFirstMoveCmdWithinAGeometry)
		{
			if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.FillOnly)
			{
				currentFillFigure.MoveTo(val);
			}
			isFirstMoveCmdWithinAGeometry = false;
		}
		else
		{
			if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.FillOnly)
			{
				currentFillFigure.LineTo(val);
			}
			if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.LineOnly)
			{
				AddToPath(FillLineType.LineOnly);
			}
		}
		if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.LineOnly)
		{
			currentOutlineFigure.MoveTo(val);
		}
		SetBeginCoordinates(num, num2);
		SetCurrentCoordinates(num, num2);
		mustClose = false;
	}

	private void Simplify(RelativeMoveCmd relativeMoveCmd)
	{
		MoveCmd moveCmd = new MoveCmd();
		moveCmd.X = relativeMoveCmd.RelativeX * shapeWidth;
		moveCmd.Y = relativeMoveCmd.RelativeY * shapeHeight;
		renderDrawCmds.Add(moveCmd);
		SetCurrentCoordinates((float)moveCmd.X, (float)moveCmd.Y);
	}

	private void Translate(LineCmd lineCmd)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)lineCmd.X;
		float num2 = (float)lineCmd.Y;
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector(num, num2);
		if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.FillOnly)
		{
			currentFillFigure.LineTo(val);
		}
		if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.LineOnly)
		{
			currentOutlineFigure.LineTo(val);
		}
		SetCurrentCoordinates(num, num2);
	}

	private void Simplify(RelativeLineCmd relativeLineCmd)
	{
		LineCmd lineCmd = new LineCmd();
		lineCmd.X = relativeLineCmd.RelativeX * shapeWidth;
		lineCmd.Y = relativeLineCmd.RelativeY * shapeHeight;
		renderDrawCmds.Add(lineCmd);
		SetCurrentCoordinates((float)lineCmd.X, (float)lineCmd.Y);
	}

	private void Translate(EllipticalArcCmd ellipticalArcCmd)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Point2D endPoint = default(Point2D);
		((Point2D)(ref endPoint))._002Ector((float)ellipticalArcCmd.X, (float)ellipticalArcCmd.Y);
		Point2D controlPoint = default(Point2D);
		((Point2D)(ref controlPoint))._002Ector((float)ellipticalArcCmd.ControlX, (float)ellipticalArcCmd.ControlY);
		Translate(currentCoordinates, controlPoint, endPoint, (float)ellipticalArcCmd.Angle, (float)ellipticalArcCmd.AxisRatio);
		SetCurrentCoordinates(endPoint.X, endPoint.Y);
	}

	private void Simplify(RelativeEllipticalArcCmd relativeEllipticalArcCmd)
	{
		EllipticalArcCmd ellipticalArcCmd = new EllipticalArcCmd();
		ellipticalArcCmd.X = relativeEllipticalArcCmd.RelativeX * shapeWidth;
		ellipticalArcCmd.Y = relativeEllipticalArcCmd.RelativeY * shapeHeight;
		ellipticalArcCmd.ControlX = relativeEllipticalArcCmd.RelativeControlX * shapeWidth;
		ellipticalArcCmd.ControlY = relativeEllipticalArcCmd.RelativeControlY * shapeHeight;
		ellipticalArcCmd.Angle = relativeEllipticalArcCmd.Angle;
		ellipticalArcCmd.AxisRatio = relativeEllipticalArcCmd.AxisRatio;
		renderDrawCmds.Add(ellipticalArcCmd);
		SetCurrentCoordinates((float)ellipticalArcCmd.X, (float)ellipticalArcCmd.Y);
	}

	internal void Translate(Point2D startPoint, Point2D controlPoint, Point2D endPoint, float angle, float axisRatio)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		EllipticalArc ellipticalArc = new EllipticalArc(new PointGeo(startPoint.X, startPoint.Y), new PointGeo(controlPoint.X, controlPoint.Y), new PointGeo(endPoint.X, endPoint.Y), angle, axisRatio);
		if (ellipticalArc.CalculateAxisAndAngles())
		{
			TranslateEllipticalArc(new Point2D(ellipticalArc.MajorAxis.X, ellipticalArc.MajorAxis.Y), new Point2D(ellipticalArc.MinorAxis.X, ellipticalArc.MinorAxis.Y), ellipticalArc.StartAngle, ellipticalArc.EndAngle);
			return;
		}
		Point2D val = controlPoint - currentCoordinates;
		Point2D val2 = endPoint - controlPoint;
		if (val.X * val2.X + val.Y * val2.Y > 0f)
		{
			LineCmd lineCmd = new LineCmd();
			lineCmd.X = endPoint.X;
			lineCmd.Y = endPoint.Y;
			Translate(lineCmd);
			return;
		}
		LineCmd lineCmd2 = new LineCmd();
		lineCmd2.X = controlPoint.X;
		lineCmd2.Y = controlPoint.Y;
		Translate(lineCmd2);
		LineCmd lineCmd3 = new LineCmd();
		lineCmd3.X = endPoint.X;
		lineCmd3.Y = endPoint.Y;
		Translate(lineCmd3);
	}

	internal void TranslateEllipticalArc(Point2D majorAxis, Point2D minorAxis, float startAngle, float endAngle)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)Math.Atan2(majorAxis.Y, majorAxis.X);
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector((float)(2.0 * Math.Sqrt(majorAxis.X * majorAxis.X + majorAxis.Y * majorAxis.Y)), (float)(2.0 * Math.Sqrt(minorAxis.X * minorAxis.X + minorAxis.Y * minorAxis.Y)));
		float num2 = majorAxis.X * minorAxis.Y - majorAxis.Y * minorAxis.X;
		if (num2 < 0f)
		{
			startAngle = 0f - startAngle;
			endAngle = 0f - endAngle;
		}
		if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.FillOnly)
		{
			currentFillFigure.Arc(val, startAngle, endAngle - startAngle, true, num);
		}
		if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.LineOnly)
		{
			currentOutlineFigure.Arc(val, startAngle, endAngle - startAngle, true, num);
		}
	}

	private void Translate(ArcCmd arcCmd)
	{
		float x = (float)arcCmd.X;
		float y = (float)arcCmd.Y;
		TranslateArc(x, y, (float)arcCmd.Bow);
		SetCurrentCoordinates(x, y);
	}

	private void TranslateArc(float x, float y, float bow)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (GeometryUtility.FZero(bow, 1E-06f))
		{
			LineCmd lineCmd = new LineCmd();
			lineCmd.X = x;
			lineCmd.Y = y;
			Translate(lineCmd);
		}
		else
		{
			TranslateArc(currentCoordinates, x, y, bow);
		}
	}

	private void TranslateArc(Point2D startPoint, float x, float y, float bow)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		PointGeo startPoint2 = new PointGeo(startPoint.X, startPoint.Y);
		PointGeo endPoint = new PointGeo(x, y);
		if (!EllipticalArc.IsZeroSizeArc(startPoint2, bow, endPoint))
		{
			EllipticalArc ellipticalArc = new EllipticalArc(startPoint2, bow, endPoint);
			TranslateEllipticalArc(new Point2D(ellipticalArc.MajorAxis.X, ellipticalArc.MajorAxis.Y), new Point2D(ellipticalArc.MinorAxis.X, ellipticalArc.MinorAxis.Y), ellipticalArc.StartAngle, ellipticalArc.EndAngle);
		}
	}

	private void Translate(EllipseCmd ellipseCmd)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		PointGeo center = new PointGeo((float)ellipseCmd.X, (float)ellipseCmd.Y);
		PointGeo onePoint = new PointGeo((float)ellipseCmd.MajorX, (float)ellipseCmd.MajorY);
		PointGeo anotherPoint = new PointGeo((float)ellipseCmd.MinorX, (float)ellipseCmd.MinorY);
		Ellipse ellipse = new Ellipse(center, onePoint, anotherPoint);
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector((float)(ellipseCmd.X + (double)ellipse.MajorAxis.X), (float)(ellipseCmd.Y + (double)ellipse.MajorAxis.Y));
		MoveCmd moveCmd = new MoveCmd();
		moveCmd.X = val.X;
		moveCmd.Y = val.Y;
		Translate(moveCmd);
		isCurrentGeomEllipse = true;
		TranslateEllipticalArc(new Point2D(ellipse.MajorAxis.X, ellipse.MajorAxis.Y), new Point2D(ellipse.MinorAxis.X, ellipse.MinorAxis.Y), 0f, (float)Math.PI * 2f);
		SetCurrentCoordinates(val.X, val.Y);
	}

	private void Simplify(InfiniteLineCmd infiniteLineCmd)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector((float)infiniteLineCmd.X, (float)infiniteLineCmd.Y);
		Point2D val2 = default(Point2D);
		((Point2D)(ref val2))._002Ector((float)infiniteLineCmd.X2, (float)infiniteLineCmd.Y2);
		if (val != val2)
		{
			Point2D boundPoint = default(Point2D);
			Point2D boundPoint2 = default(Point2D);
			if (CalculateLineBoundPoints(val, val2, ref boundPoint, ref boundPoint2))
			{
				MoveCmd moveCmd = new MoveCmd();
				moveCmd.X = boundPoint.X;
				moveCmd.Y = boundPoint.Y;
				renderDrawCmds.Add(moveCmd);
				LineCmd lineCmd = new LineCmd();
				lineCmd.X = boundPoint2.X;
				lineCmd.Y = boundPoint2.Y;
				renderDrawCmds.Add(lineCmd);
				SetCurrentCoordinates((float)lineCmd.X, (float)lineCmd.Y);
			}
		}
	}

	private void Simplify(PolyLineCmd polyLineCmd)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector((float)polyLineCmd.X, (float)polyLineCmd.Y);
		Polyline polyLineData = polyLineCmd.PolyLineData;
		Point2D val2 = default(Point2D);
		LineCmd lineCmd = null;
		for (int i = 0; i < polyLineData.XControlPoints.Length; i = checked(i + 1))
		{
			val2.X = (float)polyLineData.XControlPoints[i];
			if (polyLineData.XType == 0)
			{
				val2.X *= (float)shapeWidth;
			}
			val2.Y = (float)polyLineData.YControlPoints[i];
			if (polyLineData.YType == 0)
			{
				val2.Y *= (float)shapeHeight;
			}
			lineCmd = new LineCmd();
			lineCmd.X = val2.X;
			lineCmd.Y = val2.Y;
			renderDrawCmds.Add(lineCmd);
		}
		lineCmd = new LineCmd();
		lineCmd.X = val.X;
		lineCmd.Y = val.Y;
		renderDrawCmds.Add(lineCmd);
		if (lineCmd != null)
		{
			SetCurrentCoordinates((float)lineCmd.X, (float)lineCmd.Y);
		}
	}

	private void Simplify(NurbsCmd nurbsCmd)
	{
		NurbsHelper nurbsHelper = EnforceNurbsHelper();
		nurbsHelper.Clear();
		nurbsHelper.Add(nurbsCmd);
		nurbsHelper.SetStartPoint(currentCoordinates.X, currentCoordinates.Y);
		nurbsHelper.Apply();
		DrawCmdList updatedDrawCmds = nurbsHelper.GetUpdatedDrawCmds();
		AddUpdatedNurbsCmds(updatedDrawCmds);
	}

	private void SimplifySpline()
	{
		EnforceNurbsHelper().SetStartPoint(currentCoordinates.X, currentCoordinates.Y);
		EnforceNurbsHelper().Apply();
		DrawCmdList updatedDrawCmds = EnforceNurbsHelper().GetUpdatedDrawCmds();
		AddUpdatedNurbsCmds(updatedDrawCmds);
	}

	private void AddUpdatedNurbsCmds(DrawCmdList cmds)
	{
		checked
		{
			if (cmds != null)
			{
				for (int i = 0; i < cmds.Count; i++)
				{
					DrawCmd drawCmd = cmds[i];
					switch (drawCmd.GetTypeCode())
					{
					case DrawCmd.TypeCode.Move:
					{
						MoveCmd moveCmd = (MoveCmd)drawCmd;
						DrawCmd drawCmd2 = null;
						int count = renderDrawCmds.Count;
						if (count > 0)
						{
							drawCmd2 = renderDrawCmds[count - 1];
						}
						if (drawCmd2 != null && drawCmd2.GetTypeCode() == DrawCmd.TypeCode.Move)
						{
							drawCmd2.X = moveCmd.X;
							drawCmd2.Y = moveCmd.Y;
						}
						else
						{
							renderDrawCmds.Add(moveCmd);
						}
						SetCurrentCoordinates((float)moveCmd.X, (float)moveCmd.Y);
						break;
					}
					case DrawCmd.TypeCode.Line:
					{
						LineCmd lineCmd = (LineCmd)drawCmd;
						renderDrawCmds.Add(lineCmd);
						SetCurrentCoordinates((float)lineCmd.X, (float)lineCmd.Y);
						break;
					}
					case DrawCmd.TypeCode.RelativeCubicBezier:
					{
						RelativeCubicBezierCmd relativeCubicBezierCmd = (RelativeCubicBezierCmd)drawCmd;
						renderDrawCmds.Add(relativeCubicBezierCmd);
						SetCurrentCoordinates((float)(relativeCubicBezierCmd.X * shapeWidth), (float)(relativeCubicBezierCmd.Y * shapeHeight));
						break;
					}
					default:
						Logger.Current.LogMessageTag(1446792u, LogCategory.RDM, LogTraceLevel.Medium, "The result from the nurbs helper contains unexpected draw command type.{0}. Is throwing an exception now.", drawCmd.GetTypeCode());
						throw new ArgumentOutOfRangeException("nurbsCmd");
					}
				}
			}
			else
			{
				Logger.Current.LogMessageTag(1446793u, LogCategory.RDM, LogTraceLevel.Medium, "The nurbs helper is unable to process the nurbs and returns an empty result.");
			}
		}
	}

	private void Simplify(RelativeCubicBezierCmd relativeCubicBezierCmd)
	{
		double num = (GeometryUtility.FZero(shapeWidth, 9.999999974752427E-07) ? 1.0 : shapeWidth);
		double num2 = (GeometryUtility.FZero(shapeHeight, 9.999999974752427E-07) ? 1.0 : shapeHeight);
		renderDrawCmds.Add(GeoHelper.Clone(relativeCubicBezierCmd));
		SetCurrentCoordinates((float)(relativeCubicBezierCmd.RelativeX * num), (float)(relativeCubicBezierCmd.RelativeY * num2));
	}

	private void Translate(RelativeCubicBezierCmd relativeCubicBezierCmd)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		double num = (GeometryUtility.FZero(shapeWidth, 9.999999974752427E-07) ? 1.0 : shapeWidth);
		double num2 = (GeometryUtility.FZero(shapeHeight, 9.999999974752427E-07) ? 1.0 : shapeHeight);
		Point2D point = default(Point2D);
		((Point2D)(ref point))._002Ector((float)(relativeCubicBezierCmd.RelativeControl1X * num), (float)(relativeCubicBezierCmd.RelativeControl1Y * num2));
		Point2D point2 = default(Point2D);
		((Point2D)(ref point2))._002Ector((float)(relativeCubicBezierCmd.RelativeControl2X * num), (float)(relativeCubicBezierCmd.RelativeControl2Y * num2));
		Point2D point3 = default(Point2D);
		((Point2D)(ref point3))._002Ector((float)(relativeCubicBezierCmd.RelativeX * num), (float)(relativeCubicBezierCmd.RelativeY * num2));
		DrawBezier(point, point2, point3);
		SetCurrentCoordinates(point3.X, point3.Y);
	}

	private void Simplify(RelativeQuadraticBezierCmd relativeQuadraticBezierCmd)
	{
		double num = (GeometryUtility.FZero(shapeWidth, 9.999999974752427E-07) ? 1.0 : shapeWidth);
		double num2 = (GeometryUtility.FZero(shapeHeight, 9.999999974752427E-07) ? 1.0 : shapeHeight);
		PointGeo b = new PointGeo(currentCoordinates.X, currentCoordinates.Y);
		PointGeo p = new PointGeo((float)(relativeQuadraticBezierCmd.RelativeControlX * num), (float)(relativeQuadraticBezierCmd.RelativeControlY * num2));
		PointGeo pointGeo = new PointGeo((float)(relativeQuadraticBezierCmd.RelativeX * num), (float)(relativeQuadraticBezierCmd.RelativeY * num2));
		if (GeometryUtility.Collinear(pointGeo, b, p, 1E-06f))
		{
			LineCmd lineCmd = new LineCmd();
			lineCmd.X = pointGeo.X;
			lineCmd.Y = pointGeo.Y;
			renderDrawCmds.Add(lineCmd);
		}
		else
		{
			renderDrawCmds.Add(GeoHelper.Clone(relativeQuadraticBezierCmd));
		}
		SetCurrentCoordinates(pointGeo.X, pointGeo.Y);
	}

	private void Translate(RelativeQuadraticBezierCmd relativeQuadraticBezierCmd)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		double num = (GeometryUtility.FZero(shapeWidth, 9.999999974752427E-07) ? 1.0 : shapeWidth);
		double num2 = (GeometryUtility.FZero(shapeHeight, 9.999999974752427E-07) ? 1.0 : shapeHeight);
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector(currentCoordinates.X, currentCoordinates.Y);
		Point2D val2 = default(Point2D);
		((Point2D)(ref val2))._002Ector((float)(relativeQuadraticBezierCmd.RelativeControlX * num), (float)(relativeQuadraticBezierCmd.RelativeControlY * num2));
		Point2D point = default(Point2D);
		((Point2D)(ref point))._002Ector((float)(relativeQuadraticBezierCmd.RelativeX * num), (float)(relativeQuadraticBezierCmd.RelativeY * num2));
		Point2D point2 = default(Point2D);
		point2.X = (2f * val2.X + val.X) / 3f;
		point2.Y = (2f * val2.Y + val.Y) / 3f;
		Point2D point3 = default(Point2D);
		point3.X = (2f * val2.X + point.X) / 3f;
		point3.Y = (2f * val2.Y + point.Y) / 3f;
		DrawBezier(point2, point3, point);
		SetCurrentCoordinates(point.X, point.Y);
	}

	private void DrawBezier(Point2D point1, Point2D point2, Point2D point3)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.FillOnly)
		{
			currentFillFigure.BezierTo(point1, point2, point3);
		}
		if (currentFillLineType == FillLineType.Both || currentFillLineType == FillLineType.LineOnly)
		{
			currentOutlineFigure.BezierTo(point1, point2, point3);
		}
	}

	private bool CalculateLineBoundPoints(Point2D point1, Point2D point2, ref Point2D boundPoint1, ref Point2D boundPoint2)
	{
		Matrix matrix = Helper.CalcTransformLocToPage(currentShape);
		Point point3 = new Point(point1.X, point1.Y);
		Point point4 = new Point(point2.X, point2.Y);
		Point point5 = matrix.TransformPoint(point3);
		Point point6 = matrix.TransformPoint(point4);
		bool flag = GeometryUtility.FEqual(point5.X, point6.X, 9.999999974752427E-07);
		bool flag2 = GeometryUtility.FEqual(point5.Y, point6.Y, 9.999999974752427E-07);
		if (flag && flag2)
		{
			Logger.Current.LogMessageTag(2475935u, LogCategory.RDM, LogTraceLevel.Medium, "Invalid points for infinite line.");
			return false;
		}
		Point[] array = new Point[2];
		checked
		{
			if (flag)
			{
				array[0] = new Point(point5.X, 0.0);
				array[1] = new Point(point6.X, pageHeight);
			}
			else if (flag2)
			{
				array[0] = new Point(0.0, point5.Y);
				array[1] = new Point(pageWidth, point6.Y);
			}
			else
			{
				double num = (point6.Y - point5.Y) / (point6.X - point5.X);
				double num2 = point5.Y - num * point5.X;
				double num3 = num2;
				int num4 = 0;
				if (0.0 <= num3 && num3 <= (double)pageHeight)
				{
					array[num4++] = new Point(0.0, num3);
				}
				num3 = num * (double)pageWidth + num2;
				if (0.0 <= num3 && num3 <= (double)pageHeight)
				{
					array[num4++] = new Point(pageWidth, num3);
				}
				double num5 = (0.0 - num2) / num;
				if (num4 < 2 && 0.0 <= num5 && num5 <= (double)pageWidth)
				{
					array[num4++] = new Point(num5, 0.0);
				}
				num5 = ((double)pageHeight - num2) / num;
				if (num4 < 2 && 0.0 <= num5 && num5 <= (double)pageWidth)
				{
					array[num4++] = new Point(num5, pageHeight);
				}
				if (num4 != 2)
				{
					Logger.Current.LogMessageTag(1446801u, LogCategory.RDM, LogTraceLevel.Medium, "Line bound box calculation encountered an invalid number of bound points. {0}.", num4);
					return false;
				}
			}
			Point point7 = matrix.InvertTransformPoint(array[0]);
			Point point8 = matrix.InvertTransformPoint(array[1]);
			boundPoint1.X = (float)point7.X;
			boundPoint1.Y = (float)point7.Y;
			boundPoint2.X = (float)point8.X;
			boundPoint2.Y = (float)point8.Y;
			return true;
		}
	}

	private void SetBeginCoordinates(float x, float y)
	{
		beginCoordinates.X = x;
		beginCoordinates.Y = y;
	}

	private void SetCurrentCoordinates(float x, float y)
	{
		currentCoordinates.X = x;
		currentCoordinates.Y = y;
	}

	private void SetEffects(Shape shape, GroupShapeBuilder gsb)
	{
		RenderingEffects renderingEffects = new RenderingEffects(shape, context);
		renderingEffects.Apply3DFormat(gsb);
		renderingEffects.SetSoftEdges();
		if (renderingEffects.EffectParams != null)
		{
			((ShapeBuilder)gsb).EffectParams = renderingEffects.EffectParams;
		}
	}

	internal static bool ContainOutlineMaster(Shape shape)
	{
		if (shape.LineFormat.Pattern != 254)
		{
			return false;
		}
		return true;
	}

	internal static bool ContainFillMaster(Shape shape)
	{
		if (shape.FillFormat.FillPattern != 254)
		{
			return false;
		}
		return true;
	}

	internal static bool ContainBeginArrowMaster(Shape shape)
	{
		if (shape.LineFormat.BeginArrow != 254)
		{
			return false;
		}
		return true;
	}

	internal static bool ContainEndArrowMaster(Shape shape)
	{
		if (shape.LineFormat.EndArrow != 254)
		{
			return false;
		}
		return true;
	}

	internal void TranslateFillMaster(Shape shape, PathUsageType type, Point2D controllingPoint, FigureStyle fillStyle)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Master referredMaster = GetReferredMaster(shape, type);
		if (referredMaster != null)
		{
			GroupShapeBuilder val = RenderingMaster.TranslateFillMaster(referredMaster, controllingPoint, context);
			if (val != null && val.ShapeCount > 0)
			{
				fillStyle.TextureLayer = (ShapeBuilder)(object)val;
			}
		}
	}

	internal void TranslateOutlineMaster(Shape shape, LineFormat lineFormat, FigureStyle outlineFigureStyle)
	{
		Master referredMaster = GetReferredMaster(shape, PathUsageType.MasterOutline);
		if (referredMaster != null)
		{
			RenderingMaster.TranslateOutlineMaster(referredMaster, lineFormat, context, outlineFigureStyle);
		}
	}

	internal void TranslateArrowMaster(Shape shape, PathUsageType type, Point2D point, float angle, ref GroupShapeBuilder gsb)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (type == PathUsageType.MasterBeginArrow || type == PathUsageType.MasterEndArrow)
		{
			Master referredMaster = GetReferredMaster(shape, type);
			if (referredMaster != null)
			{
				bool isBeginArrow = type == PathUsageType.MasterBeginArrow;
				float arrowMasterSizeScale = GetArrowMasterSizeScale(shape, isBeginArrow);
				float lineWeight = GetLineWeight(shape);
				GroupShapeBuilder val = RenderingMaster.TranslateArrowMaster(referredMaster, isBeginArrow, point, angle, lineWeight, arrowMasterSizeScale, context);
				if (val != null && val.ShapeCount > 0)
				{
					gsb.Add((ShapeBuilder)(object)val);
					lineOnlyNoEndPath = false;
				}
				else if (val != null)
				{
					val = null;
				}
			}
			return;
		}
		Logger.Current.LogMessageTag(1446806u, LogCategory.RDM, LogTraceLevel.Medium, "Arrow master translation encountered invalid path usage type. {0}. Is throwing an exception now.", type);
		throw new ArgumentOutOfRangeException("type");
	}

	internal static float GetArrowMasterSizeScale(Shape shape, bool isBeginArrow)
	{
		float result = 1f;
		LineFormat lineFormat = shape.LineFormat;
		if (lineFormat != null)
		{
			int num = (isBeginArrow ? lineFormat.BeginArrowSize : lineFormat.EndArrowSize);
			if (num >= 0 && num < LineEnd.markerSizeTable.Length)
			{
				result = 1f + 20f * (LineEnd.markerSizeTable[num] - LineEnd.markerSizeTable[2]);
			}
		}
		return result;
	}

	internal static float GetLineWeight(Shape shape)
	{
		LineFormat lineFormat = shape.LineFormat;
		return RenderUtility.NormalizeLineWeight(lineFormat.Weight);
	}

	internal static Master GetReferredMaster(Shape shape, PathUsageType type)
	{
		MetaProperty metaProperty;
		switch (type)
		{
		case PathUsageType.MasterBeginArrow:
			metaProperty = LineFormat.BeginArrowProperty;
			break;
		case PathUsageType.MasterEndArrow:
			metaProperty = LineFormat.EndArrowProperty;
			break;
		case PathUsageType.MasterOutline:
			metaProperty = LineFormat.PatternProperty;
			break;
		case PathUsageType.MasterFill:
			metaProperty = FillFormat.FillPatternProperty;
			break;
		default:
			Logger.Current.LogMessageTag(1446810u, LogCategory.RDM, LogTraceLevel.Medium, "Unable to get referred master due to invalid path usage type. {0}. Is throwing an exception now.", type);
			throw new ArgumentOutOfRangeException("type");
		}
		return Helper.GetMasterFromUseFunction(shape, metaProperty.ValuePath);
	}

	internal static bool ContainBuiltinBeginArrow(Shape shape)
	{
		if (shape.LineFormat.BeginArrow <= 0 || shape.LineFormat.BeginArrow > 45)
		{
			return false;
		}
		return true;
	}

	internal static bool ContainBuiltinEndArrow(Shape shape)
	{
		if (shape.LineFormat.EndArrow <= 0 || shape.LineFormat.EndArrow > 45)
		{
			return false;
		}
		return true;
	}

	internal void TranslateBuiltinArrow(int index, int markerSizeIndex, PathUsageType lineEndType, LineFormat lineFormat, Point2D point, float angle, Color lineColor, ref DrawCmdList cmdsFromBuiltinArrow, ref Matrix transformFromBuiltinArrow, ref GroupShapeBuilder lineEndOutlineGSB, ref GroupShapeBuilder lineEndFillGSB)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		float lineWeight = RenderUtility.NormalizeLineWeight(lineFormat.Weight);
		FigureStyle outlineFigureStyle = LinePattern.Translate(lineFormat, currentShape.Gradient, currentShape.LineGradientStops, context, lineWeight, supportIndexedFormats: false);
		FigureStyle fillFigureStyle = LineEnd.CreateFillFigureStyleFromLineGradient(currentShape.Gradient, currentShape.LineGradientStops, context);
		LineEnd.Translate(index, markerSizeIndex, lineEndType, lineWeight, point, angle, lineColor, outlineFigureStyle, fillFigureStyle, context, ref cmdsFromBuiltinArrow, ref transformFromBuiltinArrow, ref lineEndOutlineGSB, ref lineEndFillGSB);
	}

	internal void TranslateBuiltinSegment(DrawCmdList segmentCmdList, bool isFill)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		currentFillFigure = new Figure();
		currentOutlineFigure = new Figure();
		checked
		{
			if (cmdsFromLineEnd != null)
			{
				for (int i = 0; i < segmentCmdList.Count; i++)
				{
					cmdsFromLineEnd.Add(segmentCmdList[i]);
				}
			}
			if (context.SketchEffectEnabled)
			{
				EnforceSketchEffectHelper().Clear();
				EnforceSketchEffectHelper().ApplySketchEffectLineEnd(segmentCmdList, pathUsageType == PathUsageType.BuiltinBeginArrow);
				if (isFill)
				{
					DrawCmdList fillCmds = EnforceSketchEffectHelper().GetFillCmds();
					Translate(fillCmds, FillLineType.FillOnly);
					return;
				}
				int numLineCmds = EnforceSketchEffectHelper().GetNumLineCmds();
				for (int j = 0; j < numLineCmds; j++)
				{
					DrawCmdList lineCmds = EnforceSketchEffectHelper().GetLineCmds(j);
					Translate(lineCmds, FillLineType.LineOnly);
				}
			}
			else
			{
				Translate(segmentCmdList, isFill ? FillLineType.FillOnly : FillLineType.LineOnly);
			}
		}
	}

	internal static Matrix9A GetBuiltinArrowLayoutTransform(Matrix matrix)
	{
		return RenderUtility.Translate(matrix) * RenderUtility.GetVisioToSBMatrix();
	}

	internal Point2D CalcControllingPoint(PathUsageType pathUsageTypeValue)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		switch (pathUsageTypeValue)
		{
		case PathUsageType.BuiltinBeginArrow:
		case PathUsageType.MasterBeginArrow:
			return GetFirstPoint(renderDrawCmds);
		case PathUsageType.BuiltinEndArrow:
		case PathUsageType.MasterEndArrow:
			return GetLastPoint(renderDrawCmds);
		default:
			Logger.Current.LogMessageTag(1446816u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered an invalid path usage type. {0}. Is throwing an exception now.", pathUsageTypeValue);
			throw new ArgumentException(null, "pathUsageTypeValue");
		}
	}

	internal float CalcControllingAngle(PathUsageType pathUsageTypeValue)
	{
		double angle = 0.0;
		LineEndHelper lineEndHelper = EnforceLineEndHelper();
		lineEndHelper.Clear();
		int count = renderDrawCmds.Count;
		DrawCmd cmd = null;
		checked
		{
			switch (pathUsageTypeValue)
			{
			case PathUsageType.BuiltinBeginArrow:
			case PathUsageType.MasterBeginArrow:
			{
				lineEndHelper.SetIsBegin(isStart: true);
				DrawCmd drawCmd2 = renderDrawCmds[0];
				DrawCmd drawCmd;
				if (drawCmd2.GetTypeCode() == DrawCmd.TypeCode.Ellipse)
				{
					drawCmd = drawCmd2;
				}
				else
				{
					cmd = drawCmd2;
					drawCmd = renderDrawCmds[1];
				}
				lineEndHelper.GetTangent(cmd, drawCmd, ref angle);
				angle += Math.PI;
				break;
			}
			case PathUsageType.BuiltinEndArrow:
			case PathUsageType.MasterEndArrow:
			{
				lineEndHelper.SetIsBegin(isStart: false);
				DrawCmd drawCmd = renderDrawCmds[count - 1];
				if (drawCmd.GetTypeCode() != DrawCmd.TypeCode.Ellipse)
				{
					cmd = renderDrawCmds[count - 2];
				}
				lineEndHelper.GetTangent(cmd, renderDrawCmds[count - 1], ref angle);
				break;
			}
			default:
				Logger.Current.LogMessageTag(1446818u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered an invalid path usage type. {0}. Is throwing an exception now.", pathUsageTypeValue);
				throw new ArgumentOutOfRangeException("pathUsageTypeValue");
			}
			return (float)angle;
		}
	}

	internal static Point2D GetFirstPoint(DrawCmdList cmdList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int count = cmdList.Count;
		DrawCmd drawCmd = null;
		if (count == 1)
		{
			drawCmd = cmdList[0];
			if (drawCmd.GetTypeCode() == DrawCmd.TypeCode.Ellipse)
			{
				return GetFirstLastPoint((EllipseCmd)drawCmd);
			}
		}
		else if (count > 1)
		{
			for (int num = 0; num < count; num = checked(num - 1))
			{
				drawCmd = cmdList[num];
				if (drawCmd != null)
				{
					break;
				}
			}
			if (drawCmd != null && drawCmd.GetTypeCode() == DrawCmd.TypeCode.Move)
			{
				return new Point2D((float)drawCmd.X, (float)drawCmd.Y);
			}
		}
		Logger.Current.LogMessageTag(1450833u, LogCategory.RDM, LogTraceLevel.Medium, "Failed to GetFirstPoint with given cmd list. Is throwing an exception now.");
		throw new ArgumentException(null, "cmdList");
	}

	internal Point2D GetLastPoint(DrawCmdList cmdList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		int count = cmdList.Count;
		DrawCmd drawCmd = null;
		checked
		{
			if (count == 1)
			{
				drawCmd = cmdList[0];
				if (drawCmd.GetTypeCode() == DrawCmd.TypeCode.Ellipse)
				{
					return GetFirstLastPoint((EllipseCmd)drawCmd);
				}
			}
			else if (count > 1)
			{
				DrawCmd.TypeCode typeCode = DrawCmd.TypeCode.Unknown;
				for (int num = count - 1; num >= 0; num--)
				{
					drawCmd = cmdList[count - 1];
					if (drawCmd != null)
					{
						typeCode = drawCmd.GetTypeCode();
						if (typeCode != DrawCmd.TypeCode.Move)
						{
							break;
						}
					}
				}
				if (drawCmd != null)
				{
					if (typeCode == DrawCmd.TypeCode.RelativeCubicBezier || typeCode == DrawCmd.TypeCode.RelativeQuadraticBezier)
					{
						return new Point2D((float)(drawCmd.X * shapeWidth), (float)(drawCmd.Y * shapeHeight));
					}
					return new Point2D((float)drawCmd.X, (float)drawCmd.Y);
				}
			}
			Logger.Current.LogMessageTag(1450834u, LogCategory.RDM, LogTraceLevel.Medium, "Failed to GetLastPoint with given cmd list. Is throwing an exception now.");
			throw new ArgumentException(null, "cmdList");
		}
	}

	internal static Point2D GetFirstLastPoint(EllipseCmd ellipseCmd)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		PointGeo center = new PointGeo((float)ellipseCmd.X, (float)ellipseCmd.Y);
		PointGeo onePoint = new PointGeo((float)ellipseCmd.MajorX, (float)ellipseCmd.MajorY);
		PointGeo anotherPoint = new PointGeo((float)ellipseCmd.MinorX, (float)ellipseCmd.MinorY);
		Ellipse ellipse = new Ellipse(center, onePoint, anotherPoint);
		return new Point2D((float)(ellipseCmd.X + (double)ellipse.MajorAxis.X), (float)(ellipseCmd.Y + (double)ellipse.MajorAxis.Y));
	}

	private void AddToPath(FillLineType fillLineType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if ((fillLineType == FillLineType.LineOnly || fillLineType == FillLineType.Both) && !currentOutlineFigure.IsEmpty)
		{
			if (mustClose || beginCoordinates == currentCoordinates)
			{
				currentOutlineFigure.Close();
			}
			outlinePath.AddFigure(currentOutlineFigure);
			currentOutlineFigure.Empty();
		}
		if ((fillLineType == FillLineType.FillOnly || fillLineType == FillLineType.Both) && !currentFillFigure.IsEmpty)
		{
			currentFillFigure.Close();
			fillPath.AddFigureAndConnect(currentFillFigure);
			currentFillFigure.Empty();
		}
	}

	private static FillLineType GetFillLineType(Geometry geom)
	{
		FillLineType result = FillLineType.None;
		if (geom != null && !geom.NoShow)
		{
			if (!geom.NoFill && !geom.NoLine)
			{
				result = FillLineType.Both;
			}
			else if (!geom.NoFill)
			{
				result = FillLineType.FillOnly;
			}
			else if (!geom.NoLine)
			{
				result = FillLineType.LineOnly;
			}
		}
		return result;
	}

	internal static FigureShapeBuilder TranslateRectangle(Rect rect, Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		Figure val = new Figure();
		val.MoveTo(new Point2D(rect.Left, rect.Top));
		val.LineTo(new Point2D(rect.Right, rect.Top));
		val.LineTo(new Point2D(rect.Right, rect.Bottom));
		val.LineTo(new Point2D(rect.Left, rect.Bottom));
		val.LineTo(new Point2D(rect.Left, rect.Top));
		Path val2 = new Path();
		val2.AddFigureAndConnect(val);
		PathPrimitive val3 = new PathPrimitive(val2);
		((FigurePrimitive)val3).LayoutTransform = RenderUtility.GetVisioToSBMatrix();
		FigureStyle val4 = new FigureStyle();
		val4.SetSolidFill(color);
		return new FigureShapeBuilder((FigurePrimitive)(object)val3, val4);
	}
}
