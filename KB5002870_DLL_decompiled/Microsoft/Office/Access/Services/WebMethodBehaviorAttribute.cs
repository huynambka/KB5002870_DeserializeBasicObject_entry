using System;
using System.Reflection;

namespace Microsoft.Office.Access.Services;

[CLSCompliant(false)]
internal sealed class WebMethodBehaviorAttribute : Attribute
{
	private static WebMethodBehaviorAttribute[] s_webMethodBehavior = InitializeWebMethodBehaviorAttributes();

	private WebMethodBehaviorType m_webMethodBehaviorType;

	internal bool LocksSession => (m_webMethodBehaviorType & WebMethodBehaviorType.LocksSession) != 0;

	internal bool RequiresWritePermission => (m_webMethodBehaviorType & WebMethodBehaviorType.RequiresWritePermission) != 0;

	internal bool ForcesOpenSession => (m_webMethodBehaviorType & WebMethodBehaviorType.ForcesOpenSession) != 0;

	internal bool AllowRetryFailover => (m_webMethodBehaviorType & WebMethodBehaviorType.AllowRetryFailover) == WebMethodBehaviorType.AllowRetryFailover;

	internal bool RequiresInMemorySession => (m_webMethodBehaviorType & WebMethodBehaviorType.DoesNotRequireInMemorySession) == 0;

	internal bool RequiresInMemorySessionSite => (m_webMethodBehaviorType & WebMethodBehaviorType.DoesNotRequireInMemorySessionSite) == 0;

	internal bool AllocatesOnlyTemporaryMemory => !ForcesOpenSession;

	internal bool CreatesRequest => (m_webMethodBehaviorType & WebMethodBehaviorType.DoesNotCreateRequest) == 0;

	internal bool RequiresReadyWorkbook => (m_webMethodBehaviorType & WebMethodBehaviorType.RequiresReadyWorkbook) != 0;

	internal bool ClosesSession => (m_webMethodBehaviorType & WebMethodBehaviorType.ClosesSession) != 0;

	internal WebMethodBehaviorAttribute()
	{
	}

	internal WebMethodBehaviorAttribute(WebMethodBehaviorType webMethodBehaviorType)
	{
		m_webMethodBehaviorType = webMethodBehaviorType;
	}

	internal static WebMethodBehaviorAttribute GetBehavior(WebMethodType webMethodType)
	{
		return s_webMethodBehavior[(int)webMethodType];
	}

	internal static WebMethodBehaviorAttribute GetWebMethodBehavior(WebMethodType webMethodType)
	{
		return GetBehavior(webMethodType);
	}

	private static WebMethodBehaviorAttribute[] InitializeWebMethodBehaviorAttributes()
	{
		FieldInfo[] fields = typeof(WebMethodType).GetFields();
		WebMethodBehaviorAttribute[] array = new WebMethodBehaviorAttribute[fields.Length];
		for (int i = 0; i < fields.Length; i++)
		{
			if (fields[i].FieldType.Equals(typeof(WebMethodType)))
			{
				object[] customAttributes = fields[i].GetCustomAttributes(typeof(WebMethodBehaviorAttribute), inherit: false);
				int num = (int)fields[i].GetValue(null);
				if (customAttributes.Length > 0)
				{
					array[num] = (WebMethodBehaviorAttribute)customAttributes[0];
				}
				else
				{
					array[num] = new WebMethodBehaviorAttribute();
				}
			}
		}
		return array;
	}
}
