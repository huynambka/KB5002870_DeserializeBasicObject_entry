using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.SpAclParser;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.Feeding;

internal class CTSDocument
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private class MEMORYSTATUSEX
	{
		public uint dwLength;

		public uint dwMemoryLoad;

		public ulong ullTotalPhys;

		public ulong ullAvailPhys;

		public ulong ullTotalPageFile;

		public ulong ullAvailPageFile;

		public ulong ullTotalVirtual;

		public ulong ullAvailVirtual;

		public ulong ullAvailExtendedVirtual;

		public MEMORYSTATUSEX()
		{
			dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
		}
	}

	private const string ATTACHMENTS = "attachments";

	private bool m_enableAdditionalLog;

	private string m_docID;

	private string m_operation;

	private string m_researchFolder = string.Empty;

	private bool m_serviceAccountReadPermission;

	private FeedingDocument m_doc;

	private Dictionary<string, VariantProperties> m_properties;

	private Stream m_stream;

	private long m_sizeInBytes;

	private string m_csCorrelationId;

	public FeedingDocument FeedingDocument
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			if (m_doc == null)
			{
				if (m_properties != null || m_stream == null)
				{
					ULS.SendTraceTag(4072226u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: FeedingDocument: m_properties != null || m_stream == null - document not prepared");
					return null;
				}
				m_doc = new FeedingDocument();
				try
				{
					using (GZipStream serializationStream = new GZipStream(m_stream, CompressionMode.Decompress, leaveOpen: true))
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						Type[] knownTypes = new Type[1] { typeof(Guid) };
						binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, VariantProperties>>("DeserializeDictionary", knownTypes);
						m_properties = (Dictionary<string, VariantProperties>)binaryFormatter.Deserialize(serializationStream);
					}
					m_stream.Position = 0L;
					foreach (KeyValuePair<string, VariantProperties> property in m_properties)
					{
						switch (property.Value.m_type)
						{
						case VarEnum.VT_I8:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (long)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (long)data).ToList());
							break;
						case VarEnum.VT_UI8:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (long)(ulong)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (long)(ulong)data).ToList());
							break;
						case VarEnum.VT_UI4:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (long)(uint)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, ((IEnumerable<object>)property.Value.m_values).Select((Func<object, long>)((object data) => (uint)data)).ToList());
							break;
						case VarEnum.VT_I2:
						case VarEnum.VT_I4:
						case VarEnum.VT_I1:
						case VarEnum.VT_UI1:
						case VarEnum.VT_UI2:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (int)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (int)data).ToList());
							break;
						case VarEnum.VT_R4:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (float)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (float)data).ToList());
							break;
						case VarEnum.VT_R8:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (double)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (double)data).ToList());
							break;
						case VarEnum.VT_BOOL:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (bool)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (bool)data).ToList());
							break;
						case VarEnum.VT_DATE:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (DateTime)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (DateTime)data).ToList());
							break;
						case VarEnum.VT_BSTR:
							if (property.Key == "attachments")
							{
								m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => new Uri((string)data)).ToList());
							}
							else if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (string)property.Value.m_values[0]);
							}
							else
							{
								m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (string)data).ToList());
							}
							break;
						case VarEnum.VT_BLOB:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (byte[])property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (byte[])data).ToList());
							break;
						case VarEnum.VT_CLSID:
							if (property.Value.m_values.Count == 1)
							{
								m_doc.Values.Add(property.Key, (Guid)property.Value.m_values[0]);
								break;
							}
							m_doc.Values.Add(property.Key, property.Value.m_values.Select((object data) => (Guid)data).ToList());
							break;
						default:
							ULS.SendTraceTag(4072227u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: FeedingDocument: unsupported property type strDocID = {0} propertyName = {1} iVarType = {2}", m_docID, property.Key, property.Value.m_type);
							throw new ExeptionWithHResult(2147749326L);
						case VarEnum.VT_EMPTY:
							break;
						}
					}
					m_doc.Values.Add("id", m_docID);
					m_doc.Values.Add("correlationid", m_csCorrelationId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4072256u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: FeedingDocument caught: " + ex.Message);
					m_doc = null;
				}
				m_properties = null;
				if ((ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.VerboseEx) || EnableAdditionalLog) && m_doc != null)
				{
					TraceProperties();
				}
			}
			return m_doc;
		}
	}

	internal Dictionary<string, VariantProperties> Properties => m_properties;

	public string DocID => m_docID;

	public string Operation => m_operation;

	public string ResearchFolder
	{
		set
		{
			m_researchFolder = value;
		}
	}

	public bool ServiceAccountReadPermission
	{
		set
		{
			m_serviceAccountReadPermission = value;
		}
	}

	public string CorrelationId
	{
		get
		{
			return m_csCorrelationId;
		}
		set
		{
			m_csCorrelationId = value;
		}
	}

	public long SizeInBytes
	{
		get
		{
			return m_sizeInBytes;
		}
		set
		{
			m_sizeInBytes = value;
		}
	}

	public bool EnableAdditionalLog
	{
		get
		{
			return m_enableAdditionalLog;
		}
		set
		{
			m_enableAdditionalLog = value;
		}
	}

	public DateTime SubmitTime { get; set; }

	public int NumberSubmitAttempts { get; set; }

	public int NumberRetries_SessionTimedOut { get; set; }

	public int NumberRetries_DocumentTimedOut { get; set; }

	public int NumberRetries_SubmittedWithTimedOutDoc { get; set; }

	public int NumberRetries_Transient { get; set; }

	public int NumberRetries_InfiniteRetryError { get; set; }

	internal CTSDocument(string docID)
	{
		m_docID = docID;
		m_properties = new Dictionary<string, VariantProperties>();
	}

	~CTSDocument()
	{
		if (m_stream == null)
		{
			return;
		}
		try
		{
			try
			{
				m_stream.Dispose();
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			m_stream = null;
		}
	}

	internal void SetOperation(string operation)
	{
		m_operation = operation;
	}

	private void TraceProperties()
	{
		ULSTraceLevel level = ULSTraceLevel.VerboseEx;
		if (EnableAdditionalLog)
		{
			level = ULSTraceLevel.High;
		}
		ULS.SendTraceTag(4072257u, ULSCat.msoulscat_SEARCH_ContentPI, level, "CTSDocument: FeedingDocument: dumping document content : docID = {0}", m_docID);
		foreach (KeyValuePair<string, object> value in m_doc.Values)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (value.Value is byte[])
			{
				byte[] array = value.Value as byte[];
				if (array.Length > 0)
				{
					stringBuilder = new StringBuilder(array.Length);
					for (int i = 0; i < array.Length; i++)
					{
						stringBuilder.AppendFormat("{0:x2}", array[i]);
					}
					if (value.Key.Equals("spacl"))
					{
						try
						{
							string transformedSpAcl = DecodeSpAcl.GetTransformedSpAcl(array);
							if (!string.IsNullOrEmpty(transformedSpAcl))
							{
								ULS.SendTraceTag(7975879u, ULSCat.msoulscat_SEARCH_ContentPI, level, "CTSDocument: FeedingDocument: properties : strDocID = {0}, Parsed SPAcl information = {1}", m_docID, transformedSpAcl);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(7975880u, ULSCat.msoulscat_SEARCH_ContentPI, level, "CTSDocument: FeedingDocument: Parsing SpAcl. " + ex.Message);
						}
					}
				}
			}
			else if (value.Value is List<DateTime>)
			{
				List<DateTime> list = value.Value as List<DateTime>;
				for (int j = 0; j < list.Count; j++)
				{
					stringBuilder.Append(list[j].ToString() + ";");
				}
			}
			else if (value.Value is List<int>)
			{
				List<int> list2 = value.Value as List<int>;
				for (int k = 0; k < list2.Count; k++)
				{
					stringBuilder.Append(list2[k].ToString(CultureInfo.InvariantCulture) + ";");
				}
			}
			else if (value.Value is List<long>)
			{
				List<long> list3 = value.Value as List<long>;
				for (int l = 0; l < list3.Count; l++)
				{
					stringBuilder.Append(list3[l].ToString(CultureInfo.InvariantCulture) + ";");
				}
			}
			else if (value.Value is List<string>)
			{
				List<string> list4 = value.Value as List<string>;
				for (int m = 0; m < list4.Count; m++)
				{
					stringBuilder.Append(list4[m] + ";");
				}
			}
			else
			{
				stringBuilder.Append(value.Value.ToString());
			}
			if (stringBuilder.Length > 0)
			{
				ULS.SendTraceTag(4072258u, ULSCat.msoulscat_SEARCH_ContentPI, level, "CTSDocument: FeedingDocument: properties : strDocID = {0} key = {1} values = {2}", m_docID, value.Key, stringBuilder.ToString());
			}
			else
			{
				ULS.SendTraceTag(4072259u, ULSCat.msoulscat_SEARCH_ContentPI, level, "CTSDocument: FeedingDocument: properties : strDocID = {0} key = {1} has empty value", m_docID, value.Key);
			}
		}
	}

	internal void AbandonFeedingDocument()
	{
		m_doc = null;
	}

	internal void CompressDocument()
	{
		if (!string.IsNullOrEmpty(m_researchFolder) && m_serviceAccountReadPermission)
		{
			SavePropertiesToXML();
		}
		m_stream = new MemoryStream();
		using (GZipStream serializationStream = new GZipStream(m_stream, CompressionMode.Compress, leaveOpen: true))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(serializationStream, m_properties);
		}
		m_stream.Position = 0L;
		m_properties = null;
	}

	private void SavePropertiesToXML()
	{
		string researchFolder = m_researchFolder;
		if (!long.TryParse(m_docID.Substring(CSSFeedersManager.ProtocolPrefix.Length), out var result))
		{
			ULS.SendTraceTag(4072260u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: SavePropertiesToXML: long.TryParse(m_docID.Substring(CSSFeedersManager.ProtocolPrefix.Length), &docID) failed");
			return;
		}
		string text = Environment.GetEnvironmentVariable("Temp");
		if (!text.EndsWith("\\"))
		{
			text += "\\";
		}
		text += "0x";
		text += m_docID.Substring(CSSFeedersManager.ProtocolPrefix.Length);
		text += "_properties";
		text += ".xml";
		researchFolder += "\\";
		researchFolder += result % 4095;
		researchFolder += "\\";
		try
		{
			Directory.CreateDirectory(researchFolder);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072261u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: SavePropertiesToXML: failed to create directory {0}, exception {1}", researchFolder, ex.Message);
			return;
		}
		researchFolder += "0x";
		researchFolder += m_docID.Substring(CSSFeedersManager.ProtocolPrefix.Length);
		researchFolder += "_properties";
		researchFolder += ".xml";
		bool flag = true;
		FileInfo fileInfo = new FileInfo(researchFolder);
		try
		{
			fileInfo.Delete();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4072262u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: SavePropertiesToXML: failed to delete existing file with properties : {0}, excpetion {1}", researchFolder, ex2.Message);
			flag = false;
		}
		if (!flag)
		{
			return;
		}
		try
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.IndentChars = "  ";
			using (XmlWriter xmlWriter = XmlWriter.Create(text, xmlWriterSettings))
			{
				xmlWriter.WriteStartElement("Document");
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (FileStream input = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				using XmlReader reader = XmlReader.Create(input);
				xmlDocument.Load(reader);
			}
			XmlNode xmlNode = xmlDocument.CreateElement("Properties");
			xmlDocument.DocumentElement.AppendChild(xmlNode);
			xmlDocument.Save(text);
			foreach (KeyValuePair<string, VariantProperties> property in m_properties)
			{
				string text2 = string.Empty;
				if (property.Value.m_values.Count == 1)
				{
					text2 = property.Value.m_values[0].ToString();
				}
				else
				{
					for (int i = 0; i < property.Value.m_values.Count; i++)
					{
						if (i != 0)
						{
							text2 += "; ";
						}
						text2 += property.Value.m_values[i].ToString();
					}
				}
				XmlElement xmlElement = xmlDocument.CreateElement("Name");
				xmlElement.InnerText = property.Key;
				xmlNode.AppendChild(xmlElement);
				xmlElement = xmlDocument.CreateElement("Value");
				xmlElement.InnerText = text2;
				xmlNode.AppendChild(xmlElement);
			}
			xmlDocument.Save(text);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4072263u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: SavePropertiesToXML: failed to write properties of the file : {0} to xml, excpetion {1}", text, ex3.Message);
		}
		try
		{
			File.Move(text, researchFolder);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(4072264u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSDocument: SavePropertiesToXML: failed to move file from {0} to {1}, excpetion {2}", text, researchFolder, ex4.Message);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GlobalMemoryStatusEx([In][Out] MEMORYSTATUSEX lpBuffer);
}
