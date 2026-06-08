using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E50 RID: 3664
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[XmlInclude(typeof(OrType))]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(AndType))]
	[Serializable]
	public abstract class MultipleOperandBooleanExpressionType : SearchExpressionType
	{
		// Token: 0x17002F47 RID: 12103
		// (get) Token: 0x06009B6B RID: 39787 RVA: 0x0040AE5D File Offset: 0x0040905D
		// (set) Token: 0x06009B6C RID: 39788 RVA: 0x0040AE65 File Offset: 0x00409065
		[XmlElement("Exists", typeof(ExistsType), Order = 0)]
		[XmlElement("Not", typeof(NotType), Order = 0)]
		[XmlElement("And", typeof(AndType), Order = 0)]
		[XmlElement("Contains", typeof(ContainsExpressionType), Order = 0)]
		[XmlElement("Excludes", typeof(ExcludesType), Order = 0)]
		[XmlElement("IsEqualTo", typeof(IsEqualToType), Order = 0)]
		[XmlElement("IsGreaterThan", typeof(IsGreaterThanType), Order = 0)]
		[XmlElement("IsGreaterThanOrEqualTo", typeof(IsGreaterThanOrEqualToType), Order = 0)]
		[XmlElement("IsLessThan", typeof(IsLessThanType), Order = 0)]
		[XmlElement("IsLessThanOrEqualTo", typeof(IsLessThanOrEqualToType), Order = 0)]
		[XmlElement("IsNotEqualTo", typeof(IsNotEqualToType), Order = 0)]
		[XmlElement("Or", typeof(OrType), Order = 0)]
		[XmlElement("SearchExpression", typeof(SearchExpressionType), Order = 0)]
		public SearchExpressionType[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x040058E3 RID: 22755
		private SearchExpressionType[] itemsField;
	}
}
