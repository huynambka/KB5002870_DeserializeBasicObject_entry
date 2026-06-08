using System;
using System.Reflection;

namespace Microsoft.Office.Access.Server;

internal sealed class ExcelServerSettingAttribute : Attribute
{
	internal enum Group
	{
		[Group("EcsExternalData")]
		EcsExternalData,
		[Group("EcsLoadBalancing")]
		EcsLoadBalancing,
		[Group("EcsSessionManagement")]
		EcsSessionManagement,
		[Group("EcsWorkbookCache")]
		EcsWorkbookCache,
		[Group("EcsSecurity")]
		EcsSecurity,
		[Group("EcsMemoryUtilization")]
		EcsMemoryUtilization,
		[Group("EcsFileTrustedLocations")]
		EcsFileTrustedLocations,
		[Group("EcsSafeDataProviders")]
		EcsSafeDataProviders,
		[Group("EcsTrustedDataConnectionLibraries")]
		EcsTrustedDataConnectionLibraries,
		[Group("EcsUserDefinedFunctions")]
		EcsUserDefinedFunctions,
		[Group("EcsBlockedExcelFileTypes")]
		EcsBlockedFileTypes
	}

	internal sealed class GroupAttribute : Attribute
	{
		private string m_groupName;

		internal string GroupName => m_groupName;

		internal GroupAttribute(string groupName)
		{
			ExceptionHelper.VerifyStringArgumentValid(groupName, "groupName");
			m_groupName = groupName;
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

	private string m_powershellName;

	private bool m_required;

	private bool m_powershellId;

	internal string Id => m_id;

	internal string ArgumentName => m_argumentName;

	internal string PowershellName
	{
		get
		{
			if (m_powershellName != null)
			{
				return m_powershellName;
			}
			return string.Empty;
		}
	}

	internal bool IsPowershellId => m_powershellId;

	internal string GroupName => GroupAttr.GroupName;

	internal string HelpText => StringManager.GetString(m_helpTextId, StringManager.EncodingType.NoEncoding);

	internal string SyntaxHelpDescription => StringManager.GetString(m_syntaxHelpDescription.Value, StringManager.EncodingType.NoEncoding);

	internal int Order => m_order;

	internal bool Required => m_required;

	private GroupAttribute GroupAttr => GroupAttribute.GetGroupAttribute(m_group);

	internal ExcelServerSettingAttribute(string id, Group group)
		: this(id, group, string.Empty, null, StringManager.StringId.InternalError, -1)
	{
	}

	internal ExcelServerSettingAttribute(string id, Group group, string argumentName, string powershellName, StringManager.StringId helpTextId, int order)
		: this(id, group, argumentName, powershellName, helpTextId, order, null)
	{
	}

	internal ExcelServerSettingAttribute(string id, Group group, string argumentName, string powershellName, StringManager.StringId helpTextId, int order, object syntaxHelpDescription)
		: this(id, group, argumentName, powershellName, helpTextId, order, syntaxHelpDescription, required: false)
	{
	}

	internal ExcelServerSettingAttribute(string id, Group group, string argumentName, string powershellName, StringManager.StringId helpTextId, int order, object syntaxHelpDescription, bool required)
		: this(id, group, argumentName, powershellName, helpTextId, order, syntaxHelpDescription, required, powershellId: false)
	{
	}

	internal ExcelServerSettingAttribute(string id, Group group, string argumentName, string powershellName, StringManager.StringId helpTextId, int order, object syntaxHelpDescription, bool required, bool powershellId)
	{
		m_id = id;
		m_group = group;
		m_argumentName = argumentName;
		m_powershellName = powershellName;
		m_helpTextId = helpTextId;
		m_order = order;
		if (syntaxHelpDescription != null)
		{
			m_syntaxHelpDescription = (StringManager.StringId)syntaxHelpDescription;
		}
		m_required = required;
		m_powershellId = powershellId;
	}
}
