using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000554 RID: 1364
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "BindingRedirectionException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class BindingRedirectionException : MsolAdministrationException
	{
		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003346 RID: 13126 RVA: 0x001F7565 File Offset: 0x001F5765
		// (set) Token: 0x06003347 RID: 13127 RVA: 0x001F756D File Offset: 0x001F576D
		[DataMember]
		public string[] Locations
		{
			get
			{
				return this.LocationsField;
			}
			set
			{
				this.LocationsField = value;
			}
		}

		// Token: 0x040022F1 RID: 8945
		private string[] LocationsField;
	}
}
