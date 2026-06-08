using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200360F RID: 13839
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DateTimeNormalize : InterpretedRule
	{
		// Token: 0x0602031E RID: 131870 RVA: 0x00B27ECC File Offset: 0x00B260CC
		private DateTimeNormalize(int mode)
		{
			this.backEndMode = mode;
		}

		// Token: 0x0602031F RID: 131871 RVA: 0x00B27EDC File Offset: 0x00B260DC
		public DateTimeNormalize(DateTimeKind lobKind)
		{
			switch (lobKind)
			{
			case DateTimeKind.Unspecified:
				this.backEndMode = 3;
				return;
			case DateTimeKind.Utc:
				this.backEndMode = 1;
				return;
			case DateTimeKind.Local:
				this.backEndMode = 2;
				return;
			default:
				return;
			}
		}

		// Token: 0x06020320 RID: 131872 RVA: 0x00B27F1C File Offset: 0x00B2611C
		internal DateTimeNormalize(IDictionary<string, string> configuration)
		{
			string text;
			if ((text = configuration["LobDateTimeMode"]) != null)
			{
				if (text == "UTC")
				{
					this.backEndMode = 1;
					return;
				}
				if (text == "Local")
				{
					this.backEndMode = 2;
					return;
				}
				if (text == "Unspecified")
				{
					this.backEndMode = 3;
					return;
				}
				if (text == "Fixed")
				{
					this.backEndMode = 4;
					throw new NotImplementedException();
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x1700A4EF RID: 42223
		// (get) Token: 0x06020321 RID: 131873 RVA: 0x00B27FA0 File Offset: 0x00B261A0
		public DateTimeKind LobDateTimeKind
		{
			get
			{
				switch (this.backEndMode)
				{
				case 1:
					return DateTimeKind.Utc;
				case 2:
					return DateTimeKind.Local;
				case 3:
					return DateTimeKind.Unspecified;
				default:
					return DateTimeKind.Local;
				}
			}
		}

		// Token: 0x06020322 RID: 131874 RVA: 0x00B27FD4 File Offset: 0x00B261D4
		internal override IDictionary<string, string> GetConfiguration()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			switch (this.backEndMode)
			{
			case 1:
				dictionary.Add("LobDateTimeMode", "UTC");
				break;
			case 2:
				dictionary.Add("LobDateTimeMode", "Local");
				break;
			case 3:
				dictionary.Add("LobDateTimeMode", "Unspecified");
				break;
			}
			return dictionary;
		}

		// Token: 0x06020323 RID: 131875 RVA: 0x00B2803C File Offset: 0x00B2623C
		internal override void Apply(ref object value)
		{
			DateTime? dateTime = value as DateTime?;
			if (dateTime != null)
			{
				bool flag = value.GetType() == typeof(DateTime?);
				DateTime value2 = dateTime.Value;
				switch (value2.Kind)
				{
				case DateTimeKind.Unspecified:
					if (this.backEndMode == 1 || this.backEndMode == 3)
					{
						value = DateTime.SpecifyKind(value2, DateTimeKind.Utc);
					}
					else if (this.backEndMode == 2)
					{
						value = value2.ToUniversalTime();
					}
					else if (this.backEndMode == 4)
					{
					}
					break;
				case DateTimeKind.Utc:
					if (this.backEndMode == 2)
					{
						value = value2.ToUniversalTime();
					}
					else
					{
						int num = this.backEndMode;
					}
					break;
				case DateTimeKind.Local:
					if (this.backEndMode == 1 || this.backEndMode == 2)
					{
						value = value2.ToUniversalTime();
					}
					else if (this.backEndMode == 3)
					{
						value = DateTime.SpecifyKind(value2, DateTimeKind.Utc);
					}
					else if (this.backEndMode == 4)
					{
					}
					break;
				}
				if (flag)
				{
					value = (DateTime?)value;
				}
			}
		}

		// Token: 0x06020324 RID: 131876 RVA: 0x00B28164 File Offset: 0x00B26364
		internal override void ReverseApply(ref object value)
		{
			DateTime? dateTime = value as DateTime?;
			if (dateTime != null)
			{
				bool flag = value.GetType() == typeof(DateTime?);
				DateTime value2 = dateTime.Value;
				switch (value2.Kind)
				{
				case DateTimeKind.Unspecified:
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_DateTimeIsUnspecified"));
				case DateTimeKind.Utc:
					if (this.backEndMode == 2)
					{
						value = value2.ToLocalTime();
					}
					else if (this.backEndMode == 3)
					{
						value = DateTime.SpecifyKind(value2, DateTimeKind.Unspecified);
					}
					else
					{
						int num = this.backEndMode;
					}
					break;
				case DateTimeKind.Local:
					if (this.backEndMode == 1)
					{
						value = value2.ToUniversalTime();
					}
					else if (this.backEndMode == 3)
					{
						value = DateTime.SpecifyKind(value2, DateTimeKind.Unspecified);
					}
					else if (this.backEndMode == 4)
					{
					}
					break;
				}
				if (flag)
				{
					value = (DateTime?)value;
				}
			}
		}

		// Token: 0x06020325 RID: 131877 RVA: 0x00B28266 File Offset: 0x00B26466
		internal override void ApplyToType(ref Type type)
		{
		}

		// Token: 0x06020326 RID: 131878 RVA: 0x00B28268 File Offset: 0x00B26468
		internal override void ApplyToTypeName(ref string typeName)
		{
		}

		// Token: 0x06020327 RID: 131879 RVA: 0x00B2826A File Offset: 0x00B2646A
		internal override bool CanApplyToType(Type type)
		{
			return type == typeof(DateTime) || type == typeof(DateTime?);
		}

		// Token: 0x06020328 RID: 131880 RVA: 0x00B28290 File Offset: 0x00B26490
		internal static InterpretedRule SpecificDeserialization(string serialized)
		{
			return new DateTimeNormalize((int)(serialized[0] - 'A'));
		}

		// Token: 0x06020329 RID: 131881 RVA: 0x00B282A4 File Offset: 0x00B264A4
		internal override string SpecificSerialization()
		{
			return ((char)(65 + this.backEndMode)).ToString();
		}

		// Token: 0x1700A4F0 RID: 42224
		// (get) Token: 0x0602032A RID: 131882 RVA: 0x00B282C3 File Offset: 0x00B264C3
		internal override char TypeCode
		{
			get
			{
				return 'D';
			}
		}

		// Token: 0x1700A4F1 RID: 42225
		// (get) Token: 0x0602032B RID: 131883 RVA: 0x00B282C7 File Offset: 0x00B264C7
		internal override string RuleName
		{
			get
			{
				return "NormalizeDateTime";
			}
		}

		// Token: 0x0401A4E1 RID: 107745
		private int backEndMode;
	}
}
