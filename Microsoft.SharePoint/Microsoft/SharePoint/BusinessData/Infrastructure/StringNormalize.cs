using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200360D RID: 13837
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class StringNormalize : InterpretedRule
	{
		// Token: 0x0602030E RID: 131854 RVA: 0x00B27CBF File Offset: 0x00B25EBF
		public StringNormalize(StringNormalize.Mode fromLob, StringNormalize.Mode toLob)
		{
			this.forward = (int)fromLob;
			this.backward = (int)toLob;
		}

		// Token: 0x0602030F RID: 131855 RVA: 0x00B27CD5 File Offset: 0x00B25ED5
		internal StringNormalize(bool bdcnull, bool backendNull)
		{
			this.forward = (bdcnull ? 2 : 1);
			this.backward = (backendNull ? 2 : 1);
		}

		// Token: 0x06020310 RID: 131856 RVA: 0x00B27CF7 File Offset: 0x00B25EF7
		private StringNormalize()
		{
		}

		// Token: 0x1700A4EB RID: 42219
		// (get) Token: 0x06020311 RID: 131857 RVA: 0x00B27CFF File Offset: 0x00B25EFF
		public StringNormalize.Mode FromLob
		{
			get
			{
				return (StringNormalize.Mode)this.forward;
			}
		}

		// Token: 0x1700A4EC RID: 42220
		// (get) Token: 0x06020312 RID: 131858 RVA: 0x00B27D07 File Offset: 0x00B25F07
		public StringNormalize.Mode ToLob
		{
			get
			{
				return (StringNormalize.Mode)this.backward;
			}
		}

		// Token: 0x06020313 RID: 131859 RVA: 0x00B27D10 File Offset: 0x00B25F10
		internal StringNormalize(IDictionary<string, string> configuration)
		{
			this.forward = -1;
			this.backward = -1;
			for (int i = 0; i < 3; i++)
			{
				if (configuration["FromLOB"] == ((StringNormalize.Mode)i).ToString())
				{
					this.forward = i;
				}
				if (configuration["ToLOB"] == ((StringNormalize.Mode)i).ToString())
				{
					this.backward = i;
				}
			}
			if (this.forward == -1 || this.backward == -1)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x06020314 RID: 131860 RVA: 0x00B27DA0 File Offset: 0x00B25FA0
		internal override IDictionary<string, string> GetConfiguration()
		{
			return new Dictionary<string, string>
			{
				{
					"FromLOB",
					((StringNormalize.Mode)this.forward).ToString()
				},
				{
					"ToLOB",
					((StringNormalize.Mode)this.backward).ToString()
				}
			};
		}

		// Token: 0x06020315 RID: 131861 RVA: 0x00B27DEA File Offset: 0x00B25FEA
		internal override void Apply(ref object value)
		{
			if (this.forward == 1 && value == null)
			{
				value = string.Empty;
				return;
			}
			if (this.forward == 2 && string.Empty.Equals(value))
			{
				value = null;
			}
		}

		// Token: 0x06020316 RID: 131862 RVA: 0x00B27E1B File Offset: 0x00B2601B
		internal override void ReverseApply(ref object value)
		{
			if (this.backward == 1 && value == null)
			{
				value = string.Empty;
				return;
			}
			if (this.backward == 2 && string.Empty.Equals(value))
			{
				value = null;
			}
		}

		// Token: 0x06020317 RID: 131863 RVA: 0x00B27E4C File Offset: 0x00B2604C
		internal override void ApplyToType(ref Type type)
		{
		}

		// Token: 0x06020318 RID: 131864 RVA: 0x00B27E4E File Offset: 0x00B2604E
		internal override void ApplyToTypeName(ref string typeName)
		{
		}

		// Token: 0x06020319 RID: 131865 RVA: 0x00B27E50 File Offset: 0x00B26050
		internal override bool CanApplyToType(Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x0602031A RID: 131866 RVA: 0x00B27E64 File Offset: 0x00B26064
		internal static InterpretedRule SpecificDeserialization(string serialized)
		{
			int num = (int)(serialized[0] - 'A');
			return new StringNormalize
			{
				forward = num / 10,
				backward = num % 10
			};
		}

		// Token: 0x0602031B RID: 131867 RVA: 0x00B27E98 File Offset: 0x00B26098
		internal override string SpecificSerialization()
		{
			return ((char)(65 + this.forward * 10 + this.backward)).ToString();
		}

		// Token: 0x1700A4ED RID: 42221
		// (get) Token: 0x0602031C RID: 131868 RVA: 0x00B27EC1 File Offset: 0x00B260C1
		internal override char TypeCode
		{
			get
			{
				return 'S';
			}
		}

		// Token: 0x1700A4EE RID: 42222
		// (get) Token: 0x0602031D RID: 131869 RVA: 0x00B27EC5 File Offset: 0x00B260C5
		internal override string RuleName
		{
			get
			{
				return "NormalizeString";
			}
		}

		// Token: 0x0401A4DB RID: 107739
		private int forward;

		// Token: 0x0401A4DC RID: 107740
		private int backward;

		// Token: 0x0200360E RID: 13838
		public enum Mode
		{
			// Token: 0x0401A4DE RID: 107742
			NoChange,
			// Token: 0x0401A4DF RID: 107743
			NormalizeToEmptyString,
			// Token: 0x0401A4E0 RID: 107744
			NormalizeToNull
		}
	}
}
