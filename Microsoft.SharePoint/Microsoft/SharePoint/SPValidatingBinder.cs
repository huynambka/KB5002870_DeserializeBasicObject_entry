using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001627 RID: 5671
	public sealed class SPValidatingBinder : SerializationBinder
	{
		// Token: 0x0600E71D RID: 59165 RVA: 0x005AA5BC File Offset: 0x005A87BC
		public SPValidatingBinder(IEnumerable<Type> allowList, bool allowAllEnums, bool throwException = true, string additionalMessage = null)
		{
			this.m_hsAllowList = ((allowList != null) ? new HashSet<Type>(allowList) : new HashSet<Type>());
			this.m_allowAllEnums = allowAllEnums;
			this.m_throwException = throwException;
			this.m_additionalMessage = additionalMessage;
		}

		// Token: 0x0600E71E RID: 59166 RVA: 0x005AA5F0 File Offset: 0x005A87F0
		public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600E71F RID: 59167 RVA: 0x005AA5F8 File Offset: 0x005A87F8
		public override Type BindToType(string assemblyName, string typeName)
		{
			Type type = Type.GetType(string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[] { typeName, assemblyName }));
			string text = ((type != null) ? type.FullName : string.Empty);
			bool flag = false;
			if (type != null && (this.m_hsAllowList.Contains(type) || (this.m_allowAllEnums && type.IsEnum)))
			{
				flag = true;
			}
			if (!flag)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "SPValidatingBinder: blocked type {0} denied.", new object[] { (text != null) ? text : "Unknown" });
				ULS.SendTraceTag(594891035U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
				if (!string.IsNullOrEmpty(this.m_additionalMessage))
				{
					ULS.SendTraceTag(545784972U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Join(" ", new string[] { text2, this.m_additionalMessage }));
				}
				throw new SafeSerialization.BlockedTypeException(text2);
			}
			return type;
		}

		// Token: 0x04009154 RID: 37204
		private HashSet<Type> m_hsAllowList;

		// Token: 0x04009155 RID: 37205
		private bool m_allowAllEnums;

		// Token: 0x04009156 RID: 37206
		private bool m_throwException;

		// Token: 0x04009157 RID: 37207
		private string m_additionalMessage;
	}
}
