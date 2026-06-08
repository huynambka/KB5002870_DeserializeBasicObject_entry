using System;
using System.Reflection;

namespace Microsoft.Office.Access.Services;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
internal sealed class AllowedAccessServerMessagesAttribute : Attribute
{
	private AllowedMessagesGroup m_allowedMessagesGroup;

	private AccessServerMessageId[] m_allowedMessageIds;

	internal AllowedAccessServerMessagesAttribute(params AccessServerMessageId[] allowedMessages)
	{
		m_allowedMessageIds = allowedMessages;
	}

	internal AllowedAccessServerMessagesAttribute(AllowedMessagesGroup allowedMessagesGroup)
	{
		m_allowedMessagesGroup = allowedMessagesGroup;
	}

	internal static bool IsAllowedMessage(WebMethodType webMethodType, AccessServerMessageId messageId)
	{
		AllowedAccessServerMessagesAttribute[] array = FindAllowedMessagesAttributes(webMethodType);
		if (array.Length == 0)
		{
			return IsAllowedMessageInternal(AllowedMessagesGroup.Default, messageId);
		}
		return IsAllowedMessageInternal(array, messageId);
	}

	private static bool IsAllowedMessageInternal<T>(T enumTypeField, AccessServerMessageId accessServerMessageId)
	{
		AllowedAccessServerMessagesAttribute[] allowedMessagesAttrs = FindAllowedMessagesAttributes(enumTypeField);
		return IsAllowedMessageInternal(allowedMessagesAttrs, accessServerMessageId);
	}

	private static bool IsAllowedMessageInternal(AllowedAccessServerMessagesAttribute[] allowedMessagesAttrs, AccessServerMessageId accessServerMessageId)
	{
		if (allowedMessagesAttrs.Length == 0)
		{
			return false;
		}
		bool flag = false;
		foreach (AllowedAccessServerMessagesAttribute allowedAccessServerMessagesAttribute in allowedMessagesAttrs)
		{
			if (allowedAccessServerMessagesAttribute.m_allowedMessageIds != null)
			{
				flag = Array.Exists(allowedAccessServerMessagesAttribute.m_allowedMessageIds, (AccessServerMessageId id) => id == accessServerMessageId);
			}
			if (!flag && allowedAccessServerMessagesAttribute.m_allowedMessagesGroup != AllowedMessagesGroup.Empty)
			{
				flag = IsAllowedMessageInternal(allowedAccessServerMessagesAttribute.m_allowedMessagesGroup, accessServerMessageId);
			}
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	private static AllowedAccessServerMessagesAttribute[] FindAllowedMessagesAttributes<EnumType>(EnumType enumTypeField)
	{
		FieldInfo field = typeof(EnumType).GetField(enumTypeField.ToString());
		return Array.ConvertAll(Attribute.GetCustomAttributes(field, typeof(AllowedAccessServerMessagesAttribute)), (Attribute attr) => (AllowedAccessServerMessagesAttribute)attr);
	}
}
