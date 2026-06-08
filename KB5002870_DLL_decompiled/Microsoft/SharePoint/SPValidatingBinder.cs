using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

public sealed class SPValidatingBinder : SerializationBinder
{
	private HashSet<Type> m_hsAllowList;

	private bool m_allowAllEnums;

	private bool m_throwException;

	private string m_additionalMessage;

	public SPValidatingBinder(IEnumerable<Type> allowList, bool allowAllEnums, bool throwException = true, string additionalMessage = null)
	{
		m_hsAllowList = ((allowList != null) ? new HashSet<Type>(allowList) : new HashSet<Type>());
		m_allowAllEnums = allowAllEnums;
		m_throwException = throwException;
		m_additionalMessage = additionalMessage;
	}

	public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
	{
		throw new NotImplementedException();
	}

	public override Type BindToType(string assemblyName, string typeName)
	{
		Type type = Type.GetType(string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2] { typeName, assemblyName }));
		string text = ((type != null) ? type.FullName : string.Empty);
		bool flag = false;
		if (type != null && (m_hsAllowList.Contains(type) || (m_allowAllEnums && type.IsEnum)))
		{
			flag = true;
		}
		if (!flag)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "SPValidatingBinder: blocked type {0} denied.", new object[1] { (text != null) ? text : "Unknown" });
			ULS.SendTraceTag(594891035u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
			if (!string.IsNullOrEmpty(m_additionalMessage))
			{
				ULS.SendTraceTag(545784972u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Join(" ", text2, m_additionalMessage));
			}
			throw new SafeSerialization.BlockedTypeException(text2);
		}
		return type;
	}
}
