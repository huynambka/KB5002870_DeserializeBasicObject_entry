using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B2 RID: 14258
	internal class WcfEndpointComponents
	{
		// Token: 0x06021020 RID: 135200 RVA: 0x00B71F3C File Offset: 0x00B7013C
		public WcfEndpointComponents(Type baseType, Binding endpointBinding, EndpointAddress address)
		{
			this.clientBaseType = baseType;
			this.binding = endpointBinding;
			this.endpointAddress = address;
		}

		// Token: 0x1700A7A2 RID: 42914
		// (get) Token: 0x06021021 RID: 135201 RVA: 0x00B71F59 File Offset: 0x00B70159
		// (set) Token: 0x06021022 RID: 135202 RVA: 0x00B71F61 File Offset: 0x00B70161
		public Type ClientBaseType
		{
			get
			{
				return this.clientBaseType;
			}
			set
			{
				this.clientBaseType = value;
			}
		}

		// Token: 0x1700A7A3 RID: 42915
		// (get) Token: 0x06021023 RID: 135203 RVA: 0x00B71F6A File Offset: 0x00B7016A
		// (set) Token: 0x06021024 RID: 135204 RVA: 0x00B71F72 File Offset: 0x00B70172
		public Binding Binding
		{
			get
			{
				return this.binding;
			}
			set
			{
				this.binding = value;
			}
		}

		// Token: 0x1700A7A4 RID: 42916
		// (get) Token: 0x06021025 RID: 135205 RVA: 0x00B71F7B File Offset: 0x00B7017B
		// (set) Token: 0x06021026 RID: 135206 RVA: 0x00B71F83 File Offset: 0x00B70183
		public EndpointAddress EndpointAddress
		{
			get
			{
				return this.endpointAddress;
			}
			set
			{
				this.endpointAddress = value;
			}
		}

		// Token: 0x0401AC37 RID: 109623
		private Type clientBaseType;

		// Token: 0x0401AC38 RID: 109624
		private Binding binding;

		// Token: 0x0401AC39 RID: 109625
		private EndpointAddress endpointAddress;
	}
}
