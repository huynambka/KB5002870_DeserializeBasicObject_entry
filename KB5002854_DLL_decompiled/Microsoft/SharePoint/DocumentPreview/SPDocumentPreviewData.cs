using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

public sealed class SPDocumentPreviewData : IDisposable
{
	private const string ULSPrefix = "SPDocumentPreviewData::";

	private const string SPFilePropertySystemPrefix = "vti_";

	private const string SPFilePropertyCommonPrefix = "DocVizPreviewMetadata_";

	private const string SPFilePropertyCount = "DocVizPreviewMetadata_Count";

	internal const string SPFileDatePictureTaken = "vti_exif_DatePictureTaken";

	private readonly List<SPDocumentPreviewDataEntry> entries;

	internal static string SPFilePropertyPreviewMetadataCount => GetFilePropertyNamePreviewMetadataCount(noSystemPrefix: false);

	internal IList<SPDocumentPreviewDataEntry> Entries => entries;

	internal static string GetFilePropertyNamePreviewMetadataCount(bool noSystemPrefix)
	{
		if (!noSystemPrefix)
		{
			return "vti_DocVizPreviewMetadata_Count";
		}
		return "DocVizPreviewMetadata_Count";
	}

	internal static string GetFilePropertyNamePreviewMetadata(int imageIndex, bool noSystemPrefix)
	{
		if (!noSystemPrefix)
		{
			return "vti_DocVizPreviewMetadata_" + imageIndex;
		}
		return "DocVizPreviewMetadata_" + imageIndex;
	}

	internal static Stream CreateDocumentPreviewStream(SPDocumentPreviewData data, out string previewMetadataPropertyValue)
	{
		previewMetadataPropertyValue = GetMetadataToken(data);
		SPChunkedStream sPChunkedStream = new SPChunkedStream((int)data.EstimateSize());
		using (BinaryWriter writer = new BinaryWriter(sPChunkedStream, Encoding.UTF8, leaveOpen: true))
		{
			data.Serialize(writer);
		}
		sPChunkedStream.Position = 0L;
		return sPChunkedStream;
	}

	public static Stream CreateDocumentPreviewStream(Stream previewStream, string mimeType, int height, int width, PreviewImageSource source, out string previewMetadataPropertyValue)
	{
		using SPDocumentPreviewData data = CreateDocumentPreviewData(previewStream, mimeType, height, width, source);
		return CreateDocumentPreviewStream(data, out previewMetadataPropertyValue);
	}

	public static Dictionary<object, object> CreatePreviewMetadataProperties(int? previewImageCount, params KeyValuePair<int, string>[] propertyValues)
	{
		Dictionary<object, object> dictionary = new Dictionary<object, object>();
		if (previewImageCount.HasValue)
		{
			dictionary[SPFilePropertyPreviewMetadataCount] = previewImageCount.Value;
		}
		for (int i = 0; i < propertyValues.Length; i++)
		{
			KeyValuePair<int, string> keyValuePair = propertyValues[i];
			dictionary[GetFilePropertyNamePreviewMetadata(keyValuePair.Key, noSystemPrefix: false)] = keyValuePair.Value;
		}
		return dictionary;
	}

	internal static SPDocumentPreviewData CreateDocumentPreviewData(Stream previewStream, string mimeType, int height, int width, PreviewImageSource source)
	{
		if (previewStream == null)
		{
			throw new ArgumentNullException("previewStream");
		}
		if (!previewStream.CanRead || !previewStream.CanSeek)
		{
			throw new ArgumentException("previewStream");
		}
		try
		{
			Image.FromStream(previewStream);
		}
		finally
		{
			previewStream.Position = 0L;
		}
		SPDocumentPreviewDataEntry sPDocumentPreviewDataEntry = new SPDocumentPreviewDataEntry(mimeType, width, height, previewStream, source);
		SPDocumentPreviewDataEntry[] array = new SPDocumentPreviewDataEntry[1] { sPDocumentPreviewDataEntry };
		return new SPDocumentPreviewData(array);
	}

	public static Stream ParseDocumentPreviewStream(Stream documentPreviewDataStream, out string mimeType, out int height, out int width, out PreviewImageSource source)
	{
		if (documentPreviewDataStream == null)
		{
			throw new ArgumentNullException("documentPreviewDataStream");
		}
		if (documentPreviewDataStream.Length == 0)
		{
			mimeType = string.Empty;
			height = (width = -1);
			source = PreviewImageSource.ImageSourceUnknown;
			return null;
		}
		SPChunkedStream sPChunkedStream = new SPChunkedStream();
		using BinaryReader reader = new BinaryReader(documentPreviewDataStream, Encoding.UTF8, leaveOpen: true);
		using SPDocumentPreviewData sPDocumentPreviewData = new SPDocumentPreviewData(reader);
		SPDocumentPreviewDataEntry sPDocumentPreviewDataEntry = ((sPDocumentPreviewData.Entries.Count > 0) ? sPDocumentPreviewData.Entries[0] : null);
		if (sPDocumentPreviewDataEntry != null)
		{
			mimeType = sPDocumentPreviewDataEntry.MimeType;
			height = sPDocumentPreviewDataEntry.Height;
			width = sPDocumentPreviewDataEntry.Width;
			source = sPDocumentPreviewDataEntry.Source;
			sPDocumentPreviewDataEntry.WritePreviewBytes(sPChunkedStream);
			sPChunkedStream.Position = 0L;
			return sPChunkedStream;
		}
		mimeType = string.Empty;
		height = (width = -1);
		source = PreviewImageSource.ImageSourceUnknown;
		return null;
	}

