using System;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

public sealed class DpiCommon
{
	public const float DEFAULT = 96f;

	public const float DEFAULT_2X = 192f;

	private static bool? isHighDpiScreen;

	public static bool IsHighDpiScreen
	{
		get
		{
			if (isHighDpiScreen.HasValue)
			{
				return isHighDpiScreen.Value;
			}
			return false;
		}
	}

	private static Tuple<float, float> DetectDPI(Control control)
	{
		Tuple<float, float> result = new Tuple<float, float>(96f, 96f);
		if (control == null)
		{
			using Graphics graphics = Graphics.FromHwnd(IntPtr.Zero);
			result = new Tuple<float, float>(graphics.DpiX, graphics.DpiY);
		}
		else
		{
			using Graphics graphics2 = control.CreateGraphics();
			result = new Tuple<float, float>(graphics2.DpiX, graphics2.DpiY);
		}
		return result;
	}

	public static bool IsHighDpi(Control control)
	{
		return DetectDPI(control).Item1 >= 192f;
	}

	public static bool IsHighDpi(Control control, out double scaleFactor)
	{
		float item = DetectDPI(control).Item1;
		scaleFactor = item / 96f;
		return item >= 192f;
	}

	public static double GetScaleFactor(Control currentControl)
	{
		if (IsHighDpi(currentControl, out var scaleFactor))
		{
			return scaleFactor;
		}
		return 1.0;
	}

	public static void ComputeClientDpi(Control control)
	{
		isHighDpiScreen = IsHighDpi(control);
	}
}
