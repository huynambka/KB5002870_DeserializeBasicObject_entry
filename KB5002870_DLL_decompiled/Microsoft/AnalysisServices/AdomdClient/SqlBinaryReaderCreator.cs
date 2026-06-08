using System.IO;
using System.Reflection;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

internal static class SqlBinaryReaderCreator
{
	private static MethodInfo createSqlReaderMethodInfo;

	static SqlBinaryReaderCreator()
	{
		createSqlReaderMethodInfo = typeof(XmlReader).GetMethod("CreateSqlReader", BindingFlags.Static | BindingFlags.NonPublic);
	}

	internal static XmlReader CreateReader(Stream stream)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		object[] parameters = new object[3] { stream, xmlReaderSettings, null };
		return (XmlReader)createSqlReaderMethodInfo.Invoke(null, parameters);
	}
}
