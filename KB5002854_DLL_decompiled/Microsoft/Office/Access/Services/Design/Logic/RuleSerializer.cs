using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Access.SharedClient.Logic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Logic;

internal class RuleSerializer
{
	private readonly DataContractSerializer m_serializer = new DataContractSerializer(typeof(Rule));

	public string Serialize(Rule rule)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream(8192);
			using StreamReader streamReader = new StreamReader(memoryStream);
			m_serializer.WriteObject(memoryStream, rule);
			memoryStream.Flush();
			memoryStream.Position = 0L;
			return streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6571217u, ULSCat.msoulscat_ACCSRV_Design, ex, "Exception serializing Rule object.");
			throw;
		}
	}

	public Rule Deserialize(string rule)
	{
		try
		{
			using XmlReader reader = XmlUtilities.CreateXmlReader(null, rule, validate: false);
			return (Rule)m_serializer.ReadObject(reader);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6571218u, ULSCat.msoulscat_ACCSRV_Design, ex, "Exception deserializing Rule object.");
			throw;
		}
	}
}
