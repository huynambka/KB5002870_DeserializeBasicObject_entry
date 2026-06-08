using System;
using System.Xml.Linq;

namespace System.Data
{
	// Token: 0x02000024 RID: 36
	internal static class Constants
	{
		// Token: 0x04000040 RID: 64
		private const string MSD_NS = "urn:schemas-microsoft-com:xml-msdata";

		// Token: 0x04000041 RID: 65
		private const string MSD_DATATYPE = "DataType";

		// Token: 0x04000042 RID: 66
		private const string MSD_EXPRESSION = "Expression";

		// Token: 0x04000043 RID: 67
		private const string MSD_INSTANCETYPE = "InstanceType";

		// Token: 0x04000044 RID: 68
		internal const string DATATABLE_BINARYFORMATTER_XMLSCHEMA = "XmlSchema";

		// Token: 0x04000045 RID: 69
		internal const string DATATABLE_BINARYFORMATTER_XMLDIFFGRAM = "XmlDiffGram";

		// Token: 0x04000046 RID: 70
		internal static readonly XName MSD_DATATYPE_XName = XName.Get("DataType", "urn:schemas-microsoft-com:xml-msdata");

		// Token: 0x04000047 RID: 71
		internal static readonly XName MSD_EXPRESSION_XName = XName.Get("Expression", "urn:schemas-microsoft-com:xml-msdata");

		// Token: 0x04000048 RID: 72
		internal static readonly XName MSD_INSTANCETYPE_XName = XName.Get("InstanceType", "urn:schemas-microsoft-com:xml-msdata");
	}
}
