using System;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Render;

internal abstract class GeoHelper : IDisposable
{
	protected MGeoHelper utilityGeoHelper;

	protected readonly double shapeWidth;

	protected readonly double shapeHeight;

	internal GeoHelper(double shapeWidth, double shapeHeight)
	{
		this.shapeWidth = shapeWidth;
		this.shapeHeight = shapeHeight;
	}

	public void Dispose()
	{
		if (utilityGeoHelper != null)
		{
			Clear();
			utilityGeoHelper.Dispose();
			utilityGeoHelper = null;
		}
	}

	internal void SetTransform(double m00, double m01, double m10, double m11, double t0, double t1)
	{
		utilityGeoHelper.SetTransform(m00, m01, m10, m11, t0, t1);
	}

	internal virtual void Apply()
	{
		throw new InvalidOperationException();
	}

	internal void Clear()
	{
		utilityGeoHelper.Clear();
	}

	internal void Add(DrawCmd cmd)
	{
		double num = cmd.X;
		double num2 = cmd.Y;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		DrawCmd.TypeCode typeCode = cmd.GetTypeCode();
		NurbsCmd nurbsCmd = null;
		switch (typeCode)
		{
		case DrawCmd.TypeCode.RelativeMove:
			num *= shapeWidth;
			num2 *= shapeHeight;
			typeCode = DrawCmd.TypeCode.Move;
			break;
		case DrawCmd.TypeCode.RelativeLine:
			num *= shapeWidth;
			num2 *= shapeHeight;
			typeCode = DrawCmd.TypeCode.Line;
			break;
		case DrawCmd.TypeCode.EllipticalArc:
		{
			EllipticalArcCmd ellipticalArcCmd = (EllipticalArcCmd)cmd;
			num3 = ellipticalArcCmd.ControlX;
			num4 = ellipticalArcCmd.ControlY;
			num5 = ellipticalArcCmd.Angle;
			num6 = ellipticalArcCmd.AxisRatio;
			break;
		}
		case DrawCmd.TypeCode.RelativeEllipticalArc:
		{
			RelativeEllipticalArcCmd relativeEllipticalArcCmd = (RelativeEllipticalArcCmd)cmd;
			num = relativeEllipticalArcCmd.RelativeX * shapeWidth;
			num2 = relativeEllipticalArcCmd.RelativeY * shapeHeight;
			num3 = relativeEllipticalArcCmd.RelativeControlX * shapeWidth;
			num4 = relativeEllipticalArcCmd.RelativeControlY * shapeHeight;
			num5 = relativeEllipticalArcCmd.Angle;
			num6 = relativeEllipticalArcCmd.AxisRatio;
			typeCode = DrawCmd.TypeCode.EllipticalArc;
			break;
		}
		case DrawCmd.TypeCode.Arc:
		{
			ArcCmd arcCmd = (ArcCmd)cmd;
			num3 = arcCmd.Bow;
			break;
		}
		case DrawCmd.TypeCode.Ellipse:
		{
			EllipseCmd ellipseCmd = (EllipseCmd)cmd;
			num3 = ellipseCmd.MajorX;
			num4 = ellipseCmd.MajorY;
			num5 = ellipseCmd.MinorX;
			num6 = ellipseCmd.MinorY;
			break;
		}
		case DrawCmd.TypeCode.RelativeCubicBezier:
		{
			RelativeCubicBezierCmd relativeCubicBezierCmd = (RelativeCubicBezierCmd)cmd;
			num = relativeCubicBezierCmd.RelativeX * shapeWidth;
			num2 = relativeCubicBezierCmd.RelativeY * shapeHeight;
			num3 = relativeCubicBezierCmd.RelativeControl1X * shapeWidth;
			num4 = relativeCubicBezierCmd.RelativeControl1Y * shapeHeight;
			num5 = relativeCubicBezierCmd.RelativeControl2X * shapeWidth;
			num6 = relativeCubicBezierCmd.RelativeControl2Y * shapeHeight;
			break;
		}
		case DrawCmd.TypeCode.RelativeQuadraticBezier:
		{
			RelativeQuadraticBezierCmd relativeQuadraticBezierCmd = (RelativeQuadraticBezierCmd)cmd;
			num = relativeQuadraticBezierCmd.RelativeX * shapeWidth;
			num2 = relativeQuadraticBezierCmd.RelativeY * shapeHeight;
			num3 = relativeQuadraticBezierCmd.RelativeControlX * shapeWidth;
			num4 = relativeQuadraticBezierCmd.RelativeControlY * shapeHeight;
			break;
		}
		case DrawCmd.TypeCode.Nurbs:
			nurbsCmd = cmd as NurbsCmd;
			num3 = nurbsCmd.NurbsKnot;
			num4 = nurbsCmd.NurbsWeight;
			num5 = nurbsCmd.NurbsKnotPrevious;
			num6 = nurbsCmd.NurbsWeightPrevious;
			break;
		case DrawCmd.TypeCode.SplineStart:
		{
			SplineStartCmd splineStartCmd = (SplineStartCmd)cmd;
			num3 = splineStartCmd.SecondSplineKnot;
			num4 = splineStartCmd.FirstSplineKnot;
			num5 = splineStartCmd.LastSplineKnot;
			num6 = splineStartCmd.SplineDegree;
			break;
		}
		case DrawCmd.TypeCode.SplineKnot:
			num3 = ((SplineKnotCmd)cmd).SplineKnot;
			break;
		default:
			Logger.Current.LogMessageTag(1624214u, LogCategory.RDM, LogTraceLevel.Medium, "An unknown geometry type is passed to geo component. Is throwing an exception now.");
			throw new InvalidOperationException();
		case DrawCmd.TypeCode.Move:
		case DrawCmd.TypeCode.Line:
		case DrawCmd.TypeCode.InfiniteLine:
		case DrawCmd.TypeCode.PolyLine:
			break;
		}
		utilityGeoHelper.Add(checked((uint)typeCode), num, num2, num3, num4, num5, num6);
		if (cmd.GetTypeCode() == DrawCmd.TypeCode.Nurbs)
		{
			SetNurbs(nurbsCmd.NurbsData);
		}
		else if (cmd.GetTypeCode() == DrawCmd.TypeCode.PolyLine)
		{
			PolyLineCmd polyLineCmd = cmd as PolyLineCmd;
			SetPolyLine(polyLineCmd.PolyLineData);
		}
	}

