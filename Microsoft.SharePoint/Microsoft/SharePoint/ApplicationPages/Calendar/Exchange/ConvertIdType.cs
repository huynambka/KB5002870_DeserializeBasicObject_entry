using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE9 RID: 3817
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ConvertIdType : BaseRequestType
	{
		// Token: 0x17003048 RID: 12360
		// (get) Token: 0x06009DF4 RID: 40436 RVA: 0x0040C3A6 File Offset: 0x0040A5A6
		// (set) Token: 0x06009DF5 RID: 40437 RVA: 0x0040C3AE File Offset: 0x0040A5AE
		[XmlArrayItem("AlternateId", typeof(AlternateIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 0)]
		[XmlArrayItem("AlternatePublicFolderId", typeof(AlternatePublicFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("AlternatePublicFolderItemId", typeof(AlternatePublicFolderItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public AlternateIdBaseType[] SourceIds
		{
			get
			{
				return this.sourceIdsField;
			}
			set
			{
				this.sourceIdsField = value;
			}
		}

		// Token: 0x17003049 RID: 12361
		// (get) Token: 0x06009DF6 RID: 40438 RVA: 0x0040C3B7 File Offset: 0x0040A5B7
		// (set) Token: 0x06009DF7 RID: 40439 RVA: 0x0040C3BF File Offset: 0x0040A5BF
		[XmlAttribute]
		public IdFormatType DestinationFormat
		{
			get
			{
				return this.destinationFormatField;
			}
			set
			{
				this.destinationFormatField = value;
			}
		}

		// Token: 0x04005A53 RID: 23123
		private AlternateIdBaseType[] sourceIdsField;

		// Token: 0x04005A54 RID: 23124
		private IdFormatType destinationFormatField;
	}
}
