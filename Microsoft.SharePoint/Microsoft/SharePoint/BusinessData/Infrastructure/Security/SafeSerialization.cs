using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Security
{
	// Token: 0x0200361E RID: 13854
	internal class SafeSerialization
	{
		// Token: 0x0200361F RID: 13855
		public class AllowList
		{
			// Token: 0x06020373 RID: 131955 RVA: 0x00B2A275 File Offset: 0x00B28475
			public AllowList(IEnumerable<Type> allowList)
			{
				this.List = allowList;
			}

			// Token: 0x0401A51A RID: 107802
			public readonly IEnumerable<Type> List;
		}

		// Token: 0x02003620 RID: 13856
		public sealed class ValidatingBinder : SerializationBinder
		{
			// Token: 0x06020374 RID: 131956 RVA: 0x00B2A284 File Offset: 0x00B28484
			public ValidatingBinder(SafeSerialization.AllowList allowList, bool allowAllEnums, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback)
			{
				this.m_allowList = ((allowList != null) ? new HashSet<Type>(allowList.List) : new HashSet<Type>());
				this.m_allowAllEnums = allowAllEnums;
				this.m_typeEncounteredCallback = typeEncounteredCallback;
			}

			// Token: 0x06020375 RID: 131957 RVA: 0x00B2A2B8 File Offset: 0x00B284B8
			public override Type BindToType(string assemblyName, string typeName)
			{
				Type type = Type.GetType(string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[] { typeName, assemblyName }));
				string text = ((type != null) ? type.FullName : string.Empty);
				SafeSerialization.FilterDecision filterDecision = SafeSerialization.FilterDecision.Deny;
				if (type != null && (this.m_allowList.Contains(type) || (this.m_allowAllEnums && type.IsEnum)))
				{
					filterDecision = SafeSerialization.FilterDecision.Allow;
				}
				if (this.m_typeEncounteredCallback != null)
				{
					this.m_typeEncounteredCallback(text, filterDecision);
				}
				if (filterDecision == SafeSerialization.FilterDecision.Deny)
				{
					throw new SafeSerialization.BlockedTypeException(text);
				}
				return type;
			}

			// Token: 0x0401A51B RID: 107803
			private HashSet<Type> m_allowList;

			// Token: 0x0401A51C RID: 107804
			private SafeSerialization.TypeEncounteredDelegate m_typeEncounteredCallback;

			// Token: 0x0401A51D RID: 107805
			private bool m_allowAllEnums;
		}

		// Token: 0x02003621 RID: 13857
		public enum FilterDecision
		{
			// Token: 0x0401A51F RID: 107807
			Allow,
			// Token: 0x0401A520 RID: 107808
			Deny
		}

		// Token: 0x02003622 RID: 13858
		// (Invoke) Token: 0x06020377 RID: 131959
		public delegate void TypeEncounteredDelegate(string fullName, SafeSerialization.FilterDecision decision);

		// Token: 0x02003623 RID: 13859
		[Serializable]
		public sealed class BlockedTypeException : ApplicationException
		{
			// Token: 0x0602037A RID: 131962 RVA: 0x00B2A34D File Offset: 0x00B2854D
			public BlockedTypeException(string message)
				: base(message)
			{
			}

			// Token: 0x0602037B RID: 131963 RVA: 0x00B2A356 File Offset: 0x00B28556
			private BlockedTypeException(SerializationInfo si, StreamingContext sc)
				: base(si, sc)
			{
			}
		}
	}
}
