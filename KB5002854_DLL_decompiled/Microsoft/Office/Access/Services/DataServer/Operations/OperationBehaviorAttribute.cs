using System;
using System.Reflection;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal sealed class OperationBehaviorAttribute : Attribute
{
	private static OperationBehaviorAttribute[] s_operationBehaviorType = GetOperationBehaviorAttributes();

	private OperationBehaviorType m_operationBehaviorType;

	internal bool ConcurrentRequest => (m_operationBehaviorType & OperationBehaviorType.ConcurrentRequest) != 0;

	internal bool OutOfBand => (m_operationBehaviorType & OperationBehaviorType.OutOfBand) != 0;

	internal OperationBehaviorAttribute()
	{
	}

	internal OperationBehaviorAttribute(OperationBehaviorType operationBehaviorType)
	{
		m_operationBehaviorType = operationBehaviorType;
	}

	internal static OperationBehaviorAttribute GetOperationBehavior(WebMethodType webMethodType)
	{
		return s_operationBehaviorType[(int)webMethodType];
	}

	private static OperationBehaviorAttribute[] GetOperationBehaviorAttributes()
	{
		FieldInfo[] fields = typeof(WebMethodType).GetFields();
		OperationBehaviorAttribute[] array = new OperationBehaviorAttribute[fields.Length];
		for (int i = 0; i < fields.Length; i++)
		{
			if (fields[i].FieldType.Equals(typeof(WebMethodType)))
			{
				object[] customAttributes = fields[i].GetCustomAttributes(typeof(OperationBehaviorAttribute), inherit: false);
				int num = (int)fields[i].GetValue(null);
				if (customAttributes.Length > 0)
				{
					array[num] = (OperationBehaviorAttribute)customAttributes[0];
				}
				else
				{
					array[num] = new OperationBehaviorAttribute();
				}
			}
		}
		return array;
	}
}
