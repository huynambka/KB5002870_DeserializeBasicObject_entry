using System;
using System.IO;
using System.IO.Packaging;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class VectorDiagramPackage : IDisposable
{
	private const string ShapeGraphicPartName = "ShapeGraphic.xaml";

	private const string ShapeInfoPartName = "ShapeInfo.xml";

	private const string ErrorInfoPartName = "ErrorInfo.xml";

	private const string PackageContentType = "application/octet-stream";

	private const string XamlContentType = "text/xaml";

	private const string XmlContentType = "text/xml";

	private const string OdttfContentType = "application/octet-stream";

	private const string PngContentType = "image/png";

	private const string JpgContentType = "image/jpeg";

	private const int BufferLength = 1024;

	private Stream packageStream;

	private Package zipPackage;

	public string ContentType => "application/octet-stream";

	private VectorDiagramPackage()
	{
		packageStream = new MemoryStream();
		zipPackage = System.IO.Packaging.Package.Open(packageStream, FileMode.CreateNew, FileAccess.ReadWrite);
	}

	public static VectorDiagramPackage Create(VectorDiagram diagram)
	{
		VectorDiagramPackage vectorDiagramPackage = new VectorDiagramPackage();
		try
		{
			vectorDiagramPackage.Package(diagram);
			return vectorDiagramPackage;
		}
		catch
		{
			((IDisposable)vectorDiagramPackage).Dispose();
			throw;
		}
	}

	public static VectorDiagramPackage Create(Exception exception)
	{
		VectorDiagramPackage vectorDiagramPackage = new VectorDiagramPackage();
		try
		{
			vectorDiagramPackage.Package(exception);
			return vectorDiagramPackage;
		}
		catch
		{
			((IDisposable)vectorDiagramPackage).Dispose();
			throw;
		}
	}

	public void WriteToStream(Stream output)
	{
		zipPackage.Flush();
		packageStream.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[1024];
		int count;
		while ((count = packageStream.Read(array, 0, array.Length)) > 0)
		{
			output.Write(array, 0, count);
		}
	}

	void IDisposable.Dispose()
	{
		zipPackage.Close();
		packageStream.Dispose();
	}

	private void Package(VectorDiagram diagram)
	{
		Uri uri = null;
		string text = null;
		uri = PackUriHelper.CreatePartUri(new Uri("ShapeGraphic.xaml", UriKind.Relative));
		AddPart(uri, "text/xaml", diagram.OutputPage.Xaml);
		uri = PackUriHelper.CreatePartUri(new Uri("ShapeInfo.xml", UriKind.Relative));
		AddPart(uri, "text/xml", diagram.OutputPage.ShapeInfo);
		DiagramResource[] resources = diagram.OutputPage.Resources;
		foreach (DiagramResource diagramResource in resources)
		{
			CompressionOption compressionOption = CompressionOption.NotCompressed;
			if (diagramResource.Name.EndsWith(".odttf", StringComparison.OrdinalIgnoreCase))
			{
				text = "application/octet-stream";
				compressionOption = CompressionOption.Normal;
			}
			else if (diagramResource.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
			{
				text = "image/png";
			}
			else
			{
				if (!diagramResource.Name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException();
				}
				text = "image/jpeg";
			}
			uri = PackUriHelper.CreatePartUri(new Uri(Path.GetFileName(diagramResource.Name), UriKind.Relative));
			AddPart(uri, text, diagramResource.ByteData, compressionOption);
		}
	}

	private void Package(Exception exception)
	{
		Uri uri = PackUriHelper.CreatePartUri(new Uri("ErrorInfo.xml", UriKind.Relative));
		VwaErrorInfo vwaErrorInfo = VwaErrorInfo.Create(exception);
		AddPart(uri, "text/xml", vwaErrorInfo.ToXml());
	}

	private void AddPart(Uri uri, string contentType, byte[] data, CompressionOption compressionOption)
	{
		PackagePart packagePart = zipPackage.CreatePart(uri, contentType, compressionOption);
		Stream stream = packagePart.GetStream();
		stream.Write(data, 0, data.Length);
		stream.Close();
	}

	private void AddPart(Uri uri, string contentType, string data)
	{
		PackagePart packagePart = zipPackage.CreatePart(uri, contentType, CompressionOption.Normal);
		Stream stream = packagePart.GetStream();
		using (StreamWriter streamWriter = new StreamWriter(stream))
		{
			streamWriter.Write(data);
		}
		stream.Close();
	}
}
