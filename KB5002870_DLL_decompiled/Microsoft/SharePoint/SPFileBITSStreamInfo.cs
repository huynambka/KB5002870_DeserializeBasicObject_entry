using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPFileBITSStreamInfo
{
	private const int StreamInfoVersion1 = 1;

	private const int StreamInfoVersion2 = 2;

	public Guid ParentDocId { get; private set; }

	public SPResourcePath Name { get; private set; }

	public Guid BITSSessionID { get; private set; }

	public string OriginalETag { get; private set; }

	public string FinalETag { get; private set; }

	public byte[] StreamHash { get; private set; }

	public long OriginalLength { get; private set; }

	public bool Decrypted { get; private set; }

	internal bool EmitV2 { get; set; }

	public byte[] XorHash => SPFile.GetHashFromStreamHash(StreamHash);

	public SPFileBITSStreamInfo(Guid ParentDocId, SPResourcePath Name, Guid BITSSessionID, string OriginalETag, string FinalETag, byte[] StreamHash, long OriginalLength, bool Decrypted)
	{
		this.ParentDocId = ParentDocId;
		this.Name = Name;
		this.BITSSessionID = BITSSessionID;
		this.OriginalETag = OriginalETag;
		this.FinalETag = FinalETag;
		this.StreamHash = StreamHash;
		this.OriginalLength = OriginalLength;
		this.Decrypted = Decrypted;
	}

	public static SPFileBITSStreamInfo FromString(string propStr)
	{
		string[] array = propStr.Split(new string[1] { ";#" }, StringSplitOptions.None);
		if (array.Length < 8)
		{
			ULS.SendTraceTag(9188443u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString - unexpected format");
			return null;
		}
		if (!int.TryParse(array[0], out var result) || (result != 1 && result != 2))
		{
			ULS.SendTraceTag(9188444u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString - invalid version: {0}", array[0]);
			return null;
		}
		if (!Guid.TryParse(array[1], out var result2))
		{
			ULS.SendTraceTag(9188445u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString failed to parse the ParentId: {0}", array[1]);
			return null;
		}
		string path = array[2];
		if (!Guid.TryParse(array[3], out var result3))
		{
			ULS.SendTraceTag(9188446u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString failed to parse the BITSSessionId: {0}", array[3]);
			return null;
		}
		string originalETag = array[4];
		string finalETag = array[5];
		byte[] streamHash = SPUtility.HexStringToByteArray(array[6]);
		if (!long.TryParse(array[7], out var result4))
		{
			ULS.SendTraceTag(9188447u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString failed to parse the file length: {0}", array[7]);
			return null;
		}
		bool decrypted = false;
		if (array.Length > 8)
		{
			decrypted = array[8] == "1";
		}
		return new SPFileBITSStreamInfo(result2, SPResourcePath.FromDecodedUrl(path), result3, originalETag, finalETag, streamHash, result4, decrypted);
	}

	public override string ToString()
	{
		if (EmitV2)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2};#{3};#{4};#{5};#{6};#{7};#{8}", 2, ParentDocId, SPResourcePath.GetDecodedUrlOrDefault(Name), BITSSessionID, OriginalETag, FinalETag, SPUtility.HexStringFromBytes(StreamHash), OriginalLength, Decrypted ? "1" : "0");
		}
		return string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2};#{3};#{4};#{5};#{6};#{7}", 1, ParentDocId, SPResourcePath.GetDecodedUrlOrDefault(Name), BITSSessionID, OriginalETag, FinalETag, SPUtility.HexStringFromBytes(StreamHash), OriginalLength);
	}
}
