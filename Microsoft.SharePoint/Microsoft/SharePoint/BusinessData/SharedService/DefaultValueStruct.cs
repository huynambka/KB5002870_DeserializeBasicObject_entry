using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003744 RID: 14148
	[DataContract(Name = "DefaultValueStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DefaultValueStruct : ComplexValueStruct
	{
		// Token: 0x06020BB7 RID: 134071 RVA: 0x00B5ADBA File Offset: 0x00B58FBA
		internal DefaultValueStruct(uint typeDescriptorId, uint methodInstanceId, string methodInstanceName, object value)
			: base(value, true)
		{
			this.methodInstanceName = methodInstanceName;
			this.methodInstanceId = methodInstanceId;
			this.typeDescriptorId = typeDescriptorId;
		}

		// Token: 0x06020BB8 RID: 134072 RVA: 0x00B5ADDA File Offset: 0x00B58FDA
		public DefaultValueStruct(uint typeDescriptorId, uint methodInstanceId, object value)
			: base(value, false)
		{
			this.methodInstanceId = methodInstanceId;
			this.typeDescriptorId = typeDescriptorId;
		}

		// Token: 0x1700A6CC RID: 42700
		// (get) Token: 0x06020BB9 RID: 134073 RVA: 0x00B5ADF2 File Offset: 0x00B58FF2
		// (set) Token: 0x06020BBA RID: 134074 RVA: 0x00B5ADFA File Offset: 0x00B58FFA
		public uint TypeDescriptorId
		{
			get
			{
				return this.typeDescriptorId;
			}
			set
			{
				this.typeDescriptorId = value;
			}
		}

		// Token: 0x1700A6CD RID: 42701
		// (get) Token: 0x06020BBB RID: 134075 RVA: 0x00B5AE03 File Offset: 0x00B59003
		// (set) Token: 0x06020BBC RID: 134076 RVA: 0x00B5AE0B File Offset: 0x00B5900B
		public uint MethodInstanceId
		{
			get
			{
				return this.methodInstanceId;
			}
			set
			{
				this.methodInstanceId = value;
			}
		}

		// Token: 0x1700A6CE RID: 42702
		// (get) Token: 0x06020BBD RID: 134077 RVA: 0x00B5AE14 File Offset: 0x00B59014
		// (set) Token: 0x06020BBE RID: 134078 RVA: 0x00B5AE1C File Offset: 0x00B5901C
		public string MethodInstanceName
		{
			get
			{
				return this.methodInstanceName;
			}
			set
			{
				this.methodInstanceName = value;
			}
		}

		// Token: 0x0401AA87 RID: 109191
		[DataMember]
		private uint typeDescriptorId;

		// Token: 0x0401AA88 RID: 109192
		[DataMember]
		private uint methodInstanceId;

		// Token: 0x0401AA89 RID: 109193
		[DataMember]
		private string methodInstanceName;
	}
}
