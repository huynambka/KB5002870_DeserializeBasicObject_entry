using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets.Internal;
using Microsoft.Office.DocumentManagement.VideoSets.Internal.LogUtility;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Security.SandboxLogging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.VideoSets;

internal class VideoThumbnailingUtility
{
	internal struct FILE_ZERO_DATA_INFORMATION
	{
		public long FileOffset;

		public long BeyondFinalZero;
	}

	internal class NativeMethods
	{
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern int DeviceIoControl(SafeHandle handle, uint controlCode, IntPtr inBuffer, int inBufferSize, IntPtr outBuffer, int outBufferSize, ref int bytesReturned, IntPtr overlapped);

		[DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
		public static extern int DeviceIoControl2(SafeHandle handle, uint controlCode, ref FILE_ZERO_DATA_INFORMATION fzdi, int inBufferSize, IntPtr outBuffer, int outBufferSize, ref int bytesReturned, IntPtr overlapped);
	}

	private const string videoThumbnailerConfigLocation = "SharePoint/VideoThumbnailing";

	private const string videoThumbnailerConfigThreadLimit = "MaxThreadsPerAppPool";

	private const string videoThumbnailerConfigVideoTruncationAtStart = "TruncationAtStartLengthBytes";

	private const string videoThumbnailerConfigVideoTruncationFromEnd = "TruncationFromEndLengthBytes";

	private const int megaByteInBytes = 1048576;

	private const string videoThumbnailerConfigMaxWait = "MaxWaitForThumbnailsMilliseconds";

	private const string videoThumbnailerConfigAllowed = "Allowed";

	private const string localOutputFileName = "output.txt";

	private const string localVideoLeafName = "video";

	private const string localThumbnailFileName = "thumbnail.png";

	private const string localMetadataFileName = "metadata.xml";

	private const uint FSCTL_SET_SPARSE = 590020u;

	private const uint FSCTL_SET_ZERO_DATA = 622792u;

	private static object limiterInitLock = new object();

	private static bool limiterInitialized = false;

	private static SemaphoreSlim processLimiter;

	private static int videoThumbnailerThreadLimit = 3;

	private static int lengthOfTruncatedVideoStreamAtStart = 6291456;

	private static int lengthOfTruncatedVideoStreamFromEnd = 1048576;

	private static uint maxTimeToWaitForThumbnailMilliseconds = 3000u;

	private static bool videoThumbnailingAllowed = true;

	private static t GetValue<t>(string key, Hashtable section, t defaultValue)
	{
		t result = defaultValue;
		if (section.ContainsKey(key) && section[key] is string text)
		{
			if (typeof(t) == typeof(int))
			{
				result = (t)(object)int.Parse(text, CultureInfo.CurrentCulture);
			}
			else if (typeof(t) == typeof(uint))
			{
				result = (t)(object)uint.Parse(text, CultureInfo.CurrentCulture);
			}
			else if (typeof(t) == typeof(bool))
			{
				result = (t)(object)bool.Parse(text);
			}
		}
		return result;
	}

	private static void Initialize()
	{
		if (limiterInitialized)
		{
			return;
		}
		lock (limiterInitLock)
		{
			if (!limiterInitialized)
			{
				if (WebConfigurationManager.GetSection("SharePoint/VideoThumbnailing") is Hashtable section)
				{
					videoThumbnailerThreadLimit = GetValue("MaxThreadsPerAppPool", section, videoThumbnailerThreadLimit);
					lengthOfTruncatedVideoStreamAtStart = GetValue("TruncationAtStartLengthBytes", section, lengthOfTruncatedVideoStreamAtStart);
					lengthOfTruncatedVideoStreamFromEnd = GetValue("TruncationFromEndLengthBytes", section, lengthOfTruncatedVideoStreamFromEnd);
					maxTimeToWaitForThumbnailMilliseconds = GetValue("MaxWaitForThumbnailsMilliseconds", section, maxTimeToWaitForThumbnailMilliseconds);
					videoThumbnailingAllowed = GetValue("Allowed", section, videoThumbnailingAllowed);
				}
				if (processLimiter == null && videoThumbnailerThreadLimit > 0)
				{
					processLimiter = new SemaphoreSlim(videoThumbnailerThreadLimit);
				}
				limiterInitialized = true;
			}
		}
	}

