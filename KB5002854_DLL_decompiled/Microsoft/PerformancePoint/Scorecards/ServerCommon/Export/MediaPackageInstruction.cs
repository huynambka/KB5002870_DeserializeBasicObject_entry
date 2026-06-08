using System.IO;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public class MediaPackageInstruction : PackageInstruction
{
	private byte[] media;

	private string sharedImageId;

	public override bool CreateNew => true;

	public string SharedImageId
	{
		get
		{
			return sharedImageId;
		}
		set
		{
			sharedImageId = value;
		}
	}

	public override void Save(Stream stream)
	{
		MemoryStream memoryStream = new MemoryStream(media);
		PackageInstruction.CopyStream(memoryStream, stream);
		memoryStream.Close();
	}

	public MediaPackageInstruction(byte[] media, string contentType)
	{
		this.media = media;
		base.ContentType = contentType;
	}
}
