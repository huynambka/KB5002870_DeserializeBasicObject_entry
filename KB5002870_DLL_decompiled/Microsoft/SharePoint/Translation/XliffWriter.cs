using System;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffWriter : XmlWriter
{
	private uint filesWritten;

	private long length;

	private XmlWriter writer;

	internal uint FilesWritten => filesWritten;

	internal long Length => length;

	public override WriteState WriteState => writer.WriteState;

	internal XliffWriter(Stream stream)
	{
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		writer = XmlWriter.Create(stream, new XmlWriterSettings
		{
			CloseOutput = false,
			Indent = true,
			IndentChars = "  "
		});
	}

	internal void WriteXliffStartElement()
	{
		XliffRoot.WriteStartElement(this);
		checked
		{
			length += XliffRoot.Length;
		}
	}

	internal void WriteXliffEndElement()
	{
		XliffRoot.WriteEndElement(this);
	}

	internal void WriteXliffFile(XliffFile file)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		try
		{
			file.EnsureValidForExport();
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(1639448u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffWriter.WriteXliffFile: XLIFF file element failed validation for export.");
			throw;
		}
		checked
		{
			try
			{
				length += file.Length;
				file.Serialize(this);
			}
			catch (XmlException ex2)
			{
				ULS.SendTraceTag(1639449u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffWriter.WriteXliffFile: XLIFF file element failed serialization.  (Exception: {0})", ex2);
				throw;
			}
			ULS.SendTraceTag(1639450u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "XliffWriter.WriteXliffFile: Successfully wrote XLIFF file element.  (Id: {0})", file.Original.ToString());
			filesWritten++;
		}
	}

	public override void Close()
	{
		writer.Close();
	}

	public override void Flush()
	{
		writer.Flush();
	}

	public override string LookupPrefix(string ns)
	{
		return writer.LookupPrefix(ns);
	}

	public override void WriteBase64(byte[] buffer, int index, int count)
	{
		writer.WriteBase64(buffer, index, count);
	}

	public override void WriteCData(string text)
	{
		writer.WriteCData(text);
	}

	public override void WriteCharEntity(char ch)
	{
		writer.WriteCharEntity(ch);
	}

	public override void WriteChars(char[] buffer, int index, int count)
	{
		writer.WriteChars(buffer, index, count);
	}

	public override void WriteComment(string text)
	{
		writer.WriteComment(text);
	}

	public override void WriteDocType(string name, string pubid, string sysid, string subset)
	{
		writer.WriteDocType(name, pubid, sysid, subset);
	}

	public override void WriteEndAttribute()
	{
		writer.WriteEndAttribute();
	}

	public override void WriteEndDocument()
	{
		writer.WriteEndDocument();
	}

	public override void WriteEndElement()
	{
		writer.WriteEndElement();
	}

	public override void WriteEntityRef(string name)
	{
		writer.WriteEntityRef(name);
	}

	public override void WriteFullEndElement()
	{
		writer.WriteFullEndElement();
	}

	public override void WriteProcessingInstruction(string name, string text)
	{
		writer.WriteProcessingInstruction(name, text);
	}

	public override void WriteRaw(string data)
	{
		writer.WriteRaw(data);
	}

	public override void WriteRaw(char[] buffer, int index, int count)
	{
		writer.WriteRaw(buffer, index, count);
	}

	public override void WriteStartAttribute(string prefix, string localName, string ns)
	{
		writer.WriteStartAttribute(prefix, localName, ns);
	}

	public override void WriteStartDocument()
	{
		writer.WriteStartDocument();
	}

	public override void WriteStartDocument(bool standalone)
	{
		writer.WriteStartDocument(standalone);
	}

	public override void WriteStartElement(string prefix, string localName, string ns)
	{
		writer.WriteStartElement(prefix, localName, ns);
	}

	public override void WriteString(string text)
	{
		writer.WriteString(text);
	}

	public override void WriteSurrogateCharEntity(char lowChar, char highChar)
	{
		writer.WriteSurrogateCharEntity(lowChar, highChar);
	}

	public override void WriteWhitespace(string ws)
	{
		writer.WriteWhitespace(ws);
	}
}
