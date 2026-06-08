using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000496 RID: 1174
	[DataContract(Name = "GetConfigurationSettingsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetConfigurationSettingsResponse : Response
	{
		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003156 RID: 12630 RVA: 0x001F654C File Offset: 0x001F474C
		// (set) Token: 0x06003157 RID: 12631 RVA: 0x001F6554 File Offset: 0x001F4754
		[DataMember]
		public ConfigurationSettings ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x04002258 RID: 8792
		private ConfigurationSettings ReturnValueField;
	}
}
