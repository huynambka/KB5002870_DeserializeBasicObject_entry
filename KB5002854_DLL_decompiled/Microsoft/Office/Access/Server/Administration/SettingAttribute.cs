using System;
using System.Reflection;

namespace Microsoft.Office.Access.Server.Administration;

internal sealed class SettingAttribute : Attribute
{
	internal enum Group
	{
		[Group("ListsAndQueries")]
		ListsAndQueries,
		[Group("ApplicationObjects")]
		ApplicationObjects,
		[Group("SessionManagement")]
		SessionManagement,
		[Group("MemoryUtilization")]
		MemoryUtilization,
		[Group("Templates")]
		Templates,
		[Group("ExcelServices")]
		ExcelServices
	}

	internal sealed class GroupAttribute : Attribute
	{
		private string m_groupName;

		private string m_commandName;

		internal string GroupName => m_groupName;

		internal string CommandName => m_commandName;

		internal GroupAttribute(string groupName)
			: this(groupName, groupName)
		{
		}

		internal GroupAttribute(string groupName, string commandName)
		{
			ExceptionHelper.VerifyStringArgumentValid(groupName, "groupName");
			ExceptionHelper.VerifyStringArgumentValid(commandName, "commandName");
			m_groupName = groupName;
			m_commandName = commandName;
		}

		internal static GroupAttribute GetGroupAttribute(Group group)
		{
			MemberInfo[] member = typeof(Group).GetMember(group.ToString());
			object[] customAttributes = member[0].GetCustomAttributes(typeof(GroupAttribute), inherit: true);
			return customAttributes[0] as GroupAttribute;
		}
	}

	private string m_id;

	private Group m_group;

	private StringManager.StringId m_helpTextId;

	private int m_order;

	private StringManager.StringId? m_syntaxHelpDescription;

	private string m_argumentName;

	private bool m_required;

	internal string Id => m_id;

	internal string ArgumentName => m_argumentName;

	internal string GroupName => GroupAttr.GroupName;

	internal string CommandName => GroupAttr.CommandName;

	internal string HelpText => StringManager.GetString(m_helpTextId, false, StringManager.EncodingType.NoEncoding);

	internal string SyntaxHelpDescription => StringManager.GetString(m_syntaxHelpDescription.Value, false, StringManager.EncodingType.NoEncoding);

	internal int Order => m_order;

	internal bool Required => m_required;

	private GroupAttribute GroupAttr => GroupAttribute.GetGroupAttribute(m_group);

	internal SettingAttribute(string id, Group group)
		: this(id, group, string.Empty, StringManager.StringId.InternalError, -1)
	{
	}

	internal SettingAttribute(string id, Group group, string argumentName)
		: this(id, group, argumentName, StringManager.StringId.InternalError, -1)
	{
	}

	internal SettingAttribute(string id, Group group, string argumentName, StringManager.StringId helpTextId, int order)
		: this(id, group, argumentName, helpTextId, order, null)
	{
	}

	internal SettingAttribute(string id, Group group, string argumentName, StringManager.StringId helpTextId, int order, object syntaxHelpDescription)
		: this(id, group, argumentName, helpTextId, order, syntaxHelpDescription, required: false)
	{
	}

	internal SettingAttribute(string id, Group group, string argumentName, StringManager.StringId helpTextId, int order, object syntaxHelpDescription, bool required)
	{
		m_id = id;
		m_group = group;
		m_argumentName = argumentName;
		m_helpTextId = helpTextId;
		m_order = order;
		if (syntaxHelpDescription != null)
		{
			m_syntaxHelpDescription = (StringManager.StringId)syntaxHelpDescription;
		}
		m_required = required;
	}
}
