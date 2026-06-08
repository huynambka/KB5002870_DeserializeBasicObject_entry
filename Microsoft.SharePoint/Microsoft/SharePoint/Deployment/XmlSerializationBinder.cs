using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018B9 RID: 6329
	internal class XmlSerializationBinder : SerializationBinder
	{
		// Token: 0x06010020 RID: 65568 RVA: 0x00650680 File Offset: 0x0064E880
		public override Type BindToType(string assemblyName, string typeName)
		{
			Type type;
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
				type = Type.GetType(string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.{0}", new object[] { typeName }));
			}
			if (type == null)
			{
				throw new ArgumentException("Type was not resolvable");
			}
			return type;
		}
	}
}
