using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal struct FileProperty : IBinarySerializable
{
	private string _strName;

	private string _strValue;

	private string _strType;

	internal string Name => _strName;

	internal string Value => _strValue;

	internal string Type => _strType;

	internal FileProperty(string strName, string strValue, string strType)
	{
		_strName = strName;
		_strValue = strValue;
		_strType = strType;
	}

	internal FileProperty(EnhancedBinaryReader reader)
	{
		_strName = reader.ReadString();
		_strValue = reader.ReadString();
		_strType = reader.ReadString();
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_strName);
		writer.Write(_strValue);
		writer.Write(_strType);
	}
}