	private static void EnterLimiter()
	{
		if (!limiterInitialized)
		{
			Initialize();
		}
		if (processLimiter != null)
		{
			processLimiter.Wait();
		}
	}

	private static void ExitLimiter()
	{
		if (processLimiter != null)
		{
			processLimiter.Release();
		}
	}

	private static string GetExtension(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			int num = s.LastIndexOf('.');
			if (num > 0)
			{
				return s.Substring(num);
			}
		}
		return s;
	}

	private static bool isThumbnailingEnabled(SPContentType videoSetCT)
	{
		bool result = false;
		if (videoSetCT != null)
		{
			VideoSetTemplate videoSetTemplate = new VideoSetTemplate(videoSetCT);
			result = videoSetTemplate.AllowExtractPreview;
		}
		return result;
	}

	private static void copyVideoToTempFolder(string localFileName, SPFile video)
	{
		using Stream stream = video.OpenBinaryStream();
		using FileStream fileStream = new FileStream(localFileName, FileMode.OpenOrCreate);
		int num = ((lengthOfTruncatedVideoStreamAtStart > lengthOfTruncatedVideoStreamFromEnd) ? lengthOfTruncatedVideoStreamAtStart : lengthOfTruncatedVideoStreamFromEnd);
		bool flag = stream.Length > lengthOfTruncatedVideoStreamAtStart && stream.Length <= lengthOfTruncatedVideoStreamAtStart + lengthOfTruncatedVideoStreamFromEnd;
		if (flag)
		{
			num = (int)stream.Length;
		}
		using BinaryReader binaryReader = new BinaryReader(stream);
		byte[] buffer = new byte[num];
		binaryReader.Read(buffer, 0, flag ? num : lengthOfTruncatedVideoStreamAtStart);
		using BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		bool flag2 = stream.Length > lengthOfTruncatedVideoStreamAtStart + lengthOfTruncatedVideoStreamFromEnd;
		int bytesReturned = 0;
		if (flag2)
		{
			ULS.SendTraceTag(528645u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Using NTFS sparse files to extract only first {0} and last {1} MB from {2} which is {3} MB", (double)lengthOfTruncatedVideoStreamAtStart / 1048576.0, (double)lengthOfTruncatedVideoStreamFromEnd / 1048576.0, video.Name, (double)stream.Length / 1048576.0);
			NativeMethods.DeviceIoControl(fileStream.SafeFileHandle, 590020u, IntPtr.Zero, 0, IntPtr.Zero, 0, ref bytesReturned, IntPtr.Zero);
		}
		binaryWriter.Write(buffer);
		if (flag2)
		{
			FILE_ZERO_DATA_INFORMATION fzdi = new FILE_ZERO_DATA_INFORMATION
			{
				FileOffset = lengthOfTruncatedVideoStreamAtStart,
				BeyondFinalZero = stream.Length - lengthOfTruncatedVideoStreamFromEnd
			};
			stream.Seek(fzdi.BeyondFinalZero, SeekOrigin.Begin);
			binaryReader.Read(buffer, 0, lengthOfTruncatedVideoStreamFromEnd);
			NativeMethods.DeviceIoControl2(fileStream.SafeFileHandle, 622792u, ref fzdi, Marshal.SizeOf((object)fzdi), IntPtr.Zero, 0, ref bytesReturned, IntPtr.Zero);
			fileStream.Seek(fzdi.BeyondFinalZero, SeekOrigin.Begin);
			fileStream.Write(buffer, 0, lengthOfTruncatedVideoStreamFromEnd);
		}
	}

	private static bool uploadThumbnail(VideoSet videoSet, SPFile video, string localThumbnailName)
	{
		bool result = false;
		SPFolder val = null;
		try
		{
			val = video.ParentFolder.SubFolders["Preview Images"];
		}
		catch (ArgumentException)
		{
			val = video.ParentFolder;
			ULS.SendTraceTag(295360u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Video Ingestion: {0} folder not found in {1}. Will attempt to upload thumbnail to root folder.", "Preview Images", val.ServerRelativeUrl);
		}
		string text = UrlUtility.EnsureTrailingSlash(val.ServerRelativeUrl) + video.Name.Replace(".", "_") + ".png";
		try
		{
			using FileStream fileStream = new FileStream(localThumbnailName, FileMode.Open);
			SPFile val2 = videoSet.ParentList.ParentWeb.GetFile(text);
			if (val2.Exists)
			{
				val2.SaveBinary((Stream)fileStream);
			}
			else
			{
				val2 = val.Files.Add(text, (Stream)fileStream);
			}
			val2.Update();
			CommonUtility.SetItemNoCrawl(val2.Item, value: true, updateItem: true);
			CommonUtility.CheckInFile(val2);
			string urlFieldValue = CommonUtilities.GetUrlFieldValue(videoSet.Item, SPBuiltInFieldId.AlternateThumbnailUrl);
			if (string.IsNullOrWhiteSpace(urlFieldValue) || !string.Equals(val2.ServerRelativeUrl, urlFieldValue, StringComparison.OrdinalIgnoreCase))
			{
				CommonUtilities.SetUrlFieldValue(videoSet.Item, SPBuiltInFieldId.AlternateThumbnailUrl, val2.ServerRelativeUrl);
				result = true;
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(120967u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "no thumbnail produced");
		}
		return result;
	}

	private static bool setVideoRenditionMetadata(SPListItem video, VideoMetadata vm, bool isDefaultLabelSet)
	{
		bool flag = false;
		if (vm != null && video != null)
		{
			flag |= updateVideoStringField(video, SPBuiltInFieldId.Title, vm.Title);
			flag |= setVideoDuration(video, vm);
			if (vm.IsAvailable(MetadataId.Bitrate) && ((SPItem)video).Fields.Contains(FieldId.VideoRenditionBitRate))
			{
				flag |= updateVideoUnsignedIntegerField(video, FieldId.VideoRenditionBitRate, vm.Bitrate);
				if (((SPItem)video).Fields.Contains(FieldId.VideoRenditionLabel))
				{
					bool flag2 = string.IsNullOrWhiteSpace(video[FieldId.VideoRenditionLabel] as string) || isDefaultLabelSet;
					flag = flag || flag2;
					if (flag2)
					{
						uint num = vm.Bitrate / 8192;
						video[FieldId.VideoRenditionLabel] = string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.VideoSet_Rendition_DefaultLabel, CultureInfo.CurrentUICulture), new object[1] { num.ToString(CultureInfo.InvariantCulture) });
					}
				}
			}
			flag |= setVideoDimensions(video, vm);
		}
		return flag;
	}

	private static bool setVideoDimensions(SPListItem item, VideoMetadata vm)
	{
		bool flag = false;
		if (vm != null && item != null)
		{
			flag |= setVideoDimension(item, vm, MetadataId.Width);
			flag |= setVideoDimension(item, vm, MetadataId.Height);
		}
		return flag;
	}

	private static bool setVideoDimension(SPListItem item, VideoMetadata vm, MetadataId dimension)
	{
		if (vm == null || item == null || (dimension != MetadataId.Height && dimension != MetadataId.Width) || !vm.IsAvailable(dimension))
		{
			return false;
		}
		bool flag = dimension == MetadataId.Width;
		Guid fieldId = (flag ? DlcFieldIds.VideoFrameWidth : DlcFieldIds.VideoFrameHeight);
		uint newValue = (flag ? vm.Width : vm.Height);
		return updateVideoUnsignedIntegerField(item, fieldId, newValue);
	}

	private static bool updateVideoUnsignedIntegerField<T>(SPListItem item, Guid fieldId, T newValue)
	{
		Type typeFromHandle = typeof(T);
		if (item == null || !((SPItem)item).Fields.Contains(fieldId) || (typeFromHandle != typeof(uint) && typeFromHandle != typeof(ulong)))
		{
			return false;
		}
		bool flag = true;
		object obj = item[fieldId];
		bool flag2 = typeFromHandle == typeof(uint);
		if (obj != null && obj.GetType() == typeof(int))
		{
			try
			{
				flag = ((!flag2) ? (Convert.ToUInt64(newValue) != Convert.ToUInt64(obj)) : (Convert.ToUInt32(newValue) != Convert.ToUInt32(obj)));
			}
			catch (OverflowException)
			{
			}
		}
		if (flag)
		{
			item[fieldId] = newValue;
		}
		return flag;
	}

	private static bool updateVideoStringField(SPListItem item, Guid fieldId, string newValue)
	{
		if (item == null || !((SPItem)item).Fields.Contains(fieldId))
		{
			return false;
		}
		bool flag = true;
		string text = item[fieldId] as string;
		flag = (!string.IsNullOrWhiteSpace(text) || !string.IsNullOrWhiteSpace(newValue)) && string.Equals(text, newValue, StringComparison.InvariantCulture);
		if (flag)
		{
			item[fieldId] = newValue;
		}
		return flag;
	}

	private static bool setVideoSetMetadata(VideoSet videoSet, VideoMetadata vm)
	{
		bool flag = false;
		if (videoSet != null)
		{
			flag |= setVideoDimensions(videoSet.Item, vm);
			flag |= setVideoDuration(videoSet.Item, vm);
		}
		return flag;
	}

	private static bool setVideoDuration(SPListItem videoItem, VideoMetadata vm)
	{
		bool flag = vm?.IsAvailable(MetadataId.Duration) ?? false;
		if (flag)
		{
			flag = updateVideoUnsignedIntegerField(videoItem, DlcFieldIds.VideoLengthInSeconds, vm.Duration);
		}
		return flag;
	}

	private static VideoMetadata getVideoMetadata(string localMetaName)
	{
		VideoMetadata videoMetadata = new VideoMetadata();
		try
		{
			using FileStream input = new FileStream(localMetaName, FileMode.Open);
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			videoMetadata.ReadMetadata(xmlTextReader);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(120968u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "no metadata file produced by thumbnailer");
			videoMetadata = null;
		}
		return videoMetadata;
	}

	private static void processThumbnailerLog(string localLogName)
	{
		try
		{
			using StreamReader streamReader = new StreamReader(localLogName);
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				ULS.SendTraceTag(120969u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "thumbnailer output:" + text);
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(120970u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "no log file produced by thumbnailer");
		}
	}

	internal static void ExtractThumbnailAndMetadata(VideoSet videoSet)
	{
		ExtractThumbnailAndMetadata(videoSet, null);
	}

	internal static void ExtractMetadata(SPListItem videoRendition)
	{
		ExtractThumbnailAndMetadata(null, videoRendition);
	}

	private static void ExtractThumbnailAndMetadata(VideoSet videoSet, SPListItem video)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		bool updateRequired = false;
		if (!CanExtractThumbnailAndMetadata(videoSet, ref video, out var url, out var extractMetadataOnly, out var isDefaultLabelSet, ref updateRequired))
		{
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		SPMonitoredScope val = new SPMonitoredScope("VideoThumbnailing", maxTimeToWaitForThumbnailMilliseconds + 1000, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
		try
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Expected O, but got Unknown
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Expected O, but got Unknown
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_008f: Expected O, but got Unknown
				try
				{
					EnterLimiter();
					Sandbox.Log = (ILog)(object)new SandboxLog();
					SandboxConfig val2 = new SandboxConfig();
					val2.TimeLimitInMsec = maxTimeToWaitForThumbnailMilliseconds;
					Sandbox val3 = new Sandbox(val2);
					try
					{
						string text = val3.TempFolder + "\\";
						string text2 = text + "video" + GetExtension(url);
						string text3 = text + "thumbnail.png";
						string text4 = text + "output.txt";
						string text5 = text + "metadata.xml";
						copyVideoToTempFolder(text2, video.File);
						SandboxedProcessArgs val4 = new SandboxedProcessArgs();
						val4.ExeName = SPUtility.GetCurrentGenericSetupPath("bin\\VideoThumbnailer.exe");
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\" \"{1}\" \"{2}\" {3}", text2, text5, text4, extractMetadataOnly ? string.Empty : string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { text3 }));
						val4.ExeCommandLine = stringBuilder.ToString();
						val3.CreateSandboxedProcess(val4);
						val3.ResumeProcess();
						val3.RunningProcess.WaitForExit();
						ULS.SendTraceTag(120975u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "thumbnail process exit code: {0}", val3.RunningProcess.ExitCode);
						VideoMetadata videoMetadata = getVideoMetadata(text5);
						if (videoSet != null)
						{
							if (!extractMetadataOnly)
							{
								updateRequired |= uploadThumbnail(videoSet, video.File, text3);
							}
							updateRequired |= setVideoSetMetadata(videoSet, videoMetadata);
						}
						updateRequired |= setVideoRenditionMetadata(video, videoMetadata, isDefaultLabelSet);
						processThumbnailerLog(text4);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				catch (Win32Exception ex)
				{
					if (ex.ErrorCode == -2147467259)
					{
						ULS.SendTraceTag(591633u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Unable to run the thumbnail process due to insufficient priveleges.");
					}
					else
					{
						ULS.SendExceptionTag(591634u, ULSCat.msoulscat_DLC_DM, ex);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(120976u, ULSCat.msoulscat_DLC_DM, ex2);
					throw;
				}
				finally
				{
					try
					{
						if (updateRequired)
						{
							SaveRendition(video, !extractMetadataOnly);
						}
					}
					finally
					{
						ExitLimiter();
					}
				}
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		DateTime utcNow2 = DateTime.UtcNow;
		TimeSpan timeSpan = utcNow2 - utcNow;
		ULS.SendTraceTag(120977u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "thumbnail generation for {0} finished in {1} milliseconds", url, timeSpan.TotalMilliseconds);
	}

	private static bool CanExtractThumbnailAndMetadata(VideoSet videoSet, ref SPListItem video, out string url, out bool extractMetadataOnly, out bool isDefaultLabelSet, ref bool updateRequired)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		if (videoSet == null && video == null)
		{
			throw new ArgumentException("At least one of videoSet or video must be specified.");
		}
		isDefaultLabelSet = false;
		url = ((videoSet != null) ? videoSet.DefaultEncoding : video.Url);
		Initialize();
		extractMetadataOnly = videoSet == null;
		if (videoSet != null)
		{
			video = videoSet.ParentList.ParentWeb.GetListItem(videoSet.DefaultEncoding);
		}
		SPContentTypeId contentTypeId = video.ContentTypeId;
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.Video))
		{
			video[SPBuiltInFieldId.ContentTypeId] = ContentTypeId.Video;
			_ = updateRequired;
			updateRequired = true;
		}
		if (((SPItem)video).Fields.Contains(FieldId.VideoRenditionLabel) && string.IsNullOrWhiteSpace(video[FieldId.VideoRenditionLabel] as string))
		{
			video[FieldId.VideoRenditionLabel] = video.Name;
			isDefaultLabelSet = true;
			_ = updateRequired;
			updateRequired = true;
		}
		if (!videoThumbnailingAllowed)
		{
			ULS.SendTraceTag(120971u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Video Ingestion: thumbnailing disallowed");
			if (updateRequired)
			{
				SaveRendition(video, !extractMetadataOnly);
			}
			return false;
		}
		if (!extractMetadataOnly && (!((SPItem)video).Fields.Contains(SPBuiltInFieldId.AlternateThumbnailUrl) || !string.IsNullOrEmpty(video[SPBuiltInFieldId.AlternateThumbnailUrl] as string)))
		{
			ULS.SendTraceTag(120972u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Video Ingestion: video rendition has no thumbnail column or thumbnail is already set");
			if (updateRequired)
			{
				SaveRendition(video, !extractMetadataOnly);
			}
			return false;
		}
		SPContentType val = ((videoSet != null) ? videoSet.ContentType : video.File.ParentFolder.Item.ContentType);
		if (!isThumbnailingEnabled(val))
		{
			ULS.SendTraceTag(120973u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Video Ingestion: thumbnailing not turned on the content type with ID {0}", (val != null) ? ((object)val.Id/*cast due to .constrained prefix*/).ToString() : string.Empty);
			if (updateRequired)
			{
				SaveRendition(video, !extractMetadataOnly);
			}
			return false;
		}
		return true;
	}

	private static void SaveRendition(SPListItem video, bool checkInAndApprove)
	{
		CommonUtility.SetItemNoCrawl(video, value: true, updateItem: false);
		((SPItem)video).Update();
		if (checkInAndApprove)
		{
			CommonUtility.CheckInFile(video.File);
		}
	}
}
