using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class ImagingAPI_Internal
{
	public const string SuccessfulProbeLogId = "HealthCheckPass";

	public const string FailingProbeLogId = "HealthCheckFail";

	private static readonly ImagingServiceHeuristics _heuristics = new ImagingServiceHeuristics();

	private static BitmapDecoder LoadImage(Stream imageStream, string logId)
	{
		if (imageStream.CanSeek)
		{
			imageStream.Seek(0L, SeekOrigin.Begin);
		}
		try
		{
			return BitmapDecoder.Create(imageStream, BitmapCreateOptions.None, BitmapCacheOption.None);
		}
		catch (FileFormatException ex)
		{
			Log.TraceTag(1664248885u, (LogCategory)699, Log.Level.Warning, "[LogId: {0}] File format exception occurred loading an image: {1}", logId, ex);
		}
		catch (NotSupportedException ex2)
		{
			Log.TraceTag(1664248886u, (LogCategory)699, (logId == "HealthCheckFail") ? Log.Level.Info : Log.Level.Warning, "[LogId: {0}] Not supported exception occurred loading an image: {1}", logId, ex2);
		}
		catch (Exception ex3)
		{
			Log.TraceTag(1702443368u, (LogCategory)699, Log.Level.Error, "[LogId: {0}] Unexpected exception occurred loading an image: {1}", logId, ex3);
			if (ExceptionUtils.IsFatalException(ex3))
			{
				throw;
			}
		}
		return null;
	}

	private static Stream SaveFileToStream(BitmapSource bitmapSource, BitmapEncoder encoder)
	{
		Stream stream = new MemoryStream();
		encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
		encoder.Save(stream);
		return stream;
	}

	private static double GetScaleFactor(int width, int height, double maxDimension)
	{
		double result = 1.0;
		if (width >= height && (double)width > maxDimension)
		{
			result = maxDimension / (double)width;
		}
		else if ((double)height > maxDimension)
		{
			result = maxDimension / (double)height;
		}
		return result;
	}

	private static void GetScaledDimensions(int origWidth, int origHeight, double maxDefaultDimension, out int width, out int height)
	{
		double scaleFactor = GetScaleFactor(origWidth, origHeight, maxDefaultDimension);
		checked
		{
			if (scaleFactor < 1.0)
			{
				width = (int)Math.Round((double)origWidth * scaleFactor);
				height = (int)Math.Round((double)origHeight * scaleFactor);
			}
			else
			{
				width = origWidth;
				height = origHeight;
			}
		}
	}

	private static bool GetResizedBitmap(double maxWebFriendlyDimension, ref BitmapSource bitmapSource)
	{
		int pixelWidth = bitmapSource.PixelWidth;
		int pixelHeight = bitmapSource.PixelHeight;
		double scaleFactor = GetScaleFactor(pixelWidth, pixelHeight, maxWebFriendlyDimension);
		if (scaleFactor < 1.0)
		{
			ScaleTransform newTransform = new ScaleTransform(scaleFactor, scaleFactor);
			TransformedBitmap transformedBitmap = new TransformedBitmap(bitmapSource, newTransform);
			bitmapSource = transformedBitmap;
			return true;
		}
		return false;
	}

	private static bool GetRotatedBitmap(ref BitmapSource bitmapSource)
	{
		ushort num = 0;
		if (bitmapSource.Metadata is BitmapMetadata bitmapMetadata && bitmapMetadata.ContainsQuery("/app1/ifd/exif:{uint=274}"))
		{
			object query = bitmapMetadata.GetQuery("/app1/ifd/exif:{uint=274}");
			if (query != null)
			{
				num = (ushort)query;
			}
		}
		if (num == 3 || num == 6 || num == 8)
		{
			int num2 = 0;
			switch (num)
			{
			case 3:
				num2 = 180;
				break;
			case 6:
				num2 = 90;
				break;
			case 8:
				num2 = 270;
				break;
			}
			RotateTransform newTransform = new RotateTransform(num2);
			TransformedBitmap transformedBitmap = new TransformedBitmap(bitmapSource, newTransform);
			bitmapSource = transformedBitmap;
			return true;
		}
		return false;
	}

	private static bool NeedsReEncoding(Type decoderType, string logId)
	{
		if (decoderType == typeof(PngBitmapDecoder) || decoderType == typeof(GifBitmapDecoder) || decoderType == typeof(JpegBitmapDecoder))
		{
			return false;
		}
		return true;
	}

	private static BitmapEncoder GetEncoder(Type decoderType, string logId)
	{
		if (decoderType == typeof(PngBitmapDecoder))
		{
			return new PngBitmapEncoder();
		}
		if (decoderType == typeof(GifBitmapDecoder))
		{
			return new GifBitmapEncoder();
		}
		return new JpegBitmapEncoder();
	}

	private static string GetContentType(Type decoderType, string logId)
	{
		if (decoderType == typeof(JpegBitmapDecoder) || decoderType == typeof(JpegBitmapEncoder))
		{
			return "image/jpeg";
		}
		if (decoderType == typeof(PngBitmapDecoder) || decoderType == typeof(PngBitmapEncoder))
		{
			return "image/png";
		}
		if (decoderType == typeof(GifBitmapDecoder) || decoderType == typeof(GifBitmapEncoder))
		{
			return "image/gif";
		}
		if (decoderType == typeof(BmpBitmapDecoder))
		{
			return "image/bmp";
		}
		if (decoderType == typeof(TiffBitmapDecoder))
		{
			return "image/tif";
		}
		Log.TraceTag(1664248929u, (LogCategory)699, Log.Level.Info, "[LogId: {0}] Unknown content type for image: {1}", logId, decoderType.ToString());
		return string.Empty;
	}

	private static ValidatedImageInfo GetValidatedImage(BitmapDecoder decoder, CroppingRectangle croppingRectangle, string logId)
	{
		if (decoder == null || decoder.Frames.Count == 0 || decoder.Frames[0] == null)
		{
			Log.TraceTag(1664248934u, (LogCategory)699, Log.Level.Info, "[LogId: {0}] Failed to load image while validating it.", logId);
			return null;
		}
		Type type = decoder.GetType();
		BitmapSource bitmapSource = decoder.Frames[0];
		return GetValidatedImage(type, bitmapSource, croppingRectangle, logId);
	}

	private static ValidatedImageInfo GetValidatedImage(Type decoderType, BitmapSource bitmapSource, CroppingRectangle croppingRectangle, string logId)
	{
		if (decoderType == typeof(WmpBitmapDecoder))
		{
			return null;
		}
		BitmapEncoder encoder = GetEncoder(decoderType, logId);
		string contentType = GetContentType(encoder.GetType(), logId);
		if (string.IsNullOrEmpty(contentType))
		{
			return null;
		}
		Log.TraceTag(24736720u, (LogCategory)699, Log.Level.Info, "[LogId: {0}] Content type: {1}", logId, contentType);
		try
		{
			bitmapSource = new TransformedBitmap(bitmapSource, new ScaleTransform(1.0, 1.0));
			if (croppingRectangle != null)
			{
				Log.TraceTag(1718368624u, (LogCategory)708, Log.Level.Verbose, "[LogId: {0}] Cropping Rectangle: T:{1}, L:{2}, B:{3}, R:{4}", logId, croppingRectangle.Top, croppingRectangle.Left, croppingRectangle.Bottom, croppingRectangle.Right);
				Int32Rect croppedBitmapRectangle = GetCroppedBitmapRectangle(bitmapSource, croppingRectangle);
				Log.TraceTag(1718368625u, (LogCategory)708, Log.Level.Verbose, "[LogId: {0}] Int32Rect Cropping Rectangle: X:{1}, Y:{2}, W:{3}, H:{4}", logId, croppedBitmapRectangle.X, croppedBitmapRectangle.Y, croppedBitmapRectangle.Width, croppedBitmapRectangle.Height);
				bitmapSource = new CroppedBitmap(bitmapSource, croppedBitmapRectangle);
			}
			uint num = checked((uint)(bitmapSource.PixelHeight * bitmapSource.PixelWidth));
			Log.TraceTag(16798545u, (LogCategory)708, Log.Level.Info, "[LogId: {0}] ValidatedImageInfo: [PixelHeight: {1}][PixelWidth: {2}][TotalPixelCount: {3}]", logId, bitmapSource.PixelHeight, bitmapSource.PixelWidth, num);
			if (Config.GetValue("ImageServicePixelCountValidationIsEnabled", defaultValue: true) && num >= Config.GetValue("ImageServiceMaximumPixelCount", 100000000u))
			{
				Log.TraceTag(16798546u, (LogCategory)708, Log.Level.Warning, "[LogId: {0}] ValidatedImageInfo- Image has too many pixels: [PixelHeight: {1}][PixelWidth: {2}][TotalPixelCount: {3}]", logId, bitmapSource.PixelHeight, bitmapSource.PixelWidth, num);
				return null;
			}
			using Stream stream = SaveFileToStream(bitmapSource, encoder);
			return new ValidatedImageInfo
			{
				ContentType = contentType,
				PixelHeight = bitmapSource.PixelHeight,
				PixelWidth = bitmapSource.PixelWidth,
				ValidatedImage = Imaging.ConvertStreamToByteArray(stream)
			};
		}
		catch (Exception ex)
		{
			Log.TraceTag(1664444983u, (LogCategory)699, Log.Level.Warning, "[LogId: {0}] Exception thrown saving validated image: {1}", logId, ex);
			return null;
		}
	}

	private static Int32Rect GetCroppedBitmapRectangle(BitmapSource bitmapSource, CroppingRectangle croppingRectangle)
	{
		double num = bitmapSource.PixelWidth;
		double num2 = bitmapSource.PixelHeight;
		double num3 = num2 * (1.0 - (double)croppingRectangle.Bottom / 100000.0);
		double num4 = num * (double)croppingRectangle.Left / 100000.0;
		double num5 = num * (1.0 - (double)croppingRectangle.Right / 100000.0);
		double num6 = num2 * (double)croppingRectangle.Top / 100000.0;
		double num7 = num5 - num4;
		double num8 = num3 - num6;
		return checked(new Int32Rect((int)num4, (int)num6, (int)num7, (int)num8));
	}

	public static ProcessImageInfo ProcessImage(Stream imageStream, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, string logId)
	{
		bool flag = false;
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)138, isSuccessfulDefault: false);
		logId = EnsureLogId(logId, "ProcessImage");
		bool flag2 = false;
		ThreadPriority priority = Thread.CurrentThread.Priority;
		Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
		try
		{
			Log.TraceTag(5906453u, (LogCategory)699, Log.Level.Info, "ProcessImage: Begin. [LogId: {0}] [MaxDefaultDimension: {1}] [MaxWebFriendlyDimension: {2}] [AdjustOrientation: {3}]", logId, maxDefaultDimension, maxWebFriendlyDimension, adjustOrientation);
			_heuristics.Record(ImagingServiceOperation.ProcessImage, ImagingServiceEvent.Start, logId);
			InjectSleep();
			BitmapDecoder bitmapDecoder = LoadImage(imageStream, logId);
			if (bitmapDecoder == null || bitmapDecoder.Frames.Count == 0 || bitmapDecoder.Frames[0] == null)
			{
				Log.TraceTag(1664248930u, (LogCategory)699, Log.Level.Info, "[LogId: {0}] Failed to load the image in WIC.", logId);
				return null;
			}
			BitmapSource bitmapSource = bitmapDecoder.Frames[0];
			Type type = bitmapDecoder.GetType();
			ProcessImageInfo processImageInfo = new ProcessImageInfo();
			if (adjustOrientation)
			{
				bool rotatedBitmap = GetRotatedBitmap(ref bitmapSource);
				Log.TraceTag(2967361u, (LogCategory)699, Log.Level.Verbose, "[LogId: {0}] Checked if we need to correct for EXIF orientation. Rotated? {1}", logId, rotatedBitmap);
				if (rotatedBitmap)
				{
					BitmapEncoder encoder = GetEncoder(type, logId);
					using Stream stream = SaveFileToStream(bitmapSource, encoder);
					processImageInfo.ImageToSave = Imaging.ConvertStreamToByteArray(stream);
				}
			}
			ValidatedImageInfo validatedImage = GetValidatedImage(type, bitmapSource, null, logId);
			if (validatedImage == null)
			{
				Log.TraceTag(1664444984u, (LogCategory)699, Log.Level.Info, "[LogId: {0}] Image failed validation in ProcessImage.", logId);
				return null;
			}
			processImageInfo.ValidatedImageInfo = validatedImage;
			processImageInfo.OriginalImageInfo.PixelWidth = bitmapSource.PixelWidth;
			processImageInfo.OriginalImageInfo.PixelHeight = bitmapSource.PixelHeight;
			bool resizedBitmap = GetResizedBitmap(maxWebFriendlyDimension, ref bitmapSource);
			GetScaledDimensions(processImageInfo.OriginalImageInfo.PixelWidth, processImageInfo.OriginalImageInfo.PixelHeight, maxDefaultDimension, out var width, out var height);
			processImageInfo.ResizedImageInfo.PixelWidth = width;
			processImageInfo.ResizedImageInfo.PixelHeight = height;
			processImageInfo.OriginalImageInfo.ContentType = GetContentType(type, logId);
			Log.TraceTag(1664248931u, (LogCategory)699, Log.Level.Verbose, "[LogId: {0}] Original image content type: {1}. Original image dimensions: {2}x{3}; ImageNode dimensions {4}x{5}.", logId, processImageInfo.OriginalImageInfo.ContentType, processImageInfo.OriginalImageInfo.PixelWidth, processImageInfo.OriginalImageInfo.PixelHeight, processImageInfo.ResizedImageInfo.PixelWidth, processImageInfo.ResizedImageInfo.PixelHeight);
			flag2 = resizedBitmap || NeedsReEncoding(type, logId);
			if (flag2)
			{
				BitmapEncoder encoder2 = GetEncoder(type, logId);
				processImageInfo.ResizedImageInfo.ContentType = GetContentType(encoder2.GetType(), logId);
				Log.TraceTag(1664248932u, (LogCategory)699, Log.Level.Verbose, "[LogId: {0}] Saving web-friendly image ({1}). Dimensions: {2}x{3}. Encoding: {4}", logId, resizedBitmap ? "resized" : "NOT resized", bitmapSource.PixelWidth, bitmapSource.PixelHeight, processImageInfo.ResizedImageInfo.ContentType);
				Stream stream2 = SaveFileToStream(bitmapSource, encoder2);
				stream2.Seek(0L, SeekOrigin.Begin);
				processImageInfo.ResizedImage = new byte[stream2.Length];
				stream2.Read(processImageInfo.ResizedImage, 0, checked((int)stream2.Length));
			}
			else
			{
				Log.TraceTag(1664248933u, (LogCategory)699, Log.Level.Verbose, "[LogId: {0}] No web-friendly image was generated.", logId);
			}
			flag = true;
			return processImageInfo;
		}
		finally
		{
			perfMeasurementScoper.SetLogInfo(flag, string.Format(CultureInfo.InvariantCulture, "[LogId: {0}] [HasWebFriendlyStream: {1}]", new object[2] { logId, flag2 }));
			_heuristics.Record(ImagingServiceOperation.ProcessImage, flag ? ImagingServiceEvent.FinishSuccess : ImagingServiceEvent.FinishFailure, logId);
			Thread.CurrentThread.Priority = priority;
			Dispatcher.CurrentDispatcher.InvokeShutdown();
		}
	}

	public static ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, string logId)
	{
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)198, isSuccessfulDefault: false);
		logId = EnsureLogId(logId, "GetValidatedImage");
		ThreadPriority priority = Thread.CurrentThread.Priority;
		Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
		bool flag = false;
		try
		{
			Log.TraceTag(1664444985u, (LogCategory)699, Log.Level.Info, "Validating image. [ImageBytes.Length: {0}] [LogId: {1}]", imageBytes.Length, logId);
			_heuristics.Record(ImagingServiceOperation.GetValidatedImage, ImagingServiceEvent.Start, logId);
			InjectSleep();
			using MemoryStream imageStream = new MemoryStream(imageBytes);
			ValidatedImageInfo validatedImage = GetValidatedImage(LoadImage(imageStream, logId), croppingRectangle, logId);
			flag = validatedImage != null;
			return validatedImage;
		}
		finally
		{
			perfMeasurementScoper.SetLogInfo(flag, string.Format(CultureInfo.InvariantCulture, "[LogId: {0}]", new object[1] { logId }));
			_heuristics.Record(ImagingServiceOperation.GetValidatedImage, flag ? ImagingServiceEvent.FinishSuccess : ImagingServiceEvent.FinishFailure, logId);
			Thread.CurrentThread.Priority = priority;
			Dispatcher.CurrentDispatcher.InvokeShutdown();
		}
	}

	public static byte[] TransformImage(Stream inStream, uint resizeWidth, uint resizeHeight, string format, string logId)
	{
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)191, isSuccessfulDefault: false);
		logId = EnsureLogId(logId, "TransformImage");
		ThreadPriority priority = Thread.CurrentThread.Priority;
		Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
		bool flag = false;
		try
		{
			Log.TraceTag(1731473456u, (LogCategory)712, Log.Level.Info, "Transforming image. [ResizeWidth: {0}]] [ResizeHeight: {1}] [Format: {2}] [LogId: {3}]", resizeWidth, resizeHeight, format, logId);
			_heuristics.Record(ImagingServiceOperation.TransformImage, ImagingServiceEvent.Start, logId);
			InjectSleep();
			BitmapDecoder bitmapDecoder = LoadImage(inStream, logId);
			if (bitmapDecoder == null || bitmapDecoder.Frames[0] == null)
			{
				Log.TraceTag(1718379568u, (LogCategory)712, Log.Level.Info, "[LogId: {0}] Failed to load the image in WIC.", logId);
				return null;
			}
			BitmapFrame bitmapFrame = bitmapDecoder.Frames[0];
			int pixelWidth = bitmapFrame.PixelWidth;
			int pixelHeight = bitmapFrame.PixelHeight;
			double scaleX = (double)resizeWidth / (double)pixelWidth;
			double scaleY = (double)resizeHeight / (double)pixelHeight;
			BitmapFrame item = BitmapFrame.Create(new TransformedBitmap(bitmapFrame, new ScaleTransform(scaleX, scaleY)));
			BitmapEncoder bitmapEncoder = ((!string.Equals(format, "png", StringComparison.OrdinalIgnoreCase)) ? ((BitmapEncoder)new JpegBitmapEncoder()) : ((BitmapEncoder)new PngBitmapEncoder()));
			bitmapEncoder.Frames.Add(item);
			using MemoryStream memoryStream = new MemoryStream();
			bitmapEncoder.Save(memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			byte[] array = new byte[memoryStream.Length];
			memoryStream.Read(array, 0, checked((int)memoryStream.Length));
			flag = true;
			return array;
		}
		finally
		{
			perfMeasurementScoper.SetLogInfo(flag, string.Format(CultureInfo.InvariantCulture, "[LogId: {0}]", new object[1] { logId }));
			_heuristics.Record(ImagingServiceOperation.TransformImage, flag ? ImagingServiceEvent.FinishSuccess : ImagingServiceEvent.FinishFailure, logId);
			Thread.CurrentThread.Priority = priority;
			Dispatcher.CurrentDispatcher.InvokeShutdown();
		}
	}

	private static void InjectSleep()
	{
		BehaviorInjectionUtils.InjectSleep("ImagingServiceInjectSleepRate", "ImagingServiceInjectSleepInSec", TimeType.Seconds);
	}

	private static string EnsureLogId(string logId, [CallerMemberName] string caller = null)
	{
		if (string.IsNullOrWhiteSpace(logId))
		{
			logId = Guid.NewGuid().ToString("D");
			Log.TraceTag(36488390u, (LogCategory)699, Log.Level.Verbose, "{0}: No logId provided generating one. [LogId: {1}]", caller, logId);
		}
		return logId;
	}
}
