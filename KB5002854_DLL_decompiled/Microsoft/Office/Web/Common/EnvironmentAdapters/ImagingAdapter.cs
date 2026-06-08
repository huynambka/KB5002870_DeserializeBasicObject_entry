using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.ServiceDefinitions;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class ImagingAdapter : IImagingAdapter, IDisposable
{
	private class RemoteImagingAdapter : RemoteServiceAdapterBase<IImagingService>, IImagingAdapter
	{
		private static int MaxRetries => Config.GetValue("ImageServiceMaxRetries", 60);

		public RemoteImagingAdapter()
			: base((LogCategory)699)
		{
		}

		public ProcessImageInfo ProcessImage(Stream imageStream, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, string logId)
		{
			Log.TraceTag(816009u, (LogCategory)699, Log.Level.Info, "ImageAdapter.ProcessImage [imageStream.Length:{0}, maxDefaultDimension:{1}, maxWebFriendlyDimension:{2}, logId:{3}]", imageStream.Length, maxDefaultDimension, maxWebFriendlyDimension, logId);
			using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)137, isSuccessfulDefault: false);
			ProcessImageInfo processImageInfo = RemoteCall((IImagingService imageService) => imageService.ProcessImage(Imaging.ConvertStreamToByteArray(imageStream), maxDefaultDimension, maxWebFriendlyDimension, adjustOrientation, new RemoteCorrelationData(), logId), MaxRetries);
			perfMeasurementScoper.PerfMeasurement.SetLogExtras(processImageInfo != null, imageStream.Length, logId);
			return processImageInfo;
		}

		public ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, string logId)
		{
			if (Log.ShouldTrace((LogCategory)699, Log.Level.Info))
			{
				string traceMessage = ((croppingRectangle == null) ? string.Format(CultureInfo.InvariantCulture, "ImageAdapter.GetValidatedImage(byte[] [length: {0}], CroppingRectangle = null, LogId = {1})", new object[2] { imageBytes.Length, logId }) : string.Format(CultureInfo.InvariantCulture, "ImageAdapter.GetValidatedImage(byte[] [length: {0}], CroppingRectangle [t:{1} r:{2} b:{3} l:{4}], LogId = {5})", imageBytes.Length, croppingRectangle.Top, croppingRectangle.Right, croppingRectangle.Bottom, croppingRectangle.Left, logId));
				Log.TraceTag(816010u, (LogCategory)699, Log.Level.Info, traceMessage);
			}
			using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)197, isSuccessfulDefault: false);
			ValidatedImageInfo validatedImageInfo = RemoteCall((IImagingService imageService) => imageService.GetValidatedImage(imageBytes, croppingRectangle, new RemoteCorrelationData(), logId), MaxRetries);
			perfMeasurementScoper.SetLogInfo(validatedImageInfo != null, imageBytes.Length, logId);
			return validatedImageInfo;
		}

		public byte[] TransformImage(Stream inStream, uint resizeWidth, uint resizeHeight, string format, string logId)
		{
			Log.TraceTag(2101378u, (LogCategory)699, Log.Level.Info, "ImageAdapter.TransformImage [inStream.Length:{0}, resizeWidth:{1}, resizeHeight:{2}, format:{3}, logId:{4}]", inStream.Length, resizeWidth, resizeHeight, format, logId);
			using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)190, isSuccessfulDefault: false);
			byte[] imageBytes = Imaging.ConvertStreamToByteArray(inStream);
			byte[] array = RemoteCall((IImagingService imageService) => imageService.TransformImage(imageBytes, resizeWidth, resizeHeight, format, new RemoteCorrelationData(), logId), MaxRetries);
			perfMeasurementScoper.SetLogInfo(array != null, imageBytes.Length, logId);
			return array;
		}
	}

	private RemoteImagingAdapter _remoteAdapter;

	private RemoteImagingAdapter RemoteAdapter
	{
		get
		{
			if (_remoteAdapter == null)
			{
				_remoteAdapter = new RemoteImagingAdapter();
			}
			return _remoteAdapter;
		}
	}

	public ProcessImageInfo ProcessImage(Stream imageStream, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, string logId)
	{
		return RemoteAdapter.ProcessImage(imageStream, maxDefaultDimension, maxWebFriendlyDimension, adjustOrientation, logId);
	}

	public ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, string logId)
	{
		return RemoteAdapter.GetValidatedImage(imageBytes, croppingRectangle, logId);
	}

	public byte[] TransformImage(Stream inStream, uint resizeWidth, uint resizeHeight, string format, string logId)
	{
		return RemoteAdapter.TransformImage(inStream, resizeWidth, resizeHeight, format, logId);
	}

	public void Dispose()
	{
		if (_remoteAdapter != null)
		{
			_remoteAdapter.Dispose();
			_remoteAdapter = null;
		}
		GC.SuppressFinalize(this);
	}
}
