using System.Collections.Generic;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingMaster : RObject
{
	internal static GroupShapeBuilder TranslateFillMaster(Master master, Point2D controllingPoint, RenderingContext context)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		GroupShapeBuilder val = null;
		int customPatternFlags = master.CustomPatternFlags;
		if (RenderUtility.HasFlag(customPatternFlags, 4) && RenderUtility.HasFlag(customPatternFlags, 4096))
		{
			val = Translate(master, context);
			float num = 1f;
			if (!RenderUtility.HasFlag(customPatternFlags, 16384))
			{
				num /= context.DrawingScale;
			}
			GetMasterPinAndBox(master, out var pinX, out var pinY, out var _, out var _, out var _, out var _);
			Matrix9A masterTransform = GetMasterTransform(controllingPoint, 0f, num);
			Matrix9A fillMasterAdjustmentTransform = GetFillMasterAdjustmentTransform(pinX, pinY, num);
			masterTransform *= fillMasterAdjustmentTransform;
			((ShapeBuilder)val).DocumentTransform = Matrix16.Translation(masterTransform);
		}
		else
		{
			Logger.Current.LogMessageTag(1590786u, LogCategory.RDM, LogTraceLevel.Medium, "The type of the fill custom pattern master is unsupported.");
		}
		return val;
	}

	internal static GroupShapeBuilder TranslateArrowMaster(Master master, bool isBeginArrow, Point2D controllingPoint, float controllingAngle, float lineWeight, float masterSizeScale, RenderingContext context)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		GroupShapeBuilder val = null;
		int customPatternFlags = master.CustomPatternFlags;
		if (customPatternFlags == 2 || customPatternFlags == 1026)
		{
			val = Translate(master, context);
			GetMasterPinAndBox(master, out var _, out var _, out var locPinX, out var locPinY, out var _, out var height);
			float num = masterSizeScale;
			if (!RenderUtility.HasFlag(customPatternFlags, 1024) && !GeometryUtility.FZero(height, 1E-06f))
			{
				num *= lineWeight;
				num /= height;
			}
			Matrix9A arrowMasterTransform = GetArrowMasterTransform(controllingPoint, locPinX, locPinY, controllingAngle, num);
			((ShapeBuilder)val).DocumentTransform = Matrix16.Translation(arrowMasterTransform);
		}
		else
		{
			Logger.Current.LogMessageTag(1590788u, LogCategory.RDM, LogTraceLevel.Medium, "The type of the arrow custom pattern master is unsupported.");
		}
		return val;
	}

	internal static GroupShapeBuilder Translate(Master master, RenderingContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		if (master == null)
		{
			return null;
		}
		GroupShapeBuilder val = new GroupShapeBuilder();
		ShapeContainer shapes = master.Shapes;
		for (int i = 0; i < shapes.Count; i = checked(i + 1))
		{
			Shape shape = shapes[i];
			RenderingShape renderingShape = new RenderingShape(shape, null, context);
			renderingShape.Translate(applyTransform: false);
			if (renderingShape.GeneralGsb != null)
			{
				val.Add((ShapeBuilder)(object)renderingShape.GeneralGsb);
			}
		}
		if (val.ShapeCount == 0)
		{
			val = null;
		}
		return val;
	}

	internal static void GetMasterPinAndBox(Master master, out float pinX, out float pinY, out float locPinX, out float locPinY, out float width, out float height)
	{
		if (master == null)
		{
			pinX = (pinY = 0f);
			locPinX = (locPinY = 0f);
			width = (height = 0f);
		}
		ShapeContainer shapes = master.Shapes;
		if (shapes.Count == 1)
		{
			Shape shape = shapes[0];
			XForm xForm = shape.XForm;
			width = (float)xForm.Width;
			height = (float)xForm.Height;
			pinX = (float)xForm.PinX;
			pinY = (float)xForm.PinY;
			locPinX = (float)xForm.LocPinX;
			locPinY = (float)xForm.LocPinY;
		}
		else
		{
			width = (float)master.Properties.Width;
			height = (float)master.Properties.Height;
			pinX = (locPinX = width / 2f);
			pinY = (locPinY = height / 2f);
		}
	}

	internal static List<float> TranslateOutlineMaster(Master outlineMaster, LineFormat lineFormat, RenderingContext context, FigureStyle figureStyle)
	{
		List<float> list = null;
		int customPatternFlags = outlineMaster.CustomPatternFlags;
		if (customPatternFlags == 1 || customPatternFlags == 65)
		{
			bool honorPageScale = RenderUtility.HasFlag(customPatternFlags, 64);
			list = GetOutlineMasterCustomDashes(outlineMaster, context, honorPageScale);
			if (list != null && list.Count > 0)
			{
				SetOutlineMasterFigureStyle(lineFormat, list, context, honorPageScale, figureStyle);
			}
		}
		else
		{
			Logger.Current.LogMessageTag(1590789u, LogCategory.RDM, LogTraceLevel.Medium, "The type of the outline custom pattern master is unsupported. The default outline will be used.");
		}
		return list;
	}

	internal static List<float> GetOutlineMasterCustomDashes(Master outlineMaster, RenderingContext context, bool honorPageScale)
	{
		ShapeContainer shapes = outlineMaster.Shapes;
		List<float> list = null;
		checked
		{
			if (shapes.Count > 0)
			{
				Shape shape = shapes[0];
				int count = shape.Geometries.Count;
				if (count > 0)
				{
					list = new List<float>();
					for (int i = 0; i < count; i++)
					{
						if (list == null)
						{
							break;
						}
						Geometry geometry = shape.Geometries[i];
						DrawCmdList commands = geometry.Commands;
						foreach (DrawCmd item in commands)
						{
							float num = (float)item.X;
							if (honorPageScale)
							{
								num /= context.DrawingScale;
							}
							switch (item.GetTypeCode())
							{
							case DrawCmd.TypeCode.Move:
								list.Add(num);
								continue;
							case DrawCmd.TypeCode.Line:
								list.Add(num);
								continue;
							default:
								Logger.Current.LogMessageTag(1446726u, LogCategory.RDM, LogTraceLevel.Medium, "This custom outline master contains unsupported draw command and will be ignored. The default outline will be used.");
								list = null;
								break;
							}
							break;
						}
					}
				}
			}
			List<float> list2 = null;
			if (list != null)
			{
				int count2 = list.Count;
				if (count2 > 1)
				{
					list.Sort();
					list2 = new List<float>();
					for (int j = 1; j < count2; j++)
					{
						list2.Add(LinePattern.DDASH * (list[j] - list[j - 1]));
					}
				}
			}
			if (list2 == null || list2.Count == 0)
			{
				Logger.Current.LogMessageTag(1590790u, LogCategory.RDM, LogTraceLevel.Medium, "The content of the outline custom pattern master is unsupported and will be ignored. The default outline will be used.");
			}
			return list2;
		}
	}

	internal static void SetOutlineMasterFigureStyle(LineFormat lineFormat, List<float> dashes, RenderingContext context, bool honorPageScale, FigureStyle figureStyle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		LineStyle lineStyle = null;
		try
		{
			lineStyle = new LineStyle();
			lineStyle.Weight = (honorPageScale ? ((float)lineFormat.Weight / context.DrawingScale) : ((float)lineFormat.Weight));
			lineStyle.DashCustom = dashes;
			LinePattern.TranslateMiteringAndCompound(LinePattern.GetMiteringType(lineFormat.LineCap), lineFormat.CompoundType, dash: false, ref lineStyle);
			figureStyle.SetSolidOutline(lineStyle, LinePattern.TranslateLineColor(lineFormat, ref context));
		}
		finally
		{
			if (lineStyle != null)
			{
				lineStyle.Dispose();
			}
		}
	}

	internal static Matrix9A GetMasterTransform(Point2D controllingPoint, float controllingAngle, float masterSizeScale)
	{
		Matrix matrix = Helper.CreateShapeTransformMatrix(controllingPoint.X / masterSizeScale, controllingPoint.Y / masterSizeScale, 0.0, 0.0, controllingAngle, flipX: false, flipY: false);
		matrix.Scaling(masterSizeScale);
		return RenderUtility.GetVisioToSBMatrix() * RenderUtility.Translate(matrix) * RenderUtility.GetSBToVisioMatrix();
	}

	internal static Matrix9A GetArrowMasterTransform(Point2D controllingPoint, float locPinX, float locPinY, float controllingAngle, float masterSizeScale)
	{
		Matrix matrix = Helper.CreateShapeTransformMatrix(controllingPoint.X / masterSizeScale, controllingPoint.Y / masterSizeScale, locPinX, locPinY, controllingAngle, flipX: false, flipY: false);
		matrix.Scaling(masterSizeScale);
		return RenderUtility.GetVisioToSBMatrix() * RenderUtility.Translate(matrix) * RenderUtility.GetSBToVisioMatrix();
	}

	internal static Matrix9A GetFillMasterAdjustmentTransform(float pinX, float pinY, float masterSizeScale)
	{
		float num = (0f - pinX) * masterSizeScale;
		float num2 = pinY * masterSizeScale;
		return Matrix9A.Translation(num, num2);
	}
}
