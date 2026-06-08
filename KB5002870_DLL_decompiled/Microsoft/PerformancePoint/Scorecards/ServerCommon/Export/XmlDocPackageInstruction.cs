using System.IO;
using System.Xml;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public class XmlDocPackageInstruction : PackageInstruction
{
	private bool createNew;

	private XmlDocument document;

	public override bool CreateNew => createNew;

	public XmlDocPackageInstruction(XmlDocument document)
		: this(document, null, createNew: false)
	{
	}

	public XmlDocPackageInstruction(XmlDocument document, string contentType, bool createNew)
	{
		base.ContentType = contentType;
		this.createNew = createNew;
		this.document = document;
	}

	public override void Save(Stream stream)
	{
		MemoryStream memoryStream = new MemoryStream();
		document.Save(memoryStream);
		memoryStream.Position = 0L;
		PackageInstruction.CopyStream(memoryStream, stream);
		memoryStream.Close();
	}
}
