using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.AnalysisServices.AdomdClient.Internal.SPClient.Interfaces;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class ASLinkFile
{
	private sealed class NonClosingStreamWrapper : Stream
	{
		private Stream innerStream;

		public override bool CanRead => innerStream.CanRead;

		public override bool CanSeek => innerStream.CanSeek;

		public override bool CanWrite => innerStream.CanWrite;

		public override long Length => innerStream.Length;

		public override long Position
		{
			get
			{
				return innerStream.Position;
			}
			set
			{
				innerStream.Position = value;
			}
		}

		public NonClosingStreamWrapper(Stream innerStream)
		{
			this.innerStream = innerStream;
		}

		protected override void Dispose(bool disposing)
		{
		}

		public override void Flush()
		{
			innerStream.Flush();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return innerStream.Read(buffer, offset, count);
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return innerStream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			innerStream.SetLength(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			innerStream.Write(buffer, offset, count);
		}
	}

	private static class Schema
	{
		public static class Elements
		{
			public static class Database
			{
				public const string Name = "Database";
			}

			public static class Description
			{
				public const string Name = "Description";
			}

			public static class Root
			{
				public static class Attributes
				{
					public static class AllowDelegation
					{
						public const string Name = "allowDelegation";
					}
				}

				public const string Name = "ASLinkFile";
			}

			public static class Server
			{
				public const string Name = "Server";
			}
		}

		public const string XmlVersion = "1.0";

		public const string Namespace = "http://schemas.microsoft.com/analysisservices/linkfile";

		public const string NamespacePrefix = "lnk";

		public const string FullSchema = "<?xml version='1.0' encoding='utf-8'?> \r\n<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='http://schemas.microsoft.com/analysisservices/linkfile' elementFormDefault='qualified'>\r\n  <xs:element name='ASLinkFile'>\r\n    <xs:complexType>\r\n      <xs:all>\r\n        <xs:element name='Server' type='xs:string'/> \r\n        <xs:element name='Database' type='xs:string' />\r\n        <xs:element name='Description' type='xs:string' minOccurs='0'/>\r\n      </xs:all>\r\n      <xs:attribute name='allowDelegation' type='xs:boolean' default='false'/>\r\n    </xs:complexType>\r\n  </xs:element>\r\n</xs:schema>";
	}

	public const int MaxLinkFileSize = 4096;

	private string database;

	private string description;

	private bool isDelegationAllowed;

	private bool isInFarm;

	private XmlSchemaException malformedFileException;

	private string server;

	public string Database
	{
		get
		{
			return database;
		}
		set
		{
			database = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public bool IsDelegationAllowed
	{
		get
		{
			return isDelegationAllowed;
		}
		set
		{
			isDelegationAllowed = value;
		}
	}

	public bool IsFileMalformed => malformedFileException != null;

	public bool IsInFarm => isInFarm;

	public static ASLinkFile NotInFarm
	{
		get
		{
			ASLinkFile aSLinkFile = new ASLinkFile(isInFarm: false, null);
			aSLinkFile.Database = null;
			aSLinkFile.Description = null;
			aSLinkFile.IsDelegationAllowed = false;
			aSLinkFile.Server = null;
			return aSLinkFile;
		}
	}

	public string Server
	{
		get
		{
			return server;
		}
		set
		{
			server = value;
		}
	}

	public ASLinkFile()
		: this(isInFarm: true, null)
	{
	}

	private ASLinkFile(bool isInFarm, XmlSchemaException malformedFileException)
	{
		this.isInFarm = isInFarm;
		this.malformedFileException = malformedFileException;
	}

	public ASLinkFile(ILinkFile linkFile)
	{
		database = linkFile.Database;
		description = linkFile.Description;
		isDelegationAllowed = linkFile.IsDelegationAllowed;
		isInFarm = linkFile.IsInFarm;
		malformedFileException = (linkFile.IsFileMalformed ? new XmlSchemaException() : null);
		server = linkFile.Server;
	}

	public static ASLinkFile LoadFromStream(Stream stream)
	{
		return LoadFromStream(stream, throwOnValidationError: false);
	}

	public static ASLinkFile LoadFromStream(Stream stream, bool throwOnValidationError)
	{
		try
		{
			using NonClosingStreamWrapper input = new NonClosingStreamWrapper(stream);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
			xmlReaderSettings.ProhibitDtd = true;
			xmlReaderSettings.MaxCharactersInDocument = 4096L;
			xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/analysisservices/linkfile", new XmlTextReader("<?xml version='1.0' encoding='utf-8'?> \r\n<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='http://schemas.microsoft.com/analysisservices/linkfile' elementFormDefault='qualified'>\r\n  <xs:element name='ASLinkFile'>\r\n    <xs:complexType>\r\n      <xs:all>\r\n        <xs:element name='Server' type='xs:string'/> \r\n        <xs:element name='Database' type='xs:string' />\r\n        <xs:element name='Description' type='xs:string' minOccurs='0'/>\r\n      </xs:all>\r\n      <xs:attribute name='allowDelegation' type='xs:boolean' default='false'/>\r\n    </xs:complexType>\r\n  </xs:element>\r\n</xs:schema>", XmlNodeType.Document, null));
			xmlReaderSettings.ValidationEventHandler += delegate(object sender, ValidationEventArgs args)
			{
				throw args.Exception;
			};
			using XmlReader linkFileReader = XmlReader.Create(input, xmlReaderSettings);
			return LoadFromXmlReader(linkFileReader);
		}
		catch (XmlSchemaException ex)
		{
			if (throwOnValidationError)
			{
				throw;
			}
			return CreateMalformed(ex);
		}
	}

	private static ASLinkFile LoadFromXmlReader(XmlReader linkFileReader)
	{
		ASLinkFile aSLinkFile = new ASLinkFile();
		while (linkFileReader.Read())
		{
			if (linkFileReader.NodeType != XmlNodeType.Element || !linkFileReader.NamespaceURI.Equals("http://schemas.microsoft.com/analysisservices/linkfile"))
			{
				continue;
			}
			if (linkFileReader.LocalName.Equals("ASLinkFile"))
			{
				if (linkFileReader.MoveToAttribute("allowDelegation"))
				{
					aSLinkFile.IsDelegationAllowed = linkFileReader.ReadContentAsBoolean();
				}
			}
			else if (linkFileReader.LocalName.Equals("Server"))
			{
				aSLinkFile.Server = linkFileReader.ReadString();
			}
			else if (linkFileReader.LocalName.Equals("Database"))
			{
				aSLinkFile.Database = linkFileReader.ReadString();
			}
			else if (linkFileReader.LocalName.Equals("Description"))
			{
				aSLinkFile.Description = linkFileReader.ReadString();
			}
		}
		return aSLinkFile;
	}

	internal static ASLinkFile CreateMalformed(XmlSchemaException malformedFileException)
	{
		ASLinkFile aSLinkFile = new ASLinkFile(isInFarm: true, malformedFileException);
		aSLinkFile.Database = null;
		aSLinkFile.Description = null;
		aSLinkFile.IsDelegationAllowed = false;
		aSLinkFile.Server = null;
		return aSLinkFile;
	}

	public void SaveToStream(Stream stream)
	{
		using NonClosingStreamWrapper w = new NonClosingStreamWrapper(stream);
		using XmlTextWriter w2 = new XmlTextWriter(w, Encoding.UTF8);
		XmlDocument xmlDocument = CreateXmlDocument();
		xmlDocument.Save(w2);
	}

	private XmlDocument CreateXmlDocument()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", null, null);
		xmlDocument.AppendChild(newChild);
		XmlElement xmlElement = xmlDocument.CreateElement("ASLinkFile", "http://schemas.microsoft.com/analysisservices/linkfile");
		xmlDocument.AppendChild(xmlElement);
		XmlElement xmlElement2 = xmlDocument.CreateElement("Server", "http://schemas.microsoft.com/analysisservices/linkfile");
		xmlElement2.InnerText = server;
		xmlElement.AppendChild(xmlElement2);
		XmlElement xmlElement3 = xmlDocument.CreateElement("Database", "http://schemas.microsoft.com/analysisservices/linkfile");
		xmlElement3.InnerText = database;
		xmlElement.AppendChild(xmlElement3);
		XmlElement xmlElement4 = xmlDocument.CreateElement("Description", "http://schemas.microsoft.com/analysisservices/linkfile");
		if (!string.IsNullOrEmpty(description))
		{
			xmlElement4.InnerText = description;
		}
		xmlElement.AppendChild(xmlElement4);
		xmlElement.SetAttribute("allowDelegation", null, IsDelegationAllowed.ToString().ToLowerInvariant());
		return xmlDocument;
	}
}
