using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E56 RID: 3670
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class NotType : SearchExpressionType
	{
		// Token: 0x17002F4F RID: 12111
		// (get) Token: 0x06009B7F RID: 39807 RVA: 0x0040AF05 File Offset: 0x00409105
		// (set) Token: 0x06009B80 RID: 39808 RVA: 0x0040AF0D File Offset: 0x0040910D
		[XmlElement("Or", typeof(OrType), Order = 0)]
		[XmlElement("IsGreaterThanOrEqualTo", typeof(IsGreaterThanOrEqualToType), Order = 0)]
		[XmlElement("And", typeof(AndType), Order = 0)]
		[XmlElement("Contains", typeof(ContainsExpressionType), Order = 0)]
		[XmlElement("Excludes", typeof(ExcludesType), Order = 0)]
		[XmlElement("Exists", typeof(ExistsType), Order = 0)]
		[XmlElement("IsEqualTo", typeof(IsEqualToType), Order = 0)]
		[XmlElement("IsGreaterThan", typeof(IsGreaterThanType), Order = 0)]
		[XmlElement("Not", typeof(NotType), Order = 0)]
		[XmlElement("SearchExpression", typeof(SearchExpressionType), Order = 0)]
		[XmlElement("IsLessThanOrEqualTo", typeof(IsLessThanOrEqualToType), Order = 0)]
		[XmlElement("IsNotEqualTo", typeof(IsNotEqualToType), Order = 0)]
		[XmlElement("IsLessThan", typeof(IsLessThanType), Order = 0)]
		public SearchExpressionType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x040058FA RID: 22778
		private SearchExpressionType itemField;
	}
}
