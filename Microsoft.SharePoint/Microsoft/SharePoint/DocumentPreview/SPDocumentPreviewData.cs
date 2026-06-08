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

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F3 RID: 6643
	public sealed class SPDocumentPreviewData : IDisposable
	{
		// Token: 0x170052F5 RID: 21237
		// (get) Token: 0x06010BE6 RID: 68582 RVA: 0x0067AB88 File Offset: 0x00678D88
		internal static string SPFilePropertyPreviewMetadataCount
		{
			get
			{
				return SPDocumentPreviewData.GetFilePropertyNamePreviewMetadataCount(false);
			}
		}

		// Token: 0x06010BE7 RID: 68583 RVA: 0x0067AB90 File Offset: 0x00678D90
		internal static string GetFilePropertyNamePreviewMetadataCount(bool noSystemPrefix)
		{
			if (!noSystemPrefix)
			{
				return "vti_DocVizPreviewMetadata_Count";
			}
			return "DocVizPreviewMetadata_Count";
		}

		// Token: 0x06010BE8 RID: 68584 RVA: 0x0067ABA0 File Offset: 0x00678DA0
		internal static string GetFilePropertyNamePreviewMetadata(int imageIndex, bool noSystemPrefix)
		{
			if (!noSystemPrefix)
			{
				return "vti_DocVizPreviewMetadata_" + imageIndex;
			}
			return "DocVizPreviewMetadata_" + imageIndex;
		}

		// Token: 0x06010BE9 RID: 68585 RVA: 0x0067ABC8 File Offset: 0x00678DC8
		internal static Stream CreateDocumentPreviewStream(SPDocumentPreviewData data, out string previewMetadataPropertyValue)
		{
			previewMetadataPropertyValue = SPDocumentPreviewData.GetMetadataToken(new SPDocumentPreviewData[] { data });
			SPChunkedStream spchunkedStream = new SPChunkedStream((int)data.EstimateSize());
			using (BinaryWriter binaryWriter = new BinaryWriter(spchunkedStream, Encoding.UTF8, true))
			{
				data.Serialize(binaryWriter);
			}
			spchunkedStream.Position = 0L;
			return spchunkedStream;
		}

		// Token: 0x06010BEA RID: 68586 RVA: 0x0067AC30 File Offset: 0x00678E30
		public static Stream CreateDocumentPreviewStream(Stream previewStream, string mimeType, int height, int width, PreviewImageSource source, out string previewMetadataPropertyValue)
		{
			Stream stream;
			using (SPDocumentPreviewData spdocumentPreviewData = SPDocumentPreviewData.CreateDocumentPreviewData(previewStream, mimeType, height, width, source))
			{
				stream = SPDocumentPreviewData.CreateDocumentPreviewStream(spdocumentPreviewData, out previewMetadataPropertyValue);
			}
			return stream;
		}

		// Token: 0x06010BEB RID: 68587 RVA: 0x0067AC70 File Offset: 0x00678E70
		public static Dictionary<object, object> CreatePreviewMetadataProperties(int? previewImageCount, params KeyValuePair<int, string>[] propertyValues)
		{
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			if (previewImageCount != null)
			{
				dictionary[SPDocumentPreviewData.SPFilePropertyPreviewMetadataCount] = previewImageCount.Value;
			}
			foreach (KeyValuePair<int, string> keyValuePair in propertyValues)
			{
				dictionary[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadata(keyValuePair.Key, false)] = keyValuePair.Value;
			}
			return dictionary;
		}

		// Token: 0x06010BEC RID: 68588 RVA: 0x0067ACDC File Offset: 0x00678EDC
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
			SPDocumentPreviewDataEntry spdocumentPreviewDataEntry = new SPDocumentPreviewDataEntry(mimeType, width, height, previewStream, source);
			SPDocumentPreviewDataEntry[] array = new SPDocumentPreviewDataEntry[] { spdocumentPreviewDataEntry };
			return new SPDocumentPreviewData(array);
		}

		// Token: 0x06010BED RID: 68589 RVA: 0x0067AD58 File Offset: 0x00678F58
		public static Stream ParseDocumentPreviewStream(Stream documentPreviewDataStream, out string mimeType, out int height, out int width, out PreviewImageSource source)
		{
			if (documentPreviewDataStream == null)
			{
				throw new ArgumentNullException("documentPreviewDataStream");
			}
			if (documentPreviewDataStream.Length == 0L)
			{
				mimeType = string.Empty;
				height = (width = -1);
				source = PreviewImageSource.ImageSourceUnknown;
				return null;
			}
			SPChunkedStream spchunkedStream = new SPChunkedStream();
			Stream stream;
			using (BinaryReader binaryReader = new BinaryReader(documentPreviewDataStream, Encoding.UTF8, true))
			{
				using (SPDocumentPreviewData spdocumentPreviewData = new SPDocumentPreviewData(binaryReader))
				{
					SPDocumentPreviewDataEntry spdocumentPreviewDataEntry = ((spdocumentPreviewData.Entries.Count > 0) ? spdocumentPreviewData.Entries[0] : null);
					if (spdocumentPreviewDataEntry != null)
					{
						mimeType = spdocumentPreviewDataEntry.MimeType;
						height = spdocumentPreviewDataEntry.Height;
						width = spdocumentPreviewDataEntry.Width;
						source = spdocumentPreviewDataEntry.Source;
						spdocumentPreviewDataEntry.WritePreviewBytes(spchunkedStream);
						spchunkedStream.Position = 0L;
						stream = spchunkedStream;
					}
					else
					{
						mimeType = string.Empty;
						height = (width = -1);
						source = PreviewImageSource.ImageSourceUnknown;
						stream = null;
					}
				}
			}
			return stream;
		}

		// Token: 0x06010BEE RID: 68590 RVA: 0x0067AE50 File Offset: 0x00679050
		public static Stream GetPreviewImageStream(SPFile file, out string mimeType, out int height, out int width, out PreviewImageSource source)
		{
			Stream stream2;
			using (Stream stream = file.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D")))
			{
				if (stream != null && stream.Length > 0L)
				{
					stream2 = SPDocumentPreviewData.ParseDocumentPreviewStream(stream, out mimeType, out height, out width, out source);
				}
				else
				{
					mimeType = string.Empty;
					height = (width = -1);
					source = PreviewImageSource.ImageSourceUnknown;
					stream2 = null;
				}
			}
			return stream2;
		}

		// Token: 0x06010BEF RID: 68591 RVA: 0x0067AEC8 File Offset: 0x006790C8
		internal static SPDocumentPreviewDataEntry GetPreviewEntry(SPDocumentPreviewData persistentPreviewData, bool? needSmallImage)
		{
			if (persistentPreviewData.Entries.Count == 0)
			{
				ULS.SendTraceTag(5837252U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewData::No preview entries");
				return null;
			}
			if (needSmallImage == null)
			{
				return persistentPreviewData.Entries[0];
			}
			ULS.SendTraceTag(5837253U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewData::Need small image:{0}, entries:{1}", new object[]
			{
				needSmallImage,
				persistentPreviewData.Entries.Count
			});
			int num = -1;
			int num2 = -1;
			for (int i = 0; i < persistentPreviewData.Entries.Count; i++)
			{
				SPDocumentPreviewDataEntry spdocumentPreviewDataEntry = persistentPreviewData.Entries[i];
				if (num < 0 || (needSmallImage.Value && spdocumentPreviewDataEntry.Width < num) || (!needSmallImage.Value && spdocumentPreviewDataEntry.Width > num))
				{
					num = spdocumentPreviewDataEntry.Width;
					num2 = i;
				}
			}
			return persistentPreviewData.Entries[num2];
		}

		// Token: 0x06010BF0 RID: 68592 RVA: 0x0067AFB2 File Offset: 0x006791B2
		internal SPDocumentPreviewData(params SPDocumentPreviewDataEntry[] entries)
		{
			this.entries = new List<SPDocumentPreviewDataEntry>(entries);
		}

		// Token: 0x06010BF1 RID: 68593 RVA: 0x0067AFC8 File Offset: 0x006791C8
		internal SPDocumentPreviewData(BinaryReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.entries = new List<SPDocumentPreviewDataEntry>();
			try
			{
				int num = reader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					this.entries.Add(new SPDocumentPreviewDataEntry(reader));
				}
			}
			catch (EndOfStreamException ex)
			{
				ULS.SendTraceTag(5248857U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPDocumentPreviewData::Parsing the preview stream failed. ex:{0}", new object[] { ex });
				throw new InvalidDataException("Was not able to parse the stream.", ex);
			}
		}

		// Token: 0x06010BF2 RID: 68594 RVA: 0x0067B05C File Offset: 0x0067925C
		internal void Serialize(BinaryWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.Write(this.entries.Count);
			foreach (SPDocumentPreviewDataEntry spdocumentPreviewDataEntry in this.entries)
			{
				spdocumentPreviewDataEntry.Serialize(writer);
			}
		}

		// Token: 0x170052F6 RID: 21238
		// (get) Token: 0x06010BF3 RID: 68595 RVA: 0x0067B0D0 File Offset: 0x006792D0
		internal IList<SPDocumentPreviewDataEntry> Entries
		{
			get
			{
				return this.entries;
			}
		}

		// Token: 0x06010BF4 RID: 68596 RVA: 0x0067B0E3 File Offset: 0x006792E3
		internal long EstimateSize()
		{
			return (long)(this.entries.Sum<SPDocumentPreviewDataEntry>((SPDocumentPreviewDataEntry entry) => entry.PreviewByteLength + 64) + 8);
		}

		// Token: 0x06010BF5 RID: 68597 RVA: 0x0067B110 File Offset: 0x00679310
		public void Dispose()
		{
			foreach (SPDocumentPreviewDataEntry spdocumentPreviewDataEntry in this.entries)
			{
				spdocumentPreviewDataEntry.Dispose();
			}
		}

		// Token: 0x06010BF6 RID: 68598 RVA: 0x0067B164 File Offset: 0x00679364
		internal static string GetMetadataToken(params SPDocumentPreviewData[] documentPreviewData)
		{
			StringBuilder stringBuilder = new StringBuilder(documentPreviewData.Length * 12);
			foreach (SPDocumentPreviewData spdocumentPreviewData in documentPreviewData)
			{
				foreach (SPDocumentPreviewDataEntry spdocumentPreviewDataEntry in spdocumentPreviewData.Entries)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append('y');
					}
					stringBuilder.Append(PreviewImageMetadataInfo.GetHashAsBase64String(spdocumentPreviewDataEntry.Width, spdocumentPreviewDataEntry.Height, spdocumentPreviewDataEntry.Source));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06010BF7 RID: 68599 RVA: 0x0067B20C File Offset: 0x0067940C
		internal static string GetMetadataTokenFromFileProperties(SPFile file, out PreviewImageMetadataInfo[] previewImageMetadata, bool noSystemPrefix)
		{
			Hashtable properties = file.Properties;
			object obj = properties[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadataCount(noSystemPrefix)];
			if (obj == null)
			{
				previewImageMetadata = new PreviewImageMetadataInfo[0];
				return null;
			}
			int num = Convert.ToInt32(obj);
			if (num == 0)
			{
				previewImageMetadata = new PreviewImageMetadataInfo[] { PreviewImageMetadataInfo.NoPreviewMetadata };
				return PreviewImageMetadataInfo.GetNoPreviewMetadataToken();
			}
			StringBuilder stringBuilder = new StringBuilder(num * 12);
			for (int i = 0; i < num; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append('y');
				}
				string text = properties[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadata(i, noSystemPrefix)] as string;
				stringBuilder.Append(text ?? string.Empty);
			}
			string text2 = stringBuilder.ToString();
			previewImageMetadata = PreviewImageMetadataInfo.FromString(text2);
			return text2;
		}

		// Token: 0x06010BF8 RID: 68600 RVA: 0x0067B2C4 File Offset: 0x006794C4
		internal static string GetMetadataTokenFromFileProperties(SPFile file, out PreviewImageMetadataInfo[] previewImageMetadata)
		{
			string metadataTokenFromFileProperties = SPDocumentPreviewData.GetMetadataTokenFromFileProperties(file, out previewImageMetadata, false);
			if (metadataTokenFromFileProperties == null)
			{
				return SPDocumentPreviewData.GetMetadataTokenFromFileProperties(file, out previewImageMetadata, true);
			}
			return metadataTokenFromFileProperties;
		}

		// Token: 0x0400ABB4 RID: 43956
		private const string ULSPrefix = "SPDocumentPreviewData::";

		// Token: 0x0400ABB5 RID: 43957
		private const string SPFilePropertySystemPrefix = "vti_";

		// Token: 0x0400ABB6 RID: 43958
		private const string SPFilePropertyCommonPrefix = "DocVizPreviewMetadata_";

		// Token: 0x0400ABB7 RID: 43959
		private const string SPFilePropertyCount = "DocVizPreviewMetadata_Count";

		// Token: 0x0400ABB8 RID: 43960
		internal const string SPFileDatePictureTaken = "vti_exif_DatePictureTaken";

		// Token: 0x0400ABB9 RID: 43961
		private readonly List<SPDocumentPreviewDataEntry> entries;
	}
}
