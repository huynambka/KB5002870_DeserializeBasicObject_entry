using System;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037C7 RID: 14279
	internal class WebServiceTypeReflector : DotNetTypeReflector
	{
		// Token: 0x060210DF RID: 135391 RVA: 0x00B7B2DD File Offset: 0x00B794DD
		protected WebServiceTypeReflector()
		{
		}

		// Token: 0x1700A7BD RID: 42941
		// (get) Token: 0x060210E0 RID: 135392 RVA: 0x00B7B2E8 File Offset: 0x00B794E8
		public new static ITypeReflector Instance
		{
			get
			{
				if (WebServiceTypeReflector.instance == null)
				{
					lock (WebServiceTypeReflector.sync)
					{
						if (WebServiceTypeReflector.instance == null)
						{
							WebServiceTypeReflector.instance = new WebServiceTypeReflector();
						}
					}
				}
				return WebServiceTypeReflector.instance;
			}
		}

		// Token: 0x060210E1 RID: 135393 RVA: 0x00B7B340 File Offset: 0x00B79540
		protected override object InstantiateType(Type type, ITypeDescriptor typeDescriptor)
		{
			if (type.Equals(typeof(DataRow)))
			{
				return new DataTable
				{
					Locale = CultureInfo.InvariantCulture
				}.NewRow();
			}
			return base.InstantiateType(type, typeDescriptor);
		}

		// Token: 0x060210E2 RID: 135394 RVA: 0x00B7B380 File Offset: 0x00B79580
		protected override void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, ITypeDescriptor typeDescriptor)
		{
			DataRow dataRow = instance as DataRow;
			if (dataRow != null)
			{
				DataTable table = dataRow.Table;
				DataColumn dataColumn;
				if (!table.Columns.Contains(typeDescriptor.Name))
				{
					dataColumn = new DataColumn(typeDescriptor.Name, this.GetDotNetType(typeDescriptor));
					table.Columns.Add(dataColumn);
				}
				dataColumn = table.Columns[typeDescriptor.Name];
				dataRow[dataColumn] = value;
				return;
			}
			base.SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
		}

		// Token: 0x0401AC9B RID: 109723
		private static object sync = new object();

		// Token: 0x0401AC9C RID: 109724
		private static WebServiceTypeReflector instance;
	}
}
