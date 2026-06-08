using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E71 RID: 3697
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ResolveNamesResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F7F RID: 12159
		// (get) Token: 0x06009BF7 RID: 39927 RVA: 0x0040B2F5 File Offset: 0x004094F5
		// (set) Token: 0x06009BF8 RID: 39928 RVA: 0x0040B2FD File Offset: 0x004094FD
		[XmlElement(Order = 0)]
		public ArrayOfResolutionType ResolutionSet
		{
			get
			{
				return this.resolutionSetField;
			}
			set
			{
				this.resolutionSetField = value;
			}
		}

		// Token: 0x04005939 RID: 22841
		private ArrayOfResolutionType resolutionSetField;
	}
}
