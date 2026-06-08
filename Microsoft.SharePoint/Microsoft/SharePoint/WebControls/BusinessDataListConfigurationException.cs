using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003563 RID: 13667
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class BusinessDataListConfigurationException : BusinessDataException
	{
		// Token: 0x0601FCC8 RID: 130248 RVA: 0x00B0384D File Offset: 0x00B01A4D
		public BusinessDataListConfigurationException()
		{
		}

		// Token: 0x0601FCC9 RID: 130249 RVA: 0x00B03855 File Offset: 0x00B01A55
		public BusinessDataListConfigurationException(string message)
			: base(message)
		{
		}

		// Token: 0x0601FCCA RID: 130250 RVA: 0x00B0385E File Offset: 0x00B01A5E
		public BusinessDataListConfigurationException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0601FCCB RID: 130251 RVA: 0x00B03868 File Offset: 0x00B01A68
		protected BusinessDataListConfigurationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