	private void SetNurbs(Nurbs nurbsData)
	{
		checked
		{
			utilityGeoHelper.SetNurbsProperties(nurbsData.KnotLast, (uint)nurbsData.Degree, (uint)nurbsData.Weights.Length, nurbsData.XType, nurbsData.YType);
			for (uint num = 0u; num < nurbsData.Weights.Length; num++)
			{
				utilityGeoHelper.SetNurbDataKnot(num, nurbsData.XControlPoints[num], nurbsData.YControlPoints[num], nurbsData.Knots[num], nurbsData.Weights[num]);
			}
		}
	}

	private void SetPolyLine(Polyline polylineData)
	{
		int num = polylineData.XControlPoints.Length;
		checked
		{
			utilityGeoHelper.SetPolyLineProperties((uint)num, polylineData.XType, polylineData.YType);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				utilityGeoHelper.SetPolylineDataPoint(num2, polylineData.XControlPoints[num2], polylineData.YControlPoints[num2]);
			}
		}
	}

	internal void AddDrawCmds(DrawCmdList cmds)
	{
		foreach (DrawCmd cmd in cmds)
		{
			if (cmd != null)
			{
				Add(cmd);
			}
		}
	}

	internal void AddDrawCmds(DrawCmdList cmds, int startIndex, int count)
	{
		checked
		{
			int num = startIndex + count;
			for (int i = startIndex; i < num; i++)
			{
				Add(cmds[i]);
			}
		}
	}

	internal DrawCmdList GetUpdatedDrawCmds()
	{
		int updatedCount = utilityGeoHelper.GetUpdatedCount();
		if (updatedCount <= 0)
		{
			return null;
		}
		DrawCmdList drawCmdList = new DrawCmdList();
		for (int i = 0; i < updatedCount; i = checked(i + 1))
		{
			DrawCmd updatedDrawCmd = GetUpdatedDrawCmd(i);
			if (updatedDrawCmd != null)
			{
				drawCmdList.Add(updatedDrawCmd);
			}
		}
		return drawCmdList;
	}

	internal DrawCmd GetUpdatedDrawCmd(int index)
	{
		uint num = 0u;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		utilityGeoHelper.GetUpdatedItem(index, ref num, ref num2, ref num3, ref num4, ref num5, ref num6, ref num7);
		DrawCmd drawCmd;
		switch ((DrawCmd.TypeCode)checked((int)num))
		{
		case DrawCmd.TypeCode.Move:
			drawCmd = new MoveCmd();
			drawCmd.X = num2;
			drawCmd.Y = num3;
			break;
		case DrawCmd.TypeCode.Line:
			drawCmd = new LineCmd();
			drawCmd.X = num2;
			drawCmd.Y = num3;
			break;
		case DrawCmd.TypeCode.EllipticalArc:
		{
			drawCmd = new EllipticalArcCmd();
			EllipticalArcCmd ellipticalArcCmd = (EllipticalArcCmd)drawCmd;
			ellipticalArcCmd.X = num2;
			ellipticalArcCmd.Y = num3;
			ellipticalArcCmd.ControlX = num4;
			ellipticalArcCmd.ControlY = num5;
			ellipticalArcCmd.Angle = num6;
			ellipticalArcCmd.AxisRatio = num7;
			break;
		}
		case DrawCmd.TypeCode.Arc:
			drawCmd = new ArcCmd();
			drawCmd.X = num2;
			drawCmd.Y = num3;
			((ArcCmd)drawCmd).Bow = num4;
			break;
		case DrawCmd.TypeCode.Ellipse:
		{
			drawCmd = new EllipseCmd();
			EllipseCmd ellipseCmd = (EllipseCmd)drawCmd;
			ellipseCmd.X = num2;
			ellipseCmd.Y = num3;
			ellipseCmd.MajorX = num4;
			ellipseCmd.MajorY = num5;
			ellipseCmd.MinorX = num6;
			ellipseCmd.MinorY = num7;
			break;
		}
		case DrawCmd.TypeCode.InfiniteLine:
			drawCmd = new InfiniteLineCmd();
			drawCmd.X = num2;
			drawCmd.Y = num3;
			break;
		case DrawCmd.TypeCode.RelativeCubicBezier:
		{
			drawCmd = new RelativeCubicBezierCmd();
			RelativeCubicBezierCmd relativeCubicBezierCmd = (RelativeCubicBezierCmd)drawCmd;
			double num10 = (GeometryUtility.FZero((float)shapeWidth, 1E-06f) ? 1.0 : shapeWidth);
			relativeCubicBezierCmd.RelativeX = num2 / num10;
			relativeCubicBezierCmd.RelativeControl1X = num4 / num10;
			relativeCubicBezierCmd.RelativeControl2X = num6 / num10;
			double num11 = (GeometryUtility.FZero((float)shapeHeight, 1E-06f) ? 1.0 : shapeHeight);
			relativeCubicBezierCmd.RelativeY = num3 / num11;
			relativeCubicBezierCmd.RelativeControl1Y = num5 / num11;
			relativeCubicBezierCmd.RelativeControl2Y = num7 / num11;
			break;
		}
		case DrawCmd.TypeCode.RelativeQuadraticBezier:
		{
			drawCmd = new RelativeQuadraticBezierCmd();
			RelativeQuadraticBezierCmd relativeQuadraticBezierCmd = (RelativeQuadraticBezierCmd)drawCmd;
			double num8 = (GeometryUtility.FZero((float)shapeWidth, 1E-06f) ? 1.0 : shapeWidth);
			relativeQuadraticBezierCmd.RelativeX = num2 / num8;
			relativeQuadraticBezierCmd.RelativeControlX = num4 / num8;
			double num9 = (GeometryUtility.FZero((float)shapeHeight, 1E-06f) ? 1.0 : shapeHeight);
			relativeQuadraticBezierCmd.RelativeY = num3 / num9;
			relativeQuadraticBezierCmd.RelativeControlY = num5 / num9;
			break;
		}
		case DrawCmd.TypeCode.PolyLine:
		{
			drawCmd = new PolyLineCmd();
			PolyLineCmd cmd2 = (PolyLineCmd)drawCmd;
			cmd2.X = num2;
			cmd2.Y = num3;
			GetPolylineData(ref cmd2);
			break;
		}
		case DrawCmd.TypeCode.Nurbs:
		{
			drawCmd = new NurbsCmd();
			NurbsCmd cmd = (NurbsCmd)drawCmd;
			cmd.X = num2;
			cmd.Y = num3;
			cmd.NurbsKnot = num4;
			cmd.NurbsWeight = num5;
			cmd.NurbsKnotPrevious = num6;
			cmd.NurbsWeightPrevious = num7;
			GetNurbsData(ref cmd);
			break;
		}
		case DrawCmd.TypeCode.SplineStart:
		{
			drawCmd = new SplineStartCmd();
			SplineStartCmd splineStartCmd = (SplineStartCmd)drawCmd;
			splineStartCmd.X = num2;
			splineStartCmd.Y = num3;
			splineStartCmd.SecondSplineKnot = num4;
			splineStartCmd.FirstSplineKnot = num5;
			splineStartCmd.LastSplineKnot = num6;
			splineStartCmd.SplineDegree = num7;
			break;
		}
		case DrawCmd.TypeCode.SplineKnot:
		{
			drawCmd = new SplineKnotCmd();
			SplineKnotCmd splineKnotCmd = (SplineKnotCmd)drawCmd;
			splineKnotCmd.X = num2;
			splineKnotCmd.Y = num3;
			splineKnotCmd.SplineKnot = num4;
			break;
		}
		default:
			Logger.Current.LogMessageTag(1624215u, LogCategory.RDM, LogTraceLevel.Medium, "An unknown geometry type is returned from geo component. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		return drawCmd;
	}

	internal void GetNurbsData(ref NurbsCmd cmd)
	{
		uint num = 0u;
		double knotLast = 0.0;
		uint num2 = 0u;
		utilityGeoHelper.GetNurbsProperties(ref knotLast, ref num, ref num2);
		double[] array = new double[num2];
		double[] array2 = new double[num2];
		double[] array3 = new double[num2];
		double[] array4 = new double[num2];
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		checked
		{
			for (uint num7 = 0u; num7 < num2; num7++)
			{
				utilityGeoHelper.GetNurbDataKnot(num7, ref num4, ref num5, ref num6, ref num3);
				array[num7] = num4;
				array2[num7] = num5;
				array3[num7] = num6;
				array4[num7] = num3;
			}
			Nurbs nurbsData = new Nurbs(knotLast, (int)num, 1u, 1u, array, array2, array3, array4);
			cmd.NurbsData = nurbsData;
		}
	}

	internal void GetPolylineData(ref PolyLineCmd cmd)
	{
		uint polyLineDataPointCount = utilityGeoHelper.GetPolyLineDataPointCount();
		double[] array = new double[polyLineDataPointCount];
		double[] array2 = new double[polyLineDataPointCount];
		double num = 0.0;
		double num2 = 0.0;
		for (uint num3 = 0u; num3 < polyLineDataPointCount; num3 = checked(num3 + 1))
		{
			utilityGeoHelper.GetPolyLineDataPoint(num3, ref num, ref num2);
			array[num3] = num;
			array2[num3] = num2;
		}
		Polyline polyLineData = new Polyline(1u, 1u, array, array2);
		cmd.PolyLineData = polyLineData;
	}

	internal static DrawCmd Clone(DrawCmd cmdFrom)
	{
		DrawCmd cmdTo;
		switch (cmdFrom.GetTypeCode())
		{
		case DrawCmd.TypeCode.Move:
			cmdTo = new MoveCmd();
			break;
		case DrawCmd.TypeCode.Line:
			cmdTo = new LineCmd();
			break;
		case DrawCmd.TypeCode.EllipticalArc:
			cmdTo = new EllipticalArcCmd();
			break;
		case DrawCmd.TypeCode.Arc:
			cmdTo = new ArcCmd();
			break;
		case DrawCmd.TypeCode.Ellipse:
			cmdTo = new EllipseCmd();
			break;
		case DrawCmd.TypeCode.InfiniteLine:
			cmdTo = new InfiniteLineCmd();
			break;
		case DrawCmd.TypeCode.RelativeCubicBezier:
			cmdTo = new RelativeCubicBezierCmd();
			break;
		case DrawCmd.TypeCode.RelativeQuadraticBezier:
			cmdTo = new RelativeQuadraticBezierCmd();
			break;
		case DrawCmd.TypeCode.SplineStart:
			cmdTo = new SplineStartCmd();
			break;
		case DrawCmd.TypeCode.SplineKnot:
			cmdTo = new SplineKnotCmd();
			break;
		case DrawCmd.TypeCode.Nurbs:
			cmdTo = new NurbsCmd();
			break;
		default:
			Logger.Current.LogMessageTag(1618138u, LogCategory.RDM, LogTraceLevel.Medium, "An unknown geometry type is given to clone. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		Copy(cmdFrom, ref cmdTo);
		return cmdTo;
	}

	internal static void Copy(DrawCmd cmdFrom, ref DrawCmd cmdTo)
	{
		if (cmdFrom.GetTypeCode() == cmdTo.GetTypeCode())
		{
			switch (cmdFrom.GetTypeCode())
			{
			case DrawCmd.TypeCode.Move:
			case DrawCmd.TypeCode.Line:
			case DrawCmd.TypeCode.InfiniteLine:
				cmdTo.X = cmdFrom.X;
				cmdTo.Y = cmdFrom.Y;
				break;
			case DrawCmd.TypeCode.EllipticalArc:
			{
				EllipticalArcCmd ellipticalArcCmd = (EllipticalArcCmd)cmdTo;
				EllipticalArcCmd ellipticalArcCmd2 = (EllipticalArcCmd)cmdFrom;
				ellipticalArcCmd.X = ellipticalArcCmd2.X;
				ellipticalArcCmd.Y = ellipticalArcCmd2.Y;
				ellipticalArcCmd.ControlX = ellipticalArcCmd2.ControlX;
				ellipticalArcCmd.ControlY = ellipticalArcCmd2.ControlY;
				ellipticalArcCmd.Angle = ellipticalArcCmd2.Angle;
				ellipticalArcCmd.AxisRatio = ellipticalArcCmd2.AxisRatio;
				break;
			}
			case DrawCmd.TypeCode.Arc:
			{
				ArcCmd arcCmd = (ArcCmd)cmdTo;
				ArcCmd arcCmd2 = (ArcCmd)cmdFrom;
				arcCmd.X = arcCmd2.X;
				arcCmd.Y = arcCmd2.Y;
				arcCmd.Bow = arcCmd2.Bow;
				break;
			}
			case DrawCmd.TypeCode.Ellipse:
			{
				EllipseCmd ellipseCmd = (EllipseCmd)cmdTo;
				EllipseCmd ellipseCmd2 = (EllipseCmd)cmdFrom;
				ellipseCmd.X = ellipseCmd2.X;
				ellipseCmd.Y = ellipseCmd2.Y;
				ellipseCmd.MajorX = ellipseCmd2.MajorX;
				ellipseCmd.MajorY = ellipseCmd2.MajorY;
				ellipseCmd.MinorX = ellipseCmd2.MinorX;
				ellipseCmd.MinorY = ellipseCmd2.MinorY;
				break;
			}
			case DrawCmd.TypeCode.RelativeCubicBezier:
			{
				RelativeCubicBezierCmd relativeCubicBezierCmd = (RelativeCubicBezierCmd)cmdTo;
				RelativeCubicBezierCmd relativeCubicBezierCmd2 = (RelativeCubicBezierCmd)cmdFrom;
				relativeCubicBezierCmd.RelativeX = relativeCubicBezierCmd2.RelativeX;
				relativeCubicBezierCmd.RelativeY = relativeCubicBezierCmd2.RelativeY;
				relativeCubicBezierCmd.RelativeControl1X = relativeCubicBezierCmd2.RelativeControl1X;
				relativeCubicBezierCmd.RelativeControl1Y = relativeCubicBezierCmd2.RelativeControl1Y;
				relativeCubicBezierCmd.RelativeControl2X = relativeCubicBezierCmd2.RelativeControl2X;
				relativeCubicBezierCmd.RelativeControl2Y = relativeCubicBezierCmd2.RelativeControl2Y;
				break;
			}
			case DrawCmd.TypeCode.RelativeQuadraticBezier:
			{
				RelativeQuadraticBezierCmd relativeQuadraticBezierCmd = (RelativeQuadraticBezierCmd)cmdTo;
				RelativeQuadraticBezierCmd relativeQuadraticBezierCmd2 = (RelativeQuadraticBezierCmd)cmdFrom;
				relativeQuadraticBezierCmd.RelativeX = relativeQuadraticBezierCmd2.RelativeX;
				relativeQuadraticBezierCmd.RelativeY = relativeQuadraticBezierCmd2.RelativeY;
				relativeQuadraticBezierCmd.RelativeControlX = relativeQuadraticBezierCmd2.RelativeControlX;
				relativeQuadraticBezierCmd.RelativeControlY = relativeQuadraticBezierCmd2.RelativeControlY;
				break;
			}
			case DrawCmd.TypeCode.SplineStart:
			{
				SplineStartCmd splineStartCmd = (SplineStartCmd)cmdTo;
				SplineStartCmd splineStartCmd2 = (SplineStartCmd)cmdFrom;
				splineStartCmd.X = splineStartCmd2.X;
				splineStartCmd.Y = splineStartCmd2.Y;
				splineStartCmd.FirstSplineKnot = splineStartCmd2.FirstSplineKnot;
				splineStartCmd.SecondSplineKnot = splineStartCmd2.SecondSplineKnot;
				splineStartCmd.LastSplineKnot = splineStartCmd2.LastSplineKnot;
				splineStartCmd.SplineDegree = splineStartCmd2.SplineDegree;
				break;
			}
			case DrawCmd.TypeCode.SplineKnot:
			{
				SplineKnotCmd splineKnotCmd = (SplineKnotCmd)cmdTo;
				SplineKnotCmd splineKnotCmd2 = (SplineKnotCmd)cmdFrom;
				splineKnotCmd.X = splineKnotCmd2.X;
				splineKnotCmd.Y = splineKnotCmd2.Y;
				splineKnotCmd.SplineKnot = splineKnotCmd2.SplineKnot;
				break;
			}
			case DrawCmd.TypeCode.Nurbs:
			{
				NurbsCmd nurbsCmd = (NurbsCmd)cmdTo;
				NurbsCmd nurbsCmd2 = (NurbsCmd)cmdFrom;
				nurbsCmd.X = nurbsCmd2.X;
				nurbsCmd.Y = nurbsCmd2.Y;
				nurbsCmd.NurbsKnot = nurbsCmd2.NurbsKnot;
				nurbsCmd.NurbsKnotPrevious = nurbsCmd2.NurbsKnotPrevious;
				nurbsCmd.NurbsWeight = nurbsCmd2.NurbsWeight;
				nurbsCmd.NurbsWeightPrevious = nurbsCmd2.NurbsWeightPrevious;
				CopyNurbsData(nurbsCmd2, ref nurbsCmd);
				break;
			}
			default:
				Logger.Current.LogMessageTag(1624217u, LogCategory.RDM, LogTraceLevel.Medium, "An unknown geometry type is given to copy. Is throwing an exception now.");
				throw new InvalidOperationException();
			}
		}
	}

	private static bool CopyNurbsData(NurbsCmd nurbsCmdFrom, ref NurbsCmd nurbsCmd)
	{
		Nurbs nurbsData = nurbsCmdFrom.NurbsData;
		if (nurbsData.XControlPoints == null || nurbsData.YControlPoints == null || nurbsData.Knots == null || nurbsData.Weights == null)
		{
			return false;
		}
		int num = nurbsData.XControlPoints.Length;
		if (num != nurbsData.YControlPoints.Length || num != nurbsData.Knots.Length || num != nurbsData.Weights.Length)
		{
			return false;
		}
		int degree = nurbsData.Degree;
		double knotLast = nurbsData.KnotLast;
		double[] array = new double[num];
		double[] array2 = new double[num];
		double[] array3 = new double[num];
		double[] array4 = new double[num];
		for (uint num2 = 0u; num2 < num; num2 = checked(num2 + 1))
		{
			array[num2] = nurbsData.XControlPoints[num2];
			array2[num2] = nurbsData.YControlPoints[num2];
			array3[num2] = nurbsData.Knots[num2];
			array4[num2] = nurbsData.Weights[num2];
		}
		Nurbs nurbsData2 = new Nurbs(knotLast, degree, nurbsData.XType, nurbsData.YType, array, array2, array3, array4);
		nurbsCmd.NurbsData = nurbsData2;
		return true;
	}
}
