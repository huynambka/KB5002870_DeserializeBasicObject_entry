using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Calculation;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal class RenderingForeignObject : RObject
{
	internal struct ImageProcessInfo
	{
		public double Gamma;

		public double Sharpen;

		public double DeNoise;

		public double Blur;

		public double Brightness;

		public double Contrast;

		public ImageProcessInfo(ImageProperties imageProps)
		{
			Gamma = imageProps.Gamma;
			Sharpen = imageProps.Sharpen;
			DeNoise = imageProps.Denoise;
			Blur = imageProps.Blur;
			Brightness = imageProps.Brightness;
			Contrast = imageProps.Contrast;
		}

		public bool ShouldPreprocessBitmap()
		{
			if (!(Sharpen >= 9.999999717180685E-10) && !(DeNoise >= 9.999999717180685E-10) && !(Blur >= 9.999999717180685E-10) && !(Math.Abs(Gamma - 1.0) >= 9.999999717180685E-10) && !(Math.Abs(Brightness - 0.5) >= 9.999999717180685E-10))
			{
				return Math.Abs(Contrast - 0.5) >= 9.999999717180685E-10;
			}
			return true;
		}
	}

	private const double GammaDefaultValue = 1.0;

	private const double ContrastBrightnessDefaultValue = 0.5;

	private Shape shape;

	private GroupShapeBuilder foreignObjectGsb;

	private RenderingContext context;

	private Rect boundsNoEffects;

	internal GroupShapeBuilder ForeignObjectGsb => foreignObjectGsb;

	internal Rect BoundsNoEffects => boundsNoEffects;

	internal RenderingForeignObject(Shape shape, RenderingContext context)
	{
		this.shape = shape;
		this.context = context;
	}

	internal Path GetClippingPath(ForeignProperties foreignProps)
	{
		string clippingPath = foreignProps.ClippingPath;
		if (!string.IsNullOrEmpty(clippingPath))
		{
			EntryContext entryContext = new EntryContext(shape, PositionTreePath.Empty, ContextFlag.RenderContext);
			Formula formula = Formula.Parse(clippingPath, entryContext);
			if (formula != null)
			{
				if (formula.Evaluate(entryContext) is CellRefToken { OwnerPropertyRef: { TreePath: var treePath } })
				{
					if (Helper.IsGeometrySection(treePath))
					{
						int index = treePath[0].Index;
						if (index >= 0 && index < shape.Geometries.Count)
						{
							Geometry geometry = shape.Geometries[index];
							if (geometry != null)
							{
								RenderingPath renderingPath = new RenderingPath(context);
								return renderingPath.GetGeometryPath(shape, geometry);
							}
						}
					}
				}
				else
				{
					Logger.Current.LogMessageTag(1454984u, LogCategory.RDM, LogTraceLevel.Medium, "Failed to get a CellRefToken from clipPathFormula");
				}
			}
		}
		return null;
	}

	internal void Translate()
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Expected O, but got Unknown
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Expected O, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Expected O, but got Unknown
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected O, but got Unknown
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		XForm xForm = shape.XForm;
		if (Entry.IsMissingValue(xForm))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Shape {0} of page {1} in document {2} doesn't have valid XForm property", new object[3]
			{
				shape.ID,
				shape.Page.ID,
				shape.OwnerDocument.Info.Url
			});
			throw new InvalidOperationException(message);
		}
		ForeignProperties foreignProperties = shape.ForeignProperties;
		bool flag = !Entry.IsMissingValue(foreignProperties);
		float num = (float)xForm.Width;
		float num2 = (float)xForm.Height;
		float num3 = (flag ? ((float)foreignProperties.ImageWidth) : num);
		float num4 = (flag ? ((float)foreignProperties.ImageHeight) : num2);
		if (num3 < 1E-06f || num4 < 1E-06f)
		{
			return;
		}
		float num5 = (flag ? ((float)foreignProperties.ImageOffsetX) : 0f);
		float num6 = (flag ? ((float)foreignProperties.ImageOffsetY) : 0f);
		float num7 = (flag ? Math.Min(num2, num6 + num4) : num2);
		float num8 = (flag ? Math.Min(num, num5 + num3) : num);
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(Math.Max(0f, num5), num7, num8, Math.Max(0f, num6));
		if (val.Left >= val.Right || val.Top <= val.Bottom)
		{
			return;
		}
		Path val2 = GetClippingPath(foreignProperties);
		if (val2 == null)
		{
			Rect val3 = default(Rect);
			((Rect)(ref val3))._002Ector(Math.Min(val.Left, val.Right), Math.Min(val.Top, val.Bottom), Math.Max(val.Left, val.Right), Math.Max(val.Top, val.Bottom));
			val2 = new Path(val3);
		}
		Image image = GetImage(shape);
		try
		{
			if (image == null)
			{
				Logger.Current.LogMessageTag(1437698u, LogCategory.RDM, LogTraceLevel.Medium, "Cannot get image in shape {0} of page {1} in document {2}", shape.ID, shape.Page.ID, shape.OwnerDocument.Info.Url);
				return;
			}
			float num9;
			float num10;
			if (GeometryUtility.FZero(((Rect)(ref val)).Width, 1E-06f))
			{
				num9 = 1f;
				num10 = 0f;
			}
			else
			{
				num9 = num3 / ((Rect)(ref val)).Width;
				num10 = (num5 - val.Left) / ((Rect)(ref val)).Width;
			}
			float num11;
			float num12;
			if (GeometryUtility.FZero(((Rect)(ref val)).Height, 1E-06f))
			{
				num11 = 1f;
				num12 = 0f;
			}
			else
			{
				num11 = num4 / (0f - ((Rect)(ref val)).Height);
				num12 = (val.Bottom - num6) / (0f - ((Rect)(ref val)).Height);
			}
			float num13 = ((shape.ForeignData.Type == ForeignDataType.Bitmap) ? ((float)shape.ImageProperties.Transparency) : 0f);
			FigureImageOptions val4 = default(FigureImageOptions);
			((FigureImageOptions)(ref val4))._002Ector(true, new Point2D(num9, num11), (Alignment)7, new Point2D(num10, num12), (WrapMode)4, 1f - num13);
			FigureStyle val5 = new FigureStyle();
			val5.SetImageFill(image, val4);
			val5.SetNoOutline();
			PathPrimitive val6 = new PathPrimitive(val2);
			((FigurePrimitive)val6).LayoutTransform = RenderUtility.GetVisioToSBMatrix();
			FigureShapeBuilder val7 = new FigureShapeBuilder((FigurePrimitive)(object)val6, val5);
			if (foreignObjectGsb == null)
			{
				foreignObjectGsb = new GroupShapeBuilder();
			}
			foreignObjectGsb.Add((ShapeBuilder)(object)val7);
		}
		finally
		{
			((IDisposable)image)?.Dispose();
		}
		if (shape.Gradient.FillGradientEnabled || context.NeedReflectionBounds)
		{
			boundsNoEffects = ((ShapeBuilder)foreignObjectGsb).Bounds;
		}
		SetEffects(shape, context, foreignObjectGsb);
		bounds = ((ShapeBuilder)foreignObjectGsb).Bounds;
	}

	private static bool ShouldPreprocessBitmap(ImageProperties imageProps, out ImageProcessInfo processInfo)
	{
		if (Entry.IsMissingValue(imageProps))
		{
			processInfo = default(ImageProcessInfo);
			return false;
		}
		processInfo = new ImageProcessInfo(imageProps);
		return processInfo.ShouldPreprocessBitmap();
	}

	private static Image GetImage(Shape shape)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		Image val = null;
		using (MemoryStream memoryStream = new MemoryStream(shape.ForeignData.DataStream))
		{
			if (shape.ForeignData.IsMetaFile)
			{
				Metafile metafile = new Metafile(memoryStream);
				IntPtr henhmetafile = metafile.GetHenhmetafile();
				val = new Image(henhmetafile);
			}
			else
			{
				if (shape.ForeignData.Type != ForeignDataType.Bitmap)
				{
					Logger.Current.LogMessageTag(1437700u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered unknown foreign data type. {0}. Is throwing an exception now.", shape.ForeignData.Type);
					throw new InvalidOperationException(null);
				}
				ImageProperties imageProperties = shape.ImageProperties;
				ImageProcessInfo processInfo;
				bool shouldPreprocess = ShouldPreprocessBitmap(imageProperties, out processInfo);
				val = CreateBitmapImageFromPixelArray(memoryStream, processInfo, shouldPreprocess);
				if (val == null)
				{
					memoryStream.Seek(0L, SeekOrigin.Begin);
					val = new Image((Stream)memoryStream);
				}
			}
		}
		return val;
	}

	private static void SetEffects(Shape shape, RenderingContext context, GroupShapeBuilder gsb)
	{
		RenderingEffects renderingEffects = new RenderingEffects(shape, context);
		renderingEffects.Apply3DFormat(gsb);
		renderingEffects.SetSoftEdges();
		if (renderingEffects.EffectParams != null)
		{
			((ShapeBuilder)gsb).EffectParams = renderingEffects.EffectParams;
		}
	}

	private static bool TryTranslatePixelFormat(PixelFormat pixelFormat, out GelPixelFormat gelPixelFormat)
	{
		gelPixelFormat = (GelPixelFormat)2498570;
		bool result = true;
		switch (pixelFormat)
		{
		case PixelFormat.Format24bppRgb:
			gelPixelFormat = (GelPixelFormat)137224;
			break;
		case PixelFormat.Format32bppRgb:
		case PixelFormat.Format32bppArgb:
			gelPixelFormat = (GelPixelFormat)2498570;
			break;
		case PixelFormat.Format32bppPArgb:
			gelPixelFormat = (GelPixelFormat)925707;
			break;
		default:
			result = false;
			Logger.Current.LogMessageTag(1437702u, LogCategory.RDM, LogTraceLevel.Medium, "Unsupported GEL iamge pixel format");
			break;
		}
		return result;
	}

	private static Image CreateBitmapImageFromPixelArray(MemoryStream stream, ImageProcessInfo processInfo, bool shouldPreprocess)
	{
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		Image val = null;
		using Bitmap bitmap = new Bitmap(stream);
		if (!TryTranslatePixelFormat(bitmap.PixelFormat, out var gelPixelFormat))
		{
			return null;
		}
		Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
		BitmapData bitmapData = bitmap.LockBits(rect, ImageLockMode.ReadWrite, bitmap.PixelFormat);
		IntPtr scan = bitmapData.Scan0;
		if (shouldPreprocess)
		{
			ImageProcess val2 = new ImageProcess(scan, bitmapData.Width, bitmapData.Height, bitmapData.Stride, gelPixelFormat);
			try
			{
				if (processInfo.DeNoise >= 9.999999717180685E-10 && !val2.DeNoise(processInfo.DeNoise * 100.0))
				{
					Logger.Current.LogMessageTag(1437703u, LogCategory.RDM, LogTraceLevel.Medium, "Image DeNoise failed");
				}
				if (processInfo.Blur >= 9.999999717180685E-10 && !val2.Blur(processInfo.Blur * 100.0))
				{
					Logger.Current.LogMessageTag(1437704u, LogCategory.RDM, LogTraceLevel.Medium, "Image blurring failed");
				}
				if (processInfo.Sharpen >= 9.999999717180685E-10 && !val2.Sharpen(processInfo.Sharpen * 100.0))
				{
					Logger.Current.LogMessageTag(1437705u, LogCategory.RDM, LogTraceLevel.Medium, "Image sharpening failed");
				}
				if ((Math.Abs(processInfo.Brightness - 0.5) >= 9.999999717180685E-10 || Math.Abs(processInfo.Contrast - 0.5) >= 9.999999717180685E-10) && !val2.AdjustBrightnessAndContrast(processInfo.Brightness * 100.0, processInfo.Contrast * 100.0))
				{
					Logger.Current.LogMessageTag(1437706u, LogCategory.RDM, LogTraceLevel.Medium, "Image brightness or contrast adjustment failed");
				}
				if (Math.Abs(processInfo.Gamma - 1.0) > 9.999999717180685E-10 && !val2.AdjustGamma(processInfo.Gamma))
				{
					Logger.Current.LogMessageTag(1437707u, LogCategory.RDM, LogTraceLevel.Medium, "Image gamma adjustment failed");
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		Point2D val3 = default(Point2D);
		((Point2D)(ref val3))._002Ector(bitmap.HorizontalResolution, bitmap.VerticalResolution);
		val = checked(new Image(scan, (uint)bitmapData.Width, (uint)bitmapData.Height, bitmapData.Stride, gelPixelFormat, val3));
		bitmap.UnlockBits(bitmapData);
		return val;
	}
}
