using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Security;

internal class SafeSerialization
{
	public class AllowList
	{
		public readonly IEnumerable<Type> List;

		public AllowList(IEnumerable<Type> allowList)
		{
			List = allowList;
		}
	}

	public sealed class ValidatingBinder : SerializationBinder
	{
		private HashSet<Type> m_allowList;

		private TypeEncounteredDelegate m_typeEncounteredCallback;

		private bool m_allowAllEnums;

		public ValidatingBinder(AllowList allowList, bool allowAllEnums, TypeEncounteredDelegate typeEncounteredCallback)
		{
			m_allowList = ((allowList != null) ? new HashSet<Type>(allowList.List) : new HashSet<Type>());
			m_allowAllEnums = allowAllEnums;
			m_typeEncounteredCallback = typeEncounteredCallback;
		}

		public override Type BindToType(string assemblyName, string typeName)
		{
			Type type = Type.GetType(string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2] { typeName, assemblyName }));
			string text = ((type != null) ? type.FullName : string.Empty);
			FilterDecision filterDecision = FilterDecision.Deny;
			if (type != null && (m_allowList.Contains(type) || (m_allowAllEnums && type.IsEnum)))
			{
				filterDecision = FilterDecision.Allow;
			}
			if (m_typeEncounteredCallback != null)
			{
				m_typeEncounteredCallback(text, filterDecision);
			}
			if (filterDecision == FilterDecision.Deny)
			{
				throw new BlockedTypeException(text);
			}
			return type;
		}
	}

	public enum FilterDecision
	{
		Allow,
		Deny
	}

	public delegate void TypeEncounteredDelegate(string fullName, FilterDecision decision);

	[Serializable]
	public sealed class BlockedTypeException : ApplicationException
	{
		public BlockedTypeException(string message)
			: base(message)
		{
		}

		private BlockedTypeException(SerializationInfo si, StreamingContext sc)
			: base(si, sc)
		{
		}
	}
}
