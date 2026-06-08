using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class XmlSerializationBinder : SerializationBinder
{
	public override Type BindToType(string assemblyName, string typeName)
	{
		Type type = null;
		if (typeName == "ArrayList")
		{
			type = Type.GetType("System.Collections.ArrayList");
		}
		else if (typeName == "DictionaryEntry")
		{
			type = Type.GetType("System.Collections.DictionaryEntry");
		}
		else
		{
			assemblyName = "Microsoft.Sharepoint";
			type = Type.GetType(string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.{0}", new object[1] { typeName }));
		}
		if (type == null)
		{
			throw new ArgumentException("Type was not resolvable");
		}
		return type;
	}
}
