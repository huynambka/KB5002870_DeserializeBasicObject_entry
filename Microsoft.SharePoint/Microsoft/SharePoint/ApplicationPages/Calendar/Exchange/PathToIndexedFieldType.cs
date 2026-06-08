using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E2F RID: 3631
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class PathToIndexedFieldType : BasePathToElementType
	{
		// Token: 0x17002EEF RID: 12015
		// (get) Token: 0x06009AA2 RID: 39586 RVA: 0x0040A7BD File Offset: 0x004089BD
		// (set) Token: 0x06009AA3 RID: 39587 RVA: 0x0040A7C5 File Offset: 0x004089C5
		[XmlAttribute]
		public DictionaryURIType FieldURI
		{
			get
			{
				return this.fieldURIField;
			}
			set
			{
				this.fieldURIField = value;
			}
		}

		// Token: 0x17002EF0 RID: 12016
		// (get) Token: 0x06009AA4 RID: 39588 RVA: 0x0040A7CE File Offset: 0x004089CE
		// (set) Token: 0x06009AA5 RID: 39589 RVA: 0x0040A7D6 File Offset: 0x004089D6
		[XmlAttribute]
		public string FieldIndex
		{
			get
			{
				return this.fieldIndexField;
			}
			set
			{
				this.fieldIndexField = value;
			}
		}

		// Token: 0x040057B6 RID: 22454
		private DictionaryURIType fieldURIField;

		// Token: 0x040057B7 RID: 22455
		private string fieldIndexField;
	}
}
