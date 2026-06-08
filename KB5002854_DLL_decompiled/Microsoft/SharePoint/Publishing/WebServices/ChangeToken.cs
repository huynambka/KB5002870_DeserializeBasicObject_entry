using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Soap;
using System.Text;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.WebServices;

[Serializable]
internal class ChangeToken : ISerializable
{
	protected const string ContentPartitionChangeTokenKey = "ContentPartitionId";

	protected const string TimeAddedKey = "TimeAdded";

	public string ContentPartitionChangeToken;

	public DateTime TimeAdded;

	public ChangeToken()
	{
	}

	protected ChangeToken(SerializationInfo info, StreamingContext context)
	{
		ContentPartitionChangeToken = (string)info.GetValue("ContentPartitionId", typeof(string));
		long ticks = (long)info.GetValue("TimeAdded", typeof(long));
		TimeAdded = new DateTime(ticks);
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("ContentPartitionId", ContentPartitionChangeToken);
		info.AddValue("TimeAdded", TimeAdded.Ticks);
	}

	public string Serialize()
	{
		string empty = string.Empty;
		StreamingContext context = new StreamingContext(StreamingContextStates.File);
		SoapFormatter soapFormatter = new SoapFormatter(null, context);
		byte[] buffer;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			soapFormatter.Serialize(memoryStream, this);
			buffer = memoryStream.GetBuffer();
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return uTF8Encoding.GetString(buffer);
	}

	public static ChangeToken Deserialize(string serializedXML)
	{
		ChangeToken changeToken = null;
		if (!string.IsNullOrEmpty(serializedXML))
		{
			string text = null;
			DateTime? dateTime = null;
			try
			{
				XDocument xDocument;
				using (TextReader textReader = new StringReader(serializedXML))
				{
					xDocument = XDocument.Load(textReader);
				}
				foreach (XElement item in xDocument.Descendants("ContentPartitionId"))
				{
					if (text != null)
					{
						ULS.SendTraceTag(4315104u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Multiple token values detected. This should not happen:'{0}'", serializedXML);
					}
					text = item.Value;
				}
				foreach (XElement item2 in xDocument.Descendants("TimeAdded"))
				{
					if (dateTime.HasValue)
					{
						ULS.SendTraceTag(4315105u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Multiple timeAdded values detected. This should not happen:'{0}'", serializedXML);
					}
					dateTime = new DateTime(long.Parse(item2.Value, CultureInfo.InvariantCulture));
				}
				if (text != null && dateTime.HasValue)
				{
					changeToken = new ChangeToken();
					changeToken.ContentPartitionChangeToken = text;
					changeToken.TimeAdded = dateTime.Value;
					return changeToken;
				}
				ULS.SendTraceTag(4315106u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to deserialize ChangeToken: '{0}'", serializedXML);
			}
			catch (Exception ex)
			{
				ULS.SendTraceWithCallStackTag(4315107u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to create datetime for change token, due to '{0}'. This may cause full crawl of furls: '{1}'", ex.GetType().Name, ex);
			}
		}
		return changeToken;
	}
}
