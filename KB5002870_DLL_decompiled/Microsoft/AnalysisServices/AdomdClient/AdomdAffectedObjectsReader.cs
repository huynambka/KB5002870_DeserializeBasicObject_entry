using System.Data;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdAffectedObjectsReader : AdomdDataReader
{
	public int BaseVersion { get; private set; }

	public int CurrentVersion { get; private set; }

	public string Database { get; private set; }

	internal AdomdAffectedObjectsReader(XmlReader xmlReader, CommandBehavior commandBehavior, AdomdConnection connection)
		: base(xmlReader, commandBehavior, connection, readerAtRoot: true)
	{
		GetAttributes();
	}

	private void GetAttributes()
	{
		string value = null;
		string value2 = null;
		string value3 = null;
		if (base.XmlaDataReader.TopLevelAttributes != null)
		{
			base.XmlaDataReader.TopLevelAttributes.TryGetValue("BaseVersion", out value);
			base.XmlaDataReader.TopLevelAttributes.TryGetValue("CurrentVersion", out value2);
			base.XmlaDataReader.TopLevelAttributes.TryGetValue("name", out value3);
		}
		if (!string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(value2))
		{
			if (string.IsNullOrEmpty(value3))
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Missing name attribute");
			}
			if (string.IsNullOrEmpty(value) || !int.TryParse(value, out var result))
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Invalid or missing BaseVersion attribute");
			}
			if (string.IsNullOrEmpty(value2) || !int.TryParse(value2, out var result2))
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Invalid or missing CurrentVersion attribute");
			}
			Database = value3;
			BaseVersion = result;
			CurrentVersion = result2;
		}
	}
}
