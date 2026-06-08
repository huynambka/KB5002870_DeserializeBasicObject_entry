using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal static class RenderUtility
{
	private const double DefaultLineWeight = 1.0 / 96.0;

	internal const float Opaque = 0f;

	internal const int MaxNumberOfGradientStops = 10;

	private static readonly Color black = new Color(0f, 0f, 0f, 1f);

	private static readonly Color white = new Color(1f, 1f, 1f, 1f);

	private static readonly Rect rect0000 = new Rect(0f, 0f, 0f, 0f);

	private static readonly Rect rect1010 = new Rect(1f, 0f, 1f, 0f);

	private static readonly Rect rect0101 = new Rect(0f, 1f, 0f, 1f);

	private static readonly Rect rect1111 = new Rect(1f, 1f, 1f, 1f);

	private static readonly Rect rect5555 = new Rect(0.5f, 0.5f, 0.5f, 0.5f);

	private static readonly Rect rect5050 = new Rect(0.5f, 0f, 0.5f, 0f);

	private static readonly Rect rect5151 = new Rect(0.5f, 1f, 0.5f, 1f);

	public static readonly Matrix9A VisioSBMatrix = Matrix9A.Scaling(1f, -1f);

	internal static Color Translate(Color color, float transparency)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (color.Equals(Color.Empty))
		{
			return new Color(0f, 0f, 0f, 0f);
		}
		if (transparency < 0f || transparency > 1f)
		{
			transparency = 0f;
		}
		return new Color(color.R, color.G, color.B, 1f - transparency);
	}

	internal static Color GetSBBlack()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return black;
	}

	internal static Color GetSBWhite()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return white;
	}

	internal static Rect GetRect1111()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return rect1111;
	}

	internal static Rect GetRect0000()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return rect0000;
	}

	internal static Rect GetRect0101()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return rect0101;
	}

	internal static Rect GetRect1010()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return rect1010;
	}

	internal static Rect GetRect5555()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return rect5555;
	}

	internal static Rect GetRect5050()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return rect5050;
	}

	internal static Rect GetRect5151()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return rect5151;
	}

	internal static Matrix9A Translate(XForm t)
	{
		Matrix m = Helper.CreateShapeTransformMatrix(t.PinX, t.PinY, t.LocPinX, t.LocPinY, t.Angle, t.FlipX, t.FlipY);
		return Translate(m);
	}

	internal static Matrix9A Translate(Matrix m)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		return new Matrix9A((float)m.M11, (float)m.M21, (float)m.M12, (float)m.M22, (float)m.OffsetX, (float)m.OffsetY);
	}

	internal static Matrix9A TranslatePartial(Matrix16 m)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		return new Matrix9A(m.M00, m.M01, m.M10, m.M11, m.M30, m.M31);
	}

	internal static Matrix9A GetShapeTransform(Shape shape)
	{
		Matrix m = Helper.CreateShapeTransformMatrix(shape);
		return GetVisioToSBMatrix() * Translate(m) * GetSBToVisioMatrix();
	}

	internal static float DegreeToRadian(float num)
	{
		return num * (float)Math.PI / 180f;
	}

	internal static float RadianToDegree(float num)
	{
		return num * 180f / (float)Math.PI;
	}

	internal static WorldCoordinatesRectangle GetWorldCoordinatesRectangle(Rect rect)
	{
		return new WorldCoordinatesRectangle(rect.Left, (double)rect.Top * -1.0, rect.Right, (double)rect.Bottom * -1.0);
	}

	internal static Rect Translate(WorldCoordinatesRectangle worldRectangle)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return new Rect((float)worldRectangle.Left, (float)worldRectangle.Top * -1f, (float)worldRectangle.Right, (float)worldRectangle.Bottom * -1f);
	}

	internal static Matrix9A GetVisioToSBMatrix()
	{
		return VisioSBMatrix;
	}

	internal static Matrix9A GetSBToVisioMatrix()
	{
		return VisioSBMatrix;
	}

	internal static string CleanPath(string path)
	{
		string pattern = "[" + string.Join("", Array.ConvertAll(Path.GetInvalidPathChars(), (char x) => Regex.Escape(x.ToString()))) + "]";
		Regex regex = new Regex(pattern, RegexOptions.Compiled);
		return regex.Replace(path, "");
	}

	internal static string CleanFileName(string fileName)
	{
		string pattern = "[" + string.Join("", Array.ConvertAll(Path.GetInvalidFileNameChars(), (char x) => Regex.Escape(x.ToString()))) + "]";
		Regex regex = new Regex(pattern, RegexOptions.Compiled);
		return regex.Replace(fileName, "");
	}

	internal static void ApplyMatrixToRect(Matrix matrix, ref Rect rect)
	{
		Point point = new Point(rect.Left, rect.Top);
		Point point2 = new Point(rect.Right, rect.Bottom);
		point = matrix.TransformPoint(point);
		point2 = matrix.TransformPoint(point2);
		rect.Left = (float)point.X;
		rect.Right = (float)point2.X;
		rect.Top = (float)point.Y;
		rect.Bottom = (float)point2.Y;
	}

	internal static void ApplyMatrixToPoint2D(Matrix matrix, ref Point2D graphicsPoint)
	{
		Point point = new Point(graphicsPoint.X, graphicsPoint.Y);
		point = matrix.TransformPoint(point);
		graphicsPoint.X = (float)point.X;
		graphicsPoint.Y = (float)point.Y;
	}

	internal static bool HasFlag(int value, int flag)
	{
		return (value & flag) == flag;
	}

	internal static float NormalizeLineWeight(double lineWeight)
	{
		if (lineWeight <= 0.0)
		{
			lineWeight = 1.0 / 96.0;
		}
		return (float)lineWeight;
	}

	internal static bool TranslateStopList(MetaList<GradientStop> stopList, out List<Color> colors, out List<float> positions)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		colors = null;
		positions = null;
		if (stopList == null || stopList.Count == 0)
		{
			return false;
		}
		int num = Math.Min(stopList.Count, 10);
		float num2 = 0f;
		for (int i = 0; i < num; i = checked(i + 1))
		{
			GradientStop gradientStop = stopList[i];
			if (gradientStop != null)
			{
				float num3 = (float)gradientStop.Position;
				if (!(num3 >= num2))
				{
					break;
				}
				if (colors == null)
				{
					colors = new List<Color>();
					positions = new List<float>();
				}
				colors.Add(Translate(gradientStop.Color, (float)gradientStop.ColorTransparency));
				positions.Add(num3);
				num2 = num3;
			}
		}
		return colors != null;
	}

	internal static bool IsRotation3DDefault(Rotation3D rotation3D)
	{
		if (rotation3D.RotationType == 0 && GeometryUtility.FZero(rotation3D.RotationXAngle, 9.999999974752427E-07) && GeometryUtility.FZero(rotation3D.RotationYAngle, 9.999999974752427E-07) && GeometryUtility.FZero(rotation3D.RotationZAngle, 9.999999974752427E-07) && GeometryUtility.FZero(rotation3D.Perspective, 9.999999974752427E-07))
		{
			return GeometryUtility.FZero(rotation3D.DistanceFromGround, 9.999999974752427E-07);
		}
		return false;
	}

	internal static Color TranslateColor(string rgbString, float trasparency)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Color result = default(Color);
		((Color)(ref result))._002Ector(0f, 0f, 0f, 1f);
		if (Color.TryParse(rgbString, out var color))
		{
			float num = color.R / 255;
			float num2 = color.G / 255;
			float num3 = color.B / 255;
			((Color)(ref result))._002Ector(num, num2, num3, trasparency);
		}
		return result;
	}
}
