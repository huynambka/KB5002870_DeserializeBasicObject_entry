using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E4E RID: 3662
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class RestrictionType
	{
		// Token: 0x17002F46 RID: 12102
		// (get) Token: 0x06009B67 RID: 39783 RVA: 0x0040AE3C File Offset: 0x0040903C
		// (set) Token: 0x06009B68 RID: 39784 RVA: 0x0040AE44 File Offset: 0x00409044
		[XmlElement("Not", typeof(NotType), Order = 0)]
		[XmlElement("IsNotEqualTo", typeof(IsNotEqualToType), Order = 0)]
		[XmlElement("IsGreaterThan", typeof(IsGreaterThanType), Order = 0)]
		[XmlElement("SearchExpression", typeof(SearchExpressionType), Order = 0)]
		[XmlElement("IsLessThan", typeof(IsLessThanType), Order = 0)]
		[XmlElement("And", typeof(AndType), Order = 0)]
		[XmlElement("Contains", typeof(ContainsExpressionType), Order = 0)]
		[XmlElement("Excludes", typeof(ExcludesType), Order = 0)]
		[XmlElement("Exists", typeof(ExistsType), Order = 0)]
		[XmlElement("IsLessThanOrEqualTo", typeof(IsLessThanOrEqualToType), Order = 0)]
		[XmlElement("Or", typeof(OrType), Order = 0)]
		[XmlElement("IsGreaterThanOrEqualTo", typeof(IsGreaterThanOrEqualToType), Order = 0)]
		[XmlElement("IsEqualTo", typeof(IsEqualToType), Order = 0)]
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

		// Token: 0x040058E2 RID: 22754
		private SearchExpressionType itemField;
	}
}
