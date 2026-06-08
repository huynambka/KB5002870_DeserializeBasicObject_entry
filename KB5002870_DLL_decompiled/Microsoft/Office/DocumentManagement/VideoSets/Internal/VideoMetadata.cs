using System;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.DocumentManagement.VideoSets.Internal;

public class VideoMetadata
{
	private string[] elementNames = new string[6] { "Title", "Duration", "Bitrate", "Width", "Height", "Author" };

	private Type[] MetaDataTypes = new Type[6]
	{
		typeof(string),
		typeof(ulong),
		typeof(uint),
		typeof(uint),
		typeof(uint),
		typeof(string)
	};

	private object[] metadata = new object[6];

	public string Title => metadata[0] as string;

	public ulong Duration => (ulong)metadata[1] / 10000000;

	public uint Bitrate => (uint)metadata[2];

	public uint Width => (uint)metadata[3];

	public uint Height => (uint)metadata[4];

	public string Author => metadata[5] as string;

	public void SetEntry(MetadataId id, object o)
	{
		metadata[(int)id] = o;
	}

	public bool IsAvailable(MetadataId id)
	{
		return metadata[(int)id] != null;
	}

	public void SerializeMetadata(XmlWriter w)
	{
		if (w != null)
		{
			w.WriteStartDocument();
			w.WriteStartElement("Metadata");
			for (int i = 0; i < 6; i++)
			{
				w.WriteElementString(elementNames[i], (metadata[i] != null) ? metadata[i].ToString() : string.Empty);
			}
			w.WriteEndElement();
			w.WriteEndDocument();
		}
	}

	public void ReadMetadata(XmlReader r)
	{
		if (r == null)
		{
			return;
		}
		r.ReadStartElement();
		try
		{
			for (int i = 0; i < 6; i++)
			{
				if (MetaDataTypes[i].Equals(typeof(string)))
				{
					metadata[i] = r.ReadElementContentAsString();
				}
				else if (MetaDataTypes[i].Equals(typeof(uint)))
				{
					string text = r.ReadElementString();
					if (!string.IsNullOrEmpty(text))
					{
						metadata[i] = uint.Parse(text, CultureInfo.InvariantCulture);
					}
				}
				else if (MetaDataTypes[i].Equals(typeof(ulong)))
				{
					string text = r.ReadElementString();
					if (!string.IsNullOrEmpty(text))
					{
						metadata[i] = ulong.Parse(text, CultureInfo.InvariantCulture);
					}
				}
			}
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(120966u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Video Ingestion: video metadata XML return value malformed");
		}
	}
}
