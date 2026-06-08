using System;

namespace Microsoft.SharePoint.Dsp
{
	// Token: 0x02002DE4 RID: 11748
	internal class ErrorCodes
	{
		// Token: 0x0601C7A0 RID: 116640 RVA: 0x009BAD1C File Offset: 0x009B8F1C
		private ErrorCodes()
		{
		}

		// Token: 0x04017BB1 RID: 97201
		internal const string SYNTAX = "Client.Dsp.Syntax";

		// Token: 0x04017BB2 RID: 97202
		internal const string FIELD = "Client.Dsp.Syntax.InvalidField";

		// Token: 0x04017BB3 RID: 97203
		internal const string LOCALHOST = "Client.Dsp.Syntax.DataRoot.Localhost";

		// Token: 0x04017BB4 RID: 97204
		internal const string AUTH = "Client.Dsp.Authentication";

		// Token: 0x04017BB5 RID: 97205
		internal const string SECURITY = "Client.Dsp.Security.CrossDomainDataAccess";

		// Token: 0x04017BB6 RID: 97206
		internal const string VERSION = "Client.Dsp.Version";

		// Token: 0x04017BB7 RID: 97207
		internal const string PARAM = "Client.Dsp.ParametersRequired";

		// Token: 0x04017BB8 RID: 97208
		internal const string INVALIDSITE = "Client.Dsp.InvalidSite";

		// Token: 0x04017BB9 RID: 97209
		internal const string EXEC = "Server.Dsp.QueryExecution";

		// Token: 0x04017BBA RID: 97210
		internal const string INVALIDOBJ = "Server.Dsp.QueryExecution.InvalidObject";

		// Token: 0x04017BBB RID: 97211
		internal const string INTERNAL = "Server.Dsp.InternalError";

		// Token: 0x04017BBC RID: 97212
		internal const string CONFIG = "Server.Dsp.Configuration";

		// Token: 0x04017BBD RID: 97213
		internal const string DISABLED = "Server.Dsp.Configuration.Disabled";

		// Token: 0x04017BBE RID: 97214
		internal const string PROVIDER = "Server.Dsp.Configuration.OleDbProviderDisabled";

		// Token: 0x04017BBF RID: 97215
		internal const string UPDATEDISABLED = "Server.Dsp.Configuration.UpdateDisabled";

		// Token: 0x04017BC0 RID: 97216
		internal const string CONNECT = "Server.Dsp.Connect";
	}
}
