using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E9 RID: 10729
	internal sealed class QnParameterTable : SqlDenaliExtendedEvent
	{
		// Token: 0x170080DA RID: 32986
		// (get) Token: 0x06019D70 RID: 105840 RVA: 0x0093DBA3 File Offset: 0x0093BDA3
		// (set) Token: 0x06019D71 RID: 105841 RVA: 0x0093DBAB File Offset: 0x0093BDAB
		public SqlserverQnParameterTableActivity Activity { get; set; }

		// Token: 0x170080DB RID: 32987
		// (get) Token: 0x06019D72 RID: 105842 RVA: 0x0093DBB4 File Offset: 0x0093BDB4
		// (set) Token: 0x06019D73 RID: 105843 RVA: 0x0093DBBC File Offset: 0x0093BDBC
		public string QueryNotificationXmlInformation { get; set; }

		// Token: 0x170080DC RID: 32988
		// (get) Token: 0x06019D74 RID: 105844 RVA: 0x0093DBC5 File Offset: 0x0093BDC5
		public override string EventName
		{
			get
			{
				return "sqlserver.qn_parameter_table";
			}
		}

		// Token: 0x06019D75 RID: 105845 RVA: 0x0093DBCC File Offset: 0x0093BDCC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Activity = (SqlserverQnParameterTableActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.QueryNotificationXmlInformation = value;
				return;
			default:
				return;
			}
		}
	}
}