	public static Stream GetPreviewImageStream(SPFile file, out string mimeType, out int height, out int width, out PreviewImageSource source)
	{
		using Stream stream = file.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"));
		if (stream != null && stream.Length > 0)
		{
			return ParseDocumentPreviewStream(stream, out mimeType, out height, out width, out source);
		}
		mimeType = string.Empty;
		height = (width = -1);
		source = PreviewImageSource.ImageSourceUnknown;
		return null;
	}

	internal static SPDocumentPreviewDataEntry GetPreviewEntry(SPDocumentPreviewData persistentPreviewData, bool? needSmallImage)
	{
		if (persistentPreviewData.Entries.Count == 0)
		{
			ULS.SendTraceTag(5837252u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewData::No preview entries");
			return null;
		}
		if (!needSmallImage.HasValue)
		{
			return persistentPreviewData.Entries[0];
		}
		ULS.SendTraceTag(5837253u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewData::Need small image:{0}, entries:{1}", needSmallImage, persistentPreviewData.Entries.Count);
		int num = -1;
		int index = -1;
		for (int i = 0; i < persistentPreviewData.Entries.Count; i++)
		{
			SPDocumentPreviewDataEntry sPDocumentPreviewDataEntry = persistentPreviewData.Entries[i];
			if (num < 0 || (needSmallImage.Value && sPDocumentPreviewDataEntry.Width < num) || (!needSmallImage.Value && sPDocumentPreviewDataEntry.Width > num))
			{
				num = sPDocumentPreviewDataEntry.Width;
				index = i;
			}
		}
		return persistentPreviewData.Entries[index];
	}

	internal SPDocumentPreviewData(params SPDocumentPreviewDataEntry[] entries)
	{
		this.entries = new List<SPDocumentPreviewDataEntry>(entries);
	}

	internal SPDocumentPreviewData(BinaryReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		entries = new List<SPDocumentPreviewDataEntry>();
		try
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				entries.Add(new SPDocumentPreviewDataEntry(reader));
			}
		}
		catch (EndOfStreamException ex)
		{
			ULS.SendTraceTag(5248857u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewData::Parsing the preview stream failed. ex:{0}", ex);
			throw new InvalidDataException("Was not able to parse the stream.", ex);
		}
	}

	internal void Serialize(BinaryWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.Write(entries.Count);
		foreach (SPDocumentPreviewDataEntry entry in entries)
		{
			entry.Serialize(writer);
		}
	}

	internal long EstimateSize()
	{
		return entries.Sum((SPDocumentPreviewDataEntry entry) => entry.PreviewByteLength + 64) + 8;
	}

	public void Dispose()
	{
		foreach (SPDocumentPreviewDataEntry entry in entries)
		{
			entry.Dispose();
		}
	}

	internal static string GetMetadataToken(params SPDocumentPreviewData[] documentPreviewData)
	{
		StringBuilder stringBuilder = new StringBuilder(documentPreviewData.Length * 12);
		foreach (SPDocumentPreviewData sPDocumentPreviewData in documentPreviewData)
		{
			foreach (SPDocumentPreviewDataEntry entry in sPDocumentPreviewData.Entries)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('y');
				}
				stringBuilder.Append(PreviewImageMetadataInfo.GetHashAsBase64String(entry.Width, entry.Height, entry.Source));
			}
		}
		return stringBuilder.ToString();
	}

	internal static string GetMetadataTokenFromFileProperties(SPFile file, out PreviewImageMetadataInfo[] previewImageMetadata, bool noSystemPrefix)
	{
		Hashtable properties = file.Properties;
		object obj = properties[GetFilePropertyNamePreviewMetadataCount(noSystemPrefix)];
		if (obj == null)
		{
			previewImageMetadata = new PreviewImageMetadataInfo[0];
			return null;
		}
		int num = Convert.ToInt32(obj);
		if (num == 0)
		{
			previewImageMetadata = new PreviewImageMetadataInfo[1] { PreviewImageMetadataInfo.NoPreviewMetadata };
			return PreviewImageMetadataInfo.GetNoPreviewMetadataToken();
		}
		StringBuilder stringBuilder = new StringBuilder(num * 12);
		for (int i = 0; i < num; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('y');
			}
			string text = properties[GetFilePropertyNamePreviewMetadata(i, noSystemPrefix)] as string;
			stringBuilder.Append(text ?? string.Empty);
		}
		string text2 = stringBuilder.ToString();
		previewImageMetadata = PreviewImageMetadataInfo.FromString(text2);
		return text2;
	}

	internal static string GetMetadataTokenFromFileProperties(SPFile file, out PreviewImageMetadataInfo[] previewImageMetadata)
	{
		string metadataTokenFromFileProperties = GetMetadataTokenFromFileProperties(file, out previewImageMetadata, noSystemPrefix: false);
		if (metadataTokenFromFileProperties == null)
		{
			return GetMetadataTokenFromFileProperties(file, out previewImageMetadata, noSystemPrefix: true);
		}
		return metadataTokenFromFileProperties;
	}
}
